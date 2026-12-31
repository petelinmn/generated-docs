---
title: "Квиз: 09 · Надёжность"
lang: ru
track: rest
kind: module
doc: quiz
slug: 09-reliability
part: 2
tags: [rest, idempotency, retries, rate-limiting, long-running-operations]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 09 · Надёжность

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Повтор платежа с тем же ключом и телом даёт:

- A) второй платёж
- B) сохранённый ответ
- C) `422`
- D) `429`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Тот же ключ, другая сумма:

- A) `201`
- B) `409`
- C) `422`
- D) `500`

<details><summary>Ответ</summary>

**C.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает `202`?

<details><summary>Ответ</summary>

Запрос принят, работа ещё не выполнена. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что сообщает `Retry-After: 10`?

<details><summary>Ответ</summary>

Повторить не раньше чем через 10 секунд. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что повторять без изменений с паузой?

- [ ] A) `503`
- [ ] B) `422`
- [ ] C) `429`
- [ ] D) `403`

<details><summary>Ответ</summary>

**A, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Три слоя по три попытки. Сколько запросов дойдёт в худшем случае?

- A) 3
- B) 9
- C) 27
- D) 6

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой алгоритм допускает всплеск при заданной средней скорости?

<details><summary>Ответ</summary>

Token bucket. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```python
if not store.has(key):
    charge(card)
    store.save(key)
```

<details><summary>Ответ</summary>

Два запроса пройдут проверку одновременно; сбой после списания не оставит следа. Ключ занимают атомарно до списания. → [Базовая теория](basics.ru.md)

</details>

## 9. 🔴 Что случится на учебном сервере после запроса с ключом и телом `oops`?

- A) ключ свободен
- B) ключ остаётся занятым
- C) создаётся пустой платёж
- D) сервер завершается

<details><summary>Ответ</summary>

**B.** Следующие повторы получают `409`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Является ли `Idempotency-Key` стандартом?

<details><summary>Ответ</summary>

Нет, это черновик IETF; детали у разных API различаются. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: сервер упал между списанием денег и сохранением результата. Что делать?

<details><summary>Ключевые пункты ответа</summary>

- Запись «выполняется» создана заранее и переживает перезапуск.
- Шлюзу передан ключ, по нему можно узнать исход.
- Фоновая сверка завершает записи.

</details>
