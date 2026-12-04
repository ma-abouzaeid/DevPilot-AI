![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Version Control & CI/CD |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | [Member Name] |

---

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
- Documentation updates under `Documentation/DEPI/`  

## CI/CD

- Primary deploy path: publish from VS / configured MonsterASP pipeline  
- Automated cloud CI may be extended; local `dotnet build` + manual smoke tests required before demo  
