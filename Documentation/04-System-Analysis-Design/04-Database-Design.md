![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Database Design |
| **Version** | 1.1 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

# Database Design & Data Modeling

## Complete Entity-Relationship Diagram (44 Tables — SQL Server · EF Core 9)

![DevPilot AI Complete Database ERD](../assets/diagrams/DevPilot_AI_Database_ERD.png)

> **Full Vector 3-Sheet ERD (A3 Landscape PDF with Full Columns & Crow's Foot Cardinality):** [`Documentation/deliverables/DevPilot_AI_Database_ERD.pdf`](../deliverables/DevPilot_AI_Database_ERD.pdf)

---

## Domain Module Breakdown (44 Tables in `DevPilotDbContext.cs`)

| # | Module | Tables | Entities |
|---|---|---|---|
| **01** | **Identity & Access** | 5 | `Users`, `Roles`, `UserRoles`, `RefreshTokens`, `EmailVerifications` |
| **02** | **AI Debugging & Similarity Engine** | 8 | `Problems`, `ProblemRequests`, `ProblemAttachments`, `DebuggingAttempts`, `DeveloperFeedbacks`, `ProblemSolutions`, `ProblemEmbeddings`, `SimilarityMatches` |
| **03** | **Knowledge Base & Challenges** | 8 | `KnowledgeArticles`, `ArticleVersions`, `ArticleLikes`, `ArticleSaves`, `ArticleComments`, `Challenges`, `ChallengeAttempts`, `ChallengeEvaluations` |
| **04** | **GitHub & AI Code Review** | 4 | `GitHubAccounts`, `GitHubRepositories`, `CodeReviews`, `CodeReviewFindings` |
| **05** | **AI Gateway, Plans, Credits & Paymob** | 12 | `AIProviders`, `AIModels`, `AIRequests`, `AIUsageEvents`, `Plans`, `Features`, `PlanFeatures`, `UserSubscriptions`, `UsagePeriods`, `UsageLedgers`, `CreditActionCosts`, `PaymentOrders` |
| **06** | **Support, Telegram & Platform Audit** | 7 | `SupportTickets`, `SupportTicketMessages`, `AdminNotifications`, `TelegramConversations`, `UserFeedbacks`, `AuditLogs`, `SystemErrorLogs` |

---

## Logical Schema & Integrity Rules

- **Primary Keys:** Identity `int` / `bigint` keys as modeled in EF Core 9 entities, plus composite keys on join tables (`UserRoles(UserId, RoleId)` and `PlanFeatures(PlanId, FeatureId)`) and string PK `ActionKey` on `CreditActionCosts`.
- **Unique Constraints:** `Users.Email`, `Problems.ProblemCode` (`DEV-000001`), `AIProviders.Name`, `ProblemEmbeddings.ProblemRequestId` (1:1), `ArticleLikes(KnowledgeArticleId, UserId)`, `ArticleSaves(KnowledgeArticleId, UserId)`, `SupportTickets.TicketCode`, `PaymentOrders.MerchantOrderId`, `TelegramConversations.ChatId`, `Plans.Code`, `Features.Key`, and `UsagePeriods(UserId, PeriodStart, PeriodEnd)`.
- **Global Soft Delete (`ISoftDeletable`):** Applied automatically via EF Core global query filter (`IsDeleted == false`) across 10 core entities (`User`, `Problem`, `ProblemAttachment`, `ProblemSolution`, `KnowledgeArticle`, `ArticleComment`, `Challenge`, `GitHubRepository`, `CodeReview`, etc.).
- **Referential Integrity:** Global `DeleteBehavior.NoAction` across all foreign keys to protect historical AI usage, billing ledgers, audit logs, and support records.

## Physical Storage

- **Engine:** Microsoft SQL Server
- **ORM:** Entity Framework Core 9 (Code-First + Migrations + Seeded `Plans`, `Features`, `PlanFeatures`, and `CreditActionCosts`)
- **Hosting:** MonsterASP SQL Server

## Detailed Visual Artifacts

- Master ERD Poster (PNG): [`Documentation/assets/diagrams/DevPilot_AI_Database_ERD.png`](../assets/diagrams/DevPilot_AI_Database_ERD.png)
- Full 3-Sheet Vector ERD (PDF): [`Documentation/deliverables/DevPilot_AI_Database_ERD.pdf`](../deliverables/DevPilot_AI_Database_ERD.pdf)
- Architecture & Class Diagrams: `Documentation/assets/diagrams/`
