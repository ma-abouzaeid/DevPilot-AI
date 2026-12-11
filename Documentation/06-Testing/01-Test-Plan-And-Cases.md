![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Test Plan & Cases |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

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
