![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Deployment & Integration |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# System Deployment & Integration

## Technology stack

| Layer | Technology |
|---|---|
| Backend | .NET 9, ASP.NET Core, C# |
| Architecture | Clean Architecture |
| Data | SQL Server, EF Core 9 |
| Frontend | HTML5, CSS3, Bootstrap 5, vanilla JS |
| Realtime | SignalR (support tickets) |
| AI | Gemini, Groq, NVIDIA, OpenRouter via AI Gateway |
| Email | Brevo |
| Bot protection | Cloudflare Turnstile |
| Messaging | Telegram Bot API |
| Payments | Paymob integration paths |
| Hosting | MonsterASP (IIS / Windows) |
| VCS | GitHub |

## Deployment diagram

```mermaid
flowchart LR
  Browser --> CDN_Static[Static_Frontend]
  Browser --> API[ASPNET_Core_API]
  Telegram --> API
  API --> SQL[(SQL_Server)]
  API --> LLM[LLM_HTTPS_APIs]
  API --> Brevo
  API --> GitHubAPI[GitHub_OAuth_API]
```

## Component diagram

```mermaid
flowchart TB
  subgraph api_host [API_Host]
    Controllers
    Hubs
    Middleware
  end
  subgraph app_layer [Application]
    Services
    DTOs
  end
  subgraph infra [Infrastructure]
    EF
    AIGateway
    Email
    Attachments
  end
  Controllers --> Services
  Hubs --> Services
  Services --> EF
  Services --> AIGateway
```

## Deployment strategy

- Publish API to MonsterASP  
- Configure env vars (`ConnectionStrings__DefaultConnection`, JWT, AI keys, Frontend base URL) — see `deployment/MONSTERASP_ENVIRONMENT_VARIABLES.md`  
- Serve frontend as static files / same site as configured  
- Telegram: prefer long polling when HTTPS webhook unstable  
