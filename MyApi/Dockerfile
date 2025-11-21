# Stage de build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src


# Copiar csproj y restaurar dependencias
COPY MyApi.csproj ./
RUN dotnet restore "MyApi.csproj"


# Copiar todo y publicar
COPY . ./
RUN dotnet publish "MyApi.csproj" -c Release -o /app/publish /p:UseAppHost=false


# Stage de runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish ./


# Puerto que exponemos
ENV ASPNETCORE_URLS=http://+:80
EXPOSE 80


ENTRYPOINT ["dotnet", "MyApi.dll"]