---
title: "Undo/redo: scale and edge cases"
lang: en
track: software-design
kind: recipe
doc: expert
slug: undo-redo
part: 2
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Undo/redo: scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [minimal solution](basics.en.md) and the [production-ready solution](advanced.en.md).

## Reference

### Choosing a storage strategy

| Strategy | What is stored | Memory | When |
|---|---|---|---|
| A command with an inverse operation | the action and rollback data | small | text editors, forms |
| A snapshot of the whole state | a copy of the state | large | small state, complex actions |
| A delta (a difference of states) | the difference from the previous one | small | large documents |
| Snapshots with key frames | rare full snapshots and commands between them | medium | long sessions |
| An event log | events as the source of truth | always grows | audit is required ([Event sourcing](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md)) |

### What a command must be able to do

| Operation | Why |
|---|---|
| `Do` | apply the change |
| `Undo` | return the exact previous state |
| `TryMerge` | merge with a neighboring homogeneous command |
| a name or description | show in the UI |
| a "can be rolled back" flag | exclude the irreversible |

## Internals

- **Two stacks implement a pointer in a linear history:** undo moves the pointer back, redo forward, a new action truncates the tail (verified: `redo possible: False`).
- **Merging changes an already executed command:** the first command absorbs the text of the next one and later `Undo` rolls everything back at once (verified: `undo steps: 1`).
- **The inverse of a delete takes its data in `Do`,** not when the command is created: at creation the text to be removed may still change.
- **A depth limit evicts the oldest commands** (verified: the depth stayed 3).

## Gotchas

### 1. A snapshot of a mutable object

```python
state = ["a"]
snapshots = [state]
state.append("b")
print(snapshots)
```

It prints `[['a', 'b']]`: the history holds the same reference, not a copy. A snapshot must be a copy or immutable.

### 2. Merging breaks the order of undo

If you merge "typing" with "deletion", undo rolls both back at once. Merge only homogeneous adjacent commands.

### 3. Capturing state too early

A command that remembered the text to delete in its constructor will be wrong if the document changed before `Do`. Capture in `Do`.

### 4. An irreversible action in the history

`Undo` of sending an email is impossible. Such actions either stay out of the history or get a compensating command ("send a correction").

### 5. One history for several documents

One stack for the whole application undoes actions in another document. The history is bound to a document.

## Trade-offs and alternatives

- **Commands against snapshots:** commands are more compact, snapshots are simpler and more reliable with complex side effects.
- **A linear history against a tree:** a tree also keeps the undone branches (as in editors with an "undo tree") but is more complex.
- **Local undo against collaboration:** in collaborative editing undo must affect only your own changes ([CRDTs and operational transformation](../../../system-design/overview.en.md)).
- **An event log against UI history:** a log is needed for audit, while undo history is often made separately.

## Interview questions

<details><summary>1. How do you implement undo/redo?</summary>

Commands with `Do` and `Undo` and two stacks (undo and redo) or a history of state snapshots.

→ [The minimal solution](basics.en.md)

</details>

<details><summary>2. Why does a new action clear the redo stack?</summary>

Redo belonged to the old branch of the future; applying it to a new state is wrong.

→ [The minimal solution](basics.en.md)

</details>

<details><summary>3. How do commands differ from snapshots?</summary>

Commands keep the action and rollback data (little memory, an inverse operation is needed); snapshots keep the whole state (simpler, more memory).

→ [Advanced level](advanced.en.md)

</details>

<details><summary>4. How do you merge typing into one undo step?</summary>

A command tries to absorb the next homogeneous adjacent one (`TryMerge`); the history creates no new step.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>5. Why is a macro command rolled back in reverse order?</summary>

Each step relies on the state after the previous ones; rollback goes from the last to the first.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>6. How do you limit the memory of the history?</summary>

A depth limit, deltas instead of snapshots, key frames.

→ [Expert level](expert.en.md)

</details>

<details><summary>7. Gotcha: what does the code with a list snapshot print?</summary>

`[['a', 'b']]`: the history holds the same reference; a copy or an immutable value is needed.

→ [Expert level](expert.en.md)

</details>

<details><summary>8. What about irreversible actions?</summary>

Keep them out of the history or add a compensating command.

→ [Expert level](expert.en.md)

</details>

<details><summary>9. Why does a delete command capture the text in `Do`?</summary>

To restore exactly what was removed at the moment of execution.

→ [Advanced level](advanced.en.md)

</details>

<details><summary>10. How does undo differ in collaboration?</summary>

Only your own changes must be undone without overwriting others'; a simple stack does not fit.

→ [Expert level](expert.en.md)

</details>

## Cheat sheet

| What | How |
|---|---|
| A command | `Do`, `Undo`, `TryMerge` |
| The history | two stacks, clearing redo, a limit |
| Snapshots | a cursor and copies of the state |
| Irreversible | not in the history |

## Related materials

- Before: [the minimal solution](basics.en.md), [production-ready](advanced.en.md)
- In system design: [Event sourcing and CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.en.md)

## Sources

- [Command (Refactoring.Guru)](https://refactoring.guru/design-patterns/command)
- [Memento (Refactoring.Guru)](https://refactoring.guru/design-patterns/memento)
- [Event Sourcing (Fowler)](https://martinfowler.com/eaaDev/EventSourcing.html)
