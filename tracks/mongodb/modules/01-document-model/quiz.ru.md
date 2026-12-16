---
title: "Квиз: документная модель"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
status: draft
updated: 2026-12-16
---

# Квиз: документная модель

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что соответствует строке таблицы?

- A) Документ
- B) Коллекция
- C) База
- D) Индекс

<details><summary>Ответ</summary>

**A.** Один объект.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что будет, если не указать `_id`?

- A) Будет 0
- B) Добавится `ObjectId`
- C) Ошибка
- D) Поле останется пустым

<details><summary>Ответ</summary>

**B.** Его создаёт драйвер или сервер.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Могут ли документы коллекции различаться полями?

- A) Только с индексом
- B) Только в Atlas
- C) Да
- D) Нет

<details><summary>Ответ</summary>

**C.** Схема гибкая.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Формат хранения?

- A) XML
- B) CSV
- C) Parquet
- D) BSON

<details><summary>Ответ</summary>

**D.** Двоичный JSON с типами.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Код ошибки дубликата ключа?

- A) 11000
- B) 404
- C) 1
- D) 50

<details><summary>Ответ</summary>

**A.** E11000.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Тип для денег?

- A) `bool`
- B) `decimal`
- C) `double`
- D) `string`

<details><summary>Ответ</summary>

**B.** Точная десятичная арифметика.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что найдёт `{x: null}`?

- A) Только отсутствующие
- B) Ничего
- C) Где `x` равно null или отсутствует
- D) Только null

<details><summary>Ответ</summary>

**C.** Различает `$exists`.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что в первых 4 байтах ObjectId?

- A) Имя базы
- B) Счётчик
- C) IP
- D) Время

<details><summary>Ответ</summary>

**D.** Секунды с 1970.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Равны ли `{a:1,b:2}` и `{b:2,a:1}` как значения?

- A) Нет
- B) Да
- C) Только с индексом
- D) Только в `$in`

<details><summary>Ответ</summary>

**A.** Порядок полей учитывается.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Максимальный размер документа?

- A) Не ограничен
- B) 16 МиБ
- C) 1 МиБ
- D) 4 ГиБ

<details><summary>Ответ</summary>

**B.** Жёсткий предел.
→ [Экспертная](expert.ru.md)

</details>
