# SafeVault Capstone Project

Peer-graded Assignment: Capstone Project Overview and Requirements

Repository: [https://github.com/islamashraful07/Peer-graded-Assignment-Capstone-Project-Overview-and-Requirements](https://github.com/islamashraful07/Peer-graded-Assignment-Capstone-Project-Overview-and-Requirements)

## Overview

SafeVault is an ASP.NET Core 8 MVC password vault application demonstrating secure coding practices from prior course activities:

- Input validation and SQL injection prevention
- Authentication and authorization with role-based access control (RBAC)
- Debugging and remediation of SQL injection and XSS vulnerabilities
- Automated security tests

## Tech Stack

- .NET 8 / ASP.NET Core MVC
- ASP.NET Core Identity (authentication + roles)
- Entity Framework Core + SQLite (parameterized queries)
- xUnit + `WebApplicationFactory` integration tests

## Getting Started

```bash
dotnet restore
dotnet build
dotnet run --project SafeVault
```

Open `http://localhost:5xxx` (see console output for the port).

### Demo Accounts

| Username   | Password   | Role  |
|-----------|------------|-------|
| admin     | Admin@123  | Admin |
| demo_user | User@123   | User  |

## Run Security Tests

```bash
dotnet test
```

## Security Features Implemented

### 1. Input Validation & SQL Injection Prevention

- Server-side validation via data annotations and `InputValidationService`
- Username restricted to `[a-zA-Z0-9_]{3,32}`
- Password complexity enforced at registration
- EF Core LINQ queries (parameterized SQL) in `VaultService` instead of string-concatenated SQL

See `SafeVault/Security/LegacyVulnerablePatterns.cs` for before/after examples.

### 2. Authentication & RBAC

- ASP.NET Core Identity with cookie authentication
- Roles: **Admin** and **User**
- `[Authorize]` protects vault routes
- `[Authorize(Roles = "Admin")]` protects the admin panel
- Account lockout after failed login attempts

### 3. XSS Mitigation

- Vault notes sanitized on write via `HtmlSanitizerService`
- Razor views HTML-encode output by default (`@entry.Notes`)
- Anti-forgery tokens on all state-changing forms

## Vulnerability Summary (Debugging & Fixes)

| Vulnerability | Risk | Fix Applied | Copilot Assistance |
|---------------|------|-------------|-------------------|
| **SQL Injection** | Attacker could bypass login or extract data using crafted input in search/login queries built with string concatenation | Replaced dynamic SQL with EF Core parameterized LINQ queries in `VaultService`; added strict username validation | Copilot suggested parameterized query patterns and helped refactor unsafe query examples into secure EF Core methods |
| **Cross-Site Scripting (XSS)** | Malicious script in vault notes could execute in another user's browser | Added `HtmlSanitizerService` to strip script tags and HTML-encode notes before storage; confirmed Razor auto-encoding on display | Copilot generated sanitizer logic and reminded to avoid `@Html.Raw()` for user content |
| **Broken Access Control** | Standard users could access admin-only vault audit pages | Added RBAC with Identity roles and `[Authorize(Roles = "Admin")]` on `AdminController` | Copilot proposed role-based authorization attributes and seed data for Admin/User roles |
| **Weak Input Validation** | Unexpected input could reach the database layer | Added view model validation + `InputValidationService` whitelist checks | Copilot helped draft regex validation rules and unit tests for invalid payloads |
| **Missing Auth on Vault Routes** | Unauthenticated users could access sensitive endpoints | Applied `[Authorize]` and configured secure cookie options (`HttpOnly`) | Copilot scaffolded Identity setup and login/register flows |

## Microsoft Copilot Usage & Issues

This project was developed with **Microsoft Copilot** (GitHub Copilot in Visual Studio / VS Code) as required by the capstone assignment. Copilot accelerated secure coding, but its suggestions still required careful review.

### How Copilot Helped

- **Input validation & SQL injection prevention:** Copilot generated starter code for `InputValidationService`, regex rules, and EF Core LINQ queries to replace unsafe string-concatenated SQL patterns.
- **Authentication & RBAC:** Copilot scaffolded ASP.NET Core Identity setup, login/register actions, role seeding in `DbInitializer`, and `[Authorize(Roles = "Admin")]` on admin routes.
- **XSS remediation:** Copilot proposed `HtmlSanitizerService` logic and reminded not to use `@Html.Raw()` for user-supplied notes.
- **Security testing:** Copilot helped draft xUnit tests for SQL injection payloads, XSS sanitization, and RBAC authorization checks.
- **Debugging:** When vulnerabilities were traced, Copilot helped compare insecure vs. secure patterns documented in `SafeVault/Security/LegacyVulnerablePatterns.cs`.

### Microsoft Copilot Issues Encountered

| Issue | What Happened | How It Was Resolved |
|-------|---------------|---------------------|
| **Insecure code suggestions** | Copilot sometimes proposed string-interpolated SQL or missing `[Authorize]` attributes | Manually rejected unsafe snippets; enforced parameterized EF Core queries and RBAC |
| **Wrong NuGet package versions** | Copilot suggested latest EF Core packages incompatible with .NET 8 | Pinned packages to `8.0.11` matching the project target framework |
| **Over-engineered solutions** | Copilot occasionally added unnecessary abstractions or duplicate validation layers | Kept only the services and validators needed for the assignment scope |
| **False sense of security** | Generated code looked correct but omitted edge cases (e.g., account lockout, anti-forgery tokens) | Added lockout policy, `[ValidateAntiForgeryToken]`, and manual security test coverage |
| **IDE / namespace confusion** | Copilot refactors caused redundant `using` directives and type aliases that triggered IDE errors | Centralized imports in `GlobalUsings.cs` and normalized the `SafeVault` folder casing |
| **Incomplete test setup** | Initial Copilot-generated integration tests failed due to duplicate Identity seeding in test host | Fixed `WebApplicationFactory` with isolated in-memory DB and a dedicated `Testing` environment |

**Important:** Copilot is a coding assistant, not a security auditor. All suggestions were reviewed, tested with `dotnet test`, and corrected before submission.

## Project Structure

```
SafeVault/
  Controllers/     Account, Vault, Admin
  Data/            AppDbContext, DbInitializer
  Models/          AppUser, VaultEntry, ViewModels
  Security/        Legacy vulnerable pattern documentation
  Services/        Validation, sanitization, vault data access
SafeVault.Tests/   Security unit and integration tests
```

## Assignment Checklist

- [x] GitHub repository created
- [x] Secure input validation and SQL injection prevention (Copilot-assisted)
- [x] Authentication and authorization with RBAC (Copilot-assisted)
- [x] SQL injection and XSS vulnerabilities debugged and resolved
- [x] Security tests generated and executed (`dotnet test`)
- [x] Summary of vulnerabilities, fixes, and Copilot assistance (see **Microsoft Copilot Usage & Issues** above)

## Author

Ashraful Islam — Secure Coding Capstone Submission
