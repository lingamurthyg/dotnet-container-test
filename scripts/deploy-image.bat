@echo off
setlocal enabledelayedexpansion

REM AWS ECS Fargate Deployment Script for SyntheticLegacyCZDotNetApp (Windows)
REM This script deploys the containerized application to AWS ECS Fargate

echo ==========================================
echo AWS ECS Fargate Deployment Script
echo ==========================================
echo.

REM Project configuration
set PROJECT_NAME=syntheticlegacyczdotnetapp
set SERVICE_NAME=!PROJECT_NAME!-service
set TASK_FAMILY=!PROJECT_NAME!-task

REM Prompt for AWS configuration
echo === AWS Configuration ===
set /p AWS_REGION="Enter AWS Region (e.g., us-east-1): "
set /p CLUSTER_NAME="Enter ECS Cluster Name (e.g., my-ecs-cluster): "

REM Get AWS Account ID
echo.
echo Retrieving AWS Account ID...
for /f "delims=" %%i in ('aws sts get-caller-identity --query Account --output text') do set ACCOUNT_ID=%%i
if !ERRORLEVEL! neq 0 (
    echo ERROR: Failed to retrieve AWS Account ID. Ensure AWS CLI is configured.
    exit /b 1
)
echo AWS Account ID: !ACCOUNT_ID!

REM Check if cluster exists, create if not
echo.
echo Checking if ECS cluster exists...
aws ecs describe-clusters --clusters "!CLUSTER_NAME!" --region "!AWS_REGION!" >nul 2>&1
if !ERRORLEVEL! neq 0 (
    echo Cluster does not exist. Creating ECS cluster...
    aws ecs create-cluster --cluster-name "!CLUSTER_NAME!" --region "!AWS_REGION!"
    if !ERRORLEVEL! neq 0 (
        echo ERROR: Failed to create ECS cluster
        exit /b 1
    )
    echo ECS cluster created successfully
)

REM Prompt for network configuration
echo.
echo === Network Configuration ===
set /p VPC_ID="Enter VPC ID (e.g., vpc-0abc123def456): "
set /p SUBNET_IDS="Enter Subnet IDs comma-separated (e.g., subnet-0abc123,subnet-0def456): "
set /p SECURITY_GROUP="Enter Security Group ID (e.g., sg-0abc123def): "

REM Parse subnets
for /f "tokens=1,2 delims=," %%a in ("!SUBNET_IDS!") do (
    set SUBNET_1=%%a
    set SUBNET_2=%%b
)
if "!SUBNET_2!"=="" set SUBNET_2=!SUBNET_1!

REM Prompt for Docker image
echo.
echo === Docker Image Configuration ===
set /p IMAGE_URI="Enter Docker Image URI (e.g., 123456789.dkr.ecr.us-east-1.amazonaws.com/app:latest): "

REM Prompt for application configuration
echo.
echo === Application Configuration ===
set /p REDIS_CONNECTION="Enter Redis Connection String (default: redis:6379): "
if "!REDIS_CONNECTION!"=="" set REDIS_CONNECTION=redis:6379

set /p JWT_AUTHORITY="Enter JWT Authority URL (default: https://your-identity-server.com): "
if "!JWT_AUTHORITY!"=="" set JWT_AUTHORITY=https://your-identity-server.com

set /p JWT_AUDIENCE="Enter JWT Audience (default: legacy-app-api): "
if "!JWT_AUDIENCE!"=="" set JWT_AUDIENCE=legacy-app-api

REM Load balancer configuration
echo.
echo === Load Balancer Configuration ===
set /p NEED_LB="Do you need a load balancer for this service? (y/n): "

if /i "!NEED_LB!"=="y" (
    echo.
    echo Creating Application Load Balancer and Target Group...
    
    REM Create target group with target-type ip
    set TG_NAME=!PROJECT_NAME!-tg
    for /f "delims=" %%i in ('aws elbv2 create-target-group --name "!TG_NAME!" --protocol HTTP --port 8080 --vpc-id "!VPC_ID!" --target-type ip --health-check-enabled --health-check-path /health --health-check-interval-seconds 30 --health-check-timeout-seconds 5 --healthy-threshold-count 2 --unhealthy-threshold-count 3 --region "!AWS_REGION!" --query "TargetGroups[0].TargetGroupArn" --output text 2^>nul') do set TARGET_GROUP_ARN=%%i
    
    if "!TARGET_GROUP_ARN!"=="" (
        echo Target group may already exist. Retrieving existing target group...
        for /f "delims=" %%i in ('aws elbv2 describe-target-groups --names "!TG_NAME!" --region "!AWS_REGION!" --query "TargetGroups[0].TargetGroupArn" --output text 2^>nul') do set TARGET_GROUP_ARN=%%i
    )
    
    if "!TARGET_GROUP_ARN!"=="" (
        echo ERROR: Failed to create or retrieve target group
        exit /b 1
    )
    
    echo Target Group ARN: !TARGET_GROUP_ARN!
    
    REM Copy service definition
    set TEMP_SERVICE_DEF=%TEMP%\service-definition-!PROJECT_NAME!.json
    copy ecs\service-definition.json "!TEMP_SERVICE_DEF!" >nul
) else (
    echo Skipping load balancer configuration...
    set TEMP_SERVICE_DEF=%TEMP%\service-definition-!PROJECT_NAME!.json
    powershell -Command "(Get-Content ecs\service-definition.json | ConvertFrom-Json | Select-Object * -ExcludeProperty loadBalancers,healthCheckGracePeriodSeconds | ConvertTo-Json -Depth 10) | Set-Content '!TEMP_SERVICE_DEF!'"
)

