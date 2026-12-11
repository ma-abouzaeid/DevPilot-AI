# DevPilot AI — API Documentation

![DevPilot AI](../assets/brand/logo.svg)

| Field | Value |
|---|---|
| **Project** | DevPilot AI |
| **Initiative / Track** | Digital Egypt Pioneers Initiative (DEPI) · Full Stack .NET |
| **API Version** | `v1` (.NET 9 / ASP.NET Core) |
| **Local Base URL** | `http://localhost:5281` (Swagger: `/swagger`) |
| **Production Base URL** | `http://devpilot-ai.runasp.net` (or same-origin `/api/*` via Vercel rewrites) |
| **SignalR Hub** | `/hubs/support-tickets` |
| **Total Endpoints** | **106 REST Endpoints** + 1 SignalR Hub |

---

## 1. Authentication & Security

- **Bearer JWT:** Include `Authorization: Bearer <access_token>` on all protected routes.
- **Token Refresh:** Access tokens expire in `120` minutes (`JwtSettings:ExpiryMinutes`); rotate via `POST /api/Auth/refresh`.
- **Admin Policy (`AppRoles.AdminPolicy`):** Required on `/api/Admin/*` and operator routes on Support Tickets, Payments, and Feedback.
- **Bot Protection:** Cloudflare Turnstile token validated on sensitive auth flows.

## 2. Standard JSON Response Envelope (`ApiResponse<T>`)

```json
{
  "success": true,
  "message": "Operation completed successfully.",
  "data": { },
  "errors": [],
  "errorCode": null,
  "traceId": "0HN5K9J2...",
  "requestId": "0HN5K9J2..."
}
```

On validation or business errors, `success` is `false`, `errorCode` carries a machine-readable code, and `errors` contains `{ field, code, message }` items.

## 3. Rate Limiting Policies

| Policy | Permit Limit | Window | Scope |
|---|---:|---:|---|
| `General` | 100 req | 60s | Standard API controllers |
| `AiAnalysis` | 5 req | 60s | AI debugging, follow-up, challenge eval, GitHub review |
| `AiFollowUp` | 10 req | 60s | Problem requests & attempt feedback |
| `ArticleGeneration` | 3 req | 60s | AI knowledge article synthesis |
| `Login` / `Register` | 5 req | 300s | Brute-force & registration abuse protection |
| `AiConcurrency` | 1 concurrent | Queue 0 | Prevents parallel AI credit race conditions |

---

## 4. Complete REST Endpoint Reference

### 01. Health & Service Status (`/`)

Root liveness endpoint (also drains queued Telegram Smart Support updates when shared hosting wakes).

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `GET` | `/` | Public | — | Returns API liveness JSON (`status`, `service`, `version`). |

### 02. Authentication & Account Security (`/api/Auth`)

Registration, 6-digit Brevo email OTP verification, JWT access + refresh token issuance, logout, and password reset.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `POST` | `/api/Auth/register` | Public | Register (5/5m) | Register a new developer account and trigger 6-digit email OTP (`RegisterRequestDto`). |
| `POST` | `/api/Auth/verify-email` | Public | General | Verify user email using the 6-digit OTP code (`VerifyEmailRequestDto`). |
| `POST` | `/api/Auth/resend-verification` | Public | General | Resend email verification OTP with cooldown enforcement (`ResendVerificationRequestDto`). |
| `POST` | `/api/Auth/login` | Public | Login (5/5m) | Authenticate with email/password + Turnstile and receive JWT + refresh token (`LoginRequestDto`). |
| `POST` | `/api/Auth/refresh` | Public | General | Rotate refresh token and issue a fresh JWT access token (alias: `/api/Auth/refresh-token`). |
| `POST` | `/api/Auth/logout` | Public | General | Revoke active refresh token session (`LogoutRequestDto`). |
| `POST` | `/api/Auth/forgot-password` | Public | General | Send password reset email token via Brevo (`ForgotPasswordRequestDto`). |
| `POST` | `/api/Auth/reset-password` | Public | General | Reset password using valid reset token (`ResetPasswordRequestDto`). |

### 03. Current User Profile (`/api/Users`)

