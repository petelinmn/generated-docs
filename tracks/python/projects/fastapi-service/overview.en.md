---
title: "Project: a REST service on FastAPI"
lang: en
track: python
kind: project
doc: overview
slug: fastapi-service
part: 2
tags: [fastapi, sqlalchemy, rest-api, testing, docker]
status: draft
updated: 2026-12-04
---

# Project: a REST service on FastAPI

🌐 [Русский](overview.ru.md) · **English**

> We build a "todo" service with a REST API: Pydantic models, a database through SQLAlchemy, authentication, tests and a container. It reinforces the web, databases, type hints and testing.

**Uses modules:** [09 · Type hints](../../modules/09-type-hints/overview.en.md), [12 · Testing with pytest](../../modules/12-testing-pytest/overview.en.md), [19 · Web with FastAPI](../../modules/19-web-fastapi/overview.en.md), [20 · Databases](../../modules/20-databases/overview.en.md)  
**Helpful materials:** [Pydantic](../../libraries/pydantic/overview.en.md), [structlog](../../libraries/structlog/overview.en.md), [Recipe: authentication in FastAPI](../../recipes/fastapi-auth/overview.en.md), [Recipe: configuration management](../../recipes/config-management/overview.en.md), [Recipe: logging setup](../../recipes/logging-setup/overview.en.md)  
**Time:** ~8–10 h

## Requirements

### Mandatory

- The resource `todos`: `POST /todos`, `GET /todos` (pagination and a `done` filter), `GET /todos/{id}`, `PATCH /todos/{id}`, `DELETE /todos/{id}`.
- Request and response models on Pydantic with validation (title length, allowed fields).
- Storage in a database through SQLAlchemy (SQLite for development), Alembic migrations.
- Login `POST /token` and endpoint protection with JWT; a user sees only their own todos.
- `pytest` tests on `TestClient` with a separate database per test; settings from the environment.

### Extra

- A background task: a reminder about overdue todos.
- Structured logs with a request identifier.
- A Dockerfile and `compose.yaml` with PostgreSQL.
- A `/health` endpoint for readiness checks.

## Architecture

```mermaid
flowchart LR
    C[Client] --> A[FastAPI app]
    A --> D[Dependencies: current user, DB session]
    D --> R[Repositories]
    R --> DB[(SQLAlchemy: SQLite / PostgreSQL)]
    S[Settings] --> A
```

The DB session and the current user are FastAPI dependencies; tests replace them (`dependency_overrides`).

## Stages

1. The application skeleton, settings and `/health`.
2. Pydantic models and SQLAlchemy ORM models.
3. CRUD for todos; pagination and a filter.
4. Alembic migrations.
5. Registration, login and JWT; data isolation per user.
6. Tests: a database per test, `TestClient`, checks of 401/403/404/422.
7. Extra: logs, a background task.
8. A Dockerfile, `compose.yaml`, a README.

## Definition of done

- `uv run pytest` passes on an empty database; tests are independent.
- The OpenAPI schema (`/docs`) describes all endpoints and errors.
- One user cannot read or change another's todos.
- Secrets and keys come only from the environment; `.env` is in `.gitignore`.

## Hints

<details><summary>Stuck on stage 6</summary>

For each test — its own in-memory SQLite database and replacing the session dependency through `app.dependency_overrides` ([20 · Databases](../../modules/20-databases/overview.en.md)). Create the tokens for tests with the same function as the service ([authentication](../../recipes/fastapi-auth/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
