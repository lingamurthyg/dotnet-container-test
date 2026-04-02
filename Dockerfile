# Multi-stage Dockerfile for SyntheticLegacyCZDotNetApp
# Optimized for AWS ECS Fargate deployment with .NET 6.0

# Build stage - Use official Microsoft SDK image
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS builder

WORKDIR /src

# Copy project file and restore dependencies (layer caching optimization)
COPY *.csproj ./
RUN dotnet restore "SyntheticLegacyCZDotNetApp.csproj"

# Copy source code
COPY . .

# Build the application
RUN dotnet build "SyntheticLegacyCZDotNetApp.csproj" -c Release -o /app/build

# Publish the application
RUN dotnet publish "SyntheticLegacyCZDotNetApp.csproj" -c Release -o /app/publish --no-restore

# Runtime stage - Use explicit base image from parameter or default to aspnet
FROM amazonlinux:latest AS runtime

# Install .NET 6.0 runtime on Amazon Linux
RUN yum update -y && \
    yum install -y libicu && \
    yum clean all

# Download and install .NET 6.0 runtime
RUN curl -sSL https://dot.net/v1/dotnet-install.sh | bash /dev/stdin --channel 6.0 --runtime aspnetcore --install-dir /usr/share/dotnet && \
    ln -s /usr/share/dotnet/dotnet /usr/bin/dotnet

WORKDIR /app

# Create non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Create application directories
RUN mkdir -p /app/data /app/backup /app/archive /app/reports /app/config /app/logs /app/plugins /app/appdata /app/documents && \
    chown -R appuser:appuser /app

# Copy published application from builder stage
COPY --from=builder /app/publish .

# Set ownership
RUN chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Set environment variables for ASP.NET Core
ENV ASPNETCORE_ENVIRONMENT=Production \
    ASPNETCORE_URLS=http://+:8080 \
    PORT=8080 \
    DOTNET_RUNNING_IN_CONTAINER=true \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# Expose application port
EXPOSE 8080

# Set entry point
ENTRYPOINT ["dotnet", "SyntheticLegacyCZDotNetApp.dll"]
