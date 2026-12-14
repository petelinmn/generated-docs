---
title: "Secrets and configuration: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 09-secrets-and-configuration
part: 2
tags: [security, application-security, secrets, security-headers, misconfiguration]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Secrets and configuration: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The life cycle of a secret

Issue, storage, rotation, revocation. For each key you need to know its owner, rights and how to replace it. Rotation without downtime rests on two valid values: add the new one, switch the clients, remove the old one.

## No secret at all

Managed identities in the cloud and OIDC federation in CI give the app a short-lived token based on where it runs. There is nothing to store or rotate.

## Diagnostics give secrets away

```csharp
var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Db:Password"] = "s3cr3t", ["Db:Host"] = "db" })
    .Build();
Console.WriteLine(config.GetDebugView());
```

```text
Db:
  Host=db (MemoryConfigurationProvider)
  Password=s3cr3t (MemoryConfigurationProvider)
```

Writing such output to a log or a diagnostics page reveals everything. The same goes for memory dumps, `env` output in CI and error reports.

## Security headers

```csharp
app.Use(async (context, next) =>
{
    var h = context.Response.Headers;
    h.XContentTypeOptions = "nosniff";
    h.ContentSecurityPolicy = "frame-ancestors 'none'";
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";
    await next();
});
```

The app's response:

```text
Server: Kestrel
X-Content-Type-Options: nosniff
Content-Security-Policy: frame-ancestors 'none'
Referrer-Policy: strict-origin-when-cross-origin
```

The `Server` header reveals the server software; in Kestrel `AddServerHeader = false` removes it. For HTTPS add HSTS (`UseHsts`).

## Hardening configuration

- Turn off unused services, ports and default accounts.
- Close service endpoints (Swagger, detailed health, metrics) to outsiders.
- Keep configuration as code and check it in CI.
- Environments differ only in values.

## Best practices

- A secret scanner before commit and in CI.
- Secrets are read at start-up and never printed; logs show a mask.
- Check required settings at start-up and fail with a clear error that omits the values.

## Common mistakes

- ❌ A secret in a command-line argument: visible in the process list.
- ❌ A secret in `ARG` or `ENV` of an image: stays in layers and metadata.
- ❌ A secret in frontend code: everything the browser received is open.

## Related materials

- [Build secrets in Docker](../../../docker/modules/07-multi-stage-and-buildkit/overview.en.md)
- [Secrets and environments in GitHub Actions](../../../cicd/modules/06-secrets-and-environments/overview.en.md)

## Sources

- [OWASP: HTTP Headers Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/HTTP_Headers_Cheat_Sheet.html)
- [ASP.NET Core: Enforce HTTPS and HSTS](https://learn.microsoft.com/en-us/aspnet/core/security/enforcing-ssl)
- [OWASP Top 10:2025, A02](https://top10.owasp.org/2025/A02_2025-Security_Misconfiguration)
