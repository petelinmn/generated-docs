---
title: "Квиз: секционирование"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: секционирование

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает уровень: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Секция объявлена `FROM ('2026-01-01') TO ('2026-02-01')`. Куда попадёт `2026-02-01`?

- A) В эту секцию
- B) Не в эту: верхняя граница исключается
- C) В обе
- D) Всегда в `DEFAULT`

<details><summary>Ответ</summary>

**B.** Нужна секция, начинающаяся с `2026-02-01`; в `DEFAULT` строка уйдёт, только если такой секции нет, а `DEFAULT` создана.

→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой первичный ключ допустим при `PARTITION BY RANGE (created_at)`?

- A) `(id)`
- B) `(id, created_at)`
- C) `(kind)`
- D) Никакой

<details><summary>Ответ</summary>

**B.** Ключ обязан включать все столбцы секционирования. A и C их не содержат.

→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Какое условие позволит отсечь секции?

- A) `date_trunc('month', created_at) = ...`
- B) `created_at >= ... AND created_at < ...`
- C) `kind = 'click'`
- D) `id = 5`

<details><summary>Ответ</summary>

**B.** Условие на сам ключ. В A ключ спрятан в функцию, C и D не касаются ключа.

→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что произойдёт при вставке строки без подходящей секции и без `DEFAULT`?

- A) Секция создастся сама
- B) Строка ляжет в родителя
- C) Ошибка
- D) Строка молча отброшена

<details><summary>Ответ</summary>

**C.** Родитель строк не хранит, автоматического создания секций нет.

→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Самый дешёвый способ удалить целый старый месяц?

- A) `DELETE` по диапазону
- B) `DROP TABLE` секции
- C) `VACUUM FULL`
- D) `UPDATE` ключа

<details><summary>Ответ</summary>

**B.** Это операция над каталогом. `DELETE` оставляет мёртвые строки.

→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Отметь все верные утверждения о `DETACH ... CONCURRENTLY`

- [ ] A) Нельзя внутри блока транзакции
- [ ] B) Нельзя при наличии `DEFAULT`
- [ ] C) Удаляет данные секции
- [ ] D) Берёт на родителя `SHARE UPDATE EXCLUSIVE`

<details><summary>Ответ</summary>

**A, B, D.** C неверно: секция остаётся обычной таблицей.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что позволяет `ATTACH` не сканировать таблицу?

- A) Индекс по ключу
- B) Действительный `CHECK`, из которого следуют границы
- C) `ANALYZE`
- D) Пустой родитель

<details><summary>Ответ</summary>

**B.** Только `CHECK` доказывает, что все строки подходят.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найди ошибку

```sql
CREATE INDEX CONCURRENTLY ON events (kind);
```

<details><summary>Ответ</summary>

Для секционированной таблицы `CONCURRENTLY` не поддерживается. Нужны `CREATE INDEX ON ONLY`, индексы секций с `CONCURRENTLY` и `ALTER INDEX ... ATTACH PARTITION`.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что сделает `UPDATE`, меняющий ключ так, что строка подходит другой секции?

- A) Ошибка всегда
- B) Переместит строку
- C) Оставит на месте
- D) Скопирует строку

<details><summary>Ответ</summary>

**B.** Строка переносится в подходящую секцию.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Кто обновляет статистику секционированной таблицы-родителя?

- A) Autovacuum
- B) `ANALYZE`, запущенный вручную или по расписанию
- C) `VACUUM` секций
- D) Статистика не нужна

<details><summary>Ответ</summary>

**B.** Autovacuum не анализирует секционированные таблицы.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🟡 У какого способа нет `DEFAULT`?

- A) `RANGE`
- B) `LIST`
- C) `HASH`
- D) Есть у всех

<details><summary>Ответ</summary>

**C.** Остатки хэша задают секции явно.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 12. 🔴 Что выведет код?

```sql
CREATE TABLE q (a int, b int) PARTITION BY RANGE (a, b);
CREATE TABLE q1 PARTITION OF q FOR VALUES FROM (1, 1) TO (3, 1);
INSERT INTO q VALUES (2, 999);
SELECT tableoid::regclass, * FROM q;
```

<details><summary>Ответ</summary>

```text
 tableoid | a |  b
----------+---+-----
 q1       | 2 | 999
```

Границы сравниваются как строки: `(2, 999)` больше `(1, 1)` и меньше `(3, 1)`.

→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Открытый вопрос: таблицу на 2 ТБ секционировали по дате, а поиск по `id` замедлился. Почему и что делать?

<details><summary>Ключевые пункты ответа</summary>

- Без условия на дату проверяется индекс каждой секции, растёт и время планирования.
- Передавать дату (или её диапазон) в запрос; уменьшить число секций.
- Пересмотреть ключ, если основной доступ идёт по `id`.
- Проверить план: `EXPLAIN (ANALYZE, BUFFERS)`.

→ [Экспертная теория](expert.ru.md)

</details>
