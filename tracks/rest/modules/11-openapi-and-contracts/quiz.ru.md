---
title: "Квиз: 11 · OpenAPI и контракт"
lang: ru
track: rest
kind: module
doc: quiz
slug: 11-openapi-and-contracts
part: 3
tags: [rest, openapi, contract, json-schema]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · OpenAPI и контракт

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [Упражнения](exercises.ru.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где описывают адреса?

- A) `info`
- B) `paths`
- C) `components`
- D) `servers`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Для чего `$ref`?

<details><summary>Ответ</summary>

Чтобы ссылаться на общее определение. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что означает design-first?

<details><summary>Ответ</summary>

Сначала описание, потом реализация. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что из этого линтер не найдёт?

- A) ссылку в никуда
- B) отсутствие `operationId`
- C) сервер присылает строку вместо числа
- D) неиспользуемую схему

<details><summary>Ответ</summary>

**C.** Нужен контрактный тест. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `readOnly: true`?

<details><summary>Ответ</summary>

Поле присылает сервер, клиент его не задаёт. → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Выберите проверки, полезные в CI

- [ ] A) линтер
- [ ] B) сравнение с прежним описанием
- [ ] C) контрактные тесты
- [ ] D) ручная правка сгенерированного клиента

<details><summary>Ответ</summary>

**A, B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем «необязательное» отличается от «может быть null»?

<details><summary>Ответ</summary>

Отсутствие поля против значения `null`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку

```yaml
parameters:
  - name: id
    in: path
    schema:
      type: integer
```

<details><summary>Ответ</summary>

Нет `required: true`. → [Базовая теория](basics.ru.md)

</details>

## 9. 🔴 Что делает `security: []` у операции?

<details><summary>Ответ</summary>

Снимает защиту, заданную по умолчанию. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Отклонит ли валидатор по умолчанию неверный `format: email`?

- A) да, всегда
- B) нет, это пометка
- C) только в ответах
- D) только в 3.0

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Открытый вопрос: как не дать описанию разойтись с сервером?

<details><summary>Ключевые пункты ответа</summary>

- Генерация одного из другого.
- Контрактные тесты в CI.
- Проверка запросов и ответов по схеме на стенде.

</details>
