---
title: "Quiz: 04 · Time operators"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 04-time-operators
part: 1
tags: [rxjs, operators, debounce, throttling, timeouts]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# Quiz: 04 · Time operators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 The same values with `throttleTime(300)`:

- A) The first and the last
- B) Only the first
- C) Only the last
- D) All of them

<details><summary>Answer</summary>

**B.** The others fell into the closed interval.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 For search as you type use:

- A) `bufferCount`
- B) `timestamp`
- C) `debounceTime`
- D) `delay`

<details><summary>Answer</summary>

**C.** Request after typing pauses.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `debounceTime(300)` on a stream firing every 100 ms forever:

- A) Every third value
- B) Once per 300 ms
- C) An error
- D) Emits nothing

<details><summary>Answer</summary>

**D.** The pause never happens.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `delay(1000)` and a source error:

- A) The error passes at once
- B) It is delayed by 1 s
- C) It is lost
- D) It becomes a value

<details><summary>Answer</summary>

**A.** Only values are delayed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `timeout({ each: 400 })` with a 500 ms gap:

- A) A retry
- B) A `TimeoutError`
- C) The value is skipped
- D) Completion

<details><summary>Answer</summary>

**B.** The gap exceeds the limit.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 What does `bufferTime(400)` emit for an interval with no values?

- A) `null`
- B) The previous buffer
- C) An empty array
- D) Nothing

<details><summary>Answer</summary>

**C.** The buffer closes on the clock.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `windowTime` emits:

- A) Arrays
- B) Values
- C) Promises
- D) `Observable` objects

<details><summary>Answer</summary>

**D.** They have to be flattened.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 Which operator times intervals independently of the values?

- A) `sampleTime`
- B) `debounceTime`
- C) `throttleTime`
- D) `auditTime`

<details><summary>Answer</summary>

**A.** Its clock starts at subscribe.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why do time operators accept a scheduler?

- A) To retry on error
- B) To swap the clock, for example in tests
- C) To run on another OS thread
- D) To cache values

<details><summary>Answer</summary>

**B.** Time becomes controllable.
→ [Expert theory](expert.en.md)

</details>
