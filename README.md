# MyApi - .NET 8 Web API


## Requisitos
- .NET 8 SDK
- Docker (si deseas ejecutar con contenedores)


## Ejecutar localmente
1. dotnet restore
2. dotnet run --project MyApi.csproj


La app quedará escuchando en el puerto configurado (por defecto HTTPS en el entorno dev).


## Construir con Docker
1. docker build -t myapi:1.0 .
2. docker run -p 5000:80 myapi:1.0


## Endpoints (ejemplos)
- GET /api/items
- GET /api/items/{id}
- POST /api/items (body JSON: { "name": "Lapicera", "price": 2.5 })
- PUT /api/items/{id} (body JSON: { "id": 1, "name": "Nuevo", "price": 1.0 })