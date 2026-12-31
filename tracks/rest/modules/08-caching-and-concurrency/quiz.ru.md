---
title: "Квиз: 08 · Кэширование и конкурентность"
lang: ru
track: rest
kind: module
doc: quiz
slug: 08-caching-and-concurrency
part: 2
tags: [rest, http-caching, etag, conditional-requests, optimistic-locking]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 08 · Кэширование и конкурентность

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что означает `max-age=60`?

- A) запрос длится не дольше 60 секунд
- B) копия свежая 60 секунд
- C) ресурс удалят через 60 секунд
- D) повтор через 60 секунд

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что содержит тело ответа `304`?

<details><summary>Ответ</summary>

Ничего: клиент использует свою копию. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `PUT` с устаревшим `If-Match` даёт:

- A) `304`
- B) `400`
- C) `412`
- D) `428`

<details><summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Когда сервер отвечает `428`?

<details><summary>Ответ</summary>

Когда обязательное условие не прислано. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Какая директива запрещает хранить ответ?

- A) `no-cache`
- B) `no-store`
- C) `private`
- D) `max-age=0`

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Ответ зависит от `Accept-Language`. Что добавить?

<details><summary>Ответ</summary>

`Vary: Accept-Language`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Выберите верное о `PUT`, прошедшем через кэш

- [ ] A) кэш отбрасывает копию этого адреса
- [ ] B) все кэши мира узнают об изменении
- [ ] C) копия списка не обязана сброситься
- [ ] D) `PUT` кэшируется

<details><summary>Ответ</summary>

**A, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```python
if request.headers["If-Match"] == etag(load(id)):
    save(id, request.body)  # several workers run this
```

<details><summary>Ответ</summary>

Между проверкой и записью может пройти другой запрос. Нужна блокировка или `UPDATE ... WHERE version = ?`. → [Базовая теория](basics.ru.md)

</details>

## 9. 🔴 Что ответит учебный сервер на `If-None-Match: W/"5c4e55cb"`, если метка `"5c4e55cb"`?

- A) `304`, как требует RFC
- B) `200`, из-за сравнения строк
- C) `412`
- D) `400`

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Почему прокси со сжатием может сломать запись с `If-Match`?

<details><summary>Ответ</summary>

Он делает метку слабой, а `If-Match` требует сильного совпадения. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: что делать, если один товар постоянно правят десятки процессов и все получают `412`?

<details><summary>Ключевые пункты ответа</summary>

- Заменить перезапись действиями: «уменьшить остаток на 2».
- Разделить ресурс по частоте изменений.
- Повторы с паузой и ограничением числа.

</details>
