---
title: "Project: task board"
lang: en
track: react
kind: project
doc: overview
slug: task-board
part: 2
tags: [task-board,state-management,routing,forms,testing]
versions: "React 19.3"
status: verified
updated: 2026-11-30
---

# Project: task board

🌐 [Русский](overview.ru.md) · **English**

> A task board with columns, forms, routes and tests. You implement the same state logic two ways and compare.

**Uses modules:** [05 · Forms](../../modules/05-forms/overview.en.md), [08 · Context and reducers](../../modules/08-context-and-reducers/overview.en.md), [10 · Testing](../../modules/10-testing/overview.en.md), [Redux Toolkit](../../libraries/redux/overview.en.md), [MobX](../../libraries/mobx/overview.en.md), [React Router](../../libraries/react-router/overview.en.md)
**Time:** ~15 h

## Requirements

### Mandatory

- "To do", "in progress", "done" columns; create, edit, move, delete tasks.
- A form with validation and accessible error messages.
- A task route `/tasks/:id`, a filter in the URL.
- Loading and saving through a fake API with delay and failures; loading, empty and error states.
- State with Redux Toolkit.
- Behaviour tests with Testing Library.

### Extra

- A second state implementation with MobX behind the same component interface.
- An optimistic move with rollback.
- Persistence in `localStorage` with a format version.

## Architecture

```mermaid
flowchart LR
  UI["components"] --> S["store (Redux or MobX)"]
  S --> API["fake API"]
  R["router"] --> UI
```

## Stages

1. Markup and local state.
2. A reducer and a Redux store.
3. Routes and a filter in the URL.
4. The fake API, errors, retry.
5. Tests.
6. The MobX version and a comparison.

## Definition of done

- `npm test` and `npx tsc --noEmit` pass.
- The board works from the keyboard.
- A README with run instructions and conclusions about the two approaches.

## Hints

<details><summary>Stuck on stage 2</summary>

Normalize tasks with `createEntityAdapter`; the column is a field of the task.

</details>

<details><summary>Stuck on stage 4</summary>

Put the API behind an interface so tests can replace it.

</details>

<details><summary>Stuck on stage 6</summary>

Give components props and callbacks; let store adapters know the library, not the components.

</details>

## Solution

Your code goes to [src/](src/).
