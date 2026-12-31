---
title: "Квиз: 10 · Безопасность"
lang: ru
track: django
kind: module
doc: quiz
slug: 10-security
part: 2
tags: [django, web-security, csrf, xss, content-security-policy, sql-injection]
versions: "Django 6.1; Python 3.12+"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Безопасность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что из этого откроет XSS?

- A) `{{ note }}`
- B) `{{ note|safe }}`
- C) `format_html("<b>{}</b>", note)`
- D) `{{ note|upper }}`

<details>
<summary>Ответ</summary>


**B.** Остальные варианты экранируют. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Почему f-строка в SQL опасна?

<details>
<summary>Ответ</summary>


Значение становится частью команды. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что получит форма без токена?

<details>
<summary>Ответ</summary>


`403 Forbidden`. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Защитит ли экранирование от `href="javascript:…"`?

<details>
<summary>Ответ</summary>


Нет, схему ссылки проверяют отдельно. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Можно ли удалять заказ по `GET`?

<details>
<summary>Ответ</summary>


Нет: CSRF для него не проверяется. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что делает nonce в CSP?

<details>
<summary>Ответ</summary>


Разрешает только встроенные сценарии с этим одноразовым значением. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Безопасен ли `next=//evil.example/`?

<details>
<summary>Ответ</summary>


Нет, это адрес чужого сайта; проверяет `url_has_allowed_host_and_scheme`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Зачем `salt` в подписи?

<details>
<summary>Ответ</summary>


Чтобы значение для одной цели не подошло для другой. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 После включения `SECURE_SSL_REDIRECT` за прокси страница бесконечно перенаправляет. Почему?

<details>
<summary>Ответ</summary>


Django видит HTTP от прокси; нужен `SECURE_PROXY_SSL_HEADER`. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасен `order_by` с параметром из адреса?

<details>
<summary>Ответ</summary>


Порядок строк раскрывает скрытые поля, даже связанных таблиц. → [Экспертная теория](expert.ru.md)


</details>
