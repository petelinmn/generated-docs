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

## 1. 🟢 `[innerHTML]` with `<img onerror=...>`:

- A) The app crashes
- B) The `onerror` attribute is removed
- C) Everything is inserted as is
- D) It is inserted as text

<details><summary>Answer</summary>

**B.** HTML sanitization.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 Where must the admin role be checked?

- A) In a template `@if`
- B) In an interceptor
- C) On the server
- D) In a route guard

<details><summary>Answer</summary>

**C.** The user controls the client.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `iframe [src]="url"` with a string:

- A) `unsafe:` is added
- B) It loads
- C) An empty frame without an error
- D) Error NG0904

<details><summary>Answer</summary>

**D.** A trusted value is needed.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 A `safe` pipe calling `bypassSecurityTrustHtml` on any input:

- A) Opens XSS wherever used
- B) Sanitizes the HTML
- C) Is safe because it is a pipe
- D) Is required for `{{ }}`

<details><summary>Answer</summary>

**A.** The method disables the check.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Which request gets `X-XSRF-TOKEN`?

- A) All of them
- B) `POST /api/orders`
- C) `GET /api/orders`
- D) `POST https://other.test/orders`

<details><summary>Answer</summary>

**B.** Mutating and same-origin.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 `this.host.nativeElement.innerHTML = userHtml`:

- A) Does not compile
- B) Shows as text
- C) Inserts without sanitizing
- D) Is sanitized by Angular

<details><summary>Answer</summary>

**C.** Angular is not involved.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 A Trusted Types app uses `bypassSecurityTrustUrl`. What is needed?

- A) `unsafe-eval`
- B) Disabling CSP
- C) Nothing
- D) The `angular#unsafe-bypass` policy

<details><summary>Answer</summary>

**D.** Bypass needs its own policy.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 A constant nonce baked into the build:

- A) Defeats CSP
- B) Is enough
- C) Is faster and safe
- D) Is required by Angular

<details><summary>Answer</summary>

**A.** An attacker learns it.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 A paid API key in `environment.ts`:

- A) Encrypted by Angular
- B) Available to any user
- C) Hidden by minification
- D) Visible only in development

<details><summary>Answer</summary>

**B.** Everything in the bundle is public.
→ [Expert theory](expert.en.md)

</details>
