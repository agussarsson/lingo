# Pīnyīn Path (`lingo`)

A personalized, pinyin-only Mandarin learning web app built with **.NET 9 (Clean Architecture + DDD)**, **React (Vite + TypeScript + Tailwind CSS)**, and **PostgreSQL**.

## Architecture

```text
docker-compose.yml           # PostgreSQL 16 (dev database)
backend/
  Lingo.sln
  src/
    Lingo.Domain/            # Pure DDD core: LearnerProfile, Curriculum, PersonalizationService, LearnerProgress (Leitner SRS), LessonSessionGenerator
    Lingo.Application/       # Use cases (LearningAppService), DTOs, FluentValidation
    Lingo.Infrastructure/    # EF Core 9 + Npgsql, PostgreSQL migrations, ASP.NET Core Identity + HttpOnly Cookie Auth
    Lingo.Api/               # ASP.NET Core 9 Minimal APIs, ProblemDetails, Rate Limiting, OpenAPI
  tests/
    Lingo.Domain.Tests/      # Unit tests for invariants, personalization, tones, SRS, curriculum integrity
    Lingo.Api.Tests/         # End-to-end API integration tests (register → onboarding → lesson → next-day review gate)
frontend/
  src/
    api/                     # Typed fetch client
    features/                # auth, onboarding, home, session (learn/practice/test/review), settings, intro
```

## Quick Start

1. **Start PostgreSQL:**
   ```bash
   docker compose up -d
   ```

2. **Start the .NET 9 API** (applies EF Core migrations automatically in Development):
   ```bash
   cd backend
   dotnet run --project src/Lingo.Api
   ```
   API runs on `http://localhost:5080`.

3. **Start the React + Vite frontend:**
   ```bash
   cd frontend
   npm install
   npm run dev
   ```
   Open `http://localhost:5173`.

## Running Tests & Builds

```bash
# Backend unit + API integration tests
cd backend && dotnet test

# Frontend TypeScript check + production build
cd frontend && npm run build
```
