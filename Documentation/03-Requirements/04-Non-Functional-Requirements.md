![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Non-Functional Requirements |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# Non-Functional Requirements

| ID | Category | Requirement |
|---|---|---|
| NFR-01 | Performance | AI calls tracked with duration; UI remains responsive during waits |
| NFR-02 | Availability | Production hosted on MonsterASP; health/logging for ingress modes |
| NFR-03 | Security | JWT, password hashing, Turnstile, CORS, rate limits, no secrets in git |
| NFR-04 | Usability | Brand-consistent UI (teal/navy), responsive layouts, clear OTP/challenge UX |
| NFR-05 | Reliability | Provider failover; soft-delete; transactional email retries/cooldowns |
| NFR-06 | Maintainability | Clean Architecture layering; meaningful commits; documented APIs |
| NFR-07 | Scalability | Stateless API + SQL Server; horizontal scale limited by host plan |
| NFR-08 | Observability | AI usage events, system errors, audit log in admin |
| NFR-09 | Compatibility | Modern evergreen browsers; .NET 9 runtime |
| NFR-10 | Accessibility | Semantic HTML, labels, focus states on critical forms |
