# Pīnyīn Path — Design Spec & Implementation Plan

> [!NOTE]
> This is the design specification and implementation plan for **Pīnyīn Path**, a personalized, pinyin-only Mandarin learning web app built with **.NET 9**, **React (Vite + TypeScript)**, and **PostgreSQL**, structured with **Domain-Driven Design (DDD)**. No new code will be written until we align on the open decisions at the bottom.

---

## 1. Product Vision & Core Learning Loop

Unlike generic flashcard or gamified apps that teach disconnected sentences, **Pīnyīn Path** starts by asking about **you** and builds every lesson from your own life.

### Personalization First (Onboarding)
Before Lesson 1, the learner answers a short set of personal questions:
- **First name** (used directly in introductions)
- **Birthday** (used in Block 2 for age and birthday phrases)
- **Gender**
- **Country & optional City** (used for nationality and where you live)
- **Occupation**
- **Hobbies** (pick 2–3; an unpicked hobby is automatically used for *"I don't like..."* practice)
- **Daily goal** (1–3 new lessons per day)

### Building-Block Progression
- **Blocks** organize the journey into relatable real-world themes:
  1. **Introducing yourself** *(Milestone 1 — full implementation)*
  2. Numbers *(age, birthday, prices)*
  3. Ordering *(food & drinks you like)*
  4. Asking for directions
  5. Describing yourself
  6. Describing objects
  7. Expanding vocabulary around your interests
- **Lessons within each block** alternate between:
  - **Words ("glosor")**: Introduce 3–6 new building-block words with tone marks, tone breakdown, audio, and quick recall/tone/matching checks.
  - **Phrases**: Combine known words + personal slots into meaningful sentences using word-tile sentence building and comprehension checks.
  - **Block Review**: Assemble a complete, personalized self-introduction.
- **Lesson Flow**: `Learn` → `Practice` (wrong answers repeat until mastered) → `Lesson Test` (≥ 80% required to pass; no retries during the test).
- **Daily Review Gate**: Passed words and sentences enter a spaced-repetition schedule (Leitner boxes: 1, 2, 4, 8, 16, 32 days). Each new day, due items are tested first before unlocking the next new lesson.
- **Pinyin-Only Display**: The learner only ever sees tone-marked pinyin (e.g., `nǐ hǎo`). Chinese characters (hanzi) are kept strictly behind the scenes to drive accurate browser text-to-speech (`zh-CN`).

---

## 2. Is Domain-Driven Design (DDD) Suitable Here?

**Yes — pragmatic, tactical DDD inside a Modular Monolith is a strong fit.**

Why it fits well:
- The domain has **real business invariants**, not just CRUD:
  - A learner cannot start a new lesson while daily reviews are overdue.
  - A lesson only unlocks when the previous lesson is passed (≥ 80%).
  - Personalization templates (`{name}`, `{nationality}`, `{hobby1}`, tone sandhi like `bù` → `bú` before `shì`) must resolve consistently across lessons and reviews.
  - Spaced-repetition scheduling (Leitner box promotion/reset, streak continuity) is pure domain logic that should be unit-tested without a database.

What we should **avoid** (to keep it clean and maintainable):
- No microservices, event sourcing, or heavy CQRS buses. A single **.NET 9 Modular Monolith** with Clean Architecture layers gives all the clarity of DDD without unnecessary ceremony.

### Bounded Contexts (Modules)

```mermaid
flowchart LR
    API["ASP.NET Core Web API"] --> Identity["Identity Context\n(Accounts, Auth)"]
    API --> Learner["Learner Context\n(Profile, Daily Goal)"]
    API --> Curriculum["Curriculum Context\n(Blocks, Lessons, Templates)"]
    API --> Learning["Learning Context\n(Sessions, Grading, SRS, Streaks)"]
    Learning --> Learner
    Learning --> Curriculum
```

