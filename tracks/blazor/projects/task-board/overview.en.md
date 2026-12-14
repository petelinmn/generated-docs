---
title: "Project: a task board"
lang: en
track: blazor
kind: project
doc: overview
slug: task-board
part: 3
tags: [blazor, forms, render-modes, authorization, bunit]
status: draft
updated: 2026-12-14
---

# Project: a task board

🌐 [Русский](overview.ru.md) · **English**

> An application with the columns "To do", "In progress" and "Done" where users keep their tasks. It practises forms, data access, authorization, the choice of a render mode and component tests.

**Uses modules:** [07 · Forms and validation](../../modules/07-forms-and-validation/overview.en.md), [08 · Render modes](../../modules/08-render-modes/overview.en.md), [10 · Data and HTTP](../../modules/10-data-and-http/overview.en.md), [12 · Authentication](../../modules/12-authentication/overview.en.md), [14 · Testing with bUnit](../../modules/14-testing-bunit/overview.en.md)  
**Time:** ~10–14 h

## Requirements

### Mandatory

- Registration, sign-in and sign-out; other people's tasks are neither visible nor changeable — checked on the server, not only in the markup.
- A task: a title (required, up to 100 characters), a description, a column, a due date.
- Creating, editing, deleting with confirmation, moving between columns with buttons.
- The data survives a restart: Entity Framework Core and SQLite, `IDbContextFactory`, migrations.
- Two render modes: the board is Interactive Server, the "About" and account pages are static server-side rendering (static SSR).
- An administrator sees the list of users and the number of their tasks.
- Tests: bUnit for the task card and form, service tests for access to someone else's task.

### Extra

- Changes are visible in all open tabs of the same user.
- Dragging cards with the mouse.
- Search and a due date filter kept in the page address.
- Concurrent editing: a conflict message instead of a silent overwrite.
- A container build checked behind a reverse proxy.

## Architecture

```mermaid
flowchart LR
    B["Browser"] -- "static SSR" --> A["Account and About pages"]
    B <-- "circuit" --> D["Board (Interactive Server)"]
    D --> S["TaskService: checks the owner"]
    S --> DB[("SQLite")]
    A --> I["ASP.NET Core Identity"]
    I --> DB
```

## Stages

1. The model, a migration and the task service with an owner check; service tests.
2. The board: columns, cards (`@key`), moving.
3. The create and edit form with validation.
4. Identity: registration, sign-in, page protection, the administrator role.
5. Component tests, error handling, empty and loading states.
6. Extra requirements of your choice.

## Definition of done

- The tests pass with a single `dotnet test` command.
- A README with run instructions; passwords and keys come only from configuration or environment variables.
- A user cannot read or change someone else's task by knowing its identifier.
- The data is in place after a page refresh and a server restart.

## Hints

<details><summary>Stuck on stage 1</summary>

Pass the owner identifier into every service method and include it in the query condition: `Where(t => t.Id == id && t.OwnerId == userId)`. Create the context from the factory for each operation.

</details>

<details><summary>Stuck on stage 4</summary>

Start with the [recipe for sign-in with ASP.NET Core Identity](../../recipes/identity-auth/basics.en.md): the account pages stay static.

</details>

<details><summary>Stuck on updating tabs</summary>

See the [real-time dashboard recipe](../../recipes/realtime-dashboard/basics.en.md): a singleton notifier, `InvokeAsync` and unsubscribing in `Dispose`.

</details>

## Solution

Your code goes to [src/](src/).

## Related materials

- [Blazor roadmap](../../overview.en.md)
- [20 · Architecture](../../modules/20-architecture/overview.en.md)
