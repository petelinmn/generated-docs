---
title: "Упражнения: Безопасность React-приложения"
lang: ru
track: react
kind: module
doc: exercises
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Упражнения: Безопасность React-приложения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Безопасный URL

**Задача:** функция, пропускающая только `http` и `https`.

**Ожидаемый результат:** `javascript:alert(1)` → `undefined`.

<details><summary>Подсказка</summary>

`new URL(value, base).protocol`.

</details>

<details><summary>Решение</summary>

```ts
function safeUrl(value: string): string | undefined {
  try {
    const url = new URL(value, 'https://teashop.example');
    return ['http:', 'https:'].includes(url.protocol) ? url.href : undefined;
  } catch {
    return undefined;
  }
}
```

Разрешающий список вместо запрещающего.

</details>

## 2. 🟡 Сериализация состояния

**Задача:** функция `toScriptJson`, безопасная для вставки в `<script>`.

**Ожидаемый результат:** в результате нет символа `<`, а `JSON.parse` даёт исходный объект.

<details><summary>Подсказка</summary>

Замените `<` на `\u003c`.

</details>

<details><summary>Решение</summary>

```ts
const toScriptJson = (value: unknown) => JSON.stringify(value).replace(/</g, '\\u003c');
```

Escape внутри строки JSON означает тот же символ.

</details>

## 3. 🔴 Перенаправление после входа

**Задача:** принять `?next=` и вернуть путь только своего сайта.

**Ожидаемый результат:** `//evil.example` → `/`.

<details><summary>Подсказка</summary>

Сравните `origin`.

</details>

<details><summary>Решение</summary>

```ts
function nextPath(next: string, origin = 'https://teashop.example'): string {
  try {
    const url = new URL(next, origin);
    return url.origin === origin ? url.pathname + url.search : '/';
  } catch {
    return '/';
  }
}
```

Проверяется результат разбора, а не начало строки.

</details>
