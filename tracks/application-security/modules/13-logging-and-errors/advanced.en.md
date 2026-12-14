---
title: "Logging and error handling: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 13-logging-and-errors
part: 3
tags: [security, application-security, logging, error-handling, audit]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Logging and error handling: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Alerts

A log nobody reads protects nothing. Rules notice spikes: many failed sign-ins, many `403` and `404` from one user, new administrators.

```python
from collections import deque

class Alerts:
    def __init__(self, limit, window):
        self.limit, self.window, self.events = limit, window, {}

    def failed(self, key, now):
        q = self.events.setdefault(key, deque())
        q.append(now)
        while q[0] <= now - self.window:
            q.popleft()
        return len(q) >= self.limit

a = Alerts(limit=3, window=60)
print([a.failed("eve", t) for t in (0, 10, 20, 100)])
```

```text
[False, False, True, False]
```

## Error responses

```csharp
builder.Services.AddProblemDetails();
app.UseExceptionHandler();
app.MapGet("/fail", string () => throw new InvalidOperationException("Password for db is s3cr3t"));
```

In production the client gets `500` with an `application/problem+json` body of these fields:

```text
type, title, status, traceId
Internal Server Error
```

The exception message is not there, and `traceId` lets you find the details in the log.

## Failing safe

- An error or timeout in a permission check means refusal.
- A transaction is rolled back whole, not in part.
- An unknown enumeration value is rejected.
- Resources are released: otherwise errors turn into denial of service.

## Best practices

- Central collection: an attacker will wipe a local file.
- Restricted read access to logs and a defined retention period.
- Synchronized time on all machines.
- Check that alerts actually arrive.

## Common mistakes

- ❌ Logging the whole request body → ✅ chosen fields.
- ❌ Hundreds of false alerts → ✅ tune thresholds, or they will be switched off.
- ❌ Catching everything and carrying on → ✅ carry on only with what you understand.

## Related materials

- [Observability in C#](../../../csharp/modules/22-observability/overview.en.md)

## Sources

- [ASP.NET Core: Handle errors](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling)
- [OWASP Top 10:2025, A10](https://top10.owasp.org/2025/A10_2025-Mishandling_of_Exceptional_Conditions)
- [OWASP: Error Handling Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Error_Handling_Cheat_Sheet.html)
