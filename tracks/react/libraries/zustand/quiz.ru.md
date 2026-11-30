---
title: "Квиз: Zustand"
lang: ru
track: react
kind: library
doc: quiz
slug: zustand
part: 2
tags: [zustand,react,state-management,selectors]
versions: "Zustand 5.1, React 19.3"
status: verified
updated: 2026-11-30
---

# Квиз: Zustand

🌐 **Русский** · [English](quiz.en.md)

> Отметка: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что возвращает `create`?

- A) Хук хранилища
- B) Компонент
- C) Context
- D) Промис

<details><summary>Ответ</summary>

**A.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `setState({ label: 'y' })` при состоянии `{ n, label }`

- A) Удаляет `n`
- B) Меняет только `label`
- C) Ошибка
- D) Сбрасывает всё

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟡 Найдите ошибку: `useStore((s) => ({ a: s.a, b: s.b }))`

<details><summary>Ответ</summary>

Новый объект каждый раз: бесконечный цикл. Нужен `useShallow`. → [Продвинутая теория](advanced.ru.md)

</details>

## 4. 🟡 Что делает `partialize`?

- A) Выбирает, что сохранять
- B) Делит хранилище
- C) Мемоизирует
- D) Отменяет запись

<details><summary>Ответ</summary>

**A.** → [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🔴 Зачем хранилище на запрос при SSR?

<details><summary>Ответ</summary>

Модульный синглтон общий для всех запросов сервера. → [Экспертная теория](expert.ru.md)

</details>
