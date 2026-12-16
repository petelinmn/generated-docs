---
title: "Квиз: таблицы и типы данных"
lang: ru
track: oracle
kind: module
doc: quiz
slug: 02-tables-and-data-types
part: 1
tags: [oracle, data-types, null, sequence, identity, constraints, ddl, temporary-table]
status: draft
updated: 2026-12-16
---

# Квиз: таблицы и типы данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что сохранится после `INSERT … VALUES ('')` в столбец `VARCHAR2`?

- A) Строка длины 0, не равная `NULL`
- B) Пробел
- C) Ошибка всегда
- D) `NULL`

<details><summary>Ответ</summary>

**D.** Пустая строка трактуется как `NULL`.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вставится в `NUMBER(5,2)` из значения `123.456`?

- A) `123.46`
- B) `123.456`
- C) `123.45`
- D) Ошибка

<details><summary>Ответ</summary>

**A.** Лишние знаки дробной части округляются.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что хранит тип `DATE`?

- A) Строку
- B) Дату и время до секунды
- C) Только дату
- D) Дату и часовой пояс

<details><summary>Ответ</summary>

**B.** Поэтому сравнение с датой находит только полночь.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что вернёт `'a' || NULL || 'b'`?

- A) Ошибку
- B) `a`
- C) `ab`
- D) `NULL`

<details><summary>Ответ</summary>

**C.** При конкатенации Oracle игнорирует `NULL`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что происходит при `ROLLBACK` после `CREATE TABLE`, выполненного в середине транзакции?

- A) Отменяется всё
- B) Таблица удаляется
- C) Ошибка
- D) Изменения до DDL уже зафиксированы

<details><summary>Ответ</summary>

**D.** DDL делает `COMMIT`.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Почему в ключах из последовательности бывают пропуски?

- A) `NEXTVAL` не откатывается
- B) Это признак порчи данных
- C) Identity пропускает чётные
- D) Так устроен `COMMIT`

<details><summary>Ответ</summary>

**A.** Откат и кэш теряют номера.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Когда проверяется `INITIALLY DEFERRED` ограничение?

- A) Никогда
- B) При `COMMIT`
- C) При каждой строке
- D) Раз в минуту

<details><summary>Ответ</summary>

**B.** Нарушение тогда откатывает всю транзакцию.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Кто видит строки глобальной временной таблицы?

- A) Только DBA
- B) Все после `COMMIT`
- C) Только сеанс, который их вставил
- D) Все сеансы

<details><summary>Ответ</summary>

**C.** Определение общее, данные личные.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 `code VARCHAR2(10)`, в таблице есть `A1`. Что вернёт `WHERE code = 1`?

- A) Ноль строк
- B) Все строки
- C) Только `1`
- D) Ошибку ORA-01722

<details><summary>Ответ</summary>

**D.** Преобразуется столбец, и `A1` не число.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что с `UNIQUE(a, b)` и двумя строками `(1, NULL)`?

- A) Вторая отклоняется
- B) Обе принимаются
- C) Обе отклоняются
- D) Зависит от порядка

<details><summary>Ответ</summary>

**A.** Ключ частично `NULL` сравнивается по заполненной части.
→ [Экспертная](expert.ru.md)

</details>
