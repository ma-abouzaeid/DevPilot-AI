# -*- coding: utf-8 -*-
"""Generate remaining DEPI Markdown documentation files."""
from pathlib import Path

ROOT = Path(__file__).resolve().parent
HDR = """![DevPilot AI]({logo})

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | {title} |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | [Member Name] |

---
"""

def h(title, depth=1):
    logo = "../assets/brand/logo.svg" if depth == 1 else ("../../assets/brand/logo.svg" if depth == 2 else "assets/brand/logo.svg")
    # files live one level under section folders
    return HDR.format(logo="../assets/brand/logo.svg", title=title)

FILES = {}

FILES["01-Planning/02-Project-Plan.md"] = h("Project Plan") + r'''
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

## 4. Resource allocation (placeholders)

| Workstream | Owner | Effort focus |
|---|---|---|
| Backend / Clean Architecture | [Member Name] | API, EF Core, AI gateway |
| Frontend | [Member Name] | HTML/CSS/JS pages |
| AI providers & prompts | [Member Name] | Gemini/Groq/NVIDIA/OpenRouter |
| DevOps / hosting | [Member Name] | MonsterASP, env, DNS |
| QA & documentation | [Member Name] | Test plan, DEPI docs |

## 5. Dependencies

- SQL Server + .NET 9 hosting  
- LLM API keys (free tiers)  
- Brevo email, Cloudflare Turnstile, Paymob (payments), Telegram Bot API, GitHub OAuth  
'''

FILES["01-Planning/03-Task-Assignment-And-Roles.md"] = h("Task Assignment & Roles") + r'''
# Task Assignment & Roles

> Replace every `[Member Name]` before final submission.

## 1. RACI overview

| Work item | PM | Backend | Frontend | AI | QA |
|---|---|---|---|---|---|
| Product scope & milestones | A/R | C | C | C | I |
| Domain & Application layer | C | A/R | I | C | C |
| Infrastructure (EF, email, AI) | I | A/R | I | R | C |
| Frontend UX pages | C | C | A/R | I | C |
| Admin dashboard | C | C | A/R | C | R |
| Telegram bot | C | R | I | C | C |
| Testing & bug triage | C | C | C | I | A/R |
| DEPI documentation | A | C | C | C | R |

**R** = Responsible, **A** = Accountable, **C** = Consulted, **I** = Informed

## 2. Role cards

| Role | Name | Responsibilities |
|---|---|---|
| Project Manager | [Member Name] | Timeline, DEPI checklist, stakeholder sync |
| Backend Lead | [Member Name] | Clean Architecture, APIs, security, migrations |
| Frontend Lead | [Member Name] | UI pages, brand system, responsive behavior |
| AI Engineer | [Member Name] | Provider routing, prompts, usage logging |
| QA / Docs | [Member Name] | Test cases, bug log, manuals, DOCX/MD pack |

## 3. Communication

- Daily progress notes in team chat  
- GitHub issues / PRs for code changes  
- Shared Documentation folder as source of truth  
'''

FILES["01-Planning/04-Risk-Assessment.md"] = h("Risk Assessment & Mitigation") + r'''
# Risk Assessment & Mitigation Plan

## Risk register

| ID | Risk | Likelihood | Impact | Mitigation |
|---|---|---|---|---|
| R1 | Free LLM providers return 503 / quota | High | High | Multi-provider gateway + failover; prefer stable free models (e.g. `gemini-3.5-flash-lite`) |
| R2 | Hosting limits (MonsterASP HTTP/webhooks) | Medium | High | Telegram long-polling fallback; health logging |
| R3 | Auth / email delivery failures | Medium | High | Brevo + OTP resend cooldown; clear verify UX |
| R4 | Scope creep near DEPI deadline | Medium | Medium | Freeze FR list; track must-have vs nice-to-have |
| R5 | Secret leakage in repo | Low | Critical | Env vars only; never commit keys |
| R6 | Soft-delete hiding admin tickets | Medium | Medium | Admin list ignores user soft-delete filters |
| R7 | Attachment MIME mis-detection | Medium | Low | Byte sniffing + preview modal for images |
| R8 | Team knowledge silos | Medium | Medium | Shared docs + meaningful commits |

## Contingency

- If primary AI provider is down → automatic next provider  
- If Telegram webhook fails → long polling mode  
- If email OTP delayed → resend + spam guidance  
'''

