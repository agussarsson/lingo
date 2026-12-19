# Stage 1: Build React (Vite) frontend
FROM node:22-alpine AS frontend
WORKDIR /src/frontend
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

# Stage 2: Build .NET 9 backend
FROM mcr.microsoft.com/dotnet/sdk:9.0-alpine AS backend
WORKDIR /src/backend
COPY backend/Lingo.sln ./
COPY backend/src/Lingo.Domain/Lingo.Domain.csproj src/Lingo.Domain/
COPY backend/src/Lingo.Application/Lingo.Application.csproj src/Lingo.Application/
COPY backend/src/Lingo.Infrastructure/Lingo.Infrastructure.csproj src/Lingo.Infrastructure/
COPY backend/src/Lingo.Api/Lingo.Api.csproj src/Lingo.Api/
RUN dotnet restore src/Lingo.Api/Lingo.Api.csproj

COPY backend/src/ src/
RUN dotnet publish src/Lingo.Api/Lingo.Api.csproj -c Release -o /app/publish --no-restore

# Stage 3: Final minimal runtime image (serves API + React SPA on one origin)
FROM mcr.microsoft.com/dotnet/aspnet:9.0-alpine AS runtime
WORKDIR /app

# Full IANA timezone database so user local timezones (e.g. Europe/Stockholm) work cleanly on Alpine
RUN apk add --no-cache tzdata

# Non-root user with read-only application binaries & static frontend assets
RUN adduser -D -H -u 10001 appuser
COPY --from=backend /app/publish ./
COPY --from=frontend /src/frontend/dist ./wwwroot
RUN chmod -R go-w /app
USER appuser

ENV HOME=/tmp
ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080

ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT} dotnet Lingo.Api.dll"]
