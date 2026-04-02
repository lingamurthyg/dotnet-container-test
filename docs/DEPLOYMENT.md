# AWS ECS Fargate Deployment Guide
## SyntheticLegacyCZDotNetApp - .NET 6.0 Application

This guide provides comprehensive instructions for deploying the SyntheticLegacyCZDotNetApp to AWS ECS Fargate.

---

## Table of Contents

1. [Prerequisites](#prerequisites)
2. [Project Overview](#project-overview)
3. [Local Development Setup](#local-development-setup)
4. [Docker Containerization](#docker-containerization)
5. [AWS ECS Fargate Prerequisites](#aws-ecs-fargate-prerequisites)
6. [ECS Fargate Setup](#ecs-fargate-setup)
7. [Building and Pushing Docker Images](#building-and-pushing-docker-images)
8. [ECS Task Definition Explained](#ecs-task-definition-explained)
9. [ECS Service Configuration](#ecs-service-configuration)
10. [Deployment Walkthrough](#deployment-walkthrough)
11. [Configuration Management](#configuration-management)
12. [Monitoring and Logging](#monitoring-and-logging)
13. [Troubleshooting](#troubleshooting)
14. [Scaling and Management](#scaling-and-management)
15. [Security Considerations](#security-considerations)
16. [Performance Optimization](#performance-optimization)

---

## Prerequisites

### Required Tools

- **Docker Desktop** (v20.10+)
  - Download: https://www.docker.com/products/docker-desktop
  - Verify: `docker --version`

- **AWS CLI** (v2.0+)
  - Download: https://aws.amazon.com/cli/
  - Verify: `aws --version`
  - Configure: `aws configure`

- **.NET 6.0 SDK** (for local development)
  - Download: https://dotnet.microsoft.com/download/dotnet/6.0
  - Verify: `dotnet --version`

- **Git** (for version control)
  - Download: https://git-scm.com/
  - Verify: `git --version`

### AWS Account Requirements

- Active AWS account with appropriate permissions
- IAM user with programmatic access
- Required IAM permissions:
  - ECS full access
  - ECR full access
  - CloudWatch Logs write access
  - VPC and networking permissions
  - IAM role creation (for task execution)

---

## Project Overview

### Technology Stack

- **Framework**: .NET 6.0 (ASP.NET Core)
- **Application Type**: Web API / Web Application
- **Build Tool**: dotnet CLI
- **Deployment Model**: Framework-dependent
- **Container Base**: Amazon Linux with .NET 6.0 runtime
- **Target Platform**: AWS ECS Fargate

### Application Architecture

```
SyntheticLegacyCZDotNetApp/
├── Configuration/          # Configuration services
├── FileSystem/            # File system abstractions
├── Framework/             # Framework utilities
├── IIS/                   # IIS compatibility layer
├── Logging/               # Logging services
├── Memory/                # Memory management
├── Networking/            # Network services
├── Platform/              # Platform abstractions
├── Registry/              # Registry services
├── Runtime/               # Runtime services
├── Security/              # Security services
├── Services/              # Application services
├── State/                 # State management
├── WindowsServices/       # Windows service compatibility
├── Program.cs             # Application entry point
├── Startup.cs             # ASP.NET Core startup configuration
├── appsettings.json       # Application configuration
└── SyntheticLegacyCZDotNetApp.csproj
```

### Key Features

- **Containerized Architecture**: Fully containerized for cloud deployment
- **Health Checks**: Built-in health endpoint at `/health`
- **Distributed Caching**: Redis integration for session and cache
- **Authentication**: JWT Bearer token authentication
- **Logging**: Structured logging to CloudWatch
- **Configuration**: Environment-based configuration management

### Application Ports

- **HTTP Port**: 8080 (configurable via `PORT` environment variable)
- **Health Check**: `/health` endpoint

---

## Local Development Setup

### 1. Clone the Repository

```bash
git clone <repository-url>
cd "Backend Services"
```

### 2. Restore Dependencies

```bash
dotnet restore SyntheticLegacyCZDotNetApp.csproj
```

### 3. Build the Application

```bash
dotnet build SyntheticLegacyCZDotNetApp.csproj -c Release
```

### 4. Run Locally

```bash
dotnet run --project SyntheticLegacyCZDotNetApp.csproj
```

The application will start on `http://localhost:8080`

### 5. Test Health Endpoint

```bash
curl http://localhost:8080/health
```

Expected response: `Healthy`

---

## Docker Containerization

### Understanding the Dockerfile

The Dockerfile uses a multi-stage build approach optimized for .NET 6.0:

**Stage 1: Builder**
- Base: `mcr.microsoft.com/dotnet/sdk:6.0`
- Restores NuGet packages
- Builds the application in Release mode
- Publishes to `/app/publish`

**Stage 2: Runtime**
- Base: `amazonlinux:latest` (as specified)
- Installs .NET 6.0 runtime
- Creates non-root user for security
- Copies published application
- Exposes port 8080

### Build Docker Image Locally

```bash
docker build -t syntheticlegacyczdotnetapp:latest -f Dockerfile .
```

### Run Container Locally

```bash
docker run -d \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  --name syntheticlegacyczdotnetapp \
  syntheticlegacyczdotnetapp:latest
```

### Test Container

```bash
curl http://localhost:8080/health
```

### View Container Logs

```bash
docker logs -f syntheticlegacyczdotnetapp
```

### Stop and Remove Container

```bash
docker stop syntheticlegacyczdotnetapp
docker rm syntheticlegacyczdotnetapp
```

---

## AWS ECS Fargate Prerequisites

### 1. AWS CLI Configuration

Configure AWS CLI with your credentials:

```bash
aws configure
```

Provide:
- AWS Access Key ID
- AWS Secret Access Key
- Default region (e.g., `us-east-1`)
- Default output format (e.g., `json`)

### 2. Create VPC and Networking (if not exists)

#### Option A: Use Default VPC

Most AWS accounts have a default VPC. Check:

```bash
aws ec2 describe-vpcs --filters "Name=isDefault,Values=true"
```

#### Option B: Create New VPC

```bash
# Create VPC
aws ec2 create-vpc --cidr-block 10.0.0.0/16

# Create Subnets (at least 2 in different AZs)
aws ec2 create-subnet --vpc-id <vpc-id> --cidr-block 10.0.1.0/24 --availability-zone us-east-1a
aws ec2 create-subnet --vpc-id <vpc-id> --cidr-block 10.0.2.0/24 --availability-zone us-east-1b

# Create Internet Gateway
aws ec2 create-internet-gateway
aws ec2 attach-internet-gateway --vpc-id <vpc-id> --internet-gateway-id <igw-id>

# Create Route Table
aws ec2 create-route-table --vpc-id <vpc-id>
aws ec2 create-route --route-table-id <rt-id> --destination-cidr-block 0.0.0.0/0 --gateway-id <igw-id>
```

### 3. Create Security Group

```bash
# Create security group
aws ec2 create-security-group \
  --group-name syntheticlegacyczdotnetapp-sg \
  --description "Security group for SyntheticLegacyCZDotNetApp" \
  --vpc-id <vpc-id>

# Allow inbound HTTP traffic on port 8080
aws ec2 authorize-security-group-ingress \
  --group-id <sg-id> \
  --protocol tcp \
  --port 8080 \
  --cidr 0.0.0.0/0

# Allow outbound traffic
aws ec2 authorize-security-group-egress \
  --group-id <sg-id> \
  --protocol -1 \
  --cidr 0.0.0.0/0
```

### 4. Create IAM Roles

#### ECS Task Execution Role

This role allows ECS to pull images from ECR and write logs to CloudWatch.

```bash
# Create trust policy file
cat > ecs-task-execution-trust-policy.json <<EOF
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Principal": {
        "Service": "ecs-tasks.amazonaws.com"
      },
      "Action": "sts:AssumeRole"
    }
  ]
}
EOF

# Create role
aws iam create-role \
  --role-name ecsTaskExecutionRole \
  --assume-role-policy-document file://ecs-task-execution-trust-policy.json

# Attach AWS managed policy
aws iam attach-role-policy \
  --role-name ecsTaskExecutionRole \
  --policy-arn arn:aws:iam::aws:policy/service-role/AmazonECSTaskExecutionRolePolicy
```

#### ECS Task Role (Optional)

This role grants permissions to the application running in the container.

```bash
# Create task role
aws iam create-role \
  --role-name ecsTaskRole \
  --assume-role-policy-document file://ecs-task-execution-trust-policy.json

# Attach policies as needed (e.g., S3, DynamoDB, etc.)
```

### 5. Create CloudWatch Log Group

```bash
aws logs create-log-group --log-group-name /ecs/syntheticlegacyczdotnetapp
```

---

## ECS Fargate Setup

### Understanding ECS Fargate

AWS Fargate is a serverless compute engine for containers that:
- Eliminates the need to manage EC2 instances
- Automatically scales based on demand
- Charges only for resources used
- Provides built-in security and isolation

### ECS Components

1. **Cluster**: Logical grouping of tasks and services
2. **Task Definition**: Blueprint for your application (like a Dockerfile for ECS)
3. **Service**: Maintains desired number of tasks running
4. **Task**: Running instance of a task definition

### Valid Fargate CPU/Memory Combinations

| CPU (vCPU) | Memory (MB) |
|------------|-------------|
| 256 (.25)  | 512, 1024, 2048 |
| 512 (.5)   | 1024, 2048, 3072, 4096 |
| 1024 (1)   | 2048-8192 (increments of 1024) |
| 2048 (2)   | 4096-16384 (increments of 1024) |
| 4096 (4)   | 8192-30720 (increments of 1024) |

**Default Configuration**: CPU: 512, Memory: 1024

---

## Building and Pushing Docker Images

### Option 1: Using build-push.sh (Linux/macOS)

```bash
cd scripts
chmod +x build-push.sh
./build-push.sh
```

Follow the prompts:
1. Select registry type (1 for ECR, 2 for Docker Hub)
2. Provide registry credentials
3. Enter image tag (default: latest)

### Option 2: Using build-push.bat (Windows)

```cmd
cd scripts
build-push.bat
```

Follow the same prompts as above.

### Manual Build and Push to ECR

```bash
# Set variables
AWS_REGION=us-east-1
AWS_ACCOUNT_ID=$(aws sts get-caller-identity --query Account --output text)
ECR_REPO=syntheticlegacyczdotnetapp
IMAGE_TAG=latest

# Authenticate with ECR
aws ecr get-login-password --region $AWS_REGION | \
  docker login --username AWS --password-stdin \
  $AWS_ACCOUNT_ID.dkr.ecr.$AWS_REGION.amazonaws.com

# Create ECR repository (if not exists)
aws ecr create-repository --repository-name $ECR_REPO --region $AWS_REGION

# Build image
docker build -t $ECR_REPO:$IMAGE_TAG -f Dockerfile .

# Tag image
docker tag $ECR_REPO:$IMAGE_TAG \
  $AWS_ACCOUNT_ID.dkr.ecr.$AWS_REGION.amazonaws.com/$ECR_REPO:$IMAGE_TAG

# Push image
docker push $AWS_ACCOUNT_ID.dkr.ecr.$AWS_REGION.amazonaws.com/$ECR_REPO:$IMAGE_TAG
```

---

## ECS Task Definition Explained

The task definition (`ecs/task-definition.json`) defines:

### Key Configuration

```json
{
  "family": "syntheticlegacyczdotnetapp-task",
  "networkMode": "awsvpc",              // Required for Fargate
  "requiresCompatibilities": ["FARGATE"], // Fargate launch type
  "cpu": "512",                          // 0.5 vCPU
  "memory": "1024",                      // 1 GB RAM
  "executionRoleArn": "...",             // Role for ECS agent
  "taskRoleArn": "...",                  // Role for application
  "containerDefinitions": [...]
}
```

### Container Definition

- **name**: Container identifier
- **image**: Docker image URI (replaced during deployment)
- **essential**: true (task fails if container fails)
- **portMappings**: Container port 8080
- **environment**: Application configuration variables
- **logConfiguration**: CloudWatch Logs integration

### Environment Variables

The task definition includes:
- ASP.NET Core configuration
- Application paths
- Redis connection
- JWT authentication settings
- Logging configuration

---

## ECS Service Configuration

The service definition (`ecs/service-definition.json`) defines:

### Key Configuration

```json
{
  "serviceName": "syntheticlegacyczdotnetapp-service",
  "launchType": "FARGATE",
  "desiredCount": 2,                    // Number of tasks
  "networkConfiguration": {
    "awsvpcConfiguration": {
      "subnets": [...],                 // VPC subnets
      "securityGroups": [...],          // Security groups
      "assignPublicIp": "ENABLED"       // Public IP assignment
    }
  },
  "loadBalancers": [...],               // Optional ALB integration
  "deploymentConfiguration": {
    "maximumPercent": 200,              // Rolling update config
    "minimumHealthyPercent": 50
  }
}
```

### Deployment Strategy

- **Rolling Update**: Gradually replaces old tasks with new ones
- **Circuit Breaker**: Automatically rolls back failed deployments
- **Health Check Grace Period**: 300 seconds for application startup

---

## Deployment Walkthrough

### Step 1: Prepare Environment

Ensure you have:
- Docker image pushed to ECR
- VPC and subnets configured
- Security group created
- IAM roles created
- CloudWatch log group created

### Step 2: Run Deployment Script

#### Linux/macOS

```bash
cd scripts
chmod +x deploy-image.sh
./deploy-image.sh
```

#### Windows

```cmd
cd scripts
deploy-image.bat
```

### Step 3: Provide Configuration

The script will prompt for:

1. **AWS Region**: e.g., `us-east-1`
2. **ECS Cluster Name**: e.g., `my-ecs-cluster`
3. **VPC ID**: e.g., `vpc-0abc123def456`
4. **Subnet IDs**: e.g., `subnet-0abc123,subnet-0def456`
5. **Security Group ID**: e.g., `sg-0abc123def`
6. **Docker Image URI**: e.g., `123456789.dkr.ecr.us-east-1.amazonaws.com/syntheticlegacyczdotnetapp:latest`
7. **Redis Connection**: e.g., `redis:6379`
8. **JWT Authority**: e.g., `https://your-identity-server.com`
9. **JWT Audience**: e.g., `legacy-app-api`
10. **Load Balancer**: y/n

### Step 4: Monitor Deployment

The script will:
1. Create/verify ECS cluster
2. Register task definition
3. Create/update ECS service
4. Wait for service to stabilize
5. Display deployment status

### Step 5: Verify Deployment

```bash
# Check service status
aws ecs describe-services \
  --cluster my-ecs-cluster \
  --services syntheticlegacyczdotnetapp-service \
  --region us-east-1

# List running tasks
aws ecs list-tasks \
  --cluster my-ecs-cluster \
  --service-name syntheticlegacyczdotnetapp-service \
  --region us-east-1

# View task details
aws ecs describe-tasks \
  --cluster my-ecs-cluster \
  --tasks <task-id> \
  --region us-east-1
```

---

## Configuration Management

### Environment Variables

Configure application behavior via environment variables in task definition:

#### ASP.NET Core Configuration

```json
{
  "name": "ASPNETCORE_ENVIRONMENT",
  "value": "Production"
}
```

#### Application Settings

```json
{
  "name": "ConnectionStrings__Redis",
  "value": "redis-host:6379"
}
```

### Secrets Management

For sensitive data, use AWS Secrets Manager:

```json
{
  "name": "JWT_SECRET",
  "valueFrom": "arn:aws:secretsmanager:region:account:secret:jwt-secret"
}
```

### Configuration Files

Mount configuration files using EFS (Elastic File System):

1. Create EFS file system
2. Mount to task
3. Store configuration files

---

## Monitoring and Logging

### CloudWatch Logs

View application logs:

```bash
# Tail logs
aws logs tail /ecs/syntheticlegacyczdotnetapp --follow --region us-east-1

# Filter logs
aws logs filter-log-events \
  --log-group-name /ecs/syntheticlegacyczdotnetapp \
  --filter-pattern "ERROR" \
  --region us-east-1
```

### CloudWatch Metrics

Monitor ECS metrics:
- CPU utilization
- Memory utilization
- Network I/O
- Task count

### Application Insights (Optional)

Integrate Application Insights for:
- Request tracking
- Dependency monitoring
- Exception tracking
- Performance metrics

Add to `.csproj`:

```xml
<PackageReference Include="Microsoft.ApplicationInsights.AspNetCore" Version="2.21.0" />
```

Configure in `Startup.cs`:

```csharp
services.AddApplicationInsightsTelemetry();
```

---

## Troubleshooting

### Common Issues

#### 1. Task Fails to Start

**Symptoms**: Tasks start and immediately stop

**Causes**:
- Invalid Docker image
- Insufficient memory/CPU
- Application crashes on startup
- Missing environment variables

**Solutions**:
```bash
# Check task stopped reason
aws ecs describe-tasks --cluster <cluster> --tasks <task-id> --query 'tasks[0].stoppedReason'

# View container logs
aws logs tail /ecs/syntheticlegacyczdotnetapp --since 10m
```

#### 2. Cannot Pull Image from ECR

**Symptoms**: "CannotPullContainerError"

**Causes**:
- Missing execution role permissions
- Invalid image URI
- ECR repository not accessible

**Solutions**:
```bash
# Verify execution role has ECR permissions
aws iam get-role-policy --role-name ecsTaskExecutionRole --policy-name ECRAccess

# Test ECR access
aws ecr describe-images --repository-name syntheticlegacyczdotnetapp
```

#### 3. Service Not Reaching Steady State

**Symptoms**: Service stuck in "RUNNING" with 0 tasks

**Causes**:
- Health check failures
- Network configuration issues
- Security group blocking traffic

**Solutions**:
```bash
# Check service events
aws ecs describe-services --cluster <cluster> --services <service> --query 'services[0].events'

# Verify security group rules
aws ec2 describe-security-groups --group-ids <sg-id>
```

#### 4. Application Not Accessible

**Symptoms**: Cannot reach application endpoint

**Causes**:
- Load balancer not configured
- Security group blocking traffic
- Tasks not registered with target group

**Solutions**:
```bash
# Check target group health
aws elbv2 describe-target-health --target-group-arn <tg-arn>

# Verify task network interface
aws ecs describe-tasks --cluster <cluster> --tasks <task-id> --query 'tasks[0].attachments[0].details'
```

### Debug Commands

```bash
# Get task public IP
aws ecs describe-tasks \
  --cluster <cluster> \
  --tasks <task-id> \
  --query 'tasks[0].attachments[0].details[?name==`networkInterfaceId`].value' \
  --output text | xargs -I {} aws ec2 describe-network-interfaces \
  --network-interface-ids {} \
  --query 'NetworkInterfaces[0].Association.PublicIp' \
  --output text

# Test connectivity
curl http://<public-ip>:8080/health

# View detailed task definition
aws ecs describe-task-definition --task-definition syntheticlegacyczdotnetapp-task
```

---

## Scaling and Management

### Manual Scaling

Update desired task count:

```bash
aws ecs update-service \
  --cluster my-ecs-cluster \
  --service syntheticlegacyczdotnetapp-service \
  --desired-count 4 \
  --region us-east-1
```

### Auto Scaling

Configure Service Auto Scaling:

```bash
# Register scalable target
aws application-autoscaling register-scalable-target \
  --service-namespace ecs \
  --resource-id service/my-ecs-cluster/syntheticlegacyczdotnetapp-service \
  --scalable-dimension ecs:service:DesiredCount \
  --min-capacity 2 \
  --max-capacity 10

# Create scaling policy (CPU-based)
aws application-autoscaling put-scaling-policy \
  --service-namespace ecs \
  --resource-id service/my-ecs-cluster/syntheticlegacyczdotnetapp-service \
  --scalable-dimension ecs:service:DesiredCount \
  --policy-name cpu-scaling-policy \
  --policy-type TargetTrackingScaling \
  --target-tracking-scaling-policy-configuration file://scaling-policy.json
```

**scaling-policy.json**:
```json
{
  "TargetValue": 70.0,
  "PredefinedMetricSpecification": {
    "PredefinedMetricType": "ECSServiceAverageCPUUtilization"
  },
  "ScaleInCooldown": 300,
  "ScaleOutCooldown": 60
}
```

### Blue/Green Deployments

Use AWS CodeDeploy for blue/green deployments:

1. Create CodeDeploy application
2. Configure deployment group
3. Update service to use CODE_DEPLOY deployment controller

### Rolling Updates

Update task definition and force new deployment:

```bash
aws ecs update-service \
  --cluster my-ecs-cluster \
  --service syntheticlegacyczdotnetapp-service \
  --task-definition syntheticlegacyczdotnetapp-task:2 \
  --force-new-deployment \
  --region us-east-1
```

---

## Security Considerations

### 1. Network Security

- Use private subnets for tasks
- Configure NAT Gateway for outbound traffic
- Restrict security group rules to minimum required
- Enable VPC Flow Logs for network monitoring

### 2. IAM Security

- Follow principle of least privilege
- Use separate roles for execution and task
- Rotate credentials regularly
- Enable CloudTrail for audit logging

### 3. Container Security

- Use non-root user in container (already configured)
- Scan images for vulnerabilities
- Keep base images updated
- Use AWS ECR image scanning

### 4. Data Security

- Encrypt data at rest (EFS, EBS)
- Encrypt data in transit (TLS/HTTPS)
- Use AWS Secrets Manager for sensitive data
- Enable encryption for CloudWatch Logs

### 5. Application Security

- Implement JWT authentication
- Use HTTPS for all endpoints
- Configure CORS policies
- Enable security headers

---

## Performance Optimization

### .NET Runtime Optimizations

1. **Use ReadyToRun Images**
   ```xml
   <PropertyGroup>
     <PublishReadyToRun>true</PublishReadyToRun>
   </PropertyGroup>
   ```

2. **Enable Tiered Compilation**
   ```json
   {
     "name": "DOTNET_TieredCompilation",
     "value": "1"
   }
   ```

3. **Configure Garbage Collection**
   ```json
   {
     "name": "DOTNET_gcServer",
     "value": "1"
   }
   ```

### Container Optimizations

1. **Right-size CPU/Memory**: Monitor usage and adjust
2. **Use Fargate Spot**: For non-critical workloads
3. **Enable Container Insights**: For detailed metrics
4. **Optimize Image Size**: Multi-stage builds, minimal base images

### Application Optimizations

1. **Enable Response Caching**
2. **Use Distributed Caching** (Redis)
3. **Implement Connection Pooling**
4. **Configure Async/Await Properly**
5. **Use Structured Logging** (Serilog)

### Monitoring Performance

```bash
# View CPU/Memory metrics
aws cloudwatch get-metric-statistics \
  --namespace AWS/ECS \
  --metric-name CPUUtilization \
  --dimensions Name=ServiceName,Value=syntheticlegacyczdotnetapp-service \
  --start-time 2024-01-01T00:00:00Z \
  --end-time 2024-01-02T00:00:00Z \
  --period 3600 \
  --statistics Average
```

---

## Additional Resources

### AWS Documentation

- [ECS Fargate Documentation](https://docs.aws.amazon.com/AmazonECS/latest/developerguide/AWS_Fargate.html)
- [ECS Task Definitions](https://docs.aws.amazon.com/AmazonECS/latest/developerguide/task_definitions.html)
- [ECS Service Definition](https://docs.aws.amazon.com/AmazonECS/latest/developerguide/service_definition_parameters.html)

### .NET Documentation

- [.NET 6.0 Documentation](https://docs.microsoft.com/en-us/dotnet/core/whats-new/dotnet-6)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Docker with .NET](https://docs.microsoft.com/en-us/dotnet/core/docker/introduction)

### Best Practices

- [AWS Well-Architected Framework](https://aws.amazon.com/architecture/well-architected/)
- [ECS Best Practices](https://docs.aws.amazon.com/AmazonECS/latest/bestpracticesguide/intro.html)
- [.NET Performance Best Practices](https://docs.microsoft.com/en-us/dotnet/core/performance/)

---

## Support and Maintenance

### Regular Maintenance Tasks

1. **Update Base Images**: Monthly
2. **Review Security Patches**: Weekly
3. **Monitor Costs**: Daily
4. **Review Logs**: Daily
5. **Update Dependencies**: Quarterly

### Backup and Disaster Recovery

1. **Task Definition Versions**: Automatically versioned
2. **Configuration Backup**: Store in version control
3. **Data Backup**: Use EFS snapshots or S3
4. **Multi-Region Deployment**: For high availability

---

## Conclusion

This guide provides a comprehensive overview of deploying the SyntheticLegacyCZDotNetApp to AWS ECS Fargate. Follow the steps carefully, and refer to the troubleshooting section for common issues.

For additional support, consult the AWS documentation or contact your DevOps team.

**Happy Deploying! 🚀**
