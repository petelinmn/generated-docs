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
updated: 2026-12-07
---

# Quiz: 05 · Combining streams

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `combineLatest` while one stream is silent:

- A) An error
- B) Emits nothing
- C) Fills in `undefined`
- D) Emits without it

<details><summary>Answer</summary>

**B.** All are required.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `concat(a$, b$)` where `a$` is endless:

- A) `b$` replaces `a$`
- B) An error
- C) `b$` is never subscribed
- D) Both run

<details><summary>Answer</summary>

**C.** The queue waits for completion.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `forkJoin([of(1), EMPTY])`:

- A) `[1, undefined]`
- B) `[1]`
- C) An error
- D) Completion only

<details><summary>Answer</summary>

**D.** One input has no value.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 `zip` of a stream A B C and a stream 1 2:

- A) Two pairs
- B) Three pairs
- C) Six pairs
- D) One pair

<details><summary>Answer</summary>

**A.** Matched by index.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A click must send the current form values:

- A) `merge(clicks$, form$)`
- B) `clicks$.pipe(withLatestFrom(form$))`
- C) `combineLatest([clicks$, form$])`
- D) `forkJoin([clicks$, form$])`

<details><summary>Answer</summary>

**B.** Emission only on a click.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `merge(a$, b$, c$, 2)`:

- A) Repeats twice
- B) Waits 2 ms
- C) At most two at once
- D) Takes two values

<details><summary>Answer</summary>

**C.** The number is the concurrency limit.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 `combineLatest([of(1,2,3), of('a')])` emits:

- A) `[1,'a']`
- B) Three pairs
- C) Nothing
- D) `[3,'a']`

<details><summary>Answer</summary>

**D.** The first has already emitted everything.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `partition` over a cold HTTP stream:

- A) Two requests
- B) One request
- C) None
- D) An error

<details><summary>Answer</summary>

**A.** Two independent subscriptions.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 An uncaught error in one `forkJoin` input:

- A) It is ignored
- B) Cancels the others
- C) The others finish with a partial result
- D) It is replaced by `null`

<details><summary>Answer</summary>

**B.** The combination errors.
→ [Expert theory](expert.en.md)

</details>
