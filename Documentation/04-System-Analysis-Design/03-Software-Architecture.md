![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Software Architecture |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# Software Architecture

## Style

**Clean Architecture** on **.NET 9** with an **AI Gateway** abstraction for multi-provider LLM routing.

```mermaid
flowchart TB
  FE[Frontend_HTML_CSS_JS] --> API[DevPilotAI.API]
  TG[Telegram_Bot] --> API
  API --> APP[DevPilotAI.Application]
  API --> INF[DevPilotAI.Infrastructure]
  APP --> DOM[DevPilotAI.Domain]
  INF --> DOM
  INF --> SQL[(SQL_Server)]
  INF --> LLM[Gemini_Groq_NVIDIA_OpenRouter]
  INF --> Mail[Brevo]
  INF --> Turnstile[Cloudflare_Turnstile]
```

## Layers

| Project | Responsibility |
|---|---|
| `DevPilotAI.Domain` | Entities, enums, soft-delete contracts |
| `DevPilotAI.Application` | Use cases, DTOs, interfaces |
| `DevPilotAI.Infrastructure` | EF Core, email, JWT, AI gateway, storage |
| `DevPilotAI.API` | Controllers, middleware, hubs, DI composition |
| `src/Frontend` | Static branded UI |

## AI Gateway

- Task-aware provider priority (e.g. ChallengeEvaluation vs TelegramSupport)  
- Failover on errors / 503 / rate limits  
- Usage events for admin observability  

## Cross-cutting

- JWT auth + refresh  
- Rate limiting policies  
- Audit logging  
- Global soft-delete query filters  
