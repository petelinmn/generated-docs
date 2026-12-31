---
title: "Integration testing"
lang: en
track: aspnet-core
kind: module
doc: overview
slug: 15-integration-testing
part: 2
levels: [1, 2, 3, 4]
tags: [aspnet-core, integration-testing, webapplicationfactory, xunit]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Integration testing

🌐 [Русский](overview.ru.md) · **English**

## In short

An integration test brings up the whole application in memory and talks to it with an ordinary `HttpClient`. This checks routes, binding, middleware, authorization and serialization together, without a network or a separate server.

## Key ideas

- `WebApplicationFactory<Program>` builds the real application with a test server.
- Dependencies are replaced in `ConfigureTestServices`.
- External systems are substituted or run in containers.
- Tests must not depend on each other.
- Unit tests are not replaced: they are faster and point to the error more precisely.

## Minimal example

```csharp
public class ApiTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_returns_ok() =>
        Assert.Equal(HttpStatusCode.OK, (await factory.CreateClient().GetAsync("/health")).StatusCode);
}
```

## When to use it and when not

- ✅ The main API scenarios, authorization, the error format.
- ❌ All branches of business logic over HTTP: it is slow, there are unit tests for that.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | WebApplicationFactory, first checks |
| [2. Advanced theory](advanced.en.md) | replacing services and authentication, isolation |
| [3. Expert theory](expert.en.md) | how the test server works, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn aspnet-core 15-integration-testing level 5` |
| 6. Tests | not created yet — `/learn aspnet-core 15-integration-testing level 6` |

## Related materials

- Prerequisites: [04 · Minimal APIs](../04-minimal-apis/overview.en.md), [integration testing in C#](../../../csharp/modules/17-testing-integration/overview.en.md)
- Next step: [16 · Kestrel and protocols](../16-kestrel-and-protocols/overview.en.md)
- [09 · Testing a service (Rust web)](../../../rust-web/modules/09-testing/overview.en.md)
