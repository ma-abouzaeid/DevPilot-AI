![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Use Case Diagram |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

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