FILES["01-Planning/05-KPIs.md"] = h("KPIs") + r'''
# Key Performance Indicators (KPIs)

## Product KPIs

| KPI | Target | Measurement |
|---|---|---|
| Successful AI debug responses | ≥ 90% of charged attempts return structured output | AI usage / AI requests |
| Debug → Solved confirmation rate | Track weekly | Problem status transitions |
| Knowledge articles published | Growing with solved problems | Articles table |
| Challenge submissions evaluated | > 0 for active users | Challenge attempts |
| Support ticket resolution | Median time tracked | Ticket accepted → resolved |

## Technical KPIs

| KPI | Target | Measurement |
|---|---|---|
| API availability | ≥ 99% during demo window | Hosting / health checks |
| Auth success | Login + refresh stable | Audit / error logs |
| Provider failover success | Failover within same request path | Gateway logs |
| p95 AI latency | Monitor; alert on extreme outliers | `DurationMs` on AI usage |
| Security basics | JWT + Turnstile + rate limits enabled | Config review |

## Learning / DEPI KPIs

| KPI | Target |
|---|---|
| Documentation completeness vs PDF checklist | 100% covered |
| Demo path walkthrough time | ≤ 10 minutes |
| Infographic understandability | ≤ 30 seconds scan |
'''

FILES["02-Literature-Review/01-Related-Work-And-Feedback.md"] = h("Literature Review / Feedback") + r'''
# Literature Review, Feedback & Grading

## 1. Related work & positioning

| Approach | Strength | Gap vs DevPilot AI |
|---|---|---|
| Generic ChatGPT / Gemini chat | Fast answers | No durable product loop, weak team knowledge reuse |
| Stack Overflow | Community knowledge | Slow for private/project-specific bugs; not interactive AI debug |
| IDE AI copilots | Inline suggestions | Limited structured root-cause pedagogy + challenge conversion |
| Internal wiki only | Shared docs | Rarely generated automatically from real debug sessions |

**DevPilot AI contribution:** explainable debug loop + similarity reuse + article generation + challenges + GitHub + multi-provider free-tier gateway + support channels.

## 2. Feedback & Evaluation (Lecturer)

| Criterion | Score ( /10 ) | Lecturer notes |
|---|---|---|
| Problem clarity & relevance |  |  |
| Technical depth |  |  |
| Implementation quality |  |  |
| Documentation quality |  |  |
| Presentation & demo |  |  |
| **Overall** |  |  |

**Evaluator name:** _______________________  
**Date:** _______________________

## 3. Suggested Improvements

| Area | Current | Suggested enhancement |
|---|---|---|
| AI capacity | Free providers / failover | Optional paid provider tier for demos |
| Similarity | Implemented in gateway path | Stronger embeddings / ranking UX |
| Mobile | Responsive web | PWA offline shell |
| Observability | Admin AI usage | Deeper dashboards / alerts |
| I18n | English UI | Arabic locale pack |

## 4. Final Grading Criteria (template)

| Component | Weight % | Evidence |
|---|---|---|
| Documentation | 25% | This DEPI pack (MD + DOCX) |
| Implementation | 40% | Running system + GitHub repo |
| Testing | 15% | Test plan + bug log |
| Presentation | 20% | Slides + optional demo video |
| **Total** | **100%** |  |
'''

FILES["03-Requirements/01-Stakeholder-Analysis.md"] = h("Stakeholder Analysis") + r'''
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
| Team members `[Member Name]` | High | High | Clear tasks, working repo |
| LLM vendors | Medium | Medium | Valid keys, fair use |
| Hosting provider | Medium | High | Stable deploy config |
'''

