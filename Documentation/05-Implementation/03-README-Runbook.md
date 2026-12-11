![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | README Runbook |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# README / Execution Runbook

## System requirements

- Windows or Linux with .NET 9 SDK  
- SQL Server (LocalDB/Express/remote)  
- Modern browser  
- Optional: Telegram bot token, AI provider keys, Brevo, Turnstile  

## Local setup (API)

```bash
cd src/DevPilotAI.API
dotnet restore
dotnet ef database update
dotnet run
```

Configure `appsettings.Development.json` / user secrets:

- `ConnectionStrings:DefaultConnection`  
- `JwtSettings:Secret`  
- `AIGateway:*ApiKey`  
- `Frontend:BaseUrl`  

## Frontend

- Static files in `src/Frontend`  
- Point `js/config.js` `API_BASE` to the API URL  
- Open via static server or host alongside API  

## Production (MonsterASP)

1. Publish API  
2. Set env vars (see `deployment/MONSTERASP_ENVIRONMENT_VARIABLES.md`)  
3. Ensure SQL migrations applied  
4. Verify Auth, Problems, Admin, Telegram ingress  

## Smoke checklist

- [ ] Register + verify email  
- [ ] Login refresh  
- [ ] Submit debug problem  
- [ ] Open challenge submit path  
- [ ] Admin AI usage + tickets  