Self-service profile inspection, updates, password rotation, and soft account deletion.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `GET` | `/api/Users/me` | Bearer JWT | General | Retrieve authenticated user's profile, role, and account metadata. |
| `PUT` | `/api/Users/me` | Bearer JWT | General | Update current user's profile details (`UpdateUserProfileRequestDto`). |
| `POST` | `/api/Users/me/change-password` | Bearer JWT | General | Change password after validating current credentials (`ChangePasswordRequestDto`). |
| `DELETE` | `/api/Users/me` | Bearer JWT | General | Soft-delete current user account (`ISoftDeletable`). |

### 04. AI Debugging Problems & Knowledge Articles (`/api/Problems`)

Core explainable debugging loop, similarity reuse, follow-ups, solved feedback, and Knowledge Base articles with social engagement.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `POST` | `/api/Problems` | Bearer JWT | AiAnalysis (5/m) | Submit code, error, and context for similarity check + structured AI debug (`CreateProblemDto`). |
| `POST` | `/api/Problems/{problemId}/requests` | Bearer JWT | AiFollowUp (10/m) | Append additional debugging request context to an existing problem (`AddProblemRequestDto`). |
| `POST` | `/api/Problems/{problemId}/follow-up` | Bearer JWT | AiAnalysis (5/m) | Run an iterative AI follow-up when prior fix did not resolve the error (`FollowUpProblemDto`). |
| `POST` | `/api/Problems/{problemId}/debug` | Bearer JWT | AiAnalysis (5/m) | Execute AI debugging analysis for a specific `requestId` query parameter. |
| `POST` | `/api/Problems/{problemId}/attempts/{attemptId}/feedback` | Bearer JWT | AiFollowUp (10/m) | Mark attempt as solved/unsolved and trigger article generation when solved (`FeedbackRequestDto`). |
| `GET` | `/api/Problems/{problemId}` | Public | General | Retrieve full problem details, latest explanation, and status by numeric ID. |
| `GET` | `/api/Problems/code/{problemCode}` | Public | General | Retrieve problem details using its shareable public code. |
| `GET` | `/api/Problems/{problemId}/history` | Public | General | Fetch chronological debugging attempts, explanations, and feedback history. |
| `GET` | `/api/Problems/stats` | Public | General | Retrieve aggregate public platform statistics for homepage counters. |
| `GET` | `/api/Problems/mine` | Bearer JWT | General | List authenticated developer's recent problems (`?recentCount=8`). |
| `GET` | `/api/Problems/search` | Public | General | Search public problems by query `q`, `technology`, `page`, and `pageSize`. |
| `GET` | `/api/Problems/articles` | Public | General | Search published Knowledge Articles (`q`, `technology`, `technologies[]`, pagination). |
| `GET` | `/api/Problems/article-technologies` | Public | General | List distinct technology filter tags available across published articles. |
| `GET` | `/api/Problems/articles/saved` | Bearer JWT | General | List Knowledge Articles bookmarked/saved by the authenticated user. |
| `GET` | `/api/Problems/articles/{articleId}/engagement` | Public | General | Get like count, save state, and comments for a published article. |
| `POST` | `/api/Problems/articles/{articleId}/like` | Bearer JWT | General | Toggle like state on a Knowledge Article. |
| `POST` | `/api/Problems/articles/{articleId}/save` | Bearer JWT | General | Toggle saved/bookmarked state on a Knowledge Article. |
| `POST` | `/api/Problems/articles/{articleId}/comments` | Bearer JWT | General | Post a new developer comment on a Knowledge Article (`CreateArticleCommentDto`). |
| `DELETE` | `/api/Problems/articles/{articleId}/comments/{commentId}` | Bearer JWT | General | Delete an owned or moderated comment from a Knowledge Article. |
| `GET` | `/api/Problems/articles/{idOrCode}` | Public | General | Fetch a single published Knowledge Article by numeric ID or public code. |

### 05. AI Coding Challenges & Leaderboard (`/api/Challenges`)

Starter-code developer challenges evaluated by AIGatewayService with automated scoring, feedback, and points ranking.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `GET` | `/api/Challenges` | Bearer JWT | General | List available coding challenges with difficulty and attempt status. |
| `GET` | `/api/Challenges/leaderboard` | Bearer JWT | General | Retrieve top-ranked developers by challenge points (`?top=10`). |
| `GET` | `/api/Challenges/{challengeId}` | Bearer JWT | General | Get challenge prompt, starter code, and prior user submissions. |
| `POST` | `/api/Challenges/{challengeId}/submit` | Bearer JWT | AiAnalysis (5/m) | Submit edited code solution for AI scoring and structured feedback (`SubmitChallengeSolutionDto`). |

