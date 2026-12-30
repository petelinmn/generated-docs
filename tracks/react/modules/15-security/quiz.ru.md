---
title: "Квиз: Безопасность React-приложения"
lang: ru
track: react
kind: module
doc: quiz
slug: 15-security
part: 3
tags: [react, security, xss, sanitization, server-functions]
versions: "React 19.3, DOMPurify 3.5"
status: draft
updated: 2026-12-29
---

# Квиз: Безопасность React-приложения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выведет `renderToStaticMarkup(<p>{'<b>x</b>'}</p>)`?

<details><summary>Ответ</summary>

```text
<p>&lt;b&gt;x&lt;/b&gt;</p>
```

→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что отключает экранирование?

- A) `className`
- B) `dangerouslySetInnerHTML`
- C) `key`
- D) `title`

<details><summary>Ответ</summary>

**B.**

</details>

## 3. 🟢 Как безопасно вывести ссылку из профиля?

<details><summary>Ответ</summary>

Разобрать через `new URL` и разрешить только `http:` и `https:`.

</details>

## 4. 🟢 Найдите ошибку: `const KEY = import.meta.env.VITE_PAYMENT_SECRET`

<details><summary>Ответ</summary>

Секрет попадёт в бандл.

</details>

## 5. 🟡 Что выведет `<div {...JSON.parse('{"dangerouslySetInnerHTML":{"__html":"<i>x</i>"}}')} />`?

<details><summary>Ответ</summary>

```text
<div><i>x</i></div>
```

→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите верное

- [ ] A) `HttpOnly` cookie недоступна скрипту.
- [ ] B) `localStorage` защищён от XSS.
- [ ] C) `'use server'` делает функцию публичной точкой входа.
- [ ] D) `JSON.stringify` безопасен внутри `<script>`.

<details><summary>Ответ</summary>

**A, C.**

</details>

## 7. 🟡 Почему очистка заменой `<script>` не работает?

<details><summary>Ответ</summary>

Код выполняют и атрибуты-обработчики, и ссылки.

</details>

## 8. 🟡 Что должна проверить Server Function?

<details><summary>Ключевые пункты ответа</summary>

- кто вызывает;
- типы аргументов;
- право на конкретный объект.

</details>

## 9. 🔴 Куда ведёт `new URL('//evil.example', 'https://shop.example')`?

<details><summary>Ответ</summary>

На `https://evil.example/`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему объект из JSON не станет элементом React?

<details><summary>Ответ</summary>

У элемента есть `$$typeof` со значением-символом, которого JSON выразить не может.

</details>
