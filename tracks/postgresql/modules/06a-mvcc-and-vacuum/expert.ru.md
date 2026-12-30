---
title: "MVCC и VACUUM: экспертная теория"
lang: ru
track: postgresql
kind: module
doc: expert
slug: 06a-mvcc-and-vacuum
part: 2
tags: [postgresql, mvcc, vacuum, autovacuum, bloat]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-29
---

# MVCC и VACUUM: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом: видимость

Снимок (snapshot) — это границы номеров транзакций и список незавершённых на момент снимка. Версия видна, если транзакция `xmin` зафиксирована до снимка, а `xmax` пуст, отменён или ещё не был зафиксирован. Статусы транзакций лежат в `pg_xact`; чтобы не ходить туда повторно, в кортеже ставят биты-подсказки (hint bits) — поэтому даже `SELECT` может изменить страницу.

В опыте после `VACUUM orders` указатель первой строки стал перенаправлением:

```text
 lp | lp_flags | lp_off | t_xmin | t_ctid
----+----------+--------+--------+--------
  1 |        2 |      3 |        |
  2 |        1 |   8152 |    740 | (0,2)
  3 |        1 |   8112 |    741 | (0,3)
```

`lp_flags = 2` (redirect) с `lp_off = 3`: индекс по-прежнему указывает на слот 1, а тот — на слот 3. Это и есть HOT-цепочка после очистки.

## Заморозка

Номер транзакции 32-битный и сравнивается по кругу: прошлым считаются около 2 млрд номеров. Старую версию нужно «заморозить» — объявить видимой всегда.

```sql
SELECT age(relfrozenxid) FROM pg_class WHERE relname = 'stock';
VACUUM (FREEZE) stock;
```

| Параметр | По умолчанию | Смысл |
|---|---|---|
| `vacuum_freeze_min_age` | 50 млн | замораживать версии старше |
| `autovacuum_freeze_max_age` | 200 млн | принудительный autovacuum, даже если он выключен |
| `vacuum_failsafe_age` | 1,6 млрд | аварийный режим: без задержек и очистки индексов |

Если запас почти исчерпан, сервер перестаёт выдавать новые номера и принимает только чтение и обслуживание.

## Что делает VACUUM по шагам

```mermaid
flowchart TD
  S["scan heap, skip all-visible pages"] --> D["collect dead item ids"]
  D --> I["clean indexes"]
  I --> H["mark heap slots reusable"]
  H --> F["update FSM, visibility map, freeze"]
  F --> T["truncate empty tail pages"]
```

Если мёртвых указателей очень мало, этап индексов пропускается (`index scan bypassed` в выводе `VERBOSE`). В PostgreSQL 17 память под список мёртвых строк организована заново и расходуется экономнее.

## Справочник диагностики

| Вопрос | Запрос или представление |
|---|---|
| где мусор | `pg_stat_user_tables.n_dead_tup` |
| идёт ли очистка | `pg_stat_progress_vacuum` |
| близко ли переполнение | `age(datfrozenxid)` из `pg_database` |
| сколько свободного места | расширение `pgstattuple` |
| карта видимости | расширение `pg_visibility` |

## Возврат места без долгой блокировки

Расширение `pg_repack` переписывает таблицу, держа исключительную блокировку лишь коротко. Оно не входит в поставку PostgreSQL.

> ⚠️ Проверить: поведение `pg_repack` описано по его документации и не запускалось.

## Code review

Плохо:

```sql
BEGIN;
SELECT * FROM orders WHERE status = 'new';
-- the application calls a payment service for every row here
UPDATE orders SET status = 'paid' WHERE status = 'new';
COMMIT;
```

Замечания: транзакция открыта на время сетевых вызовов и держит горизонт очистки; `UPDATE` может задеть заказы, появившиеся после `SELECT`.

Лучше: короткими транзакциями забирать пачку, обрабатывать вне транзакции, фиксировать результат:

```sql
UPDATE orders SET status = 'processing'
WHERE id IN (SELECT id FROM orders WHERE status = 'new'
             ORDER BY id LIMIT 100 FOR UPDATE SKIP LOCKED)
RETURNING id, total;
```

## Чек-лист code review

- Нет ли внешних вызовов внутри транзакции?
- Нет ли массовых `UPDATE` без изменения значения (`WHERE col IS DISTINCT FROM ...`)?
- Нужен ли индекс на часто меняющемся столбце?
- Разбито ли массовое удаление на пачки или секции?
- Закрываются ли транзакции на всех путях ошибок?

## Вопросы с собеседований

**1. Почему `UPDATE` увеличивает таблицу?**

<details><summary>Ответ</summary>

Создаётся новая версия строки, старая остаётся до очистки.

</details>

**2. Уменьшает ли `VACUUM` файл?**

<details><summary>Ответ</summary>

Обычно нет: только отрезает пустые страницы в конце.

</details>

**3. Чем опасна долгая транзакция?**

<details><summary>Ответ</summary>

Держит горизонт: мёртвые версии всей базы не удаляются.

</details>

**4. Что такое HOT?**

<details><summary>Ответ</summary>

Обновление без новых записей в индексах.

</details>

**5. Зачем заморозка?**

<details><summary>Ответ</summary>

Чтобы старые строки не «ушли в будущее» после оборота счётчика.

</details>

**6. Отключает ли `autovacuum_enabled = false` всё?**

<details><summary>Ответ</summary>

Нет: очистка против переполнения запустится всё равно.

</details>

**7. Почему `SELECT` пишет на диск?**

<details><summary>Ответ</summary>

Выставляет hint bits и может подчистить страницу.

</details>

**8. Почему index-only scan читает таблицу?**

<details><summary>Ответ</summary>

Страница не отмечена в карте видимости.

</details>

**9. Что такое `fillfactor`?**

<details><summary>Ответ</summary>

Доля заполнения страницы при вставке; запас нужен для HOT.

</details>

**10. Что проверить при растущем `n_dead_tup`?**

<details><summary>Ответ</summary>

Старые снимки, слоты репликации, пороги и скорость autovacuum.

</details>

## Шпаргалка

- Мусор: `n_dead_tup`.
- Виновник: `backend_xmin`, слоты, prepared.
- Возраст: `age(datfrozenxid)`.

## Связанные материалы

- [Изоляция и блокировки изнутри](../../../databases-internals/modules/08-locking-and-isolation/overview.ru.md)

## Источники

- [Preventing transaction ID wraparound](https://www.postgresql.org/docs/17/routine-vacuuming.html#VACUUM-FOR-WRAPAROUND)
- [VACUUM](https://www.postgresql.org/docs/17/sql-vacuum.html)