### 06. GitHub OAuth & Repository Reviews (`/api/GitHub`)

GitHub OAuth connection, repository exploration, AI code reviews, review history, and direct debug-from-file workflows.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `GET` | `/api/GitHub/status` | Bearer JWT | General | Check whether the authenticated user has an active GitHub OAuth connection. |
| `GET` | `/api/GitHub/connect` | Bearer JWT | General | Generate GitHub OAuth authorization redirect URL with signed state. |
| `GET` | `/api/GitHub/callback` | Public | General | OAuth callback handler exchanging `code` & `state` and redirecting to frontend. |
| `DELETE` | `/api/GitHub/disconnect` | Bearer JWT | General | Disconnect linked GitHub account and clear stored OAuth token (also `POST`). |
| `GET` | `/api/GitHub/repos` | Bearer JWT | General | List repositories accessible to the connected GitHub account. |
| `GET` | `/api/GitHub/repos/{owner}/{repo}/tree` | Bearer JWT | General | Retrieve repository file tree (`?branch=...`). |
| `GET` | `/api/GitHub/repos/{owner}/{repo}/contents` | Bearer JWT | General | Fetch decoded source file contents (`?path=...&branch=...`). |
| `POST` | `/api/GitHub/review` | Bearer JWT | AiAnalysis (5/m) | Run AI code review on selected repository files (`GitHubCodeReviewRequestDto`). |
| `GET` | `/api/GitHub/reviews` | Bearer JWT | General | Paginated history of past GitHub AI code reviews (`?page=1&pageSize=20`). |
| `GET` | `/api/GitHub/reviews/{id}` | Bearer JWT | General | Retrieve detailed findings and recommendations for a specific code review. |
| `POST` | `/api/GitHub/debug` | Bearer JWT | AiAnalysis (5/m) | Launch an AI debugging session pre-populated from a GitHub repository file (`GitHubDebugRequestDto`). |

### 07. Subscription Plans & Credit Costs (`/api/Plans`)

Public plan catalog, transparent per-action credit costs, personal usage telemetry, and plan activation.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `GET` | `/api/Plans` | Public | General | List active subscription plans, pricing, and monthly credit quotas. |
| `GET` | `/api/Plans/credit-costs` | Public | General | List per-action credit costs (e.g., AI debug, follow-up, code review, challenge). |
| `GET` | `/api/Plans/me` | Bearer JWT | General | Get authenticated user's active plan, remaining credits, and usage summary. |
| `POST` | `/api/Plans/activate` | Bearer JWT | General | Activate a free/eligible subscription plan (`ActivatePlanRequestDto`). |

### 08. Paymob Payments & Orders (`/api/Payments`)

Paymob checkout initiation, order status lookup, HMAC-verified webhooks, and admin order auditing.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `POST` | `/api/Payments/paymob/checkout` | Bearer JWT | General | Create a Paymob payment intention & checkout URL (`CreatePaymobCheckoutRequestDto`). |
| `GET` | `/api/Payments/paymob/orders/{merchantOrderId}` | Bearer JWT | General | Check live status of a Paymob order by merchant order ID. |
| `GET` | `/api/Payments/mine` | Bearer JWT | General | List authenticated user's payment orders and transaction statuses. |
| `GET` | `/api/Payments` | Admin Policy | General | List all platform payment orders for administrative reconciliation. |
| `POST` | `/api/Payments/paymob/webhook` | Public (HMAC) | General | Receive Paymob server-to-server transaction callbacks with HMAC validation. |
| `GET` | `/api/Payments/paymob/return` | Public | General | Browser redirect handler after Paymob checkout back to frontend `plans.html`. |

### 09. Support Tickets & Notifications (`/api/support-tickets`)

