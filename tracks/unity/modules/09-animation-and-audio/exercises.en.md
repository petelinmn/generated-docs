---
title: "Exercises: animation and audio"
lang: en
track: unity
kind: module
doc: exercises
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
status: draft
updated: 2026-12-16
---

# Exercises: animation and audio

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A jump

Start the jump animation.

<details><summary>Hint</summary>

A trigger.

</details>

<details><summary>Solution</summary>

```csharp
animator.SetTrigger("Jump");
```

</details>

## 2. Volume

Bind a slider to the mixer.

<details><summary>Hint</summary>

A logarithm.

</details>

<details><summary>Solution</summary>

```csharp
slider.onValueChanged.AddListener(v =>
    mixer.SetFloat("Master", Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f));
```

</details>

## 3. A calculation

How many dB is a slider at 0.1?

<details><summary>Hint</summary>

20·log10.

</details>

<details><summary>Solution</summary>

−20 dB.

</details>
