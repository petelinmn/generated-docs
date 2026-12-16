---
title: "05 · A typed event bus"
lang: en
track: typescript
kind: code-review
doc: task
slug: 05-event-bus
part: 2
tags: [code-review]
versions: "TypeScript 7.0, Node.js 24"
status: draft
updated: 2026-12-16
---


# 05 · A typed event bus 🟡

🌐 [Русский](05-event-bus.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

Application modules talk through a bus. Requirements:

- An event map sets the data type of every event; a mismatch is a compile error.
- `on` returns an unsubscribe function.
- A subscriber that unsubscribes during `emit` does not stop others from receiving **that** event.
- A failing subscriber does not cancel delivery to the others.

## Code

`event-bus.ts`:

```typescript
export type Events = {
  login: { userId: string }
  logout: undefined
}

type Handler = (data: any) => void

export class Bus {
  private handlers: Record<string, Handler[]> = {}

  on(event: keyof Events, handler: Handler): () => void {
    const list = (this.handlers[event] ??= [])
    list.push(handler)
    return () => {
      list.splice(list.indexOf(handler), 1)
    }
  }

  emit(event: keyof Events, data?: any): void {
    this.handlers[event]?.forEach((handler) => handler(data))
  }
}
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 2 blockers and 1 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Lines 6 and 19 · blocker · `any` cancels the event map**

`Events` is declared, but the data is never tied to it: you can emit a number to `login` and the subscriber crashes on `data.userId`. Make `on` and `emit` generic over `K extends keyof Events` with data of type `Events[K]`.

**PR comment:** "Blocker: the event types do nothing"

</details>

<details><summary>Problem 2</summary>

**Line 15 · blocker · a second unsubscribe removes another handler**

The second call gets `indexOf === -1`, and `splice(-1, 1)` removes the last subscriber. Use a `Set` with `delete`.

**PR comment:** "Blocker: a double unsubscribe drops someone else"

</details>

<details><summary>Problem 3</summary>

**Line 20 · important · dispatch over a live list without error isolation**

Unsubscribing during the walk shifts the elements and the next subscriber misses the event. An exception in one breaks the loop. Iterate over a copy and wrap each call in `try/catch`.

**PR comment:** "Copy the list and guard each call"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 12.** `??=` assigns only if the left side is `null` or `undefined` and returns the resulting value: a legitimate way to create the list on the first subscription.

</details>

<details><summary>Comments that do not count</summary>

Asynchronous subscribers: a rejected promise does not reach `try/catch`. If they are needed, inspect the return value.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/event-bus.ts](code/fixed/event-bus.ts), [code/tests/event-bus.test.ts](code/tests/event-bus.test.ts).

```bash
cd tracks/typescript/code-review/code
npx vitest run event-bus
```

</details>

<details><summary>Related materials</summary>

- [Generics](../modules/06-generics/overview.en.md)
- [Mapped and template literal types](../modules/11-mapped-and-template-literal-types/overview.en.md)

</details>

<details><summary>Sources</summary>

- [Generics: keyof constraints](https://www.typescriptlang.org/docs/handbook/2/generics.html#using-type-parameters-in-generic-constraints)
- [Mapped types](https://www.typescriptlang.org/docs/handbook/2/mapped-types.html)

</details>