Developer & Admin support ticket lifecycle (Open → Assigned → Resolved), chat history, attachments, and read notifications.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `POST` | `/api/support-tickets` | Bearer JWT | General | Open a new support ticket (`CreateSupportTicketDto`). |
| `GET` | `/api/support-tickets/mine` | Bearer JWT | General | List support tickets opened by the authenticated user. |
| `GET` | `/api/support-tickets/{ticketId}` | Bearer JWT | General | Get ticket metadata, status, and assignment details. |
| `GET` | `/api/support-tickets/{ticketId}/messages` | Bearer JWT | General | Fetch ordered message history for a support ticket. |
| `GET` | `/api/support-tickets/{ticketId}/messages/{messageId}/attachment` | Bearer JWT | General | Stream inline or download (`?download=true`) a ticket image/file attachment. |
| `POST` | `/api/support-tickets/{ticketId}/messages` | Bearer JWT | General | Send a chat message or attachment on an active ticket (`SendSupportMessageDto`). |
| `GET` | `/api/support-tickets/notifications` | Bearer JWT | General | List unread support notifications for the authenticated developer. |
| `POST` | `/api/support-tickets/notifications/read` | Bearer JWT | General | Mark developer notifications as read (`?id=...&ticketId=...`). |
| `GET` | `/api/support-tickets` | Admin Policy | General | List all tickets for operators with optional status filter (`?status=...`). |
| `POST` | `/api/support-tickets/{ticketId}/accept` | Admin Policy | General | Assign an Open ticket to the accepting administrator (`Open → Assigned`). |
| `POST` | `/api/support-tickets/{ticketId}/resolve` | Admin Policy | General | Resolve a ticket with resolution notes (`ResolveSupportTicketDto`). |
| `GET` | `/api/support-tickets/admin/notifications` | Admin Policy | General | List unread ticket notifications for platform administrators. |
| `POST` | `/api/support-tickets/admin/notifications/read` | Admin Policy | General | Mark administrator ticket notifications as read (`?id=...&ticketId=...`). |

### 10. User Feedback (`/api/Feedback`)

Platform ratings and qualitative user feedback with admin review workflow.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `POST` | `/api/Feedback` | Bearer JWT | General | Submit user platform feedback & rating (`CreateFeedbackRequestDto`). |
| `GET` | `/api/Feedback/mine` | Bearer JWT | General | List feedback entries submitted by the authenticated user. |
| `GET` | `/api/Feedback` | Admin Policy | General | List all user feedback entries with optional status filter (`?status=...`). |
| `POST` | `/api/Feedback/{id}/reviewed` | Admin Policy | General | Mark a user feedback record as reviewed by an admin. |

### 11. Telegram Smart Support Bot (`/api/Telegram`)

Telegram Bot operational status and optional webhook ingress (long polling enabled by default on shared hosts).

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `GET` | `/api/Telegram/status` | Public | General | Inspect Telegram Bot configuration mode (long polling vs webhook) and health. |
| `POST` | `/api/Telegram/webhook` | Public (Secret) | General | Receive Telegram Bot API updates verified via `X-Telegram-Bot-Api-Secret-Token`. |

### 12. Admin Operations & Observability (`/api/Admin`)

Protected by `AppRoles.AdminPolicy`. Full platform governance for users, plans, credit costs, articles, AI usage, audit logs, and system errors.

