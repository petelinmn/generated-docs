---
title: "Транзакции и изоляция: экспертная теория"
lang: ru
track: sql
kind: module
doc: expert
slug: 12-transactions-and-isolation
part: 2
tags: [transaction, acid, isolation-levels, mvcc, locks, deadlock, serializable, select-for-update, savepoint, write-skew]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Транзакции и изоляция: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

**MVCC.** PostgreSQL не блокирует читателей писателями: каждая строка хранится в нескольких версиях с идентификаторами транзакций создания (`xmin`) и удаления (`xmax`). Снимок (snapshot) определяет, какие версии видны. На `READ COMMITTED` снимок берётся для каждой команды, на `REPEATABLE READ` и `SERIALIZABLE` — один раз на транзакцию (на первую команду, не на `BEGIN`).

**Конфликты записи.** Если команда пытается изменить строку, которую уже изменила незавершённая транзакция, она ждёт. Если та зафиксировалась: на `READ COMMITTED` команда перечитывает строку и применяет изменение к новой версии (EvalPlanQual); на `REPEATABLE READ` и выше — ошибка `could not serialize access due to concurrent update`.

**SERIALIZABLE (SSI).** Serializable Snapshot Isolation отслеживает зависимости чтение-запись (предикатные блокировки `SIReadLock`) и отменяет транзакцию, когда обнаруживает опасную структуру (два «rw»-ребра подряд). Возможны ложные срабатывания. Приложение обязано повторять отменённые транзакции (SQLSTATE `40001`, также `40P01` для deadlock).

**Блокировки.** Блокировки строк хранятся в самой версии строки (не в общей таблице), поэтому число заблокированных строк не ограничено памятью. Табличные блокировки (`ACCESS SHARE` … `ACCESS EXCLUSIVE`) берутся неявно: обычный `SELECT` берёт самую слабую, `ALTER TABLE` — самую сильную; видны в `pg_locks`.

**Долговечность.** Изменения сначала пишутся в журнал упреждающей записи (WAL) и сбрасываются на диск при `COMMIT` (`synchronous_commit`). Страницы данных записываются позже, при контрольной точке.

**Вложенные транзакции.** `SAVEPOINT` создаёт субтранзакцию со своим идентификатором; большое их число замедляет проверку видимости.

## Справочник

| Команда / параметр | Назначение |
|---|---|
| `BEGIN [ISOLATION LEVEL ...]` / `START TRANSACTION` | начать транзакцию |
| `COMMIT` / `ROLLBACK` | зафиксировать / откатить |
| `SAVEPOINT s`, `ROLLBACK TO s`, `RELEASE s` | частичный откат |
| `SET TRANSACTION ISOLATION LEVEL ...` | уровень текущей транзакции |
| `default_transaction_isolation` | уровень по умолчанию (`read committed`) |
| `SELECT ... FOR UPDATE/NO KEY UPDATE/SHARE/KEY SHARE` | блокировка строк |
| `NOWAIT`, `SKIP LOCKED` | не ждать / пропускать занятые |
| `LOCK TABLE ... IN ... MODE` | явная блокировка таблицы |
| `lock_timeout`, `statement_timeout`, `idle_in_transaction_session_timeout` | таймауты |
| `deadlock_timeout` | через сколько искать deadlock (1 с) |
| SQLSTATE `40001` / `40P01` | сбой сериализации / deadlock — повторить |

## Подвохи

### Подвох 1. Прерванная транзакция

После первой ошибки остальные команды дают «current transaction is aborted», а `COMMIT` откатывает (проверено: баланс 100).

### Подвох 2. `READ UNCOMMITTED` — не грязное чтение

`SHOW transaction_isolation` покажет `read uncommitted`, но грязного чтения нет (проверено: 100).

### Подвох 3. Потерянное обновление на `READ COMMITTED`

Расчёт `150` в приложении затёр `+10` другой транзакции: итог 150, а не 160 (проверено).

### Подвох 4. `FOR UPDATE` и новое значение

Ожидавший `FOR UPDATE` получил уже обновлённое значение 150 (проверено): после ожидания строка перечитывается.

### Подвох 5. Write skew на `REPEATABLE READ`

Обе транзакции зафиксировались, дежурных нет (проверено); только `SERIALIZABLE` отменяет одну.

### Подвох 6. Ошибки сериализации и deadlock — норма

Это ожидаемые сбои (`40001`, `40P01`); код должен повторять транзакцию, а не падать.

### Подвох 7. Транзакция «висит»

