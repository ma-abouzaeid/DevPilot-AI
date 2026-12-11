<div align="center">

<img src="src/Frontend/images/logo.svg" alt="DevPilot AI Logo" width="280" />

<h3>Explainable AI Debugging, Reusable Knowledge &amp; Developer Practice Platform</h3>

<p>
  <strong>Digital Egypt Pioneers Initiative (DEPI)</strong> &middot; Track: <strong>Full Stack .NET</strong>
</p>

<p>
  <img src="https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 9" />
  <img src="https://img.shields.io/badge/Architecture-Clean%20Architecture-0F766E?style=for-the-badge" alt="Clean Architecture" />
  <img src="https://img.shields.io/badge/SQL%20Server-EF%20Core%209-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" alt="SQL Server" />
  <img src="https://img.shields.io/badge/Realtime-SignalR-0B1F33?style=for-the-badge" alt="SignalR" />
  <img src="https://img.shields.io/badge/AI%20Gateway-Gemini%20%7C%20Groq%20%7C%20NVIDIA%20%7C%20OpenRouter-0D9488?style=for-the-badge" alt="Multi-Provider AI Gateway" />
</p>

<p>
  <a href="Documentation/deliverables/DevPilot_AI_Project_Documentation.pdf">Project Documentation (PDF)</a> &bull;
  <a href="Documentation/deliverables/DevPilot_AI_Database_ERD.pdf">Database ERD (44 Tables PDF)</a> &bull;
  <a href="Documentation/deliverables/DevPilot_AI_API_Documentation.pdf">API Documentation (PDF)</a> &bull;
  <a href="Documentation/deliverables/API_DOCUMENTATION.md">API Reference (MD)</a> &bull;
  <a href="Documentation/deliverables/DevPilot_AI_Presentation.pptx">Presentation (PPTX)</a> &bull;
  <a href="Documentation/infographic/DevPilot_AI_DEPI_Infographic.png">Roadmap Infographic (16:9)</a>
</p>

</div>

---

## Table of Contents

