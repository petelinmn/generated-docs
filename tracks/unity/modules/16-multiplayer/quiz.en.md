---
title: "Quiz: multiplayer"
lang: en
track: unity
kind: module
doc: quiz
slug: 16-multiplayer
part: 3
tags: [unity, multiplayer, netcode, server-authority, prediction]
status: draft
updated: 2026-12-16
---

# Quiz: multiplayer

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Who decides with server authority?

- A) The editor
- B) The server
- C) Every client
- D) The fastest

<details><summary>Answer</summary>

**B.** One truth.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 What synchronizes state?

- A) `PlayerPrefs`
- B) `static`
- C) `NetworkVariable`
- D) `Debug.Log`

<details><summary>Answer</summary>

**C.** A variable.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What does a client do in prediction?

- A) Waits for the server
- B) Disconnects
- C) Sends its position as truth
- D) Applies input at once

<details><summary>Answer</summary>

**D.** Without delay.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 What does the server have at the end of the model?

- A) 4
- B) 5
- C) 3
- D) 0

<details><summary>Answer</summary>

**A.** Move 3 was blocked.
→ [Basics](basics.en.md)

</details>

## 5. 🟡 When is the client corrected in the model?

- A) On every tick
- B) When the state with the rejected move arrives
- C) At the end of the game
- D) Never

<details><summary>Answer</summary>

**B.** A divergence.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 What does a client replay after a state?

- A) Nothing
- B) Others' input
- C) Unconfirmed input
- D) The whole match

<details><summary>Answer</summary>

**C.** Reconciliation.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 Why not take damage from a client?

- A) It is slow
- B) There is no type
- C) It is not serialized
- D) It can be forged

<details><summary>Answer</summary>

**D.** Security.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 Why interpolate others?

- A) To smooth rare snapshots
- B) To speed up the server
- C) To compress assets
- D) For sound

<details><summary>Answer</summary>

**A.** Smoothness.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 A late player and RPCs?

- A) Gets them twice
- B) Will not get old events
- C) Gets all
- D) The game crashes

<details><summary>Answer</summary>

**B.** State goes in variables.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 What is latency compensation?

- A) Raising damage
- B) Switching physics off
- C) Rewinding targets to the shot moment
- D) Slowing everyone

<details><summary>Answer</summary>

**C.** Fair hits.
→ [Expert](expert.en.md)

</details>
