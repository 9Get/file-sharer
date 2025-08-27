FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /source

COPY src/FileSharer.sln .
COPY src/FileSharer.API/FileSharer.API.csproj ./FileSharer.API/
COPY src/FileSharer.Application/FileSharer.Application.csproj ./FileSharer.Application/
COPY src/FileSharer.Domain/FileSharer.Domain.csproj ./FileSharer.Domain/
COPY src/FileSharer.Infrastructure/FileSharer.Infrastructure.csproj ./FileSharer.Infrastructure/

RUN dotnet restore "FileSharer.sln"

COPY src/. .

RUN dotnet publish "FileSharer.API/FileSharer.API.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080

ENTRYPOINT [ "dotnet", "FileSharer.API.dll" ]