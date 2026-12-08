---
title: "Quiz: 07 · Subjects and sharing"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 07-subjects-and-sharing
part: 2
tags: [rxjs, subject, multicasting, sharereplay]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 07 · Subjects and sharing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 A subscriber joins a `Subject` after `next(1)`. It gets:

- A) All past values
- B) Only future values
- C) Value 1
- D) An error

<details><summary>Answer</summary>

**B.** A `Subject` stores nothing.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `new BehaviorSubject('a')`, then subscribing gives:

- A) `undefined`
- B) `a` after `complete`
- C) `a` immediately
- D) Nothing

<details><summary>Answer</summary>

**C.** It emits the current value.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `AsyncSubject` emits:

- A) Each value with a delay
- B) The first value
- C) The last two
- D) The last value on completion

<details><summary>Answer</summary>

**D.** Only on `complete`.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 Two subscribers of an unshared `http$`:

- A) Two requests
- B) One request
- C) An error
- D) The second gets a cache

<details><summary>Answer</summary>

**A.** A cold source.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `shareReplay(1)` over `interval`, everyone unsubscribed:

- A) It errors
- B) The interval keeps running
- C) It stops
- D) It completes

<details><summary>Answer</summary>

**B.** `refCount` defaults to `false`.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 How to wait briefly before disconnecting the source?

- A) `debounceTime(ms)`
- B) `bufferSize: ms`
- C) `resetOnRefCountZero: () => timer(ms)`
- D) `delay(ms)`

<details><summary>Answer</summary>

**C.** A delayed reset.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 The shared source errored and someone subscribes again:

- A) The same cached error
- B) Nothing arrives
- C) It throws
- D) The source restarts

<details><summary>Answer</summary>

**D.** `resetOnError: true`.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `of(1,2).pipe(share())` with two subscriptions in a row:

- A) The source runs twice
- B) The second gets nothing
- C) The second gets 2
- D) An error

<details><summary>Answer</summary>

**A.** Reset on `complete`.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `next` after calling `unsubscribe()` on the `Subject` itself:

- A) Emits `complete`
- B) Throws `ObjectUnsubscribedError`
- C) Is ignored
- D) Reopens it

<details><summary>Answer</summary>

**B.** The object is closed.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 What replaces `publishReplay` and `refCount`?

- A) `scan`
- B) `toArray`
- C) `share` with a `ReplaySubject`
- D) `defer`

<details><summary>Answer</summary>

**C.** One operator.
→ [Expert theory](expert.en.md)

</details>