| Bounded Context | Responsibility | Core Aggregates / Services |
| :--- | :--- | :--- |
| **Identity** | Registration, login, logout, password hashing, session/token management | `UserAccount` (ASP.NET Core Identity or custom) |
| **Learner** | Personal profile attributes used for personalization & pacing | `LearnerProfile` (Aggregate Root), `HobbySelection`, `DailyGoal` (Value Objects) |
| **Curriculum** | Structured blocks, lessons, vocabulary, and slot-based templates | `Block`, `Lesson`, `VocabItem`, `PersonalizationService` (Domain Service) |
| **Learning** | Lesson progression, test grading, daily review gate, spaced repetition, streaks & XP | `LearnerProgress` (Aggregate Root), `ReviewItem` (Leitner SRS), `LessonCompletion`, `DailyStreak` |

---

## 3. Tech Stack & Solution Architecture

### Verified Local Toolchain
- **.NET SDK**: `9.0.305`
- **Docker**: `27.5.1` (for local PostgreSQL 16 via `docker-compose.yml`)
- **Node.js**: `v21.1.0` / `npm 10.2.0`

### Backend (.NET 9 — Clean Architecture + DDD)

```text
backend/
  PinyinPath.sln
  src/
    PinyinPath.Domain/           # Entities, Value Objects, Aggregates, Domain Services, Exceptions (zero external deps)
    PinyinPath.Application/      # Use cases (Handlers/Services), DTOs, Interfaces, FluentValidation
    PinyinPath.Infrastructure/   # EF Core 9 + Npgsql, PostgreSQL DbContext, Migrations, Repositories, Auth
    PinyinPath.Api/              # ASP.NET Core 9 Minimal APIs / Controllers, Middleware, ProblemDetails, OpenAPI
  tests/
    PinyinPath.Domain.Tests/     # Fast pure unit tests (SRS, Personalization, Tone logic, Invariants)
    PinyinPath.Api.Tests/        # Integration tests against PostgreSQL
```

**Backend Best Practices Included:**
- **EF Core 9 + Npgsql** with explicit `IEntityTypeConfiguration<T>` classes and snake_case naming convention.
- **Strongly-typed Value Objects** (e.g., `PinyinText`, `DailyGoal`, `LeitnerBox`, `LessonId`) so invalid states cannot be constructed.
- **RFC 7807 `ProblemDetails`** for consistent error responses + **FluentValidation** on all incoming commands.
- **Rate limiting** (built-in ASP.NET Core `AddRateLimiter`) on auth endpoints.
- **OpenAPI / Scalar or Swagger UI** auto-generated for easy API exploration.

### Frontend (React + Vite + TypeScript)

```text
frontend/
  src/
    api/             # Typed HTTP client + React Query hooks
    features/
      auth/          # Login & Register
      onboarding/    # Multi-step personal questionnaire + Block 1 goal preview
      home/          # Daily review banner, daily goal, Block 1 path & upcoming blocks
      session/       # Lesson & daily review runner (Learn, Practice, Test, Tile Builder, Matching, Tone Quiz)
      settings/      # Edit personal profile, reset progress, logout
    components/      # Shared UI primitives (buttons, cards, progress bar, audio button)
    lib/             # Speech synthesis (zh-CN TTS), routing, helpers
```

### Infrastructure (Local Dev)
- `docker-compose.yml` running **PostgreSQL 16** with a persistent volume and healthcheck.
- Vite dev server proxy (`/api` → `http://localhost:5000`) so cookies/requests work seamlessly without CORS friction in dev.

---

## 4. Database Schema (PostgreSQL)

```mermaid
erDiagram
    users ||--o| learner_profiles : has
    users ||--o{ lesson_completions : records
    users ||--o{ review_items : tracks
    users ||--o| learner_stats : has

    users {
        uuid id PK
        text username UK
        text password_hash
        timestamptz created_at
    }
    learner_profiles {
        uuid user_id PK,FK
        text first_name
        date birthday
        text gender
        text country_code
        text city
        text occupation_code
        text[] hobby_codes
        int daily_goal
        timestamptz updated_at
    }
    learner_stats {
        uuid user_id PK,FK
        int xp
        int streak_count
        date streak_last_date
        date last_review_date
        date daily_lessons_date
        int daily_lessons_count
    }
    lesson_completions {
        uuid user_id PK,FK
        text lesson_id PK
        numeric best_score
        date first_completed_on
        timestamptz updated_at
    }
    review_items {
        uuid user_id PK,FK
        text item_key PK
        int leitner_box
        date due_on
        int correct_count
        int wrong_count
        timestamptz updated_at
    }
```

