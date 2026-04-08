# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY StudentManagement.sln .
COPY StudentManagement.API/StudentManagement.API.csproj StudentManagement.API/
COPY StudentManagement.Core/StudentManagement.Core.csproj StudentManagement.Core/
COPY StudentManagement.Infrastructure/StudentManagement.Infrastructure.csproj StudentManagement.Infrastructure/

RUN dotnet restore

COPY . .
RUN dotnet publish StudentManagement.API/StudentManagement.API.csproj -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "StudentManagement.API.dll"]
