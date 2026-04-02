#!/bin/bash
set -e
set -o pipefail

# AWS ECS Fargate Deployment Script for SyntheticLegacyCZDotNetApp
# This script deploys the containerized application to AWS ECS Fargate

echo "=========================================="
echo "AWS ECS Fargate Deployment Script"
echo "=========================================="
echo ""

# Project configuration
PROJECT_NAME="syntheticlegacyczdotnetapp"
SERVICE_NAME="${PROJECT_NAME}-service"
TASK_FAMILY="${PROJECT_NAME}-task"

# Prompt for AWS configuration
echo "=== AWS Configuration ==="
read -p "Enter AWS Region (e.g., us-east-1): " AWS_REGION
read -p "Enter ECS Cluster Name (e.g., my-ecs-cluster): " CLUSTER_NAME

# Get AWS Account ID
echo ""
echo "Retrieving AWS Account ID..."
ACCOUNT_ID=$(aws sts get-caller-identity --query Account --output text)
if [ $? -ne 0 ]; then
    echo "ERROR: Failed to retrieve AWS Account ID. Ensure AWS CLI is configured."
    exit 1
fi
echo "AWS Account ID: $ACCOUNT_ID"

# Check if cluster exists, create if not
echo ""
echo "Checking if ECS cluster exists..."
aws ecs describe-clusters --clusters "$CLUSTER_NAME" --region "$AWS_REGION" >/dev/null 2>&1 || {
    echo "Cluster does not exist. Creating ECS cluster..."
    aws ecs create-cluster --cluster-name "$CLUSTER_NAME" --region "$AWS_REGION"
    echo "ECS cluster created successfully"
}

# Prompt for network configuration
echo ""
echo "=== Network Configuration ==="
read -p "Enter VPC ID (e.g., vpc-0abc123def456): " VPC_ID
read -p "Enter Subnet IDs comma-separated (e.g., subnet-0abc123,subnet-0def456): " SUBNET_IDS
read -p "Enter Security Group ID (e.g., sg-0abc123def): " SECURITY_GROUP

# Convert comma-separated subnets to array
IFS=',' read -ra SUBNETS <<< "$SUBNET_IDS"
SUBNET_1="${SUBNETS[0]}"
SUBNET_2="${SUBNETS[1]:-$SUBNET_1}"

# Prompt for Docker image
echo ""
echo "=== Docker Image Configuration ==="
read -p "Enter Docker Image URI (e.g., 123456789.dkr.ecr.us-east-1.amazonaws.com/app:latest): " IMAGE_URI

# Prompt for application configuration
echo ""
echo "=== Application Configuration ==="
read -p "Enter Redis Connection String (default: redis:6379): " REDIS_CONNECTION
REDIS_CONNECTION=${REDIS_CONNECTION:-redis:6379}

