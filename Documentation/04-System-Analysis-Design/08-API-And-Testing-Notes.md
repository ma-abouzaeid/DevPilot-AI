![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | API & Testing Notes |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# API Documentation Notes & Testing Pointer

## API style

- REST JSON under `/api/...`  
- Envelope: `success`, `message`, `data`, `errors`, `traceId`  
- Auth: Bearer JWT  

## Major endpoint groups

| Area | Examples |
|---|---|
| Auth | `/api/Auth/register`, `login`, `verify-email`, `refresh` |
| Problems | `/api/Problems` |
| Articles | knowledge article endpoints |
| Challenges | `/api/Challenges`, `/submit` |
| Support | `/api/support-tickets` |
| Admin | `/api/Admin/...` |
| Users | `/api/Users/me` |

Detailed historical specs: `Documentation/04-System-Analysis-Design/08-API-And-Testing-Notes.md` and `Documentation/04-System-Analysis-Design/08-API-And-Testing-Notes.md`.

## Testing pointer

Full cases live in `06-Testing/01-Test-Plan-And-Cases.md`.
