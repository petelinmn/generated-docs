---
title: "Quiz: scripting and the life cycle"
lang: en
track: unity
kind: module
doc: quiz
slug: 03-scripting-and-lifecycle
part: 1
tags: [unity, monobehaviour, lifecycle, update, serialization]
status: draft
updated: 2026-12-16
---

# Quiz: scripting and the life cycle

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where are own references initialized?

- A) In `OnDestroy`
- B) In `LateUpdate`
- C) In `Awake`
- D) In a constructor

<details><summary>Answer</summary>

**C.** Before `Start`.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What happens at 144 fps without `deltaTime`?

- A) Slower
- B) The same
- C) It does not move
- D) The object moves faster

<details><summary>Answer</summary>

**D.** 14.4 m against 3.0 m.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where to move a following camera?

- A) `LateUpdate`
- B) `Awake`
- C) `OnEnable`
- D) Always `FixedUpdate`

<details><summary>Answer</summary>

**A.** After movement.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does `[SerializeField]` do?

- A) Forbids changes
- B) Shows a private field in the inspector
- C) Makes the field static
- D) Encrypts

<details><summary>Answer</summary>

**B.** Serialization.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 How many `FixedUpdate` calls on a 50 ms frame in the model?

- A) Five
- B) One
- C) Three
- D) None

<details><summary>Answer</summary>

**C.** The accumulator: 12 ms left over plus 50 ms.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why cap a long frame?

- A) For sound
- B) For UI
- C) For Git
- D) So the simulation does not spiral

<details><summary>Answer</summary>

**D.** Otherwise there are ever more steps.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What overrides a field initializer?

- A) The serialized value
- B) Nothing
- C) The compiler
- D) The tag

<details><summary>Answer</summary>

**A.** Stored in the scene.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Where to read key presses?

- A) `OnDestroy`
- B) `Update`
- C) `FixedUpdate`
- D) `Awake`

<details><summary>Answer</summary>

**B.** Otherwise they are lost.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why are statics dangerous without a domain reload?

- A) They do not compile
- B) They slow GC
- C) Values survive a Play restart
- D) They vanish

<details><summary>Answer</summary>

**C.** Reset them.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Is the order of `Update` of two objects guaranteed?

- A) By name
- B) Always by hierarchy
- C) By tag
- D) No

<details><summary>Answer</summary>

**D.** Set it explicitly if needed.
→ [Expert](expert.en.md)

</details>
