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
updated: 2026-12-08
---

# Quiz: 04 · Time operators

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Values at 0, 100, 200 ms, then silence. `debounceTime(300)` emits:

- A) Nothing
- B) The third at 500 ms
- C) The first at 300 ms
- D) All three, delayed

<details><summary>Answer</summary>

**B.** 300 ms after the last one.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 The same values with `throttleTime(300)`:

- A) All of them
- B) The first and the last
- C) Only the first
- D) Only the last

<details><summary>Answer</summary>

**C.** The others fell into the closed interval.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 For search as you type use:

- A) `delay`
- B) `bufferCount`
- C) `timestamp`
- D) `debounceTime`

<details><summary>Answer</summary>

**D.** Request after typing pauses.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `debounceTime(300)` on a stream firing every 100 ms forever:

- A) Emits nothing
- B) Every third value
- C) Once per 300 ms
- D) An error

<details><summary>Answer</summary>

**A.** The pause never happens.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `delay(1000)` and a source error:

- A) It becomes a value
- B) The error passes at once
- C) It is delayed by 1 s
- D) It is lost

<details><summary>Answer</summary>

**B.** Only values are delayed.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `timeout({ each: 400 })` with a 500 ms gap:

- A) Completion
- B) A retry
- C) A `TimeoutError`
- D) The value is skipped

<details><summary>Answer</summary>

**C.** The gap exceeds the limit.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 What does `bufferTime(400)` emit for an interval with no values?

- A) Nothing
- B) `null`
- C) The previous buffer
- D) An empty array

<details><summary>Answer</summary>

**D.** The buffer closes on the clock.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `windowTime` emits:

- A) `Observable` objects
- B) Arrays
- C) Values
- D) Promises

<details><summary>Answer</summary>

**A.** They have to be flattened.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Which operator times intervals independently of the values?

- A) `auditTime`
- B) `sampleTime`
- C) `debounceTime`
- D) `throttleTime`

<details><summary>Answer</summary>

**B.** Its clock starts at subscribe.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why do time operators accept a scheduler?

- A) To cache values
- B) To retry on error
- C) To swap the clock, for example in tests
- D) To run on another OS thread

<details><summary>Answer</summary>

**C.** Time becomes controllable.
→ [Expert theory](expert.en.md)

</details>
