# Environment Variables

All environment variables used by the Shopi backend. **Required** variables must be set in production; the app will fail to start without them.

## Database

| Variable | Required | Description |
|---|---|---|
| `POSTGRES_USER` | Yes | PostgreSQL username |
| `POSTGRES_PASSWORD` | Yes | PostgreSQL password |
| `POSTGRES_DB` | No | PostgreSQL database name (default: `shopi`) |
| `ConnectionStrings__DefaultConnection` | Yes (per-service) | Full PostgreSQL connection string (auto-composed in docker-compose) |
| `REDIS_PASSWORD` | Yes | Redis password |
| `ConnectionStrings__RedisConnection` | Yes (Identity API) | Full Redis connection string (auto-composed in docker-compose) |
| `MONGO_USER` | Yes | MongoDB root username |
| `MONGO_PASSWORD` | Yes | MongoDB root password |
| `MONGO_DB` | No | MongoDB database name (default: `shopi_db`) |
| `ConnectionStrings__MongoDbConnection` | Yes (Images API) | Full MongoDB connection string |

## Authentication (JWT)

| Variable | Required | Description |
|---|---|---|
| `JwtSettings__Secret` | Yes | JWT signing secret. Shared across all microservices. Min 32 characters. Generate with `openssl rand -hex 32` |
| `JwtSettings__ExpireTime` | No | JWT token expiry in hours (default: `4`) |
| `JwtSettings__Emitter` | No | JWT issuer claim (default: `Shopi.Auth`) |
| `JwtSettings__Audit` | No | JWT audience claim (default: `https://localhost`) |

## Encryption

| Variable | Required | Description |
|---|---|---|
| `ENCRYPTION_KEY` | Yes | Base64-encoded 32-byte AES-256-GCM key for encrypting PII at rest. Generate with `openssl rand -base64 32` |

## Email (SendGrid)

| Variable | Required | Description |
|---|---|---|
| `SendGridApiKey` | Yes | SendGrid API key for transactional emails |
| `SendGridSenderEmail` | Yes | Email sender address (must be verified in SendGrid) |
| `SendGridTemplateId` | Yes | SendGrid dynamic template ID for confirmation emails |

## Frontend

| Variable | Required | Description |
|---|---|---|
| `FrontendBaseUrl` | Yes | Base URL of the frontend app (used in email confirmation links) |

## Image Storage (Cloudinary)

| Variable | Required | Description |
|---|---|---|
| `Cloudinary__Url` | Yes (Images API) | Full Cloudinary connection URL: `cloudinary://API_KEY:API_SECRET@CLOUD_NAME` |

## CORS

| Variable | Required | Description |
|---|---|---|
| `AllowedCorsOrigins__0` | Yes (BFF, prod) | Allowed CORS origin for the frontend. Use indexed format for multiple: `__0`, `__1`, etc. |

## Microservice URLs

| Variable | Required | Description |
|---|---|---|
| `Microservices__AuthApi` | No (prod has default in core.appsettings.Production.json) | Internal URL for the Identity API |
| `Microservices__CustomerApi` | No | Internal URL for the Customer API |
| `Microservices__AdminApi` | No | Internal URL for the Admin API |
| `Microservices__ProductApi` | No | Internal URL for the Product API |
| `Microservices__CategoryApi` | No | Internal URL for the Category API |

## Infrastructure

| Variable | Required | Description |
|---|---|---|
| `ASPNETCORE_ENVIRONMENT` | No | Runtime environment: `Development` or `Production` (default: `Production`) |