FILES["03-Requirements/02-User-Stories-And-Use-Cases.md"] = h("User Stories & Use Cases") + r'''
# User Stories & Use Cases

## 1. User stories (sample)

| ID | As a… | I want… | So that… |
|---|---|---|---|
| US-01 | Developer | to register and verify email | I can securely access the platform |
| US-02 | Developer | to submit code + error for AI debug | I understand root cause and fix steps |
| US-03 | Developer | to mark solved / still broken | the system can iterate or publish knowledge |
| US-04 | Developer | to browse knowledge articles | I reuse prior solutions |
| US-05 | Developer | to solve coding challenges | I practice and earn points |
| US-06 | Developer | to connect GitHub | I review / debug repo context |
| US-07 | Developer | to open support tickets | admins can help |
| US-08 | Admin | to monitor AI usage & errors | I can operate providers |
| US-09 | Admin | to accept/resolve tickets with attachments | support is auditable |
| US-10 | User | to message the Telegram bot | I get help / open tickets / send payment proof |

## 2. Use case catalog

| UC | Name | Actor | Summary |
|---|---|---|---|
| UC-01 | Register & Verify | Developer | Account + OTP |
| UC-02 | Login / Refresh | Developer/Admin | JWT session |
| UC-03 | Debug Problem | Developer | AI analysis loop |
| UC-04 | Publish Article | System/Developer | From solved problem |
| UC-05 | Attempt Challenge | Developer | Submit code → AI eval |
| UC-06 | GitHub Review | Developer | OAuth + review |
| UC-07 | Support Ticket | Developer/Admin | Create, chat, resolve |
| UC-08 | Admin Operate | Admin | Users, plans, AI, payments |
'''

FILES["03-Requirements/03-Functional-Requirements.md"] = h("Functional Requirements") + r'''
# Functional Requirements

| ID | Requirement | Priority |
|---|---|---|
| FR-01 | User registration with email verification OTP | Must |
| FR-02 | Login with JWT access + refresh tokens | Must |
| FR-03 | Password reset flow | Must |
| FR-04 | Submit debugging problem (code, error, context) | Must |
| FR-05 | AI returns structured explanation (cause, steps, code) | Must |
| FR-06 | Feedback loop: solved / still have problem | Must |
| FR-07 | Similarity-assisted reuse when applicable | Should |
| FR-08 | Generate/publish knowledge articles from solved work | Must |
| FR-09 | Article social features (like/save/comment) | Should |
| FR-10 | Challenges list, attempt, AI evaluation, leaderboard | Must |
| FR-11 | GitHub account connect and related review flows | Should |
| FR-12 | Plans, credits/usage tracking | Must |
| FR-13 | Admin dashboard (users, plans, articles, AI usage, audit, errors, tickets, payments, feedback) | Must |
| FR-14 | Support tickets with realtime chat + attachments | Must |
| FR-15 | Telegram bot for help / tickets / payment proof | Should |
| FR-16 | Soft delete for applicable entities | Must |
| FR-17 | Rate limiting + Turnstile bot protection | Must |
| FR-18 | Multi-provider AI gateway with failover | Must |
'''

FILES["03-Requirements/04-Non-Functional-Requirements.md"] = h("Non-Functional Requirements") + r'''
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
'''

# Write system analysis docs
FILES["04-System-Analysis-Design/01-Problem-Statement-And-Objectives.md"] = h("Problem Statement & Objectives") + r'''
# Problem Statement & Objectives

## Problem statement

Developers lose time and learning value when debugging through unstructured AI chats. Solutions are ephemeral, hard to share, and rarely converted into practice material for the team.

## Goals

1. Deliver explainable AI debugging in a product workflow  
2. Persist knowledge as articles and challenges  
3. Operate reliably on constrained free AI/hosting tiers  
4. Provide admin and support tooling for a real platform  

## Objectives (SMART-style)

| Objective | Measure |
|---|---|
| Ship end-to-end debug loop | Demo path works on production |
| Multi-provider AI | Failover recorded in AI usage |
| Learning artifacts | Articles + challenges generated from solved work |
| Operability | Admin tickets/AI usage usable by operators |
| DEPI documentation | Full checklist covered in Documentation |
'''

