---
title: "Application security"
lang: en
track: application-security
kind: track
doc: overview
slug: application-security
tags: [security, application-security, owasp, threat-modeling]
versions: "OWASP Top 10:2025, ASVS 5.0, .NET 11, Python 3.14"
default_level: 4
status: draft
updated: 2026-12-30
---

# Application security

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Application security protects code and its data from a person who uses the program in a way it was not meant to be used. Most vulnerabilities appear at trust boundaries: a program accepts someone else's data and lets it become a command, markup, a file path or another user's identifier. The track goes from threat modelling to specific classes of vulnerabilities and to building defences into the development process.

**Prerequisites:** programming in any language; the examples are written in [C#](../csharp/overview.en.md) and [Python](../python/overview.en.md).

Unfamiliar terms are explained in the [glossary](glossary.en.md): on the site they are highlighted in the text, and a click opens a hint.

## Environment

| What | Tool |
|---|---|
| Example languages | C# (.NET 11), Python 3.14 |
| A single C# example | a file `app.cs` and `dotnet run app.cs` |
| Module code (levels 5–6) | `code/`: a .NET solution `Code.slnx` as in the C# track |
| Run all module tests | `dotnet test` in `code/` |

> Try attacks only on your own and training systems. Testing someone else's system without written permission is illegal.

## Roadmap

Modules are generated at detail level **4** by default (theory and self-check), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · Basics and threat modelling](modules/01-security-basics/overview.en.md) — assets and threats, trust boundaries, STRIDE, input validation, defence principles
- [02 · Injection](modules/02-injection/overview.en.md) — SQL, commands and arguments, code and templates, logs and CSV
- [03 · Cross-site scripting (XSS)](modules/03-xss/overview.en.md) — reflected, stored and DOM XSS, output encoding, sanitization, CSP, Trusted Types
- [04 · Cross-site requests](modules/04-cross-site-requests/overview.en.md) — same-origin policy, cookies, CSRF, CORS, clickjacking
- [05 · Access control](modules/05-access-control/overview.en.md) — IDOR, object and field permissions, mass assignment

### Part 2. Advanced topics

- [06 · SSRF](modules/06-ssrf/overview.en.md) — server requests to an attacker's address, DNS rebinding, cloud metadata
- [07 · Files and paths](modules/07-files-and-paths/overview.en.md) — path traversal, file upload, archives
- [08 · Deserialization and XML](modules/08-deserialization-and-xml/overview.en.md) — unsafe formats, XXE
- [09 · Secrets and configuration](modules/09-secrets-and-configuration/overview.en.md) — secret storage, headers, error messages
- [10 · Dependencies and supply chain](modules/10-supply-chain/overview.en.md) — CVE, lock files, SBOM, artifact signing

### Part 3. Expert topics

- [11 · API security](modules/11-api-security/overview.en.md) — OWASP API Security, limits, GraphQL and gRPC
- [12 · Business logic and races](modules/12-business-logic-and-races/overview.en.md) — abuse of features, idempotency, TOCTOU
- [13 · Logging and error handling](modules/13-logging-and-errors/overview.en.md) — audit, alerting, failing into a safe state
- [14 · Secure development](modules/14-secure-sdlc/overview.en.md) — SAST, DAST, fuzzing, review, ASVS

## Related tracks

- [Cryptography](../cryptography/overview.en.md) — encryption, TLS and password storage
- [SQL](../sql/overview.en.md) — queries, parameters and migrations
- [Architecture and system design](../system-design/overview.en.md) — [security architecture](../system-design/modules/15-security-architecture/overview.en.md)
- [JavaScript](../javascript/modules/20-security/overview.en.md), [Angular](../angular/modules/18-security/overview.en.md), [Blazor](../blazor/modules/18-security/overview.en.md) — protection on the UI side
- [LLM](../llm/modules/16-security/overview.en.md) — prompt injection and agents
- [MongoDB](../mongodb/overview.en.md)
- [gRPC and Protocol Buffers](../grpc-and-protobuf/overview.en.md)
- [Web platform](../web-platform/overview.en.md) — how a browser parses a page and runs scripts
- [06 · Authentication and permissions (Django)](../django/modules/06-auth-and-permissions/overview.en.md)

## Sources

- [OWASP Top 10:2025](https://top10.owasp.org/2025)
- [OWASP ASVS](https://asvs.owasp.org/)
- [OWASP Cheat Sheet Series: Threat Modeling](https://cheatsheetseries.owasp.org/cheatsheets/Threat_Modeling_Cheat_Sheet.html)
- [MITRE: CWE Top 25](https://cwe.mitre.org/top25/)
