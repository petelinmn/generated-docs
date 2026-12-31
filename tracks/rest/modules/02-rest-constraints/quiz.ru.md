---
title: "Квиз: 02 · Ограничения REST"
lang: ru
track: rest
kind: module
doc: quiz
slug: 02-rest-constraints
part: 1
tags: [rest, statelessness, http-caching, hateoas, richardson-maturity-model]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 02 · Ограничения REST

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 REST — это

- A) протокол поверх HTTP
- B) архитектурный стиль
- C) формат JSON
- D) библиотека

<details><summary>Ответ</summary>

**B.** Это набор ограничений; протоколом остаётся HTTP, формат не задан. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что нарушает отсутствие состояния?

- A) заказ хранится в базе
- B) сервер помнит в памяти, что клиент перешёл к оплате
- C) запрос несёт токен
- D) ответ кэшируется

<details><summary>Ответ</summary>

**B.** Это состояние сеанса. Заказ в базе — состояние ресурса. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает max-age=60?

- A) запрос должен уложиться в 60 секунд
- B) ответ свежий 60 секунд
- C) сеанс длится 60 секунд
- D) повторить через 60 секунд

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что вернёт сервер?

```bash
curl -i http://127.0.0.1:8765/products/1 -H 'If-None-Match: "e0189dc13bfd"'
```

<details><summary>Ответ</summary>

```text
HTTP/1.1 304 Not Modified
```

Метка совпадает с текущей, тело не передаётся. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какая директива запрещает сохранять ответ?

- A) `no-cache`
- B) `no-store`
- C) `private`
- D) `max-age=0`

<details><summary>Ответ</summary>

**B.** `no-cache` и `max-age=0` требуют проверки, `private` ограничивает круг кэшей. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Ответ зависит от Accept-Language. Что добавить?

- A) `Vary: Accept-Language`
- B) `Allow: Accept-Language`
- C) `Cache-Control: language`
- D) ничего

<details><summary>Ответ</summary>

**A.** Иначе кэш отдаст копию на другом языке. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Уровень 2 модели Ричардсона — это

- A) один адрес
- B) только ресурсы
- C) ресурсы, методы и коды HTTP
- D) ссылки в ответах

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Выберите верные утверждения

- [ ] A) ссылки избавляют сервер от проверки прав
- [ ] B) ссылки позволяют клиенту не дублировать правила переходов
- [ ] C) без `Cache-Control` ответ никогда не кэшируется
- [ ] D) `private` не даёт общим кэшам хранить ответ

<details><summary>Ответ</summary>

**B, D.** Сервер проверяет всё сам, а кэш вправе применять эвристику. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Найдите ошибку

```text
GET /orders/7 -> Cache-Control: public, max-age=300
```

<details><summary>Ответ</summary>

Заказ персональный: общий кэш может отдать его другому пользователю. Нужно `private` или `no-store`. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Какое сравнение меток использует If-None-Match?

- A) слабое, допускает список
- B) только сильное
- C) побайтовое сравнение тел
- D) по дате

<details><summary>Ответ</summary>

**A.** Сильное сравнение требуется для `If-Match`. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: почему после POST список заказов может остаться старым в кэше?

<details><summary>Ключевые пункты ответа</summary>

- Кэш на пути выбрасывает копию только того URI, на который пришёл небезопасный запрос.
- Список имеет другой URI.
- Помогают короткий срок свежести или обязательная проверка.

</details>
