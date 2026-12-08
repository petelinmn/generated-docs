---
title: "Quiz: 05 · Combining streams"
lang: en
track: rxjs
kind: module
doc: quiz
slug: 05-combination
part: 2
tags: [rxjs, operators, combination, forkjoin]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 05 · Combining streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 Several HTTP requests with one combined result need:

- A) `race`
- B) `forkJoin`
- C) `merge`
- D) `concat`

<details><summary>Answer</summary>

**B.** One set after all of them.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `combineLatest` while one stream is silent:

- A) Emits without it
- B) An error
- C) Emits nothing
- D) Fills in `undefined`

<details><summary>Answer</summary>

**C.** All are required.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 `concat(a$, b$)` where `a$` is endless:

- A) Both run
- B) `b$` replaces `a$`
- C) An error
- D) `b$` is never subscribed

<details><summary>Answer</summary>

**D.** The queue waits for completion.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `forkJoin([of(1), EMPTY])`:

- A) Completion only
- B) `[1, undefined]`
- C) `[1]`
- D) An error

<details><summary>Answer</summary>

**A.** One input has no value.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 `zip` of a stream A B C and a stream 1 2:

- A) One pair
- B) Two pairs
- C) Three pairs
- D) Six pairs

<details><summary>Answer</summary>

**B.** Matched by index.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 A click must send the current form values:

- A) `forkJoin([clicks$, form$])`
- B) `merge(clicks$, form$)`
- C) `clicks$.pipe(withLatestFrom(form$))`
- D) `combineLatest([clicks$, form$])`

<details><summary>Answer</summary>

**C.** Emission only on a click.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `merge(a$, b$, c$, 2)`:

- A) Takes two values
- B) Repeats twice
- C) Waits 2 ms
- D) At most two at once

<details><summary>Answer</summary>

**D.** The number is the concurrency limit.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 `combineLatest([of(1,2,3), of('a')])` emits:

- A) `[3,'a']`
- B) `[1,'a']`
- C) Three pairs
- D) Nothing

<details><summary>Answer</summary>

**A.** The first has already emitted everything.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `partition` over a cold HTTP stream:

- A) An error
- B) Two requests
- C) One request
- D) None

<details><summary>Answer</summary>

**B.** Two independent subscriptions.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 An uncaught error in one `forkJoin` input:

- A) It is replaced by `null`
- B) It is ignored
- C) Cancels the others
- D) The others finish with a partial result

<details><summary>Answer</summary>

**C.** The combination errors.
→ [Expert theory](expert.en.md)

</details>
