![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Project Plan |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# Project Plan — Timeline, Milestones & Resources

## 1. Timeline (DEPI industry windows)

| Phase | Window | Outcome |
|---|---|---|
| Project Planning & Management | 2 Oct – 16 Oct 2026 | Proposal, plan, roles, risks, KPIs |
| Literature Review | 9 Oct – 16 Oct 2026 | Related work + feedback templates |
| Requirements Gathering | 9 Oct – 16 Oct 2026 | Stakeholders, stories, FR/NFR |
| System Analysis & Design | 9 Oct – 6 Nov 2026 | Architecture, DB, diagrams, UI |
| Implementation | 16 Oct – 30 Nov 2026 | Source, GitHub, deploy |
| Final Presentation & Testing | 16 Oct – 4 Dec 2026 | Tests, manuals, infographic |

## 2. Gantt (Mermaid)

```mermaid
gantt
    title DevPilot AI — DEPI Delivery Plan
    dateFormat  YYYY-MM-DD
    axisFormat  %d %b
    section Planning
    Proposal_and_roles           :a1, 2026-10-02, 2026-10-16
    Risks_and_KPIs               :a2, 2026-10-09, 2026-10-16
    section Requirements
    Stakeholders_and_stories     :b1, 2026-10-09, 2026-10-16
    FR_NFR                       :b2, 2026-10-09, 2026-10-16
    section Design
    Architecture_and_DB          :c1, 2026-10-09, 2026-11-06
    UX_and_diagrams              :c2, 2026-10-16, 2026-11-06
    section Build
    Auth_and_debug_core          :d1, 2026-10-16, 2026-11-15
    Knowledge_challenges_GitHub  :d2, 2026-11-01, 2026-11-25
    Admin_Telegram_payments      :d3, 2026-11-10, 2026-11-30
    section Close
    Testing_and_docs             :e1, 2026-11-20, 2026-12-04
    Presentation_and_infographic :e2, 2026-11-25, 2026-12-04
```

## 3. Milestones & deliverables

| ID | Milestone | Deliverables |
|---|---|---|
| M1 | Planning baseline | Proposal, plan, roles, risks, KPIs |
| M2 | Requirements freeze | Stakeholder map, stories, FR/NFR |
| M3 | Design complete | Architecture, ERD, behavior diagrams, UI guidelines |
| M4 | MVP live | Auth, debug loop, articles, dashboard |
| M5 | Platform complete | Challenges, GitHub, admin, Telegram, payments |
| M6 | DEPI submission | Docs MD+DOCX, tests, presentation, infographic |

## 4. Project Team & Workstreams

- Mahmoud Ibrahem Ahmed Ibrahem
- Mahmoud Ahmed Mahmoud Abd Elsamad
- Fatma Hossam El sayed Mahmoud
- Amr Hany Ehab Mohamed
- Jana mohamed abdalaziz ghoname

| Workstream | Owner | Effort focus |
|---|---|---|
| Backend / Clean Architecture | DevPilot AI Team | API, EF Core, AI gateway |
| Frontend | DevPilot AI Team | HTML/CSS/JS pages |
| AI providers & prompts | DevPilot AI Team | Gemini/Groq/NVIDIA/OpenRouter |
| DevOps / hosting | DevPilot AI Team | MonsterASP, env, DNS |
| QA & documentation | DevPilot AI Team | Test plan, DEPI docs |

## 5. Dependencies

- SQL Server + .NET 9 hosting  
- LLM API keys (free tiers)  
- Brevo email, Cloudflare Turnstile, Paymob (payments), Telegram Bot API, GitHub OAuth  
