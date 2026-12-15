---
title: "Распределённые транзакции: базовая теория"
lang: ru
track: databases-internals
kind: module
doc: basics
slug: 13-distributed-transactions
part: 3
tags: [distributed-transactions, two-phase-commit, saga, prepared-transactions, outbox-pattern, truetime, commit-wait, calvin, idempotency, atomic-commit]
versions: "PostgreSQL 17.5, Python 3.14, SQLite 3.50.4"
status: draft
updated: 2026-12-15
---

# Распределённые транзакции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Транзакции и ACID](../06-transactions-and-acid/basics.ru.md), [Репликация](../11-replication/basics.ru.md), [Партиционирование и шардирование](../12-partitioning-and-sharding/basics.ru.md) · **Время:** ~2 ч

Транзакция в одной базе атомарна благодаря журналу ([модуль 04](../04-wal-and-recovery/basics.ru.md)). Но что, если один перевод затрагивает **два** сервера (два шарда, [модуль 12](../12-partitioning-and-sharding/basics.ru.md))? Списание на первом и зачисление на втором должны либо произойти оба, либо ни одно, а серверы могут отказывать независимо. Это задача **атомарной фиксации** (atomic commit). Модуль строит классический протокол двухфазной фиксации (two-phase commit, 2PC) на Python 3.14, запускает его в PostgreSQL 17.5 (`PREPARE TRANSACTION`) и показывает, почему он «блокирующий». Вывод скопирован из запуска.

## Двухфазная фиксация

В протоколе есть **координатор** и **участники**:

1. **Фаза подготовки** (prepare, голосование): координатор спрашивает каждого участника «можешь зафиксировать?». Участник, ответивший «да», **записывает обещание в журнал на диск** и с этого момента не вправе передумать: он ждёт решения.
2. **Фаза фиксации**: если все ответили «да» — координатор записывает решение «фиксировать» в свой журнал и рассылает его; если хоть один «нет» (или не ответил) — «отменить».

```python
class Participant:
    def __init__(self, name, can_commit=True):
        self.name, self.can_commit, self.state = name, can_commit, "INIT"

    def prepare(self):
        """Phase 1: promise to commit if asked (the promise is logged on disk before the vote is sent)."""
        self.state = "PREPARED" if self.can_commit else "ABORTED"
        return self.can_commit

    def decide(self, decision):
        self.state = decision                               # "COMMITTED" or "ABORTED"

def two_phase_commit(participants, crash_before_decision=False):
    votes = [p.prepare() for p in participants]             # phase 1: ask everyone
    decision = "COMMITTED" if all(votes) else "ABORTED"     # unanimity required
    if crash_before_decision:
        return None                                         # the coordinator dies before telling anyone
    for p in participants:                                  # phase 2: tell everyone
        p.decide(decision)
    return decision
```

```python
# (Participant and two_phase_commit from above)
for title, flags, crash in (("all vote yes", [True, True, True], False),
                            ("one votes no", [True, False, True], False),
                            ("coordinator crashes after the votes", [True, True, True], True)):
    ps = [Participant(f"db{i}", ok) for i, ok in enumerate(flags)]
    result = two_phase_commit(ps, crash_before_decision=crash)
    print(f"{title:38} -> decision: {result},  states: {[p.state for p in ps]}")
```

```text
all vote yes                           -> decision: COMMITTED,  states: ['COMMITTED', 'COMMITTED', 'COMMITTED']
one votes no                           -> decision: ABORTED,  states: ['ABORTED', 'ABORTED', 'ABORTED']
coordinator crashes after the votes    -> decision: None,  states: ['PREPARED', 'PREPARED', 'PREPARED']
```

В первых двух сценариях всё предсказуемо: единогласие даёт фиксацию, один отказ — отмену у всех. В третьем координатор «умер» после голосования, не сообщив решения: все участники остались в состоянии `PREPARED` — они проголосовали «да» и **не могут ни зафиксировать, ни отменить**, пока не узнают решение. Это главный недостаток 2PC: **блокировка** (blocking).

## 2PC в PostgreSQL: `PREPARE TRANSACTION`

PostgreSQL поддерживает фазу подготовки командой `PREPARE TRANSACTION 'имя'`: транзакция отделяется от сеанса, записывается на диск и ждёт решения — `COMMIT PREPARED` или `ROLLBACK PREPARED`. Роль координатора выполняет внешняя программа. Функция выключена по умолчанию:

