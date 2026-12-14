---
title: "Secrets and configuration: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Secrets and configuration: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** git, environment variables · **Time:** ~1.5 h

## Why it matters

A key written into code is visible to everyone who has the repository, the image or the build. Automated scanners find keys in public repositories very quickly.

## Where to get secrets

| Environment | Way |
|---|---|
| development | a `.env` file outside git; in .NET, `dotnet user-secrets` |
| CI | the build system's secrets |
| production | a secret store (Key Vault, Vault) or a managed identity |

User secrets live in the user profile (`%APPDATA%\Microsoft\UserSecrets\` on Windows) and are **not encrypted**: this is a way to keep a secret out of the repository, not to protect it.

## git remembers everything

A secret was added and removed by the next commit:

```bash
git log -p --all -S sk_live_ --format='%s'
```

```text
remove secret
-API_KEY=sk_live_demo123
add config
+API_KEY=sk_live_demo123
```

The file is gone, yet the value can be read from history. The order of actions: first revoke and replace the key, then clean the history.

## Debugging in production

```csharp
app.MapGet("/fail", string () => throw new InvalidOperationException("Password for db is s3cr3t"));
```

The app was started twice with different environment names:

```text
Development: 500, length>0=True, leaks=True
Production: 500, length>0=False, leaks=False
```

In `Development` the error page contains the exception message. Do not run production servers in that environment.

## Beginner mistakes

- ❌ A key in `appsettings.json` in the repository → ✅ the secret from the environment.
- ❌ Deleting the file and calling it done → ✅ replace the key.
- ❌ One key for all environments → ✅ different keys with minimal rights.

## Related materials

- [Configuration in Python](../../../python/recipes/config-management/overview.en.md)
- [DI, configuration and logging in C#](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [ASP.NET Core: Safe storage of app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-11.0)
- [OWASP: Secrets Management Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secrets_Management_Cheat_Sheet.html)
