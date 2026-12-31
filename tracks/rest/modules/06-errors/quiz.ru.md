---
title: "Квиз: 06 · Ошибки"
lang: ru
track: rest
kind: module
doc: quiz
slug: 06-errors
part: 2
tags: [rest, problem-details, validation, error-handling]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 06 · Ошибки

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Тип содержимого Problem Details:

- A) `application/json`
- B) `application/problem+json`
- C) `text/error`
- D) `application/error+json`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 По какому полю ветвится клиент?

- A) `detail`
- B) `title`
- C) `type`
- D) `instance`

<details><summary>Ответ</summary>

**C.** Оно устойчиво; тексты могут меняться. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что ответит учебный сервер на новом запуске?

```bash
curl -i -X POST http://127.0.0.1:8765/orders -d '{"product": "sencha", "quantity": 4}'
```

<details><summary>Ответ</summary>

```text
HTTP/1.1 409 Conflict
```

Тип `out-of-stock`, `available` равно 3. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Тело запроса — незаконченный JSON. Код?

- A) `400`
- B) `409`
- C) `422`
- D) `500`

<details><summary>Ответ</summary>

**A.** Тело нельзя разобрать. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что уместно в ответе 500?

- A) трассировка
- B) текст SQL
- C) идентификатор для поиска в журнале
- D) версия сервера

<details><summary>Ответ</summary>

**C.** Остальное раскрывает устройство системы. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Выберите ответы, после которых уместен повтор с паузой

- [ ] A) `429`
- [ ] B) `503`
- [ ] C) `422`
- [ ] D) `404`

<details><summary>Ответ</summary>

**A, B.** Остальные не изменятся без нового запроса. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Когда заводить новый type?

<details><summary>Ответ</summary>

Когда клиенту нужно вести себя иначе. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что делает клиент с незнакомым расширением?

- A) падает
- B) игнорирует
- C) повторяет запрос
- D) считает успехом

<details><summary>Ответ</summary>

**B.** Так требует RFC 9457. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Найдите ошибку

```python
if body.get("sku") not in catalogue:  # catalogue is a dict
    return problem(422)
```

<details><summary>Ответ</summary>

Если `sku` — список или объект, будет `TypeError` и `500`. Сначала проверьте тип. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что означает type, равный about:blank?

<details><summary>Ответ</summary>

Проблема не описывает ничего сверх кода статуса. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: почему ошибки приходят в разном формате, хотя обработчик один?

<details><summary>Ключевые пункты ответа</summary>

- Часть ответов формируют фреймворк, прокси или шлюз.
- Они не проходят через обработчик приложения.
- Нужно настроить каждый слой и проверить клиента на чужой `Content-Type`.

</details>
