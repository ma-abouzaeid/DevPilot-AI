![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Technical Documentation |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# Technical Documentation (Summary)

## Architecture

Clean Architecture .NET 9 solution with Domain, Application, Infrastructure, API + static Frontend. See `04-System-Analysis-Design/03-Software-Architecture.md`.

## Database

SQL Server via EF Core 9 (`DevPilotDbContext.cs` ? **44 tables** across 6 modules: Identity, AI Debugging & Similarity, Knowledge & Challenges, GitHub Reviews, AI Gateway & Billing/Paymob, and Support/Observability). Global `ISoftDeletable` query filters and `DeleteBehavior.NoAction` apply across the schema.

![DevPilot AI Complete Database ERD](../assets/diagrams/DevPilot_AI_Database_ERD.png)

- **Detailed Database Design:** [`04-System-Analysis-Design/04-Database-Design.md`](../04-System-Analysis-Design/04-Database-Design.md)
- **Full 3-Sheet Vector ERD (PDF):** [`deliverables/DevPilot_AI_Database_ERD.pdf`](../deliverables/DevPilot_AI_Database_ERD.pdf)

## API

REST JSON with standard envelope and JWT. Groups: Auth, Problems, Articles, Challenges, Support, Admin, Users.

## AI

`AIGatewayService` selects providers by task type, calls Gemini/OpenAI-compatible endpoints, records usage, rate-limits failing providers temporarily.

## Deployment

MonsterASP hosting; environment variables documented under `deployment/`.