```text
SELECT name, setting, boot_val FROM pg_settings WHERE name = 'max_prepared_transactions';
           name            | setting | boot_val
---------------------------+---------+----------
 max_prepared_transactions | 10      | 0
(1 row)
```

`boot_val = 0`: по умолчанию подготовленные транзакции запрещены; в эксперименте включено 10. Два шарда — это две базы, `shard0` и `shard1`; перевод 30 единиц со счёта 1 (шард 0) на счёт 2 (шард 1):

```text
shard0> BEGIN;
shard0> UPDATE accounts SET balance = balance - 30 WHERE id = 1;
shard0> PREPARE TRANSACTION 'tx_transfer_shard0';
shard1> BEGIN;
shard1> UPDATE accounts SET balance = balance + 30 WHERE id = 2;
shard1> PREPARE TRANSACTION 'tx_transfer_shard1';
shard1> SELECT gid, database FROM pg_prepared_xacts ORDER BY gid;
        gid         | database
--------------------+----------
 tx_transfer_shard0 | shard0
 tx_transfer_shard1 | shard1
(2 rows)
other> UPDATE accounts SET balance = balance + 1 WHERE id = 1;
    -- other is waiting ...
shard0> COMMIT PREPARED 'tx_transfer_shard0';
shard1> COMMIT PREPARED 'tx_transfer_shard1';
shard0> SELECT id, balance FROM accounts;
 id | balance
----+---------
  1 |      71
(1 row)
shard1> SELECT id, balance FROM accounts;
 id | balance
----+---------
  2 |     130
(1 row)
```

Каждый шард подготовил свою часть и записал `PREPARE TRANSACTION`; обе транзакции видны в `pg_prepared_xacts`. Пока решение не принято, **блокировка строки удерживается**: третий сеанс (`other`), желающий изменить ту же строку, ждёт. После `COMMIT PREPARED` на обоих шардах ожидающий сеанс продолжил: баланс шарда 0 равен 71 (100 − 30 + 1), шарда 1 — 130.

## Переживает ли подготовка сбой?

Подготовленная транзакция записана на диск, то есть переживает перезапуск сервера. Проверим: подготовим обе части, **убьём сервер без остановки** (`pg_ctl stop -m immediate`, как при аварии) и поднимем снова:

```text
shard1> SELECT gid, database FROM pg_prepared_xacts ORDER BY gid;
       gid       | database
-----------------+----------
 tx_crash_shard0 | shard0
 tx_crash_shard1 | shard1
(2 rows)
shard0> SELECT id, balance FROM accounts;
 id | balance
----+---------
  1 |     100
(1 row)
other> UPDATE accounts SET balance = balance + 1 WHERE id = 1;
    -- other is waiting ...
shard0> ROLLBACK PREPARED 'tx_crash_shard0';
shard1> ROLLBACK PREPARED 'tx_crash_shard1';
shard0> SELECT id, balance FROM accounts;
 id | balance
----+---------
  1 |     101
(1 row)
shard1> SELECT id, balance FROM accounts;
 id | balance
----+---------
  2 |     100
(1 row)
```

После аварийного перезапуска обе транзакции на месте (`pg_prepared_xacts`), а строка по-прежнему заблокирована: сеанс `other` ждёт. Решение принимает только внешний координатор: здесь выполнен `ROLLBACK PREPARED`, и ожидающий сеанс завершился (баланс 100 + 1 = 101, счёт 2 остался 100). Именно поэтому «забытые» подготовленные транзакции опасны: они держат блокировки неограниченно долго.

## Что запомнить

- Атомарная фиксация на нескольких серверах — 2PC: голосование, затем решение.
- После «да» участник не вправе передумать; он **блокируется**, пока не узнает решение.
- `PREPARE TRANSACTION` записывает обещание на диск (переживает перезапуск) и удерживает блокировки до `COMMIT PREPARED`/`ROLLBACK PREPARED`.
- Забытая подготовленная транзакция блокирует других; её нужно мониторить.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [PostgreSQL 17: PREPARE TRANSACTION](https://www.postgresql.org/docs/17/sql-prepare-transaction.html)
- [PostgreSQL 17: COMMIT PREPARED](https://www.postgresql.org/docs/17/sql-commit-prepared.html)
- [PostgreSQL 17: pg_prepared_xacts](https://www.postgresql.org/docs/17/view-pg-prepared-xacts.html)
- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Thomson et al. Calvin: Fast Distributed Transactions for Partitioned Database Systems, SIGMOD 2012
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Gray, Lamport. Consensus on Transaction Commit, ACM TODS 2006
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
