![DevPilot AI](../assets/brand/logo.svg)

| Meta | Value |
|---|---|
| **DEPI Track** | Full Stack .NET |
| **Document** | Source Code Standards |
| **Version** | 1.0 |
| **Date** | December 2026 |
| **Prepared by** | DevPilot AI Team |

---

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
