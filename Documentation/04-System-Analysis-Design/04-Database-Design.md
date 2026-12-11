![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Database Design |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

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

See also: `Documentation/assets/diagrams/` for architecture and class diagram PNGs.
