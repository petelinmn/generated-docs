---
title: "Квиз: 05 · Представления"
lang: ru
track: rest
kind: module
doc: quiz
slug: 05-representations
part: 1
tags: [rest, content-negotiation, json, media-types]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 05 · Представления

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Каким заголовком клиент просит формат ответа?

- A) `Content-Type`
- B) `Accept`
- C) `Allow`
- D) `Vary`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сервер не умеет отдать XML. Код?

- A) `404`
- B) `406`
- C) `415`
- D) `501`

<details><summary>Ответ</summary>

**B.** `415` — о теле запроса. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет этот код?

```javascript
console.log(JSON.parse('{"id": 9007199254740993}').id);
```

<details><summary>Ответ</summary>

```text
9007199254740992
```

Целое больше 2^53 − 1 не хранится точно. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Лучшая запись суммы:

- A) `1290.00`
- B) `"1290 руб."`
- C) `{"amount": "1290.00", "currency": "RUB"}`
- D) `{"amount": 1290.0000001}`

<details><summary>Ответ</summary>

**C.** Точное значение и валюта. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что значит Accept: text/csv;q=0, */*?

- A) только CSV
- B) всё, кроме CSV
- C) ничего
- D) CSV в приоритете

<details><summary>Ответ</summary>

**B.** Конкретный диапазон с `q=0` исключает формат. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какие изменения ломают клиентов?

- [ ] A) число стало строкой
- [ ] B) добавлено новое необязательное поле
- [ ] C) массив верхнего уровня заменён объектом
- [ ] D) переименовано поле

<details><summary>Ответ</summary>

**A, C, D.** Новое поле клиенты должны игнорировать. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Зачем Vary: Accept-Language?

<details><summary>Ответ</summary>

Чтобы кэш не отдал ответ на одном языке клиенту, просившему другой. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что меняет Content-Encoding: br?

- A) тип содержимого
- B) сжатие передаваемых байтов
- C) язык
- D) кодировку символов

<details><summary>Ответ</summary>

**B.** `Content-Type` остаётся прежним. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Что выведет Python?

```python
import json
print(json.dumps(float("nan")))
```

<details><summary>Ответ</summary>

```text
NaN
```

Результат не является JSON; нужен `allow_nan=False`. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Чем опасны повторяющиеся ключи?

<details><summary>Ответ</summary>

Разные разборщики берут разные значения, и проверку на шлюзе можно обойти. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: когда добавлять второй формат?

<details><summary>Ключевые пункты ответа</summary>

- Есть реальный потребитель.
- Формат покрыт тестами.
- Решено, что делать с вложенностью и с `406`.

</details>