FILES["04-System-Analysis-Design/02-Use-Case-Diagram.md"] = h("Use Case Diagram") + r'''
# Use Case Diagram & Descriptions

## Diagram

```mermaid
flowchart LR
  Dev((Developer))
  Adm((Admin))
  Sys((System))

  Dev --> UC1[Register_Verify]
  Dev --> UC2[Login]
  Dev --> UC3[Debug_Problem]
  Dev --> UC4[Browse_Articles]
  Dev --> UC5[Attempt_Challenge]
  Dev --> UC6[Connect_GitHub]
  Dev --> UC7[Open_Ticket]
  Adm --> UC8[Manage_Users_Plans]
  Adm --> UC9[Monitor_AI_Usage]
  Adm --> UC10[Handle_Tickets]
  Sys --> UC11[Route_AI_Providers]
  Sys --> UC12[Generate_Article]
  UC3 --> UC11
  UC3 --> UC12
  UC5 --> UC11
```

## Descriptions (selected)

### UC-03 Debug Problem
- **Actor:** Developer  
- **Precondition:** Authenticated, credits available (unless unlimited)  
- **Main flow:** Submit → similarity/AI → show result → feedback  
- **Alt:** Still broken → follow-up attempt  
- **Post:** Problem history updated; usage logged  

### UC-05 Attempt Challenge
- **Actor:** Developer  
- **Precondition:** Challenge exists; user edited starter code  
- **Main flow:** Submit → AI evaluation → scores/feedback; submit control hides  
- **Post:** Attempt stored; points updated if passed  

### UC-10 Handle Tickets
- **Actor:** Admin  
- **Flow:** List → accept → chat/attachments → resolve with summary  
'''

FILES["04-System-Analysis-Design/03-Software-Architecture.md"] = h("Software Architecture") + r'''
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
'''

FILES["04-System-Analysis-Design/04-Database-Design.md"] = h("Database Design") + r'''
# Database Design & Data Modeling

## ER overview (core)

```mermaid
erDiagram
  USER ||--o{ PROBLEM : creates
  PROBLEM ||--o{ PROBLEM_SOLUTION : has
  PROBLEM ||--o{ DEBUGGING_ATTEMPT : has
  USER ||--o{ KNOWLEDGE_ARTICLE : authors
  USER ||--o{ CHALLENGE_ATTEMPT : attempts
  CHALLENGE ||--o{ CHALLENGE_ATTEMPT : receives
  USER ||--o{ SUPPORT_TICKET : opens
  SUPPORT_TICKET ||--o{ SUPPORT_TICKET_MESSAGE : contains
  USER ||--o{ AI_USAGE_EVENT : generates
  AI_PROVIDER ||--o{ AI_MODEL : offers
  AI_MODEL ||--o{ AI_REQUEST : serves
```

## Logical schema notes

- Primary keys: identity integers / longs as modeled in EF entities  
- Soft delete: `IsDeleted` on `ISoftDeletable` entities with global query filters  
- Relationships: NoAction delete behavior to protect historical AI/support data  

## Physical

- **Engine:** Microsoft SQL Server  
- **ORM:** Entity Framework Core 9 + migrations  
- **Hosting:** MonsterASP SQL  

## Existing detailed artifacts

See also: `Documentation/04-System-Analysis-Design/04-Database-Design.md and assets/diagrams/` (professional ERD PDF/DOCX/PNG).
'''

