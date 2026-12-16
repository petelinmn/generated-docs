---
title: "Quiz: data and architecture"
lang: en
track: unity
kind: module
doc: quiz
slug: 07-data-and-architecture
part: 2
tags: [unity, scriptableobject, events, architecture, dependencies]
status: draft
updated: 2026-12-16
---

# Quiz: data and architecture

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where to keep common enemy parameters?

- A) In statics
- B) In the object name
- C) In a `ScriptableObject`
- D) In each enemy separately

<details><summary>Answer</summary>

**C.** One source.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where to keep current health?

- A) In the shared asset
- B) In a tag
- C) In a shader
- D) In the instance

<details><summary>Answer</summary>

**D.** Otherwise it is shared.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What did the second enemy see after a write into the asset?

- A) The new maximum
- B) The old one
- C) An error
- D) Zero

<details><summary>Answer</summary>

**A.** The asset is shared.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many handlers remained in the model?

- A) Two
- B) Three
- C) One
- D) Zero

<details><summary>Answer</summary>

**B.** Nobody unsubscribed.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Where to unsubscribe?

- A) `Update`
- B) Nowhere
- C) `OnDisable`
- D) `Awake`

<details><summary>Answer</summary>

**C.** Symmetry.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What is better for a link inside a prefab?

- A) `GameObject.Find`
- B) Statics
- C) A tag
- D) An inspector field

<details><summary>Answer</summary>

**D.** Explicit.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 How to make a copy of data for the game?

- A) `Instantiate(data)`
- B) By assigning a reference
- C) `Destroy`
- D) `Find`

<details><summary>Answer</summary>

**A.** A separate object.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why is logic moved out of `MonoBehaviour`?

- A) For sound
- B) To test without a scene
- C) For graphics
- D) To remove C#

<details><summary>Answer</summary>

**B.** Plain classes.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is a static event dangerous without a domain reload?

- A) It does not compile
- B) It slows rendering
- C) Subscriptions survive a Play run
- D) It is not called

<details><summary>Answer</summary>

**C.** Reset them.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 A downside of event assets?

- A) Cannot be serialized
- B) Work only in the editor
- C) Cannot unsubscribe
- D) Links are less visible in code

<details><summary>Answer</summary>

**D.** A trade-off.
→ [Expert](expert.en.md)

</details>
