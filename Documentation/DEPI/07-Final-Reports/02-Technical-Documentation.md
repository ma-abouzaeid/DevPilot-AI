![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Technical Documentation |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | [Member Name] |

---

# Technical Documentation (Summary)

## Architecture

Clean Architecture .NET 9 solution with Domain, Application, Infrastructure, API + static Frontend. See `04-System-Analysis-Design/03-Software-Architecture.md` and `Documentation/Architecture.md`.

## Database

SQL Server via EF Core. Core entities include User, Problem, KnowledgeArticle, Challenge, SupportTicket, AIProvider/AIModel/AIUsageEvent, Plans/Usage. Soft-delete filters apply to `ISoftDeletable` types.

## API

REST JSON with standard envelope and JWT. Groups: Auth, Problems, Articles, Challenges, Support, Admin, Users.

## AI

`AIGatewayService` selects providers by task type, calls Gemini/OpenAI-compatible endpoints, records usage, rate-limits failing providers temporarily.

## Deployment

MonsterASP hosting; environment variables documented under `deployment/`.
