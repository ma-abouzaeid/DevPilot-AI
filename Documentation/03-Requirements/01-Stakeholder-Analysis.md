![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Stakeholder Analysis |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# Stakeholder Analysis

```mermaid
flowchart TB
  subgraph primary [Primary]
    Dev[Software Developer]
  end
  subgraph secondary [Secondary]
    Admin[Platform Admin]
  end
  subgraph external [External systems]
    LLM[LLM Providers]
    Mail[Brevo Email]
    TG[Telegram]
    GH[GitHub]
    Pay[Paymob]
    Host[MonsterASP Hosting]
  end
  Dev --> API[DevPilot API]
  Admin --> API
  API --> LLM
  API --> Mail
  API --> TG
  API --> GH
  API --> Pay
  API --> Host
```

| Stakeholder | Interest | Influence | Needs |
|---|---|---|---|
| Software developer | High | High | Debug, articles, challenges, account |
| Platform admin | High | High | Users, AI usage, tickets, plans |
| DEPI supervisors | High | High | Docs, demo, quality |
| Project Team (DevPilot AI) | High | High | Clear tasks, working repo |
| LLM vendors | Medium | Medium | Valid keys, fair use |
| Hosting provider | Medium | High | Stable deploy config |
