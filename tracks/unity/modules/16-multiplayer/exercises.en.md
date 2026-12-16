---
title: "Exercises: multiplayer"
lang: en
track: unity
kind: module
doc: exercises
slug: 16-multiplayer
part: 3
tags: [unity, multiplayer, netcode, server-authority, prediction]
status: draft
updated: 2026-12-16
---

# Exercises: multiplayer

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A check

What to check in a damage request?

<details><summary>Hint</summary>

Ranges.

</details>

<details><summary>Solution</summary>

The amount, the distance, the cooldown and that the sender owns the weapon.

</details>

## 2. State

A door is open: a variable or an RPC?

<details><summary>Hint</summary>

Late joiners.

</details>

<details><summary>Solution</summary>

`NetworkVariable<bool>`: a new player sees the current value.

</details>

## 3. The model

What changes with latency 0?

<details><summary>Hint</summary>

The queues.

</details>

<details><summary>Solution</summary>

The confirmation arrives in the same tick and a divergence is fixed at once and unnoticed.

</details>
