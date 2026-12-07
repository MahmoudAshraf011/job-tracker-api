# Build stage: restore, then publish a release build of the API.
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY JobTracker.Api.csproj ./
RUN dotnet restore JobTracker.Api.csproj

COPY . .
RUN dotnet publish JobTracker.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage: small image with only the published output.
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Hosts like Render pass the port to listen on in $PORT.
ENV ASPNETCORE_ENVIRONMENT=Development
ENV ConnectionStrings__Default="Data Source=/tmp/jobtracker.db"
EXPOSE 8080
CMD ["sh", "-c", "exec dotnet JobTracker.Api.dll --urls http://+:${PORT:-8080}"]
