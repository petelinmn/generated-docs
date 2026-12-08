---
title: "Quiz: 18 · Security"
lang: en
track: angular
kind: module
doc: quiz
slug: 18-security
part: 3
tags: [angular, security, xss, csrf]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# Quiz: 18 · Security

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `{{ comment }}` where `comment` contains `<script>`:

- A) A compile error
- B) It is shown as text
- C) It runs
- D) It is silently removed with all the text

<details><summary>Answer</summary>

**B.** Interpolation escapes.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `[innerHTML]` with `<img onerror=...>`:

- A) It is inserted as text
- B) The app crashes
- C) The `onerror` attribute is removed
- D) Everything is inserted as is

<details><summary>Answer</summary>

**C.** HTML sanitization.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 Where must the admin role be checked?

- A) In a route guard
- B) In a template `@if`
- C) In an interceptor
- D) On the server

<details><summary>Answer</summary>

**D.** The user controls the client.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `iframe [src]="url"` with a string:

- A) Error NG0904
- B) `unsafe:` is added
- C) It loads
- D) An empty frame without an error

<details><summary>Answer</summary>

**A.** A trusted value is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 A `safe` pipe calling `bypassSecurityTrustHtml` on any input:

- A) Is required for `{{ }}`
- B) Opens XSS wherever used
- C) Sanitizes the HTML
- D) Is safe because it is a pipe

<details><summary>Answer</summary>

**B.** The method disables the check.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Which request gets `X-XSRF-TOKEN`?

- A) `POST https://other.test/orders`
- B) All of them
- C) `POST /api/orders`
- D) `GET /api/orders`

<details><summary>Answer</summary>

**C.** Mutating and same-origin.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 `this.host.nativeElement.innerHTML = userHtml`:

- A) Is sanitized by Angular
- B) Does not compile
- C) Shows as text
- D) Inserts without sanitizing

<details><summary>Answer</summary>

**D.** Angular is not involved.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 A Trusted Types app uses `bypassSecurityTrustUrl`. What is needed?

- A) The `angular#unsafe-bypass` policy
- B) `unsafe-eval`
- C) Disabling CSP
- D) Nothing

<details><summary>Answer</summary>

**A.** Bypass needs its own policy.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A constant nonce baked into the build:

- A) Is required by Angular
- B) Defeats CSP
- C) Is enough
- D) Is faster and safe

<details><summary>Answer</summary>

**B.** An attacker learns it.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 A paid API key in `environment.ts`:

- A) Visible only in development
- B) Encrypted by Angular
- C) Available to any user
- D) Hidden by minification

<details><summary>Answer</summary>

**C.** Everything in the bundle is public.
→ [Expert theory](expert.en.md)

</details>
