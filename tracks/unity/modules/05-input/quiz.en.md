---
title: "Quiz: input"
lang: en
track: unity
kind: module
doc: quiz
slug: 05-input
part: 1
tags: [unity, input-system, input-actions, devices]
status: draft
updated: 2026-12-16
---

# Quiz: input

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What does game code read?

- A) Actions
- B) Always key codes
- C) Drivers
- D) Pixels

<details><summary>Answer</summary>

**A.** Separation from devices.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What is a binding?

- A) An assembly
- B) A link of an action with a device control
- C) A link to a scene
- D) A tag

<details><summary>Answer</summary>

**B.** A control path.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the model show for the press in a short frame?

- A) There are never jumps
- B) A compile error
- C) It was lost
- D) Everything fired

<details><summary>Answer</summary>

**C.** No physics step.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where to read a one-off press?

- A) In `FixedUpdate`
- B) In `Awake`
- C) In `OnDestroy`
- D) In `Update`

<details><summary>Answer</summary>

**D.** A frame.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happens in a long frame with reading in `FixedUpdate`?

- A) Several jumps
- B) None
- C) Always one
- D) A pause

<details><summary>Answer</summary>

**A.** Several steps.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 How to fix?

- A) Two `FixedUpdate`
- B) Remember a flag in `Update`
- C) Remove physics
- D) Increase the step

<details><summary>Answer</summary>

**B.** A buffer.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What is `performed`?

- A) A scene loaded
- B) The frame ended
- C) The action happened
- D) An object was destroyed

<details><summary>Answer</summary>

**C.** A phase.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why `Player` and `UI` maps?

- A) For graphics
- B) For sound
- C) For networking
- D) To enable the set needed

<details><summary>Answer</summary>

**D.** Switching.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Where to unsubscribe?

- A) `OnDisable`
- B) Nowhere
- C) `Start`
- D) `Update`

<details><summary>Answer</summary>

**A.** Paired with subscribing.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 The Input System package in new versions?

- A) Paid
- B) Built in, with the editor version
- C) Removed
- D) Consoles only

<details><summary>Answer</summary>

**B.** A core package.
→ [Expert](expert.en.md)

</details>
