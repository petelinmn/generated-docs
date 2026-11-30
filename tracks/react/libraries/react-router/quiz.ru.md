---
title: "Квиз: React Router"
lang: ru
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

# Квиз: React Router

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где отображается дочерний маршрут?

- A) `Outlet`
- B) `Link`
- C) `Form`
- D) `Suspense`

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Откуда в v8 импортируют `createBrowserRouter`?

- A) `react-router-dom`
- B) `react-router`
- C) `react-dom`
- D) `router`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Что происходит после успешного action?

<details><summary>Ответ</summary>

Данные loader перезагружаются. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Что вызывает `throw new Response(..., { status: 404 })` в loader?

- A) `ErrorBoundary` маршрута
- B) Перезагрузку
- C) Ничего
- D) Редирект

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Как не перезапускать loader после каждого action?

- A) `shouldRevalidate`
- B) `memo`
- C) `useRef`
- D) Нельзя

<details><summary>Ответ</summary>

**A.** → [Экспертная теория](expert.ru.md)

</details>
