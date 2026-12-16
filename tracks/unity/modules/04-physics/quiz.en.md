---
title: "Quiz: physics"
lang: en
track: unity
kind: module
doc: quiz
slug: 04-physics
part: 1
tags: [unity, physics, rigidbody, collider, trigger, raycast]
status: draft
updated: 2026-12-16
---

# Quiz: physics

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What makes a body movable by physics?

- A) A tag
- B) `Rigidbody`
- C) `Transform`
- D) `Renderer`

<details><summary>Answer</summary>

**B.** The collider sets the shape.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What does `Is Trigger` do?

- A) Disables the object
- B) Switches gravity on
- C) Only reports an overlap
- D) Doubles the mass

<details><summary>Answer</summary>

**C.** No pushing.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What happened in the model at 100 m/s?

- A) Both missed
- B) Both found it
- C) An error
- D) The discrete check missed the wall

<details><summary>Answer</summary>

**D.** A step of 2 m.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 Where to apply a force?

- A) `FixedUpdate`
- B) `OnGUI`
- C) `Awake`
- D) `OnDestroy`

<details><summary>Answer</summary>

**A.** The physics step.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 Which pair gives no `OnCollisionEnter`?

- A) Dynamic and kinematic
- B) Static and kinematic
- C) Dynamic and static
- D) Two dynamic

<details><summary>Answer</summary>

**B.** A dynamic one is needed.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What replaced `velocity`?

- A) `motion`
- B) `impulse`
- C) `linearVelocity`
- D) `speed`

<details><summary>Answer</summary>

**C.** Unity 6.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What helps bullets?

- A) More triangles
- B) Switching gravity off
- C) `Update`
- D) A raycast

<details><summary>Answer</summary>

**D.** No jumping.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 The default mode?

- A) `Discrete`
- B) `Continuous`
- C) `ContinuousDynamic`
- D) `Speculative`

<details><summary>Answer</summary>

**A.** The cheapest.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why not change the `transform` of a dynamic body?

- A) There is no such property
- B) It is a teleport past physics
- C) It is always slow
- D) It does not compile

<details><summary>Answer</summary>

**B.** It passes through.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What to remember for networking?

- A) Physics does not work
- B) 2D is needed
- C) Physics results may differ
- D) Physics is always deterministic

<details><summary>Answer</summary>

**C.** Authority is needed.
→ [Expert](expert.en.md)

</details>