FILES["04-System-Analysis-Design/05-Data-Flow-And-Behavior.md"] = h("Data Flow & System Behavior") + r'''
# Data Flow & System Behavior

## 1. DFD — Context level

```mermaid
flowchart LR
  U[Developer] -->|Problems_feedback| S[DevPilot_AI_System]
  A[Admin] -->|Ops_actions| S
  S -->|Emails| M[Brevo]
  S -->|Prompts| L[LLM_Providers]
  S -->|Events| DB[(SQL_Server)]
  S -->|Messages| T[Telegram]
```

## 2. Sequence — AI debug

```mermaid
sequenceDiagram
  actor Dev as Developer
  participant UI as Frontend
  participant API as API
  participant App as ProblemService
  participant GW as AIGateway
  participant DB as SQLServer
  Dev->>UI: Submit problem
  UI->>API: POST /api/Problems
  API->>App: Create/analyze
  App->>GW: Task Debug
  GW->>GW: Provider failover
  GW-->>App: Structured result
  App->>DB: Persist attempt/usage
  App-->>UI: Solution payload
```

## 3. Sequence — Challenge evaluation

```mermaid
sequenceDiagram
  actor Dev as Developer
  participant UI as ChallengePage
  participant API as API
  participant GW as AIGateway
  Dev->>UI: Edit starter code
  UI->>UI: Show Submit
  Dev->>UI: Submit solution
  UI->>API: POST /submit
  API->>GW: ChallengeEvaluation
  GW-->>API: Scores + feedback
  API-->>UI: Hide Submit + show result
```

## 4. Activity — Support ticket

```mermaid
flowchart TD
  A[User creates ticket] --> B[Status Open]
  B --> C[Admin accepts]
  C --> D[Status Assigned]
  D --> E[Chat + attachments]
  E --> F[Admin resolves]
  F --> G[Status Resolved]
```

## 5. State — Support ticket

```mermaid
stateDiagram-v2
  [*] --> Open
  Open --> Assigned: Accept
  Assigned --> Resolved: Resolve
  Open --> Resolved: Accept_and_resolve
  Resolved --> [*]
```

## 6. Class — core domain (simplified)

```mermaid
classDiagram
  class User {
    +int UserId
    +string Email
    +bool IsDeleted
  }
  class Problem {
    +int ProblemId
    +ProblemStatus Status
  }
  class Challenge {
    +int ChallengeId
    +string StarterCode
  }
  class SupportTicket {
    +int SupportTicketId
    +SupportTicketStatus Status
  }
  class AIUsageEvent {
    +long AIUsageEventId
    +string Provider
    +string Model
  }
  User --> Problem
  User --> SupportTicket
  User --> AIUsageEvent
  Challenge --> User : attempted_by
```
'''

FILES["04-System-Analysis-Design/06-UI-UX-Design.md"] = h("UI/UX Design") + r'''
# UI/UX Design & Prototyping

## Brand guidelines

| Token | Value |
|---|---|
| Primary | `#0F766E` |
| Hover | `#0D9488` |
| Ink | `#0B1F33` |
| Soft | `#E6F4F2` |
| Display font | Sora |
| Body font | IBM Plex Sans |
| Logo | `assets/brand/logo.svg` / `logo-mark.svg` |

## Principles

1. Brand-first surfaces (logo/hero hierarchy on marketing pages)  
2. One job per section  
3. Dense admin tools; calm developer editors (IDE-like gutters)  
4. OTP as a single compact row; challenge Submit appears only after editing  

## Wireframes / mockups

UI guidance follows the live Frontend brand system. Architecture visuals are under `Documentation/assets/diagrams/` (flows implemented in `src/Frontend`).

## Accessibility

- Form labels + `aria-*` on OTP  
- Focus rings on inputs/buttons  
- Sufficient contrast teal-on-white / white-on-teal  
'''

FILES["04-System-Analysis-Design/07-Deployment-And-Integration.md"] = h("Deployment & Integration") + r'''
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
'''

FILES["04-System-Analysis-Design/08-API-And-Testing-Notes.md"] = h("API & Testing Notes") + r'''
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
'''

