# ASP.NET Model View Controller Demo
A proof of concept experimental project for ASP.NET

### Concecpts Demonstrated:
- Routing
- Layouting
- Full-stack project with ASP.NET only (No external frontend)
- Server-rendered data
- Serving static files
- Multi-model server rendered data

### Prerequisites:
- .NET Framework

### Setup:
1. After cloning the project, create a file named `appsettings.Development.json` that contains:
    ```json
    {
    "Logging": {
        "LogLevel": {
        "Default": "Information",
        "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*"
    }
    ```
2. Run your project via `dotnet watch run` if you want live changes with your codes or simply just `dotnet run` for fast and simple development. 
3. Enjoy!