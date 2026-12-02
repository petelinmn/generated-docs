---
title: "Undo/redo with Command and Memento"
lang: en
track: software-design
kind: recipe
doc: overview
slug: undo-redo
part: 2
levels: [1, 2, 3, 4]
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Undo/redo with Command and Memento

🌐 [Русский](overview.ru.md) · **English**

> A recipe: an editor's action history with undo and redo — through commands with an inverse operation or through state snapshots.

## In short

Undo and redo are needed by any editor. There are two approaches. **Commands** ([Command](../../modules/05-behavioral-patterns-1/overview.en.md)): every action is an object with `Do` and `Undo`; the history holds small objects, but an inverse operation must be written for each action. **Snapshots** ([Memento](../../modules/06-behavioral-patterns-2/overview.en.md)): the history keeps copies of the state; no inverse operations are needed, but the state is copied whole. Two stacks (undo and redo), clearing the redo stack on a new action, a depth limit and merging small actions turn a sketch into a working solution.

## Key ideas

- **A command knows its inverse operation** and stores everything needed for rollback (the removed text, the previous value).
- **Two stacks:** undo moves a command to the redo stack and back.
- **A new action clears the redo stack:** the branch of the future is no longer valid.
- **Merging:** typing "a", "b", "c" is undone in one step.
- **A depth limit bounds memory.**
- **A macro command** rolls steps back in reverse order.
- **Snapshots are simpler, commands are more compact:** the choice depends on the size of the state.

## Minimal example

```python
class Document:
    def __init__(self): self.text = ""

class Append:
    def __init__(self, doc, text): self.doc, self.text = doc, text
    def do(self): self.doc.text += self.text
    def undo(self): self.doc.text = self.doc.text[: -len(self.text)]    # exact inverse of do

class History:
    def __init__(self): self._undo, self._redo = [], []

    def execute(self, cmd):
        cmd.do()
        self._undo.append(cmd)
        self._redo.clear()                                             # a new action invalidates the redo branch

    def undo(self):
        if not self._undo: return False
        cmd = self._undo.pop(); cmd.undo(); self._redo.append(cmd)
        return True

    def redo(self):
        if not self._redo: return False
        cmd = self._redo.pop(); cmd.do(); self._undo.append(cmd)
        return True

doc, history = Document(), History()
history.execute(Append(doc, "Hello"))
history.execute(Append(doc, ", world"))
print(f"typed:  '{doc.text}'")
history.undo()
print(f"undo:   '{doc.text}'")
history.redo()
print(f"redo:   '{doc.text}'")
history.undo()
history.execute(Append(doc, "!"))
print(f"branch: '{doc.text}', redo possible: {history.redo()}")
```

```text
typed:  'Hello, world'
undo:   'Hello'
redo:   'Hello, world'
branch: 'Hello!', redo possible: False
```

All examples were run on C# (.NET 11) and Python 3.15. Details are in the [minimal solution](basics.en.md).

## When to use and when not

| Situation | What to take |
|---|---|
| Editors, forms, graphic tools | a command history |
| Small state, complex actions | snapshots |
| Large state and many small edits | commands (deltas) |
| Actions with an external effect (an email, a payment) | cannot be rolled back: a compensating operation, not undo |
| A one-off operation without undo | not needed |

- ❌ Do not keep actions that cannot be rolled back in the history: an email cannot be taken back.
- ❌ Do not copy a large document whole on every keystroke.

## Material levels

| Level | What is inside |
|---|---|
| [1. The minimal solution](basics.en.md) | a command, two stacks, clearing redo |
| [2. Production-ready](advanced.en.md) | merging, a depth limit, macro commands, snapshots |
| [3. Scale and edge cases](expert.en.md) | deltas and memory, gotchas, alternatives, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn software-design undo-redo level 5` |
| 6. Tests | not created yet — `/learn software-design undo-redo level 6` |

## Related materials

- Patterns: [05 · Command](../../modules/05-behavioral-patterns-1/overview.en.md), [06 · Memento](../../modules/06-behavioral-patterns-2/overview.en.md)
- Other recipes: [Validation pipeline](../validation-pipeline/overview.en.md)
- In C#: [Delegates, events, lambdas](../../../csharp/modules/09-delegates-events-lambdas/overview.en.md)