- [Overview](#overview)
- [The Problem & Closed Learning Loop](#the-problem--closed-learning-loop)
- [Core Features](#core-features)
- [System Architecture](#system-architecture)
- [Technology Stack](#technology-stack)
- [Repository Structure](#repository-structure)
- [Prerequisites](#prerequisites)
- [Local Development Setup](#local-development-setup)
- [Configuration & Environment Variables](#configuration--environment-variables)
- [Running Tests](#running-tests)
- [Production Deployment](#production-deployment)
- [DEPI Documentation & Deliverables](#depi-documentation--deliverables)
- [Team](#team)

---

## Overview

**DevPilot AI** is an AI-powered full-stack web platform built with **.NET 9 Clean Architecture** that helps software developers **debug real-world coding problems with deep understanding** rather than blind copy-paste fixes.

Developers submit source code, error messages, and context; DevPilot AI checks prior solved cases via similarity matching, delivers structured root-cause explanations and step-by-step patches through a resilient multi-provider **AI Gateway**, captures confirmation feedback, and turns resolved debugging sessions into **reusable Knowledge Articles**, **AI-evaluated Coding Challenges**, and **GitHub-assisted code reviews**.

---

## The Problem & Closed Learning Loop

Generic AI chats encourage copy-paste fixes with weak pedagogical retention, repeated investigation of identical bugs, unshared team knowledge, and wasted LLM quota. **DevPilot AI** replaces ephemeral chats with a durable learning loop:

```mermaid
flowchart LR
  A[1. Submit Code & Error] --> B[2. Similarity Check]
  B --> C[3. Multi-Provider AI Debug]
  C --> D[4. Root Cause + Steps + Patch]
  D --> E{5. Solved?}
  E -->|Follow-up| C
  E -->|Confirmed| F[6. Knowledge Article]
  F --> G[7. AI Challenge & GitHub Practice]
```

---

## Core Features

| Module | Key Capabilities |
|---|---|
| **Authentication & Security** | Registration with 6-digit Brevo email OTP, JWT access + refresh tokens, password reset, Cloudflare Turnstile bot protection, and endpoint rate limiting |
| **Explainable AI Debugging** | Structured root cause, step-by-step resolution, code patch, iterative follow-ups, solved/unsolved feedback loop, and similarity-assisted solution reuse |
| **Multi-Provider AI Gateway** | `AIGatewayService` with task-aware provider priority, automatic failover on `503`/rate limits, temporary provider cooldowns, and `AIUsageEvent` latency tracking |
| **Knowledge Base** | Auto-generated & published knowledge articles from solved problems with search, technology tags, likes, saves, and comments |
| **Coding Challenges & Leaderboard** | Interactive starter-code editor (Submit enabled after edits), AI-powered automated scoring & feedback, points, and global leaderboard |
| **GitHub Integration** | GitHub OAuth connection, repository tree & file browser, AI code review history, and direct debug-from-repository workflows |
| **Plans, Credits & Payments** | Tiered subscription plans, per-action credit cost governance, usage telemetry, and Paymob checkout/webhook integration |
| **Realtime Support & Telegram Bot** | Live SignalR support ticket chat (`/hubs/support-tickets`) with image/file attachment preview, plus a Telegram Smart Support Bot (long polling) for help, tickets, and payment proofs |
| **Admin Operations Hub** | Unified operator console for users, roles, soft-delete restore, plans, credit costs, articles, AI usage/capacity CSV exports, audit logs, system errors, tickets, payments, and feedback |

---

## System Architecture

DevPilot AI follows **.NET 9 Clean Architecture** with strict layer separation and global `ISoftDeletable` query filters:

```mermaid
flowchart LR
  subgraph Clients
    FE[Web Frontend<br/>HTML5 / CSS3 / Bootstrap 5 / JS]
    TG[Telegram Bot<br/>Long Polling]
  end

  subgraph API[DevPilotAI.API · ASP.NET Core .NET 9]
    CTRL[11 REST Controllers<br/>/api/...]
    HUB[SignalR Hub<br/>/hubs/support-tickets]
    MW[JWT · Rate Limiting<br/>Turnstile · Exception Middleware]
  end

  subgraph Core[Application & Domain]
    APP[DevPilotAI.Application<br/>Services · Use Cases · DTOs]
    DOM[DevPilotAI.Domain<br/>Entities · Enums · ISoftDeletable]
  end

  subgraph Infra[DevPilotAI.Infrastructure]
    EF[EF Core 9]
    GW[AIGatewayService]
    EXT[Email · OAuth · Storage]
  end

  subgraph External[Data & External Services]
    SQL[(Microsoft SQL Server)]
    LLM[Gemini · Groq<br/>NVIDIA · OpenRouter]
    SVC[Brevo · GitHub OAuth<br/>Paymob · Turnstile]
  end

  FE --> CTRL
  FE --> HUB
  TG --> CTRL
  CTRL --> APP
  HUB --> APP
  APP --> DOM
  APP --> Infra
  EF --> SQL
  GW --> LLM
  EXT --> SVC
```

---

## Database Schema & Complete ERD (44 Tables)

DevPilot AI uses **Microsoft SQL Server** with **EF Core 9 Code-First** (`DevPilotDbContext.cs` ? **44 tables** across 6 modules, global `ISoftDeletable` query filters, and `DeleteBehavior.NoAction` referential integrity):

![DevPilot AI Complete Database ERD](Documentation/deliverables/DevPilot_AI_Database_ERD.png)

> See the full 3-sheet full-column vector ERD in [`Documentation/deliverables/DevPilot_AI_Database_ERD.pdf`](Documentation/deliverables/DevPilot_AI_Database_ERD.pdf).

---

## Technology Stack

| Layer | Technologies |
|---|---|
| **Backend & API** | `.NET 9`, `ASP.NET Core`, `C#`, `Clean Architecture`, `REST JSON`, `SignalR`, `Swagger / OpenAPI` |
| **Database & ORM** | `Microsoft SQL Server`, `Entity Framework Core 9` (Migrations + Global Soft-Delete Filters) |
| **Frontend** | `HTML5`, `CSS3`, `Bootstrap 5`, `Vanilla JavaScript` (Sora & IBM Plex Sans brand system) |
| **AI & LLM Providers** | `AIGatewayService` &rarr; `Google Gemini`, `Groq`, `NVIDIA`, `OpenRouter` (with failover & observability) |
| **Auth & Security** | `JWT Bearer + Refresh Tokens`, `Cloudflare Turnstile`, `ASP.NET Core Rate Limiting`, `Security Headers` |
| **External Integrations** | `Brevo` (Transactional Email/OTP), `GitHub OAuth & REST API`, `Telegram Bot API`, `Paymob` |
| **Testing** | `xUnit` / `dotnet test` (Unit, Integration, Security, Rate-Limiting & Similarity tests) |
| **Hosting & VCS** | `MonsterASP` (IIS / Windows + SQL Server), `Vercel` (Static Frontend + API Rewrites), `GitHub` |

---

## Repository Structure

```text
DevPilot AI/
├── DevPilotAI.slnx                    # Solution file
├── README.md                          # Project overview & setup guide
├── src/
│   ├── DevPilotAI.Domain/             # Core entities, enums, ISoftDeletable contracts
│   ├── DevPilotAI.Application/        # Business services, DTOs, ApiResponse<T>, interfaces
│   ├── DevPilotAI.Infrastructure/     # EF Core 9 DbContext, AIGatewayService, Brevo, GitHub, Paymob
│   ├── DevPilotAI.API/                # 11 REST Controllers, SupportTicketHub, Middleware, Program.cs
│   └── Frontend/                      # Branded HTML/CSS/JS client + vercel.json
├── tests/
│   └── DevPilotAI.Tests/              # Unit, integration, security, auth & similarity tests
├── deployment/                        # Production SQL migration scripts & MonsterASP database scripts
└── Documentation/
    ├── deliverables/                  # Final PDF Documentation, API Docs PDF/MD, PowerPoint (PPTX)
    ├── infographic/                   # 2560x1440 Executive Roadmap Infographic (PNG & HTML)
    ├── assets/brand/                  # Official DevPilot AI & DEPI logos
    └── 01-Planning .. 07-Final-Reports/  # Complete DEPI Markdown & DOCX documentation pack
```

---

## Prerequisites

Ensure the following tools are installed before running locally:

- **[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)** (`dotnet --version` &ge; `9.0`)
- **Microsoft SQL Server** (LocalDB, SQL Server Express, Developer Edition, or remote SQL Server)
- **EF Core CLI tool** (optional for migrations): `dotnet tool restore` (configured in `.config/dotnet-tools.json`)
- **Modern web browser** + any static HTTP server for the frontend (e.g., VS Code Live Server, Python `http.server`, or `npx serve`)
- **Optional API keys** for full feature testing: Gemini / Groq / NVIDIA / OpenRouter, Brevo, Cloudflare Turnstile, GitHub OAuth, Telegram Bot Token, Paymob

---

## Local Development Setup

### 1. Clone the Repository

```bash
git clone https://github.com/ma-abouzaeid/DevPilot-AI.git
cd DevPilot-AI
```

### 2. Configure Local Secrets

Create `src/DevPilotAI.API/appsettings.Development.local.json` (automatically loaded by `Program.cs` and excluded from Git) or use `dotnet user-secrets`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=DevPilotAI;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JwtSettings": {
    "Secret": "REPLACE_WITH_A_STRONG_64_CHAR_RANDOM_SECRET_KEY",
    "Issuer": "DevPilotAI",
    "Audience": "DevPilotAIUsers",
    "ExpiryMinutes": 120
  },
  "AIGateway": {
    "GeminiApiKey": "YOUR_GEMINI_KEY",
    "GroqApiKey": "YOUR_GROQ_KEY",
    "NvidiaApiKey": "YOUR_NVIDIA_KEY",
    "OpenRouterApiKey": "YOUR_OPENROUTER_KEY"
  },
  "Brevo": {
    "ApiKey": "YOUR_BREVO_API_KEY"
  },
  "Frontend": {
    "BaseUrl": "http://localhost:5500"
  }
}
```

### 3. Restore, Apply Database Migrations & Run the API

```bash
# Restore dependencies across the solution
dotnet restore

# Apply EF Core migrations to SQL Server
dotnet ef database update --project src/DevPilotAI.Infrastructure --startup-project src/DevPilotAI.API

# Run the ASP.NET Core API (defaults to http://localhost:5281)
dotnet run --project src/DevPilotAI.API
```

Once running:
- **API Health Check:** `http://localhost:5281/`
- **Swagger UI:** `http://localhost:5281/swagger`
- **SignalR Support Hub:** `http://localhost:5281/hubs/support-tickets`

### 4. Run the Frontend Locally

`src/Frontend/js/config.js` automatically detects `localhost` / `127.0.0.1` and routes API calls to `http://localhost:5281`. Serve `src/Frontend` on port `5500`:

```bash
# Option A: Python built-in HTTP server
python -m http.server 5500 --directory src/Frontend

# Option B: Node.js static server
npx serve src/Frontend -l 5500
```

Open **`http://localhost:5500`** in your browser.

---

## Configuration & Environment Variables

In production (IIS / MonsterASP), use `__` (double underscore) for nested JSON keys:

| Configuration Key | Required | Purpose |
|---|---|---|
| `ConnectionStrings__DefaultConnection` | Yes | Microsoft SQL Server connection string |
| `JwtSettings__Secret` | Yes | Symmetric signing key for JWT access tokens |
| `JwtSettings__Issuer` / `Audience` / `ExpiryMinutes` | Yes | Token issuer (`DevPilotAI`), audience, and expiry (`120` min) |
| `AIGateway__GeminiApiKey` | Recommended | Primary/failover Google Gemini provider key |
| `AIGateway__GroqApiKey` | Recommended | Fast Groq LLM failover provider key |
| `AIGateway__NvidiaApiKey` | Optional | NVIDIA NIM LLM failover provider key |
| `AIGateway__OpenRouterApiKey` | Optional | OpenRouter failover provider key |
| `Brevo__ApiKey` / `SenderEmail` / `SenderName` | Yes (OTP) | Transactional email delivery for 6-digit OTP & password reset |
| `Turnstile__SecretKey` | Recommended | Server-side Cloudflare Turnstile bot verification |
| `GitHub__ClientId` / `ClientSecret` / `RedirectUri` | Optional | GitHub OAuth connect & repository review flows |
| `Telegram__BotToken` / `UseLongPolling` | Optional | Telegram Smart Support Bot (`UseLongPolling=true` recommended on shared hosts) |
| `Paymob__SecretKey` / `PublicKey` / `ApiKey` / `HmacSecret` / `IntegrationId` | Optional | Paymob checkout & HMAC webhook verification |
| `Frontend__BaseUrl` | Yes | Public frontend origin for CORS & OAuth/payment redirects |

---

## Running Tests

Execute the automated test suite covering Auth, JWT configuration, Problem services, Similarity engine, Debugging parser, Database relationships, Soft-delete filters, Rate limiting, and Security audits:

```bash
dotnet test
```

---

## Production Deployment

1. **Backend & Database (MonsterASP — IIS / Windows):**
   - Publish `src/DevPilotAI.API` (`dotnet publish -c Release`) to MonsterASP.
   - Apply SQL scripts under `deployment/` (or EF Core migrations) to MonsterASP SQL Server.
   - Configure all production environment variables (never commit secrets to Git).
   - Keep `Telegram__UseLongPolling=true` for reliable bot updates on shared hosting.
2. **Frontend (Vercel):**
   - Deploy `src/Frontend` to Vercel. `src/Frontend/vercel.json` automatically proxies `/api/*` and `/hubs/*` to the MonsterASP backend over HTTPS and enables SignalR LongPolling fallback.

---

## DEPI Documentation & Deliverables

| Deliverable | Path |
|---|---|
| **Project Documentation (PDF)** | [`Documentation/deliverables/DevPilot_AI_Project_Documentation.pdf`](Documentation/deliverables/DevPilot_AI_Project_Documentation.pdf) |
| **Database ERD (44 Tables ? Vector PDF & PNG)** | [`Documentation/deliverables/DevPilot_AI_Database_ERD.pdf`](Documentation/deliverables/DevPilot_AI_Database_ERD.pdf) ? [`PNG`](Documentation/deliverables/DevPilot_AI_Database_ERD.png) |
| **API Documentation (PDF)** | [`Documentation/deliverables/DevPilot_AI_API_Documentation.pdf`](Documentation/deliverables/DevPilot_AI_API_Documentation.pdf) |
| **API Reference (Markdown)** | [`Documentation/deliverables/API_DOCUMENTATION.md`](Documentation/deliverables/API_DOCUMENTATION.md) |
| **Presentation Deck (PowerPoint)** | [`Documentation/deliverables/DevPilot_AI_Presentation.pptx`](Documentation/deliverables/DevPilot_AI_Presentation.pptx) |
| **Executive Roadmap Infographic (2560&times;1440)** | [`Documentation/infographic/DevPilot_AI_DEPI_Infographic.png`](Documentation/infographic/DevPilot_AI_DEPI_Infographic.png) |
| **Full DEPI Markdown & DOCX Pack** | [`Documentation/README.md`](Documentation/README.md) |

---

## Team

- Mahmoud Ibrahem Ahmed Ibrahem
- Mahmoud Ahmed Mahmoud Abd Elsamad
- Fatma Hossam El sayed Mahmoud
- Amr Hany Ehab Mohamed
- Jana mohamed abdalaziz ghoname