| Method | Route | Auth | Rate Limit | Description |
|---|---|---|---|---|
| `GET` | `/api/Admin/overview` | Admin Policy | General | Executive platform KPI summary (users, problems, articles, AI events, tickets). |
| `GET` | `/api/Admin/users` | Admin Policy | General | Search & paginate users (`?search=&includeDeleted=false&page=1&pageSize=20`). |
| `GET` | `/api/Admin/users/{userId}` | Admin Policy | General | Retrieve full administrative profile for a specific user. |
| `POST` | `/api/Admin/users` | Admin Policy | General | Create a new user directly from the admin panel (`CreateAdminUserRequestDto`). |
| `PUT` | `/api/Admin/users/{userId}` | Admin Policy | General | Update user details from admin console (`UpdateAdminUserRequestDto`). |
| `POST` | `/api/Admin/users/{userId}/deactivate` | Admin Policy | General | Soft-delete / deactivate a user account. |
| `POST` | `/api/Admin/users/{userId}/restore` | Admin Policy | General | Restore a previously soft-deleted user account. |
| `POST` | `/api/Admin/users/{userId}/plan` | Admin Policy | General | Manually assign a subscription plan to a user (`AssignUserPlanRequestDto`). |
| `POST` | `/api/Admin/users/{userId}/admin-role` | Admin Policy | General | Grant or revoke Administrator role (`SetUserAdminRequestDto`). |
| `POST` | `/api/Admin/users/{userId}/unlimited-credits` | Admin Policy | General | Toggle unlimited credits override (`SetUserUnlimitedCreditsRequestDto`). |
| `GET` | `/api/Admin/plans` | Admin Policy | General | List all subscription plans including inactive/draft tiers. |
| `POST` | `/api/Admin/plans` | Admin Policy | General | Create a new subscription plan (`CreateAdminPlanRequestDto`). |
| `PUT` | `/api/Admin/plans/{planId}` | Admin Policy | General | Modify plan pricing, sale status, or monthly credit quota (`UpdateAdminPlanRequestDto`). |
| `GET` | `/api/Admin/credit-costs` | Admin Policy | General | List configurable credit costs per AI/platform action. |
| `PUT` | `/api/Admin/credit-costs` | Admin Policy | General | Update credit cost matrix across actions (`UpdateCreditCostsRequestDto`). |
| `GET` | `/api/Admin/articles` | Admin Policy | General | Filter & paginate Knowledge Articles (`search`, `isPublished`, `includeDeleted`). |
| `GET` | `/api/Admin/articles/{articleId}` | Admin Policy | General | Inspect full article content and metadata for editorial moderation. |
| `PUT` | `/api/Admin/articles/{articleId}` | Admin Policy | General | Edit article title, body, or tags (`UpdateAdminArticleRequestDto`). |
| `POST` | `/api/Admin/articles/{articleId}/publish` | Admin Policy | General | Publish an article to the public Knowledge Base. |
| `POST` | `/api/Admin/articles/{articleId}/unpublish` | Admin Policy | General | Unpublish an article from public search. |
| `DELETE` | `/api/Admin/articles/{articleId}` | Admin Policy | General | Soft-delete a Knowledge Article. |
| `POST` | `/api/Admin/articles/{articleId}/restore` | Admin Policy | General | Restore a soft-deleted Knowledge Article. |
| `GET` | `/api/Admin/ai-usage/capacity` | Admin Policy | General | Inspect live multi-provider AI capacity, cooldown states, and model health. |
| `GET` | `/api/Admin/ai-usage` | Admin Policy | General | Filter & paginate `AIUsageEvent` telemetry (`userId`, `status`, `fromUtc`, `toUtc`). |
| `GET` | `/api/Admin/ai-usage/export` | Admin Policy | General | Export filtered AI usage & latency logs as CSV. |
| `GET` | `/api/Admin/audit-logs` | Admin Policy | General | Filter & paginate security/admin audit trails (`userId`, `action`, date range). |
| `GET` | `/api/Admin/audit-logs/export` | Admin Policy | General | Export filtered audit logs as CSV. |
| `GET` | `/api/Admin/system-errors` | Admin Policy | General | Filter & paginate logged API exceptions (`pathContains`, `errorCode`, `minStatusCode`). |
| `GET` | `/api/Admin/system-errors/export` | Admin Policy | General | Export filtered system error logs as CSV. |

---

## 5. Realtime SignalR Hub (`/hubs/support-tickets`)

- **Authorization:** `[Authorize]` (pass JWT via `access_token` query string or `Authorization: Bearer` header).
- **Automatic Groups on Connect:** `user-{userId}` for every user; `admin-{userId}` for administrators.
- **Client-Invocable Hub Methods:**
  - `JoinTicket(int ticketId)` — Validates access, joins `ticket-{ticketId}` group, registers live presence.
  - `LeaveTicket(int ticketId)` — Leaves `ticket-{ticketId}` group and clears presence.
  - `SendMessage(int ticketId, string body, bool asAdmin = false)` — Persists and broadcasts message in real time.
- **Vercel HTTPS Note:** `src/Frontend/js/config.js` enables `DEVPILOT_SIGNALR_LONG_POLLING` automatically on HTTPS proxies where WebSockets are restricted.

---

## Project Team

- Mahmoud Ibrahem Ahmed Ibrahem
- Mahmoud Ahmed Mahmoud Abd Elsamad
- Fatma Hossam El sayed Mahmoud
- Amr Hany Ehab Mohamed
- Jana mohamed abdalaziz ghoname
