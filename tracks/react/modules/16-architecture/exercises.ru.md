---
title: "Упражнения: Архитектура приложения"
lang: ru
track: react
kind: module
doc: exercises
slug: 16-architecture
part: 3
tags: [react, architecture, feature-folders, dependency-injection, error-boundary]
versions: "React 19.3"
status: draft
updated: 2026-12-29
---

# Упражнения: Архитектура приложения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Вынести расчёт

**Задача:** функция `itemCount`, считающая штуки в корзине.

**Ожидаемый результат:** для количеств 2 и 1 — `3`.

<details><summary>Подсказка</summary>

`reduce`.

</details>

<details><summary>Решение</summary>

```ts
const itemCount = (lines: { quantity: number }[]) => lines.reduce((n, line) => n + line.quantity, 0);
```

Не зависит от React.

</details>

## 2. 🟡 Подмена API

**Задача:** дать компоненту источник названий товаров через context.

**Ожидаемый результат:** с поддельным API выводится `<h1>Fake tea #7</h1>`.

<details><summary>Подсказка</summary>

`createContext` и хук с проверкой.

</details>

<details><summary>Решение</summary>

Решение — код из раздела «Подмена зависимостей» [продвинутой теории](advanced.ru.md). Ключевая идея: компонент зависит от типа `Api`, а не от конкретной реализации.

</details>

## 3. 🔴 Редьюсер корзины

**Задача:** чистый редьюсер с действиями `add` и `remove`.

**Ожидаемый результат:** два `add` одного товара дают количество 2.

<details><summary>Подсказка</summary>

Не мутируйте массив.

</details>

<details><summary>Решение</summary>

```ts
type Line = { id: number; quantity: number };
type Action = { type: 'add' | 'remove'; id: number };

function cartReducer(lines: Line[], { type, id }: Action): Line[] {
  if (type === 'remove') return lines.filter((l) => l.id !== id);
  return lines.some((l) => l.id === id)
    ? lines.map((l) => (l.id === id ? { ...l, quantity: l.quantity + 1 } : l))
    : [...lines, { id, quantity: 1 }];
}
```

Редьюсер тестируется без рендера.

</details>
