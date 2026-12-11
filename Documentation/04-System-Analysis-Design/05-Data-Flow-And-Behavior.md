![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Data Flow & System Behavior |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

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
