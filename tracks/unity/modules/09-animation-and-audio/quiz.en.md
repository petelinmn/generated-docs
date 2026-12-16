---
title: "Quiz: animation and audio"
lang: en
track: unity
kind: module
doc: quiz
slug: 09-animation-and-audio
part: 2
tags: [unity, animator, timeline, audio-mixer, state-machine]
status: draft
updated: 2026-12-16
---

# Quiz: animation and audio

🌐 [Русский](quiz.ru.md) · **English**

> Answer on your own first, then open the answer. The mark shows the level: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 What drives Animator transitions?

- A) Parameters
- B) File names
- C) Tags
- D) The camera

<details><summary>Answer</summary>

**A.** Conditions.
→ [Basics](basics.en.md)

</details>

## 2. 🟢 Where is the `AudioListener` usually?

- A) Nowhere
- B) On the camera
- C) On every sound
- D) On the UI

<details><summary>Answer</summary>

**B.** One listener.
→ [Basics](basics.en.md)

</details>

## 3. 🟢 What is the state in the model after `grounded no`?

- A) `Idle`
- B) An error
- C) `Jump`
- D) `Run`

<details><summary>Answer</summary>

**C.** A transition from Run.
→ [Basics](basics.en.md)

</details>

## 4. 🟢 How many dB is half the slider?

- A) −50
- B) 0
- C) −20
- D) About −6

<details><summary>Answer</summary>

**D.** 20·log10(0.5).
→ [Basics](basics.en.md)

</details>

## 5. 🟡 What happens on landing while running in the model?

- A) First `Idle`, then `Run`
- B) Straight to `Run`
- C) Stays `Jump`
- D) An error

<details><summary>Answer</summary>

**A.** One transition per frame.
→ [Advanced](advanced.en.md)

</details>

## 6. 🟡 Why `StringToHash`?

- A) It is mandatory
- B) Faster and fewer mistakes on repetition
- C) Encryption
- D) For sound

<details><summary>Answer</summary>

**B.** A constant.
→ [Advanced](advanced.en.md)

</details>

## 7. 🟡 What does a layer mask give?

- A) Changes sound
- B) Speeds up
- C) It animates part of the body
- D) Hides an object

<details><summary>Answer</summary>

**C.** Bones.
→ [Advanced](advanced.en.md)

</details>

## 8. 🟡 What hinders responsiveness?

- A) A hash
- B) The mixer
- C) A prefab
- D) Exit Time

<details><summary>Answer</summary>

**D.** Waiting for the clip to end.
→ [Advanced](advanced.en.md)

</details>

## 9. 🔴 Why clamp the slider at 0?

- A) log10(0) is infinite
- B) Otherwise too loud
- C) For memory
- D) It is faster

<details><summary>Answer</summary>

**A.** A minimum of 0.0001 is −80 dB.
→ [Expert](expert.en.md)

</details>

## 10. 🔴 Why are animation events fragile?

- A) They cannot be stopped
- B) Tied by method name
- C) They do not work in a build
- D) They slow physics

<details><summary>Answer</summary>

**B.** The compiler will not check.
→ [Expert](expert.en.md)

</details>
