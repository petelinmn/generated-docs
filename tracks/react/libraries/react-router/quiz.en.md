---
title: "Quiz: React Router"
lang: en
track: react
kind: library
doc: quiz
slug: react-router
part: 2
tags: [react-router,routing,loaders,actions]
versions: "React Router 8.5, React 19.3"
status: verified
updated: 2026-11-30
---

# Quiz: React Router

🌐 [Русский](quiz.ru.md) · **English**

> Mark: 🟢 [basics](basics.en.md) · 🟡 [advanced](advanced.en.md) · 🔴 [expert](expert.en.md).

## 1. 🟢 Where does a child route render?

- A) `Outlet`
- B) `Link`
- C) `Form`
- D) `Suspense`

<details><summary>Answer</summary>

**A.** → [Basics](basics.en.md)

</details>

## 2. 🟢 Where is `createBrowserRouter` imported from in v8?

- A) `react-router-dom`
- B) `react-router`
- C) `react-dom`
- D) `router`

<details><summary>Answer</summary>

**B.** → [Basics](basics.en.md)

</details>

## 3. 🟡 What happens after a successful action?

<details><summary>Answer</summary>

Loader data is reloaded. → [Advanced](advanced.en.md)

</details>

## 4. 🟡 What does `throw new Response(..., { status: 404 })` in a loader do?

- A) Renders the route's `ErrorBoundary`
- B) Reloads
- C) Nothing
- D) Redirects

<details><summary>Answer</summary>

**A.** → [Advanced](advanced.en.md)

</details>

## 5. 🔴 How do you avoid rerunning a loader after every action?

- A) `shouldRevalidate`
- B) `memo`
- C) `useRef`
- D) You cannot

<details><summary>Answer</summary>

**A.** → [Expert](expert.en.md)

</details>
