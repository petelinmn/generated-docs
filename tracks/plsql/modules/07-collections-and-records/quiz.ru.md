---
title: "Квиз: коллекции и записи"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 07-collections-and-records
part: 2
tags: [plsql, collection, associative-array, nested-table, varray, record, multiset]
status: draft
updated: 2026-12-16
---

# Квиз: коллекции и записи

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое запись?

- A) Список одного типа
- B) Курсор
- C) Набор полей разных типов
- D) Строка на диске

<details><summary>Ответ</summary>

**C.** Коллекция — один тип, запись — разные.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какая коллекция индексируется строками?

- A) Nested table
- B) `VARRAY`
- C) Никакая
- D) Ассоциативный массив

<details><summary>Ответ</summary>

**D.** Это словарь.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что ограничивает `VARRAY`?

- A) Число элементов
- B) Длину имени
- C) Число сеансов
- D) Тип ключа

<details><summary>Ответ</summary>

**A.** Предел задан в типе.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как узнать число элементов?

- A) `SIZEOF`
- B) `COUNT`
- C) `LENGTH`
- D) `SIZE`

<details><summary>Ответ</summary>

**B.** Метод коллекции.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 После `DELETE(2)` из трёх элементов `COUNT` и `LAST`?

- A) 3 и 3
- B) 3 и 2
- C) 2 и 3
- D) 2 и 2

<details><summary>Ответ</summary>

**C.** Индекс 3 остаётся.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 `EXTEND` неинициализированной nested table?

- A) Создаст элемент
- B) Ничего
- C) `NO_DATA_FOUND`
- D) `COLLECTION_IS_NULL`

<details><summary>Ответ</summary>

**D.** Нужен конструктор.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как использовать коллекцию в `FROM`?

- A) `TABLE(coll)` со схемным типом
- B) `FROM coll`
- C) `SELECT coll`
- D) Никак

<details><summary>Ответ</summary>

**A.** Нужен тип схемы.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что делает присваивание `b := a`?

- A) Ошибка
- B) Копирует коллекцию
- C) Создаёт ссылку
- D) Перемещает

<details><summary>Ответ</summary>

**B.** Изменение `b` не трогает `a`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 `t_ids(1,2) = t_ids(2,1)`?

- A) `NULL`
- B) Ошибка
- C) Истина
- D) Ложь

<details><summary>Ответ</summary>

**C.** Порядок в nested table не учитывается.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 `(1,2,2,3) MULTISET UNION (2,3,4)` даёт…

- A) 1 2 3 4
- B) 2 3
- C) 1
- D) 1 2 2 3 2 3 4

<details><summary>Ответ</summary>

**D.** Дубли сохраняются без `DISTINCT`.
→ [Экспертная](expert.ru.md)

</details>
