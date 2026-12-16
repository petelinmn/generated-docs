---
title: "Квиз: запросы"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 03-querying
part: 1
tags: [mongodb, querying, elemmatch, pagination, projection]
status: draft
updated: 2026-12-16
---

# Квиз: запросы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как выразить «между 50 и 100»?

- A) `{$between: [50,100]}`
- B) `{total: 50..100}`
- C) `{total: {$gt: 50, $lt: 100}}`
- D) `{total: [50,100]}`

<details><summary>Ответ</summary>

**C.** Два оператора в одном документе.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что означает `$in`?

- A) Внутри массива документов
- B) Индекс
- C) Вставка
- D) Значение из списка

<details><summary>Ответ</summary>

**D.** Аналог SQL IN.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Найдёт ли `{tags: "a"}` массив `["a","b"]`?

- A) Да
- B) Нет
- C) Только с `$all`
- D) Только с индексом

<details><summary>Ответ</summary>

**A.** Сравнение с элементами.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Зачем `_id` в сортировке?

- A) Проекция
- B) Однозначный порядок
- C) Скорость всегда
- D) Требование синтаксиса

<details><summary>Ответ</summary>

**B.** Равные значения упорядочены.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Почему документ 5 нашёлся?

- A) Нет индекса
- B) Regex
- C) Условия выполнили разные элементы
- D) Ошибка сервера

<details><summary>Ответ</summary>

**C.** Нужен `$elemMatch`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что ищет `{items: {$size: 0}}`?

- A) Отсутствующее поле
- B) Null
- C) Нули
- D) Пустые массивы

<details><summary>Ответ</summary>

**D.** Ровно ноль элементов.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Почему keyset лучше `skip`?

- A) Не читает пропущенное
- B) Меньше памяти клиента всегда
- C) Не требует сортировки
- D) Выполняется в клиенте

<details><summary>Ответ</summary>

**A.** Использует индекс.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает `batchSize(2)`?

- A) Страницы
- B) Задаёт размер пачки курсора
- C) Лимит результата
- D) Число потоков

<details><summary>Ответ</summary>

**B.** Результат не урезает.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Является ли чтение курсором снимком?

- A) Только с sort
- B) Только с limit
- C) Нет по умолчанию
- D) Да всегда

<details><summary>Ответ</summary>

**C.** Возможны изменения между пачками.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем опасна подстановка объекта из запроса пользователя?

- A) SQL-инъекция
- B) Ничем
- C) Только медленно
- D) Инъекция операторов

<details><summary>Ответ</summary>

**D.** `{$ne: null}` обходит проверку.
→ [Экспертная](expert.ru.md)

</details>