FILES["05-Implementation/01-Source-Code-Standards.md"] = h("Source Code Standards") + r'''
# Source Code Standards

## Principles

- Clean Architecture boundaries respected  
- Async EF Core queries  
- DTOs at API/application edge  
- Centralized `AppError` style exceptions  
- Soft-delete via `ISoftDeletable`  

## Naming

| Kind | Convention |
|---|---|
| C# types | PascalCase |
| Methods / properties | PascalCase |
| Locals | camelCase |
| Interfaces | `I` prefix |
| EF entities | singular noun |
| JS files | kebab or feature name matching page |

## Security & errors

- Validate inputs; never trust client roles alone (DB role checks where needed)  
- Secrets only in configuration / env  
- Log correlation IDs on API responses  

## Modularity

- Feature folders under Application (Problems, Support, Telegram, Admin, …)  
- Frontend page scripts colocated (`challenge-details.js`, `admin.js`, …)  
'''

FILES["05-Implementation/02-Version-Control-And-CICD.md"] = h("Version Control & CI/CD") + r'''
# Version Control & Collaboration

## Repository

- Hosted on **GitHub** (`ma-abouzaeid/DevPilot-AI`)  
- Default branch: `main`  

## Branching strategy

**Feature-branch workflow**

1. Branch from `main`: `feature/<short-name>` or `fix/<short-name>`  
2. Commit with imperative messages focused on *why*  
3. PR / review when team available  
4. Merge to `main`  

## Commit hygiene

- No secrets  
- Prefer small focused commits  
- Documentation updates under `Documentation/`  

## CI/CD

- Primary deploy path: publish from VS / configured MonsterASP pipeline  
- Automated cloud CI may be extended; local `dotnet build` + manual smoke tests required before demo  
'''

FILES["05-Implementation/03-README-Runbook.md"] = h("README Runbook") + r'''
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
'''

FILES["06-Testing/01-Test-Plan-And-Cases.md"] = h("Test Plan & Cases") + r'''
# Test Plan & Test Cases

## Strategy

| Level | Approach |
|---|---|
| Unit | Application service tests where present under `tests/` |
| Integration | API smoke against Dev/Prod |
| UAT | Scripted demo path for DEPI jury |

## Cases (excerpt)

| ID | Scenario | Steps | Expected |
|---|---|---|---|
| TC-01 | Register | Submit valid register form | User created; OTP email path starts |
| TC-02 | Verify email | Enter 6 digits | Account verified; success view |
| TC-03 | Login | Valid credentials | JWT stored; redirect works |
| TC-04 | Debug submit | Authenticated submit problem | AI result or graceful provider error |
| TC-05 | Challenge submit visibility | Open challenge without edits | Submit hidden |
| TC-06 | Challenge submit | Edit code then submit | Evaluation result; button hidden |
| TC-07 | Admin tickets All | Open Tickets tab filter All | All tickets listed; count shown |
| TC-08 | Ticket attachment image | Show on image proof | Modal preview renders |
| TC-09 | Telegram help | Ask site question | AI/help response without charging credits path as designed |
| TC-10 | Soft-deleted user ticket | Admin list | Ticket still visible with deleted marker if applicable |

## Automated testing

- Run `dotnet test` in solution when test projects are available  
- Prefer extending tests around ProblemService / Auth edge cases  
'''

FILES["06-Testing/02-Bug-Reports.md"] = h("Bug Reports") + r'''
# Bug Reports

## Template

| Field | Value |
|---|---|
| ID | BUG-XXX |
| Title |  |
| Severity | Low / Medium / High / Critical |
| Environment | Local / Production |
| Steps |  |
| Expected |  |
| Actual |  |
| Resolution |  |
| Fixed in | commit / date |

## Known resolved examples

| ID | Title | Resolution |
|---|---|---|
| BUG-001 | Gemini `gemini-2.0-flash` 404 | Migrated model seeding to supported free models |
| BUG-002 | Telegram HTTP webhook reset | Default long polling ingress |
| BUG-003 | OTP boxes huge / 2-column | Added OTP CSS row layout |
| BUG-004 | Challenge Submit always visible | Show after edit; hide after success |
| BUG-005 | Admin tickets missing soft-deleted creators | List without filtered user INNER JOIN |
| BUG-006 | Attachment opens as octet-stream | MIME sniff + preview modal |
'''

