---
title: "Integration tests: advanced theory"
lang: en
track: testing
kind: module
doc: advanced
slug: 06-integration-tests
part: 2
tags: [integration-testing, testcontainers, webapplicationfactory, test-database]
versions: "Python 3.15, pytest 9, FastAPI 0.168, testcontainers 4.15, PostgreSQL 17, xUnit v3, .NET 11"
status: draft
updated: 2026-12-16
---

# Integration tests: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A real PostgreSQL in a container

```python
import psycopg
import pytest
from testcontainers.community.postgres import PostgresContainer


@pytest.fixture(scope="module")
def dsn():
    with PostgresContainer("postgres:17-alpine", driver=None) as postgres:
        yield postgres.get_connection_url()


@pytest.fixture
def connection(dsn):
    with psycopg.connect(dsn) as connection:
        connection.execute("create temp table users (email text unique)")
        yield connection
        connection.rollback()  # nothing survives the test


def test_case_sensitive_unique(connection):
    connection.execute("insert into users values ('A@x.com'), ('a@x.com')")
    count = connection.execute("select count(*) from users").fetchone()[0]
    assert count == 2


def test_table_is_empty_again(connection):
    assert connection.execute("select count(*) from users").fetchone()[0] == 0
```

```text
..                                                                       [100%]
2 passed in 4.46s
```

The container starts once per module, isolation comes from rolling back the transaction. PostgreSQL treats `A@x.com` and `a@x.com` as different — other databases with a case-insensitive collation would call them duplicates.

## ASP.NET Core in memory

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.AspNetCore.TestHost@11.*-*
#:package xunit.v3@3.*
#:property OutputType=Exe
#:property PublishAot=false

using System.Net;
using Microsoft.AspNetCore.TestHost;
using Xunit;

public class ApiTests
{
    private static async Task<WebApplication> StartApp()
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer(); // in-memory server instead of Kestrel
        builder.Logging.ClearProviders();
        var app = builder.Build();
        app.MapGet("/users/{id:int}", (int id) => id == 1 ? Results.Ok(new { id }) : Results.NotFound());
        await app.StartAsync();
        return app;
    }

    [Theory]
    [InlineData(1, HttpStatusCode.OK)]
    [InlineData(2, HttpStatusCode.NotFound)]
    public async Task Get_user(int id, HttpStatusCode expected)
    {
        await using var app = await StartApp();
        var response = await app.GetTestClient().GetAsync($"/users/{id}", TestContext.Current.CancellationToken);
        Assert.Equal(expected, response.StatusCode);
    }
}
```

```text
xUnit.net v3 In-Process Runner v3.2.2+728c1dce01 (64-bit .NET 11.0.0)
  Discovering: api_tests
  Discovered:  api_tests
  Starting:    api_tests
  Finished:    api_tests (ID = 'd7484f97faf1ac33e1e9a3cccd66bd22aaf1abb400f0022478447b29a353a14c')
=== TEST EXECUTION SUMMARY ===
   api_tests  Total: 2, Errors: 0, Failed: 0, Skipped: 0, Not Run: 0, Time: 0,339s
```

In a project with a real application `WebApplicationFactory<Program>` from `Microsoft.AspNetCore.Mvc.Testing` is used, replacing dependencies in `WithWebHostBuilder` → `ConfigureTestServices`.

## Data isolation

| Way | Plus | Minus |
|---|---|---|
| transaction rollback | fast | unfit if the code commits itself |
| cleaning tables between tests | honest commits | slower; .NET has Respawn |
| a database or schema per test | parallelism | long setup |
| unique keys in data | simple | rubbish accumulates |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [FastAPI: Testing](https://fastapi.tiangolo.com/tutorial/testing/)
- [Testcontainers for Python](https://testcontainers-python.readthedocs.io/en/latest/)
- [ASP.NET Core: Integration tests](https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests)
- [EF Core: Choosing a testing strategy](https://learn.microsoft.com/en-us/ef/core/testing/choosing-a-testing-strategy)
