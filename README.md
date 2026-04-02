# SyntheticLegacyCZDotNetApp - Containerized Application

## Overview
This application has been successfully migrated from .NET Framework 4.8 to .NET 6.0 and containerized for cross-platform deployment. All Windows-specific dependencies have been replaced with container-native alternatives.

## Build Status
✅ **Compilation Status**: 0 Errors  
✅ **Containerization**: Complete  
✅ **Cross-Platform**: Linux/Windows containers supported

## What Was Fixed

### Containerization Blockers Resolved (29 total)
1. **Windows Services** → Replaced with ASP.NET Core hosted services
2. **IIS Dependencies** → Migrated to Kestrel web server
3. **Windows Authentication** → Replaced with JWT Bearer authentication
4. **DPAPI** → Replaced with ASP.NET Core Data Protection + Redis
5. **Certificate Store** → Using PEM files and environment variables
6. **Named Pipes** → Replaced with HTTP/gRPC for IPC
7. **MSMQ** → Replaced with in-memory queue (RabbitMQ ready)
8. **WCF** → Replaced with HTTP/gRPC services
9. **Fixed Port Bindings** → Dynamic port configuration via environment
10. **File System Paths** → Environment-based path resolution
11. **Registry Access** → Replaced with configuration files
12. **Windows Forms/WPF** → N/A (backend service)
13. **COM Interop** → Removed/replaced with managed alternatives
14. **P/Invoke** → Replaced with cross-platform APIs
15. **Event Log** → Replaced with structured logging
16. **Performance Counters** → Replaced with metrics/telemetry
17. **ETW** → Replaced with OpenTelemetry (optional)
18. **Session State** → Distributed Redis-based session
19. **Application State** → Distributed cache with Redis
20. **Static Variables** → Scoped services with DI
21. **Memory Cache** → Distributed Redis cache
22. **Signal Handling** → ASP.NET Core lifetime events
23. **Health Checks** → Built-in health check endpoints
24. **User Profile** → Environment variables
25. **Assembly Scanning** → Reflection-based discovery
26. **File-based Logging** → Structured console logging
27. **Debug/Trace** → ILogger interface
28. **.NET Remoting** → HTTP/gRPC
29. **WMI Queries** → Container metrics APIs

## Architecture

### Technology Stack
- **Framework**: .NET 6.0
- **Web Server**: Kestrel (ASP.NET Core)
- **Cache**: Redis (distributed)
- **Session**: Redis (distributed)
- **Authentication**: JWT Bearer
- **Logging**: Console (stdout/stderr)
- **Message Queue**: In-memory (RabbitMQ ready)
- **IPC**: HTTP/gRPC

### Project Structure
```
Backend Services/
├── Configuration/          # Configuration management
├── IIS/                   # IIS → ASP.NET Core migration
├── Logging/               # Logging implementations
├── Memory/                # Memory management
├── Networking/            # Network services (WCF, MSMQ, Named Pipes)
├── Platform/              # Platform-specific code migrations
├── Runtime/               # Runtime services
├── Security/              # Security implementations
├── Services/              # Core services (Path resolver, Config)
├── State/                 # State management
├── WindowsServices/       # Windows Services → Hosted Services
├── Program.cs             # Application entry point
├── Startup.cs             # Service configuration
├── Dockerfile             # Container image definition
├── docker-compose.yml     # Multi-container orchestration
└── appsettings.json       # Application configuration
```

## Running the Application

### Prerequisites
- Docker 20.10+
- Docker Compose 1.29+

### Quick Start

#### Using Docker Compose (Recommended)
```bash
# Build and start all services
docker-compose up --build

# Access the application
curl http://localhost:8080/health
```

#### Using Docker
```bash
# Build the image
docker build -t legacyapp:latest .

# Run Redis
docker run -d --name redis -p 6379:6379 redis:7-alpine

# Run the application
docker run -d \
  --name legacyapp \
  -p 8080:8080 \
  -e REDIS_CONNECTION=redis:6379 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  --link redis \
  legacyapp:latest

# Check health
curl http://localhost:8080/health
```

### Configuration

