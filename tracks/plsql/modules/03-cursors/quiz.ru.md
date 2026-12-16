---
title: "Квиз: курсоры"
lang: ru
track: plsql
kind: module
doc: quiz
slug: 03-cursors
part: 1
tags: [plsql, cursor, cursor-for-loop, ref-cursor, for-update, open-cursors, code-review]
status: draft
updated: 2026-12-16
---

# Квиз: курсоры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает `FOR r IN (SELECT …)`?

- A) Копирует таблицу
- B) Блокирует строки
- C) Сам открывает, читает и закрывает курсор
- D) Только объявляет курсор

<details><summary>Ответ</summary>

**C.** Это неявный курсорный цикл.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Где ставить `EXIT WHEN c%NOTFOUND`?

- A) Перед `OPEN`
- B) После обработки
- C) После `CLOSE`
- D) Сразу после `FETCH`

<details><summary>Ответ</summary>

**D.** Иначе обработается старая строка.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что показывает `c%ROWCOUNT`?

- A) Число уже прочитанных строк
- B) Число строк в таблице
- C) Размер пачки
- D) Число столбцов

<details><summary>Ответ</summary>

**A.** Растёт с каждой выборкой.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как вернуть набор строк из функции клиенту?

- A) `COMMIT`
- B) `SYS_REFCURSOR`
- C) `DBMS_OUTPUT`
- D) `%ROWTYPE`

<details><summary>Ответ</summary>

**B.** Переменная курсора передаёт открытый результат.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что в переменной после `FETCH`, не нашедшего строку?

- A) 0
- B) Мусор
- C) Предыдущее значение
- D) `NULL`

<details><summary>Ответ</summary>

**C.** Переменная не меняется.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Видит ли курсор строку, вставленную после `OPEN`?

- A) Да
- B) Только при `FOR UPDATE`
- C) Только после `COMMIT`
- D) Нет

<details><summary>Ответ</summary>

**D.** Снимок на момент открытия.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Повторный `OPEN` открытого явного курсора даёт…

- A) `CURSOR_ALREADY_OPEN`
- B) Ничего
- C) `NO_DATA_FOUND`
- D) Перезапуск чтения

<details><summary>Ответ</summary>

**A.** ORA-06511.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что значит ORA-01000?

- A) Неверный пароль
- B) Слишком много открытых курсоров
- C) Нет данных
- D) Deadlock

<details><summary>Ответ</summary>

**B.** Обычно утечка.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Сколько примерно обращений за 1000 строк делает цикл `FOR` при уровне оптимизации 2?

- A) 1
- B) 500
- C) Около 10
- D) 1000

<details><summary>Ответ</summary>

**C.** Читает по 100 строк.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чему равен `SQL%ROWCOUNT` после `COMMIT`?

- A) Числу зафиксированных строк
- B) `NULL`
- C) 1
- D) 0

<details><summary>Ответ</summary>

**D.** Атрибут описывает последний SQL-оператор.
→ [Экспертная](expert.ru.md)

</details>
