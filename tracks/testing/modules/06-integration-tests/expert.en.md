---
title: "Integration tests: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
versions: "Python 3.15, pytest 9, FastAPI 0.168, testcontainers 4.15, PostgreSQL 17, xUnit v3, .NET 11"
status: draft
updated: 2026-12-16
---

# Integration tests: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## How a test client works

FastAPI's `TestClient` calls the ASGI application directly, `TestServer` passes a request into the ASP.NET Core pipeline without sockets. So TLS, proxies, server limits and the real network are not checked.

## Why not substitute another DBMS

The EF Core in-memory provider is not a relational database: there are no constraints or transactions, and Microsoft advises against using it for tests. SQLite is closer, but dialect, types, locking and collation differ. The most reliable is the same DBMS of the same version as in production.

## Testcontainers

The library starts a container through the Docker API, waits for readiness, gives an address with a random port and removes the container. A separate helper container (Ryuk) cleans up if the test process is killed.

## Reference

| Task | Python | .NET |
|---|---|---|
| API in process | `TestClient`, `httpx.ASGITransport` | `TestServer`, `WebApplicationFactory` |
| replacing a dependency | `app.dependency_overrides` | `ConfigureTestServices` |
| containers | `testcontainers` | `Testcontainers` |
| external HTTP | `respx`, `responses` | WireMock.Net |
| database cleanup | rollback, `truncate` | Respawn |
| a shared container | `session` fixture | `IClassFixture` / assembly fixture |

## Gotchas

### Gotcha 1. Waiting for readiness

The port opens before the database accepts queries. Use Testcontainers wait strategies, not `sleep`.

### Gotcha 2. A shared developer database

Tests depend on other people data and spoil it. Only a throwaway environment.

### Gotcha 3. Rollback hides commit errors

Deferred constraints and triggers on commit are not checked if the test ends with a rollback.

## Code review checklist

- [ ] The same DBMS and version as in production
- [ ] Every test creates its own data
- [ ] No fixed ports and `sleep`
- [ ] Containers are reused at suite level
- [ ] Status codes and bodies are checked
- [ ] External services are replaced at the boundary

## Interview questions

**1. How does an integration test differ from a unit test?**

<details><summary>Answer</summary>

Real external components or the framework pipeline take part.

</details>

**2. What is `WebApplicationFactory`?**

<details><summary>Answer</summary>

A factory that runs the application in memory for tests.

</details>

**3. Why Testcontainers?**

<details><summary>Answer</summary>

Real dependencies in throwaway containers.

</details>

**4. Why not the EF in-memory provider?**

<details><summary>Answer</summary>

It does not behave like a relational database.

</details>

**5. Trick: does `TestServer` check Kestrel settings?**

<details><summary>Answer</summary>

No, Kestrel does not take part.

</details>

**6. How to isolate tests with a database?**

<details><summary>Answer</summary>

Rollback, cleanup, a separate schema.

</details>

**7. How to replace a payment service?**

<details><summary>Answer</summary>

By a replacement in DI or an HTTP stub.

</details>

**8. Where to run them?**

<details><summary>Answer</summary>

Locally and in CI with Docker.

</details>

**9. How to speed them up?**

<details><summary>Answer</summary>

One container per suite, parallel schemas.

</details>

**10. What do these tests not cover?**

<details><summary>Answer</summary>

Network, TLS, environment settings: that is E2E and post-deployment checks.

</details>

## Cheat sheet

```text
in process: TestClient / WebApplicationFactory
real database: Testcontainers, same engine and version
isolation: rollback | truncate | schema per test
never: shared dev database, sleep instead of readiness
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [FastAPI: Testing](https://fastapi.tiangolo.com/tutorial/testing/)
- [Testcontainers for Python](https://testcontainers-python.readthedocs.io/en/latest/)
- [ASP.NET Core: Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [EF Core: Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
