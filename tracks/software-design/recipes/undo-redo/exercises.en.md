---
title: "Exercises: undo/redo"
lang: en
track: software-design
kind: recipe
doc: exercises
slug: undo-redo
part: 2
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Exercises: undo/redo

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself in C# or Python; hints and solutions are under spoilers. Rely on the [minimal solution](basics.en.md).

## 1. 🟢 A value replacement command

**Task:** implement a command `SetValue(target, new)` where `target` is a dictionary with the key `"v"`. `Undo` returns the previous value.

**Expected result:** after `do` the value is 5, after `undo` it is the original 1.

<details><summary>Hint</summary>

Remember the previous value in `do`.

</details>

<details><summary>Solution</summary>

```python
class SetValue:
    def __init__(self, target, new): self.target, self.new, self.old = target, new, None
    def do(self): self.old = self.target["v"]; self.target["v"] = self.new
    def undo(self): self.target["v"] = self.old

d = {"v": 1}
c = SetValue(d, 5)
c.do(); print(d["v"])     # 5
c.undo(); print(d["v"])   # 1
```

</details>

## 2. 🟡 Limit the history

**Task:** write a history with a limit of 2. After three commands the last two must remain.

**Expected result:** depth 2, only the last two commands can be rolled back.

<details><summary>Hint</summary>

After adding, remove the oldest if there are more commands than the limit.

</details>

<details><summary>Solution</summary>

```python
class History:
    def __init__(self, limit): self.limit, self.undo_stack = limit, []
    def execute(self, cmd):
        cmd.do()
        self.undo_stack.append(cmd)
        if len(self.undo_stack) > self.limit:
            self.undo_stack.pop(0)

class Inc:
    def __init__(self, d): self.d = d
    def do(self): self.d["v"] += 1
    def undo(self): self.d["v"] -= 1

d = {"v": 0}
h = History(2)
for _ in range(3): h.execute(Inc(d))
print(len(h.undo_stack), d["v"])   # 2 3
```

</details>

## 3. 🔴 Snapshots with copying

**Task:** implement a history of list snapshots so that editing the live list does not change the saved snapshots.

**Expected result:** after the original list changes the snapshot stays the same.

<details><summary>Hint</summary>

Save `list(state)` or `tuple(state)`.

</details>

<details><summary>Solution</summary>

```python
state = ["a"]
snapshots = [tuple(state)]      # a copy, not the same reference
state.append("b")
print(snapshots, state)         # [('a',)] ['a', 'b']
```

</details>
