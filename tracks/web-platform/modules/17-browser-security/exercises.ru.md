---
title: "Упражнения: Безопасность в браузере"
lang: ru
track: web-platform
kind: module
doc: exercises
slug: 17-browser-security
part: 3
tags: [web-platform, security, same-origin-policy, cors, csp, xss, cookies]
versions: "Fetch, CSP Level 3; Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Упражнения: Безопасность в браузере

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Безопасный список

**Задача:** вывести массив отзывов без `innerHTML`.

**Ожидаемый результат:** теги видны как текст.

<details><summary>Подсказка</summary>

`replaceChildren`.

</details>

<details><summary>Решение</summary>

```js
list.replaceChildren(...reviews.map(r => Object.assign(document.createElement('li'), { textContent: r })));
```

</details>

## 2. 🟡 Проверка ссылки

**Задача:** пропускать только `http` и `https` в адресе сайта пользователя.

**Ожидаемый результат:** `javascript:` отклоняется.

<details><summary>Подсказка</summary>

Класс `URL`.

</details>

<details><summary>Решение</summary>

```js
function safeUrl(value) {
  try {
    const url = new URL(value, location.href);
    return ['http:', 'https:'].includes(url.protocol) ? url.href : null;
  } catch { return null; }
}
```

</details>

## 3. 🔴 CORS со списком

**Задача:** разрешить два источника с cookie.

**Ожидаемый результат:** другие не получают заголовков; кэш различает источники.

<details><summary>Подсказка</summary>

`Vary`.

</details>

<details><summary>Решение</summary>

```js
const ALLOWED = new Set(['https://shop.example', 'https://admin.example']);
function cors(req, res) {
  res.setHeader('Vary', 'Origin');
  if (!ALLOWED.has(req.headers.origin)) return;
  res.setHeader('Access-Control-Allow-Origin', req.headers.origin);
  res.setHeader('Access-Control-Allow-Credentials', 'true');
}
```

</details>