read -p "Enter JWT Authority URL (default: https://your-identity-server.com): " JWT_AUTHORITY
JWT_AUTHORITY=${JWT_AUTHORITY:-https://your-identity-server.com}

read -p "Enter JWT Audience (default: legacy-app-api): " JWT_AUDIENCE
JWT_AUDIENCE=${JWT_AUDIENCE:-legacy-app-api}

# Load balancer configuration
echo ""
echo "=== Load Balancer Configuration ==="
read -p "Do you need a load balancer for this service? (y/n): " NEED_LB

if [ "$NEED_LB" == "y" ] || [ "$NEED_LB" == "Y" ]; then
    echo ""
    echo "Creating Application Load Balancer and Target Group..."
    
    # Create target group with target-type ip (required for Fargate awsvpc mode)
    TG_NAME="${PROJECT_NAME}-tg"
    TARGET_GROUP_ARN=$(aws elbv2 create-target-group \
        --name "$TG_NAME" \
        --protocol HTTP \
        --port 8080 \
        --vpc-id "$VPC_ID" \
        --target-type ip \
        --health-check-enabled \
        --health-check-path /health \
        --health-check-interval-seconds 30 \
        --health-check-timeout-seconds 5 \
        --healthy-threshold-count 2 \
        --unhealthy-threshold-count 3 \
        --region "$AWS_REGION" \
        --query 'TargetGroups[0].TargetGroupArn' \
        --output text 2>/dev/null || echo "")
    
    if [ -z "$TARGET_GROUP_ARN" ]; then
        echo "Target group may already exist. Retrieving existing target group..."
        TARGET_GROUP_ARN=$(aws elbv2 describe-target-groups \
            --names "$TG_NAME" \
            --region "$AWS_REGION" \
            --query 'TargetGroups[0].TargetGroupArn' \
            --output text 2>/dev/null || echo "")
    fi
    
    if [ -z "$TARGET_GROUP_ARN" ]; then
        echo "ERROR: Failed to create or retrieve target group"
        exit 1
    fi
    
    echo "Target Group ARN: $TARGET_GROUP_ARN"
    
    # Update service definition with load balancer configuration
    TEMP_SERVICE_DEF="/tmp/service-definition-${PROJECT_NAME}.json"
    cp ecs/service-definition.json "$TEMP_SERVICE_DEF"
else
    # Remove load balancer configuration from service definition
    echo "Skipping load balancer configuration..."
    TEMP_SERVICE_DEF="/tmp/service-definition-${PROJECT_NAME}.json"
    jq 'del(.loadBalancers) | del(.healthCheckGracePeriodSeconds)' ecs/service-definition.json > "$TEMP_SERVICE_DEF"
fi

# Create CloudWatch log group
echo ""
echo "Creating CloudWatch log group..."
aws logs create-log-group --log-group-name "/ecs/${PROJECT_NAME}" --region "$AWS_REGION" 2>/dev/null || echo "Log group already exists"

# Replace placeholders in task definition
echo ""
echo "Preparing task definition..."
TEMP_TASK_DEF="/tmp/task-definition-${PROJECT_NAME}.json"
sed "s|{{IMAGE_URI}}|$IMAGE_URI|g; \
     s|{{AWS_REGION}}|$AWS_REGION|g; \
     s|{{ACCOUNT_ID}}|$ACCOUNT_ID|g; \
     s|{{REDIS_CONNECTION}}|$REDIS_CONNECTION|g; \
     s|{{JWT_AUTHORITY}}|$JWT_AUTHORITY|g; \
     s|{{JWT_AUDIENCE}}|$JWT_AUDIENCE|g" \
     ecs/task-definition.json > "$TEMP_TASK_DEF"

# Register task definition
echo ""
echo "Registering ECS task definition..."
TASK_DEF_ARN=$(aws ecs register-task-definition \
    --cli-input-json file://"$TEMP_TASK_DEF" \
    --region "$AWS_REGION" \
    --query 'taskDefinition.taskDefinitionArn' \
    --output text)

if [ $? -ne 0 ] || [ -z "$TASK_DEF_ARN" ]; then
    echo "ERROR: Failed to register task definition"
    exit 1
fi

echo "Task definition registered: $TASK_DEF_ARN"

# Replace placeholders in service definition
echo ""
echo "Preparing service definition..."
sed -i "s|{{CLUSTER_NAME}}|$CLUSTER_NAME|g; \
        s|{{SUBNET_1}}|$SUBNET_1|g; \
        s|{{SUBNET_2}}|$SUBNET_2|g; \
        s|{{SECURITY_GROUP}}|$SECURITY_GROUP|g; \
        s|{{TARGET_GROUP_ARN}}|$TARGET_GROUP_ARN|g" \
        "$TEMP_SERVICE_DEF"

# Check if service exists
echo ""
echo "Checking if ECS service exists..."
EXISTING_SERVICE=$(aws ecs describe-services \
    --cluster "$CLUSTER_NAME" \
    --services "$SERVICE_NAME" \
    --region "$AWS_REGION" \
    --query 'services[?status==`ACTIVE`].serviceName' \
    --output text 2>/dev/null || echo "")

if [ -z "$EXISTING_SERVICE" ] || [ "$EXISTING_SERVICE" == "None" ]; then
    # Create new service
    echo "Service does not exist. Creating new ECS service..."
    aws ecs create-service \
        --cli-input-json file://"$TEMP_SERVICE_DEF" \
        --region "$AWS_REGION"
    
    if [ $? -ne 0 ]; then
        echo "ERROR: Failed to create ECS service"
        exit 1
    fi
    
    echo "ECS service created successfully"
else
    # Update existing service
    echo "Service exists. Updating ECS service..."
    aws ecs update-service \
        --cluster "$CLUSTER_NAME" \
        --service "$SERVICE_NAME" \
        --task-definition "$TASK_DEF_ARN" \
        --desired-count 2 \
        --force-new-deployment \
        --region "$AWS_REGION"
    
    if [ $? -ne 0 ]; then
        echo "ERROR: Failed to update ECS service"
        exit 1
    fi
    
    echo "ECS service updated successfully"
fi

# Wait for service to stabilize
echo ""
echo "Waiting for service to stabilize (this may take a few minutes)..."
aws ecs wait services-stable \
    --cluster "$CLUSTER_NAME" \
    --services "$SERVICE_NAME" \
    --region "$AWS_REGION"

if [ $? -ne 0 ]; then
    echo "WARNING: Service did not stabilize within the expected time"
else
    echo "Service is stable"
fi

# Verify deployment
echo ""
echo "=========================================="
echo "Deployment Verification"
echo "=========================================="
aws ecs describe-services \
    --cluster "$CLUSTER_NAME" \
    --services "$SERVICE_NAME" \
    --region "$AWS_REGION" \
    --query 'services[0].{ServiceName:serviceName,Status:status,DesiredCount:desiredCount,RunningCount:runningCount,TaskDefinition:taskDefinition}' \
    --output table

# Display access information
echo ""
echo "=========================================="
echo "Deployment Completed Successfully"
echo "=========================================="
echo "Cluster: $CLUSTER_NAME"
echo "Service: $SERVICE_NAME"
echo "Task Definition: $TASK_DEF_ARN"
echo "Region: $AWS_REGION"
echo ""

if [ "$NEED_LB" == "y" ] || [ "$NEED_LB" == "Y" ]; then
    echo "Load Balancer Target Group: $TARGET_GROUP_ARN"
    echo ""
    echo "To access your application, configure a load balancer listener"
    echo "to forward traffic to the target group."
fi

echo ""
echo "CloudWatch Logs: /ecs/${PROJECT_NAME}"
echo "View logs: aws logs tail /ecs/${PROJECT_NAME} --follow --region $AWS_REGION"
echo ""
echo "Troubleshooting:"
echo "- Check task status: aws ecs describe-tasks --cluster $CLUSTER_NAME --tasks <task-id> --region $AWS_REGION"
echo "- View service events: aws ecs describe-services --cluster $CLUSTER_NAME --services $SERVICE_NAME --region $AWS_REGION"
echo ""

# Cleanup temporary files
rm -f "$TEMP_TASK_DEF" "$TEMP_SERVICE_DEF"