REM Create CloudWatch log group
echo.
echo Creating CloudWatch log group...
aws logs create-log-group --log-group-name "/ecs/!PROJECT_NAME!" --region "!AWS_REGION!" 2>nul
if !ERRORLEVEL! neq 0 (
    echo Log group already exists or creation skipped
)

REM Prepare task definition
echo.
echo Preparing task definition...
set TEMP_TASK_DEF=%TEMP%\task-definition-!PROJECT_NAME!.json
powershell -Command "(Get-Content ecs\task-definition.json) -replace '{{IMAGE_URI}}','!IMAGE_URI!' -replace '{{AWS_REGION}}','!AWS_REGION!' -replace '{{ACCOUNT_ID}}','!ACCOUNT_ID!' -replace '{{REDIS_CONNECTION}}','!REDIS_CONNECTION!' -replace '{{JWT_AUTHORITY}}','!JWT_AUTHORITY!' -replace '{{JWT_AUDIENCE}}','!JWT_AUDIENCE!' | Set-Content '!TEMP_TASK_DEF!'"

REM Register task definition
echo.
echo Registering ECS task definition...
for /f "delims=" %%i in ('aws ecs register-task-definition --cli-input-json file://"!TEMP_TASK_DEF!" --region "!AWS_REGION!" --query "taskDefinition.taskDefinitionArn" --output text') do set TASK_DEF_ARN=%%i

if !ERRORLEVEL! neq 0 (
    echo ERROR: Failed to register task definition
    exit /b 1
)

if "!TASK_DEF_ARN!"=="" (
    echo ERROR: Task definition ARN is empty
    exit /b 1
)

echo Task definition registered: !TASK_DEF_ARN!

REM Prepare service definition
echo.
echo Preparing service definition...
powershell -Command "(Get-Content '!TEMP_SERVICE_DEF!') -replace '{{CLUSTER_NAME}}','!CLUSTER_NAME!' -replace '{{SUBNET_1}}','!SUBNET_1!' -replace '{{SUBNET_2}}','!SUBNET_2!' -replace '{{SECURITY_GROUP}}','!SECURITY_GROUP!' -replace '{{TARGET_GROUP_ARN}}','!TARGET_GROUP_ARN!' | Set-Content '!TEMP_SERVICE_DEF!'"

REM Check if service exists
echo.
echo Checking if ECS service exists...
for /f "delims=" %%i in ('aws ecs describe-services --cluster "!CLUSTER_NAME!" --services "!SERVICE_NAME!" --region "!AWS_REGION!" --query "services[?status==`ACTIVE`].serviceName" --output text 2^>nul') do set EXISTING_SERVICE=%%i

if "!EXISTING_SERVICE!"=="" (
    REM Create new service
    echo Service does not exist. Creating new ECS service...
    aws ecs create-service --cli-input-json file://"!TEMP_SERVICE_DEF!" --region "!AWS_REGION!"
    
    if !ERRORLEVEL! neq 0 (
        echo ERROR: Failed to create ECS service
        exit /b 1
    )
    
    echo ECS service created successfully
) else (
    REM Update existing service
    echo Service exists. Updating ECS service...
    aws ecs update-service --cluster "!CLUSTER_NAME!" --service "!SERVICE_NAME!" --task-definition "!TASK_DEF_ARN!" --desired-count 2 --force-new-deployment --region "!AWS_REGION!"
    
    if !ERRORLEVEL! neq 0 (
        echo ERROR: Failed to update ECS service
        exit /b 1
    )
    
    echo ECS service updated successfully
)

REM Wait for service to stabilize
echo.
echo Waiting for service to stabilize (this may take a few minutes)...
aws ecs wait services-stable --cluster "!CLUSTER_NAME!" --services "!SERVICE_NAME!" --region "!AWS_REGION!"

if !ERRORLEVEL! neq 0 (
    echo WARNING: Service did not stabilize within the expected time
) else (
    echo Service is stable
)

REM Verify deployment
echo.
echo ==========================================
echo Deployment Verification
echo ==========================================
aws ecs describe-services --cluster "!CLUSTER_NAME!" --services "!SERVICE_NAME!" --region "!AWS_REGION!" --query "services[0].{ServiceName:serviceName,Status:status,DesiredCount:desiredCount,RunningCount:runningCount,TaskDefinition:taskDefinition}" --output table

REM Display access information
echo.
echo ==========================================
echo Deployment Completed Successfully
echo ==========================================
echo Cluster: !CLUSTER_NAME!
echo Service: !SERVICE_NAME!
echo Task Definition: !TASK_DEF_ARN!
echo Region: !AWS_REGION!
echo.

if /i "!NEED_LB!"=="y" (
    echo Load Balancer Target Group: !TARGET_GROUP_ARN!
    echo.
    echo To access your application, configure a load balancer listener
    echo to forward traffic to the target group.
)

echo.
echo CloudWatch Logs: /ecs/!PROJECT_NAME!
echo View logs: aws logs tail /ecs/!PROJECT_NAME! --follow --region !AWS_REGION!
echo.
echo Troubleshooting:
echo - Check task status: aws ecs describe-tasks --cluster !CLUSTER_NAME! --tasks ^<task-id^> --region !AWS_REGION!
echo - View service events: aws ecs describe-services --cluster !CLUSTER_NAME! --services !SERVICE_NAME! --region !AWS_REGION!
echo.

REM Cleanup temporary files
del /f /q "!TEMP_TASK_DEF!" 2>nul
del /f /q "!TEMP_SERVICE_DEF!" 2>nul

endlocal
