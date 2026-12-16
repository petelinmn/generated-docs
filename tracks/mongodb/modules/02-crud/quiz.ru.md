---
title: "Квиз: cRUD"
lang: ru
track: mongodb
kind: module
doc: quiz
slug: 02-crud
part: 1
tags: [mongodb, crud, update-operators, upsert, atomicity]
status: draft
updated: 2026-12-16
---

# Квиз: cRUD

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как увеличить поле на 1?

- A) `$set`
- B) `$push`
- C) `$add`
- D) `$inc`

<details><summary>Ответ</summary>

**D.** Атомарный инкремент.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что добавляет в массив?

- A) `$push`
- B) `$inc`
- C) `$unset`
- D) `$rename`

<details><summary>Ответ</summary>

**A.** Или `$addToSet`.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Второй аргумент `find`?

- A) Индекс
- B) Проекция
- C) Сортировка
- D) Лимит

<details><summary>Ответ</summary>

**B.** Какие поля вернуть.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что удалит `deleteMany({})`?

- A) Один
- B) Коллекцию с индексами
- C) Все документы
- D) Ничего

<details><summary>Ответ</summary>

**C.** Пустой фильтр совпадает со всеми.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что делает `$setOnInsert`?

- A) Всегда задаёт поле
- B) Удаляет поле
- C) Переименовывает
- D) Действует только при вставке upsert

<details><summary>Ответ</summary>

**D.** Удобно для дат создания.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что стало с `age` после `replaceOne`?

- A) Исчезло
- B) Осталось
- C) Стало null
- D) Стало 0

<details><summary>Ответ</summary>

**A.** Документ заменён целиком.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Второй `sell()` вернёт?

- A) Тот же документ
- B) `null`
- C) Отрицательный остаток
- D) Ошибку

<details><summary>Ответ</summary>

**B.** Условие не выполнено.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сколько вставится при `ordered: true` и дубликате вторым?

- A) Три
- B) Ноль
- C) Один
- D) Два

<details><summary>Ответ</summary>

**C.** Остановка на ошибке.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что видит читатель во время `updateMany`?

- A) Только всё или ничего
- B) Ошибку
- C) Старые всегда
- D) Часть изменений

<details><summary>Ответ</summary>

**D.** Атомарность по документу.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Зачем уникальный индекс при upsert?

- A) Не вставить дубликат при гонке
- B) Ускорить запись
- C) Для проекции
- D) Для сортировки

<details><summary>Ответ</summary>

**A.** Сервер обнаружит конфликт.
→ [Экспертная](expert.ru.md)

</details>