---

## 5. REST API Contract (Milestone 1)

| Method | Endpoint | Purpose |
| :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Create account |
| `POST` | `/api/auth/login` | Sign in |
| `POST` | `/api/auth/logout` | Sign out |
| `GET` | `/api/auth/me` | Current user + onboarding status |
| `GET` | `/api/profile` | Fetch learner profile |
| `PUT` | `/api/profile` | Create or update personal profile (onboarding & settings) |
| `GET` | `/api/path` | Blocks, lesson lock states, daily review requirement, streak & XP |
| `GET` | `/api/lessons/{lessonId}/session` | Generate personalized lesson steps (Learn → Practice → Test) |
| `POST` | `/api/lessons/{lessonId}/complete` | Submit test results, grade (≥ 80%), unlock next lesson, enroll items in SRS |
| `GET` | `/api/reviews/daily` | Generate personalized daily review exercises for due items |
| `POST` | `/api/reviews/daily/complete` | Submit daily review results, advance/reset Leitner boxes, unlock today's lesson |
| `GET` | `/api/profile/introduction` | Return the learner's personalized full Block 1 self-introduction |
| `POST` | `/api/progress/reset` | Reset learning progress while keeping the profile |

> [!TIP]
> Notice that lesson/review generation and grading live in the **.NET Domain/Application layer** rather than only in the browser. That keeps business rules (unlock order, 80% pass threshold, SRS intervals, streak updates) authoritative on the backend and consistent across devices.

---

## 6. Milestone 1 Implementation Plan

Once we finalize the open decisions below, we will build in clean, verifiable phases:

1. **Project Scaffolding & Postgres Setup**
   - Create solution structure (`backend/`, `frontend/`, `docker-compose.yml`).
   - Spin up PostgreSQL 16 and verify EF Core connection + initial migration.
2. **Domain Layer (DDD Core) + Unit Tests**
   - Implement `LearnerProfile`, `Curriculum` (Block 1: 11 lessons alternating Words/Phrases + Block Review, vocab library, slot resolution & tone sandhi), `PinyinHelper` (tone variants for quizzes), `ReviewSchedule` (Leitner SRS), and `LessonGenerator`.
   - Write comprehensive xUnit tests verifying every country/occupation/hobby combination resolves cleanly and no word is used before it is taught.
3. **Application, Infrastructure & Web API**
   - Implement EF Core configurations, migrations, auth, FluentValidation, rate limiting, and all Milestone 1 endpoints.
   - Verify with API integration tests.
4. **React + Vite Frontend**
   - Build Auth, Onboarding (with live Block 1 goal preview), Home Path (daily review gate + Block 1 + upcoming block teasers), Lesson/Review Session Runner (Learn cards, Multiple Choice, Tone Quiz, Pair Matching, Sentence Tile Builder, Audio TTS), and Settings.
5. **End-to-End Verification**
   - Run full backend test suite, frontend typecheck/build, and verify the live app flow end-to-end.

---

## 7. Agreed Decisions

All 5 decisions are locked in:

1. **Authentication**: ASP.NET Core `HttpOnly` Cookie Auth (`SameSite=Lax`) with Vite dev proxy.
2. **Curriculum Storage**: Curated C#/JSON definitions in the Domain; all user accounts, profiles, and progress stored in PostgreSQL.
3. **Frontend Styling**: Tailwind CSS.
4. **Exercise Types (Milestone 1)**: Tap-based (Learn cards, Multiple Choice, Tone Picker, Pair Matching, Word-Tile Sentence Builder).
5. **Repository**: User's new repo (awaiting repo URL or local path).
