---
title: "Quiz: undo/redo"
lang: en
track: software-design
kind: recipe
doc: quiz
slug: undo-redo
part: 2
tags: [undo-redo,command,memento,history,design-patterns]
versions: "C# 15 (.NET 11); Python 3.12+ (checked on 3.15)"
status: verified
updated: 2026-12-02
---

# Quiz: undo/redo

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Why does a new action clear the redo stack?

- A) The redo stack is always empty
- B) Redo belonged to the old branch of the future and does not apply to the new state
- C) To free memory
- D) The C# language requires it

<details><summary>Answer</summary>

**B.** After an undo and a new action `Redo` returned `False`.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 What must a command do in undo/redo?

- A) Only save the state
- B) Send a notification
- C) Apply the change and reverse it exactly
- D) Only apply the change

<details><summary>Answer</summary>

**C.** Without an exact inverse operation the state does not return.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How many stacks does undo/redo need?

- A) One
- B) Three
- C) None: an array without a pointer is enough
- D) Two: executed and undone commands

<details><summary>Answer</summary>

**D.** Undo moves a command between the stacks.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟢 Which approach keeps copies of the state?

- A) Memento (snapshots)
- B) Command
- C) Observer
- D) Singleton

<details><summary>Answer</summary>

**A.** Snapshots need no inverse operations but take more memory.
→ [Basic theory](basics.en.md)

</details>

## 5. 🟡 How does typing "a", "b", "c" become one undo step?

- A) The letters are inserted all at once
- B) A command absorbs a neighboring homogeneous one (`TryMerge`)
- C) The history keeps one letter
- D) Undo is called three times automatically

<details><summary>Answer</summary>

**B.** In the example one step resulted: `undo steps: 1`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why does the delete command capture the text in `Do`?

- A) To avoid using a stack
- B) It is needed only for Python
- C) So that `Undo` restores exactly what was removed
- D) To speed up deletion

<details><summary>Answer</summary>

**C.** Without it `Undo` has nothing to restore.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 In what order is a macro command rolled back?

- A) In forward order
- B) In random order
- C) In parallel
- D) In reverse

<details><summary>Answer</summary>

**D.** Each step relies on the state after the previous ones.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🟡 How is the memory of the history bounded?

- A) A depth limit and eviction of the oldest steps
- B) Compressing the text
- C) Deleting the redo stack
- D) Forbidding new actions

<details><summary>Answer</summary>

**A.** After five non-adjacent inserts the depth stayed 3.
→ [Advanced theory](advanced.en.md)

</details>

## 9. 🟡 When are snapshots better than commands?

- A) An audit log is needed
- B) The state is small and inverse operations are hard to write
- C) The document is huge, edits are many
- D) Minimal memory is needed

<details><summary>Answer</summary>

**B.** For large states commands or deltas are chosen.
→ [Advanced theory](advanced.en.md)

</details>

## 10. 🔴 What does the code `state=["a"]; snaps=[state]; state.append("b"); print(snaps)` print?

- A) `[]`
- B) An error
- C) `[['a', 'b']]`
- D) `[['a']]`

<details><summary>Answer</summary>

**C.** The history holds the same reference, not a copy.
→ [Expert theory](expert.en.md)

</details>

## 11. 🔴 What to do with the action "send an email" in the history?

- A) Implement an `Undo` that recalls the email
- B) Keep the email in the redo stack
- C) Ignore it
- D) Keep it out of the history or add a compensating command

<details><summary>Answer</summary>

**D.** An irreversible action cannot be rolled back.
→ [Expert theory](expert.en.md)

</details>