Открытая транзакция удерживает блокировки и мешает `VACUUM`; ограничивайте `idle_in_transaction_session_timeout`.

## Чек-лист code review

- [ ] Связанные изменения выполняются в одной транзакции, транзакции короткие.
- [ ] Нет цикла «прочитать → посчитать в коде → записать» без `FOR UPDATE` или атомарного `UPDATE`.
- [ ] Блокировки берутся в едином порядке (например, по `id`).
- [ ] Для `REPEATABLE READ`/`SERIALIZABLE` есть повтор транзакции при `40001`/`40P01`.
- [ ] Внутри транзакции нет сетевых вызовов и ожидания пользователя.
- [ ] Заданы `lock_timeout`/`statement_timeout`/`idle_in_transaction_session_timeout`.
- [ ] Очереди заданий используют `FOR UPDATE SKIP LOCKED`.

## Вопросы с собеседований

**1. Что такое ACID?**

<details><summary>Ответ</summary>

Атомарность, согласованность, изолированность, долговечность — гарантии транзакции.

</details>

**2. (Подвох) (Подвох) Что происходит с транзакцией после ошибки в одной команде?**

<details><summary>Ответ</summary>

В PostgreSQL она прерывается: дальнейшие команды отвергаются, `COMMIT` равнозначен `ROLLBACK`; нужен `ROLLBACK TO savepoint` для частичного восстановления.

</details>

**3. Какой уровень изоляции по умолчанию и что он гарантирует?**

<details><summary>Ответ</summary>

`READ COMMITTED`: нет грязных чтений; каждая команда видит свежие зафиксированные данные.

</details>

**4. (Подвох) (Подвох) Возможно ли грязное чтение в PostgreSQL при `READ UNCOMMITTED`?**

<details><summary>Ответ</summary>

Нет: этот уровень ведёт себя как `READ COMMITTED` (проверено).

</details>

**5. Чем `REPEATABLE READ` в PostgreSQL отличается от стандарта?**

<details><summary>Ответ</summary>

Защищает и от фантомов (снимок), но допускает write skew.

</details>

**6. Что такое потерянное обновление и как его избежать?**

<details><summary>Ответ</summary>

Две транзакции читают и затем записывают, перезаписывая друг друга. Решение: `SET x = x + n`, `FOR UPDATE`, `REPEATABLE READ` с повтором или версионирование.

</details>

**7. (Подвох) (Подвох) Что покажет `SELECT ... FOR UPDATE` ожидавшей транзакции после коммита конкурента?**

<details><summary>Ответ</summary>

Новое значение: строка перечитывается (проверено: 150, а не 100).

</details>

**8. Что такое write skew и как его поймать?**

<details><summary>Ответ</summary>

Транзакции читают общее условие и меняют разные строки, нарушая инвариант. Ловит `SERIALIZABLE` (повтор при `40001`) или явная блокировка.

</details>

**9. Как возникает deadlock и как его избежать?**

<details><summary>Ответ</summary>

Циклическое ожидание блокировок; блокируйте в едином порядке, держите транзакции короткими.

</details>

**10. (Подвох) (Подвох) Чем `SKIP LOCKED` отличается от `NOWAIT`?**

<details><summary>Ответ</summary>

`NOWAIT` — ошибка при занятой строке; `SKIP LOCKED` молча пропускает занятые (основа очередей).

</details>

**11. Почему читатели не блокируют писателей в PostgreSQL?**

<details><summary>Ответ</summary>

MVCC: у строки несколько версий, читатель видит свою версию по снимку.

</details>

## Шпаргалка

```text
BEGIN … COMMIT/ROLLBACK   ошибка → транзакция прервана
READ COMMITTED (умолч.)   RR = снимок   SERIALIZABLE = повтор 40001
потерянное обновление: SET x=x+n / FOR UPDATE
NOWAIT / SKIP LOCKED   deadlock: единый порядок, короткие tx
```

## Связанные материалы

- [Базовая теория](basics.ru.md), [продвинутая](advanced.ru.md)

## Источники

- [PostgreSQL: Transactions (tutorial)](https://www.postgresql.org/docs/17/tutorial-transactions.html)
- [PostgreSQL: Transaction Isolation](https://www.postgresql.org/docs/17/transaction-iso.html)
- [PostgreSQL: Explicit Locking](https://www.postgresql.org/docs/17/explicit-locking.html)
- [PostgreSQL: SELECT — The Locking Clause](https://www.postgresql.org/docs/17/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [PostgreSQL: SAVEPOINT](https://www.postgresql.org/docs/17/sql-savepoint.html)
