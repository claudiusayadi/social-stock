# Social Stock API

A social media platform for **stock** discussions and analysis.

## Project Structure

- `api/` - .NET 8 Web API backend
- More components coming soon...

## Getting Started

1. Clone the repository
2. Navigate to the API directory: `cd api`
3. Set up User Secrets for database connection (see Environment Setup below)
4. Run the API: `dotnet run`

## Environment Setup

### Development Environment

**User Secrets (Recommended for Development)**

The database password is stored using .NET User Secrets. To set up:

1. Navigate to the API project:

   ```bash
   cd api
   ```

2. Set the connection string with your password:

   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=SocialStockDB;User Id=SA;Password=YOUR_PASSWORD;TrustServerCertificate=true"
   ```

3. To list all secrets:
   ```bash
   dotnet user-secrets list
   ```

### Production Environment

Set the connection string as an environment variable:

```bash
export ConnectionStrings__DefaultConnection="Server=your-server;Database=SocialStockDB;User Id=SA;Password=YOUR_PRODUCTION_PASSWORD;TrustServerCertificate=true"
```

## Security Notes

- User Secrets are stored outside the project directory and are never committed to source control
- User Secrets are only loaded in the Development environment
- Use environment variables or Azure Key Vault for production
- Never commit passwords or connection strings to source control
