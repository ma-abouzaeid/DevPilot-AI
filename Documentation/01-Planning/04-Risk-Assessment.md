![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Risk Assessment & Mitigation |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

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
