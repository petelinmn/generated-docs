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

## 1. 🟢 What does SSR give the user?

- A) Automatic browser caching
- B) Ready HTML before the app loads
- C) Less JavaScript
- D) No server needed

<details><summary>Answer</summary>

**B.** The code still loads.
→ [Basic theory](basics.en.md)

</details>

## 2. 🟢 `RenderMode.Prerender` produces HTML:

- A) In the browser
- B) On the first visit
- C) At build time
- D) On every request

<details><summary>Answer</summary>

**C.** That is static generation.
→ [Basic theory](basics.en.md)

</details>

## 3. 🟢 How to enable hydration?

- A) `provideRouter()`
- B) `hydrate: true` on a component
- C) `ngSkipHydration`
- D) `provideClientHydration()`

<details><summary>Answer</summary>

**D.** An application provider.
→ [Basic theory](basics.en.md)

</details>

## 4. 🟡 `width = window.innerWidth` in a component field under SSR:

- A) The error `window is not defined`
- B) The value 0
- C) The client's value
- D) The field is skipped

<details><summary>Answer</summary>

**A.** No `window` on the server.
→ [Advanced theory](advanced.en.md)

</details>

## 5. 🟡 Without `provideClientHydration` the client:

- A) Shows a blank page forever
- B) Rebuilds the DOM
- C) Reuses nodes
- D) Does not start

<details><summary>Answer</summary>

**B.** Server nodes are replaced.
→ [Advanced theory](advanced.en.md)

</details>

## 6. 🟡 The client template differs from the server one. Result:

- A) A compiler warning
- B) The page is requested again
- C) A hydration error
- D) A silent fix

<details><summary>Answer</summary>

**C.** The trees must match.
→ [Advanced theory](advanced.en.md)

</details>

## 7. 🟡 Why is the HTTP cache embedded in HTML?

- A) To work offline
- B) For search engines
- C) To hide the API
- D) So the client does not repeat the request

<details><summary>Answer</summary>

**D.** The server already has the response.
→ [Advanced theory](advanced.en.md)

</details>

## 8. 🔴 The server says `Header "host" ... is not allowed`. What to do?

- A) Allow the host name
- B) Disable SSR
- C) Add `ngSkipHydration`
- D) Switch to `Prerender`

<details><summary>Answer</summary>

**A.** SSRF protection.
→ [Expert theory](expert.en.md)

</details>

## 9. 🔴 `@defer (on idle; hydrate never)` means:

- A) The block renders only in the browser
- B) Server HTML stays static on the first load
- C) The block is never shown
- D) The block loads at once

<details><summary>Answer</summary>

**B.** No interactivity is attached.
→ [Expert theory](expert.en.md)

</details>

## 10. 🔴 Why is a mutable module-level variable dangerous on the server?

- A) It resets on every render
- B) It lands in the bundle twice
- C) It is shared by all requests
- D) It does not compile

<details><summary>Answer</summary>

**C.** One process serves everyone.
→ [Expert theory](expert.en.md)

</details>
