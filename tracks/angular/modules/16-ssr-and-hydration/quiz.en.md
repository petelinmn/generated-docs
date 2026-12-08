---
title: "Quiz: 16 · SSR and hydration"
lang: en
track: angular
kind: module
doc: quiz
slug: 16-ssr-and-hydration
part: 3
tags: [angular, ssr, hydration, prerendering]
versions: "Angular 22.3; Angular SSR 22.3"
status: draft
updated: 2026-12-08
---

# Quiz: 16 · SSR and hydration

🌐 [Русский](quiz.ru.md) · **English**

> Answer first, then open the answer. 🟢 basic · 🟡 advanced · 🔴 expert.

## 1. 🟢 `RenderMode.Prerender` produces HTML:

- A) On the first visit
- B) At build time
- C) On every request
- D) In the browser

<details><summary>Answer</summary>

**B.** That is static generation.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 How to enable hydration?

- A) `hydrate: true` on a component
- B) `ngSkipHydration`
- C) `provideClientHydration()`
- D) `provideRouter()`

<details><summary>Answer</summary>

**C.** An application provider.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟡 `width = window.innerWidth` in a component field under SSR:

- A) The value 0
- B) The client's value
- C) The field is skipped
- D) The error `window is not defined`

<details><summary>Answer</summary>

**D.** No `window` on the server.
→ [Advanced theory](advanced.en.md)

</details>

## 4. 🟡 Without `provideClientHydration` the client:

- A) Rebuilds the DOM
- B) Reuses nodes
- C) Does not start
- D) Shows a blank page forever

<details><summary>Answer</summary>

**A.** Server nodes are replaced.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 The client template differs from the server one. Result:

- A) The page is requested again
- B) A hydration error
- C) A silent fix
- D) A compiler warning

<details><summary>Answer</summary>

**B.** The trees must match.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 Why is the HTTP cache embedded in HTML?

- A) For search engines
- B) To hide the API
- C) So the client does not repeat the request
- D) To work offline

<details><summary>Answer</summary>

**C.** The server already has the response.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🔴 The server says `Header "host" ... is not allowed`. What to do?

- A) Disable SSR
- B) Add `ngSkipHydration`
- C) Switch to `Prerender`
- D) Allow the host name

<details><summary>Answer</summary>

**D.** SSRF protection.
→ [Expert theory](expert.en.md)

</details>

## 8. 🔴 `@defer (on idle; hydrate never)` means:

- A) Server HTML stays static on the first load
- B) The block is never shown
- C) The block loads at once
- D) The block renders only in the browser

<details><summary>Answer</summary>

**A.** No interactivity is attached.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 Why is a mutable module-level variable dangerous on the server?

- A) It lands in the bundle twice
- B) It is shared by all requests
- C) It does not compile
- D) It resets on every render

<details><summary>Answer</summary>

**B.** One process serves everyone.
→ [Expert theory](expert.en.md)

</details>
