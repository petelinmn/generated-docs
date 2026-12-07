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
updated: 2026-12-07
---

# Quiz: 07 · Subjects and sharing

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `new BehaviorSubject('a')`, then subscribing gives:

- A) `a` after `complete`
- B) `a` immediately
- C) Nothing
- D) `undefined`

<details><summary>Answer</summary>

**B.** It emits the current value.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `AsyncSubject` emits:

- A) The first value
- B) The last two
- C) The last value on completion
- D) Each value with a delay

<details><summary>Answer</summary>

**C.** Only on `complete`.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 Two subscribers of an unshared `http$`:

- A) One request
- B) An error
- C) The second gets a cache
- D) Two requests

<details><summary>Answer</summary>

**D.** A cold source.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `shareReplay(1)` over `interval`, everyone unsubscribed:

- A) The interval keeps running
- B) It stops
- C) It completes
- D) It errors

<details><summary>Answer</summary>

**A.** `refCount` defaults to `false`.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 How to wait briefly before disconnecting the source?

- A) `bufferSize: ms`
- B) `resetOnRefCountZero: () => timer(ms)`
- C) `delay(ms)`
- D) `debounceTime(ms)`

<details><summary>Answer</summary>

**B.** A delayed reset.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The shared source errored and someone subscribes again:

- A) Nothing arrives
- B) It throws
- C) The source restarts
- D) The same cached error

<details><summary>Answer</summary>

**C.** `resetOnError: true`.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `of(1,2).pipe(share())` with two subscriptions in a row:

- A) The second gets nothing
- B) The second gets 2
- C) An error
- D) The source runs twice

<details><summary>Answer</summary>

**D.** Reset on `complete`.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `next` after calling `unsubscribe()` on the `Subject` itself:

- A) Throws `ObjectUnsubscribedError`
- B) Is ignored
- C) Reopens it
- D) Emits `complete`

<details><summary>Answer</summary>

**A.** The object is closed.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 What replaces `publishReplay` and `refCount`?

- A) `toArray`
- B) `share` with a `ReplaySubject`
- C) `defer`
- D) `scan`

<details><summary>Answer</summary>

**B.** One operator.
→ [Expert theory](expert.en.md)

</details>
