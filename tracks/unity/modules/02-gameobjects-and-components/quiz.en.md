---
title: "Quiz: gameObjects and components"
lang: en
track: unity
kind: module
doc: quiz
slug: 02-gameobjects-and-components
part: 1
tags: [unity, gameobject, component, transform, prefab]
status: draft
updated: 2026-12-16
---

# Quiz: gameObjects and components

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What gives an object behavior?

- A) The name
- B) The tag
- C) The layer
- D) Components

<details><summary>Answer</summary>

**D.** Composition.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What changes for the muzzle when the turret rotates?

- A) The world position
- B) The local position
- C) Both
- D) Nothing

<details><summary>Answer</summary>

**A.** The local one is (3, 0).
→ [Basics](basics.en.md)

</details>

## 3. 🟢 Where to cache a component?

- A) Nowhere
- B) In `Awake`
- C) In every `Update`
- D) In `OnDestroy`

<details><summary>Answer</summary>

**B.** Once.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What is a prefab?

- A) A scene
- B) A material
- C) An object template
- D) A script

<details><summary>Answer</summary>

**C.** An asset.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What does `enemy is null` print in the model?

- A) `True`
- B) An exception
- C) `null`
- D) `False`

<details><summary>Answer</summary>

**D.** The reference is alive.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 When is an object destroyed after `Destroy`?

- A) Later, not immediately
- B) At once
- C) On a scene change
- D) Never

<details><summary>Answer</summary>

**A.** Deferred.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does disabling a parent do?

- A) Changes their `activeSelf`
- B) Descendants are inactive in the hierarchy
- C) Destroys descendants
- D) Nothing

<details><summary>Answer</summary>

**B.** `activeInHierarchy`.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 How to check an object safely?

- A) `x ??`
- B) `x is object`
- C) `if (x != null)`
- D) `x?.`

<details><summary>Answer</summary>

**C.** The overloaded `==`.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why is `==` overloaded?

- A) For speed
- B) C# requires it
- C) For serialization
- D) The native object may be destroyed before the wrapper

<details><summary>Answer</summary>

**D.** Two sides.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What replaces `GetInstanceID()`?

- A) `GetEntityId()`
- B) `GetHashCode()`
- C) `GetType()`
- D) `name`

<details><summary>Answer</summary>

**A.** EntityId.
→ [Expert](expert.en.md)

</details>
