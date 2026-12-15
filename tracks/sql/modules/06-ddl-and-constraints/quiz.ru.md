---
title: "Квиз: dDL и ограничения"
lang: ru
track: sql
kind: module
doc: quiz
slug: 06-ddl-and-constraints
part: 1
tags: [ddl, constraints, primary-key, foreign-key, check, data-types, alter-table, identity]
status: draft
updated: 2026-12-15
---

# Квиз: dDL и ограничения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой тип выбрать для денежной суммы?

- A) `double precision`
- B) `numeric(p,s)`
- C) `real`
- D) `text`

<details><summary>Ответ</summary>

**B.** Точный тип без ошибок округления.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 `PRIMARY KEY` — это...

- A) только `NOT NULL`
- B) только `UNIQUE`
- C) `UNIQUE` + `NOT NULL`
- D) индекс без ограничений

<details><summary>Ответ</summary>

**C.** Одна на таблицу.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что произойдёт при `INSERT ... pages = 0` с `CHECK (pages > 0)`?

- A) ошибка, строка не вставлена
- B) строка вставлена
- C) `pages` станет `NULL`
- D) таблица удалится

<details><summary>Ответ</summary>

**A.** Проверено.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает внешний ключ по умолчанию при удалении родителя со ссылками?

- A) каскадно удаляет
- B) обнуляет ссылки
- C) игнорирует
- D) отказывает с ошибкой

<details><summary>Ответ</summary>

**D.** `NO ACTION`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟢 Что делает `DROP TABLE IF EXISTS x`, если `x` нет?

- A) ошибка
- B) уведомление и продолжение
- C) создаёт `x`
- D) удаляет всю базу

<details><summary>Ответ</summary>

**B.** Безопасно для повторного запуска.
→ [Базовая](basics.ru.md)

</details>

## 6. 🟡 Пройдёт ли `(NULL, 1)` через `CHECK (a < b)`?

- A) нет, всегда ошибка
- B) нет, если `b` не `NULL`
- C) да, условие даёт `NULL`
- D) только в транзакции

<details><summary>Ответ</summary>

**C.** `CHECK` отвергает только ложь.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как разрешить в `UNIQUE (a,b)` только одну `(1, NULL)`?

- A) `NULLS NOT DISTINCT`
- B) `NOT NULL` без `UNIQUE`
- C) `DEFERRABLE`
- D) `CHECK`

<details><summary>Ответ</summary>

**A.** PostgreSQL 15+.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Зачем `NOT VALID`?

- A) отключить ограничение навсегда
- B) ускорить `SELECT`
- C) переименовать
- D) добавить ограничение без проверки старых строк

<details><summary>Ответ</summary>

**D.** Потом `VALIDATE CONSTRAINT`.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что даёт `DEFERRABLE INITIALLY DEFERRED`?

- A) ускоряет вставку
- B) проверка в `COMMIT`
- C) запрещает транзакции
- D) удаляет индекс

<details><summary>Ответ</summary>

**B.** Дочерняя строка до родительской.
→ [Продвинутая](advanced.ru.md)

</details>

## 10. 🟡 Что получит следующая автогенерированная строка после ручной вставки `id=10` в `BY DEFAULT` identity?

- A) 11
- B) 10
- C) 1
- D) ошибку

<details><summary>Ответ</summary>

**C.** Последовательность не знает о ручном значении.
→ [Продвинутая](advanced.ru.md)

</details>

## 11. 🔴 Что создаёт PostgreSQL автоматически для `PRIMARY KEY`/`UNIQUE`?

- A) триггер
- B) таблицу
- C) представление
- D) уникальный B-tree индекс

<details><summary>Ответ</summary>

**D.** А для внешнего ключа индекс не создаётся.
→ [Экспертная](expert.ru.md)

</details>

## 12. 🔴 Откатывается ли `ALTER TABLE` внутри транзакции в PostgreSQL?

- A) да, DDL транзакционный
- B) нет, всегда фиксируется
- C) только `DROP`
- D) только в `SERIALIZABLE`

<details><summary>Ответ</summary>

**A.** Проверено: после `ROLLBACK` столбца нет.
→ [Экспертная](expert.ru.md)

</details>