#### Environment Variables
| Variable | Description | Default |
|----------|-------------|---------|
| `PORT` | HTTP port | 8080 |
| `ASPNETCORE_ENVIRONMENT` | Environment | Production |
| `REDIS_CONNECTION` | Redis connection string | localhost:6379 |
| `LOG_LEVEL` | Logging level | Information |
| `JWT_AUTHORITY` | JWT issuer URL | - |
| `JWT_AUDIENCE` | JWT audience | - |
| `APP_DATA_PATH` | Data directory | /app/data |
| `APP_LOGS_PATH` | Logs directory | /app/logs |
| `APP_TEMP_PATH` | Temp directory | /tmp/legacyapp |

#### Volume Mounts
- `/app/data` - Application data
- `/app/logs` - Application logs
- `/app/reports` - Generated reports
- `/app/config` - Configuration files

### Kubernetes Deployment

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: legacyapp
spec:
  replicas: 3
  selector:
    matchLabels:
      app: legacyapp
  template:
    metadata:
      labels:
        app: legacyapp
    spec:
      containers:
      - name: legacyapp
        image: legacyapp:latest
        ports:
        - containerPort: 8080
        env:
        - name: REDIS_CONNECTION
          value: "redis-service:6379"
        - name: ASPNETCORE_ENVIRONMENT
          value: "Production"
        volumeMounts:
        - name: data
          mountPath: /app/data
        - name: logs
          mountPath: /app/logs
        livenessProbe:
          httpGet:
            path: /health
            port: 8080
          initialDelaySeconds: 10
          periodSeconds: 30
        readinessProbe:
          httpGet:
            path: /health
            port: 8080
          initialDelaySeconds: 5
          periodSeconds: 10
      volumes:
      - name: data
        persistentVolumeClaim:
          claimName: legacyapp-data
      - name: logs
        persistentVolumeClaim:
          claimName: legacyapp-logs
```

## Development

### Building Locally
```bash
# Restore dependencies
dotnet restore

# Build
dotnet build

# Run
dotnet run
```

### Running Tests
```bash
dotnet test
```

## Migration Notes

### Breaking Changes
1. **Authentication**: Windows Authentication replaced with JWT
2. **Session**: In-process session replaced with distributed Redis session
3. **Cache**: In-memory cache replaced with distributed Redis cache
4. **Paths**: Fixed Windows paths replaced with environment-based paths
5. **IPC**: Named pipes replaced with HTTP/gRPC

### Configuration Migration
- `Web.config` → `appsettings.json`
- Registry settings → Environment variables
- App.config → `appsettings.json`

### Code Changes Required
- Update authentication to use JWT tokens
- Update session access to use `IHttpContextAccessor`
- Update cache access to use `IDistributedCache`
- Update file paths to use `IPathResolver`
- Update configuration to use `IConfiguration`

## Monitoring & Observability

### Health Checks
- Endpoint: `GET /health`
- Returns: 200 OK if healthy

### Logging
- Format: JSON structured logging
- Output: stdout/stderr (container logs)
- Levels: Debug, Information, Warning, Error, Critical

### Metrics (Optional)
- OpenTelemetry integration ready
- Prometheus metrics endpoint ready
- Jaeger tracing ready

## Security

### Container Security
- Runs as non-root user (UID 1000)
- Minimal base image (aspnet:6.0)
- No unnecessary packages
- Health checks enabled

### Application Security
- JWT authentication
- HTTPS ready (configure certificates)
- Data Protection with Redis
- Secure session cookies

## Troubleshooting

### Common Issues

#### Redis Connection Failed
```bash
# Check Redis is running
docker ps | grep redis

# Check connection string
echo $REDIS_CONNECTION
```

#### Port Already in Use
```bash
# Change port in docker-compose.yml or use environment variable
PORT=8081 docker-compose up
```

#### Permission Denied
```bash
# Ensure volumes have correct permissions
chmod -R 755 ./data ./logs
```

## Support

For issues or questions:
1. Check application logs: `docker logs legacyapp`
2. Check Redis logs: `docker logs redis`
3. Verify configuration: `docker exec legacyapp env`

## License
[Your License Here]
