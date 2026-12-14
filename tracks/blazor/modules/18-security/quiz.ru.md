---
title: "Квиз: безопасность Blazor"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 18-security
part: 3
tags: [blazor, security, xss, csrf, content-security-policy, authorization]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Квиз: безопасность Blazor

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что выведет `@text`, если `text` равен `<b>hi</b>`?

<details><summary>Ответ</summary>

Сами символы `<b>hi</b>`, а не жирный текст. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 А `@((MarkupString)text)`?

<details><summary>Ответ</summary>

Жирное `hi`: строка станет разметкой. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что из этого доверенное? A. Параметр URL B. Память сервера C. Аргумент вызова из JavaScript

<details><summary>Ответ</summary>

B. Остальное приходит от клиента. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где хранить строку подключения?

<details><summary>Ответ</summary>

На сервере: переменные окружения или хранилище секретов. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Найдите ошибку: `<a href="@profile.Website">`.

<details><summary>Ответ</summary>

Схема не проверена: возможен `javascript:`. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Почему не связывать `EditForm` с сущностью базы?

<details><summary>Ответ</summary>

Можно заполнить лишние поля (overposting). → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какие адреса возврата безопасны? (несколько) A. `/orders` B. `//evil.example` C. `/\evil.example`

<details><summary>Ответ</summary>

Только A: остальные браузер может понять как другой хост. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Что нужно `ImportMap` при строгой CSP?

<details><summary>Ответ</summary>

Nonce или хеш. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Какой заголовок Blazor Web App с серверным режимом отправляет сам?

<details><summary>Ответ</summary>

`Content-Security-Policy: frame-ancestors 'self'`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 С чего начать внедрение CSP?

<details><summary>Ответ</summary>

С `Content-Security-Policy-Report-Only`. → [Экспертная теория](expert.ru.md)

</details>
