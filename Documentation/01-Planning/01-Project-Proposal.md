# Project Proposal — DevPilot AI

![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Project Proposal |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | [Member Name] |

---

## 1. Overview

**DevPilot AI** is an AI-powered web platform that helps software developers **debug real problems with understanding**, not copy-paste answers. Developers submit code, errors, and context; the system explains root cause, walks through a fix, captures feedback, and turns solved work into reusable knowledge, challenges, and GitHub-assisted practice.

## 2. Problem

Developers habitually paste errors into generic AI chats. They often:

- Get a fix without learning *why* it works
- Repeat the same investigation for similar bugs
- Fail to share durable knowledge with teammates
- Waste tokens on identical prompts

## 3. Solution

DevPilot AI provides a closed learning loop:

```mermaid
flowchart LR
  A[Submit problem] --> B[Similarity + AI debug]
  B --> C[Explain + steps + code]
  C --> D{Solved?}
  D -->|No| B
  D -->|Yes| E[Knowledge article]
  E --> F[Challenge + GitHub practice]
```

## 4. Objectives

1. Faster, explainable debugging for developers  
2. Reuse of prior solutions (similarity + knowledge base)  
3. Multi-provider AI gateway with failover on free tiers  
4. Practice via challenges with AI evaluation  
5. Support (web tickets + Telegram) and admin observability  

## 5. Scope

### In scope
- Auth (register, verify email OTP, JWT refresh)
- AI debugging loop + feedback
- Knowledge articles, likes/saves/comments
- Challenges + leaderboard
- GitHub connect / review flows
- Plans & credits usage
- Admin dashboard (users, plans, AI usage, tickets, payments, feedback)
- Telegram bot (help, tickets, payment proof)

### Out of scope (current release)
- Native mobile apps
- Full multi-tenant enterprise SSO
- Guaranteed paid LLM SLA (free-provider capacity varies)

## 6. Target users

| Persona | Need |
|---|---|
| Software developer | Debug, learn, practice |
| Platform admin | Operate users, AI, support, billing signals |

## 7. Success definition

- Working deployed web app + API  
- Core debug → article → challenge path functional  
- Documentation pack complete for DEPI submission  
- Measurable KPIs (see KPIs document)  

## 8. Team (placeholders)

| Role | Name |
|---|---|
| Project Manager | [Member Name] |
| Backend / API Lead | [Member Name] |
| Frontend Lead | [Member Name] |
| AI Integration | [Member Name] |
| QA / Docs | [Member Name] |