FILES["07-Final-Reports/01-User-Manual.md"] = h("User Manual") + r'''
# User Manual — DevPilot AI

## 1. Getting started

1. Open the website  
2. **Register** with name, email, password  
3. Enter the **6-digit email code**  
4. **Log in**

## 2. Debug a problem

1. Go to **Debug** / submit problem  
2. Paste code, error, and context  
3. Review AI explanation and steps  
4. Mark **Solved** or continue follow-up  

## 3. Knowledge & challenges

- Browse **Articles** for published solutions  
- Open **Challenges**, edit starter code (Submit appears), submit for AI scoring  

## 4. GitHub

- Connect account from GitHub page  
- Run review / analysis flows available in UI  

## 5. Support

- Use **Support** to open tickets and chat  
- Or message the **Telegram** bot for help / payment proof  

## 6. Admin (operators only)

- Open **Admin Dashboard**  
- Manage users, plans, AI usage, tickets, payments, feedback  
'''

FILES["07-Final-Reports/02-Technical-Documentation.md"] = h("Technical Documentation") + r'''
# Technical Documentation (Summary)

## Architecture

Clean Architecture .NET 9 solution with Domain, Application, Infrastructure, API + static Frontend. See `04-System-Analysis-Design/03-Software-Architecture.md`.

## Database

SQL Server via EF Core. Core entities include User, Problem, KnowledgeArticle, Challenge, SupportTicket, AIProvider/AIModel/AIUsageEvent, Plans/Usage. Soft-delete filters apply to `ISoftDeletable` types.

## API

REST JSON with standard envelope and JWT. Groups: Auth, Problems, Articles, Challenges, Support, Admin, Users.

## AI

`AIGatewayService` selects providers by task type, calls Gemini/OpenAI-compatible endpoints, records usage, rate-limits failing providers temporarily.

## Deployment

MonsterASP hosting; environment variables documented under `deployment/`.
'''

FILES["07-Final-Reports/03-Project-Presentation-Outline.md"] = h("Project Presentation Outline") + r'''
# Project Presentation Outline (PPT/PDF)

## Suggested slide order (10–12 slides)

1. Title — DevPilot AI / DEPI Full Stack .NET / team placeholders  
2. Problem  
3. Solution overview  
4. Key features  
5. Architecture diagram  
6. AI gateway & providers  
7. Database highlight  
8. Demo screenshots  
9. Challenges & mitigations (503s, hosting, UX fixes)  
10. Testing & KPIs  
11. Outcomes & future work  
12. Q&A  

## Demo script (≈8 minutes)

Register/login → debug sample → article/challenge → admin AI usage → ticket attachment preview  
'''

FILES["07-Final-Reports/04-Infographic-Brief.md"] = h("Infographic Brief") + r'''
# Infographic Brief

## Asset

- File: `../infographic/DevPilot_AI_DEPI_Infographic.png`  
- Format: single **16:9** presentation slide  
- Header: DEPI · Digital Egypt Pioneers Initiative · Track: **Full Stack .NET**  
- Brand: DevPilot teal `#0F766E` + ink `#0B1F33`  

## Roadmap sections (left → right)

Overview → Problem → Solution → Features → Architecture → AI → Stack → Timeline → Deploy → Outcomes  

## Rules followed

- Keywords only (no paragraphs)  
- One slide, landscape  
- Technologies only from the real project stack  
'''

def main():
    for rel, content in FILES.items():
        path = ROOT / rel
        path.parent.mkdir(parents=True, exist_ok=True)
        path.write_text(content.lstrip("\n") if content.startswith("\n") else content, encoding="utf-8")
        print("wrote", rel)
    print("done", len(FILES))

if __name__ == "__main__":
    main()
