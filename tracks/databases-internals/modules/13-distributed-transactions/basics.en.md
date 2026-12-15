---
title: "Distributed transactions: basics"
lang: en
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

# Distributed transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Transactions and ACID](../06-transactions-and-acid/basics.en.md), [Replication](../11-replication/basics.en.md), [Partitioning and sharding](../12-partitioning-and-sharding/basics.en.md) · **Time:** ~2 h

A transaction in one database is atomic thanks to the log ([module 04](../04-wal-and-recovery/basics.en.md)). But what if one transfer touches **two** servers (two shards, [module 12](../12-partitioning-and-sharding/basics.en.md))? The debit on the first and the credit on the second must either both happen or neither, while servers may fail independently. This is the **atomic commit** problem. The module builds the classic two-phase commit (2PC) protocol in Python 3.14, runs it in PostgreSQL 17.5 (`PREPARE TRANSACTION`) and shows why it is "blocking". Output is copied from a run.

## Two-phase commit

The protocol has a **coordinator** and **participants**:

1. **The prepare phase** (voting): the coordinator asks each participant "can you commit?". A participant that answered "yes" **writes the promise to the log on disk** and from that moment may not change its mind: it waits for the decision.
2. **The commit phase**: if all answered "yes" — the coordinator writes the decision "commit" into its own log and sends it; if at least one said "no" (or did not answer) — "abort".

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

The first two scenarios are predictable: unanimity gives a commit, one refusal gives an abort for everyone. In the third the coordinator "died" after voting without announcing the decision: all participants stayed in the `PREPARED` state — they voted "yes" and **can neither commit nor abort** until they learn the decision. This is the main drawback of 2PC: **blocking**.

## 2PC in PostgreSQL: `PREPARE TRANSACTION`

PostgreSQL supports the prepare phase with the command `PREPARE TRANSACTION 'name'`: the transaction is detached from the session, written to disk and waits for a decision — `COMMIT PREPARED` or `ROLLBACK PREPARED`. The coordinator role is played by an external program. The feature is off by default:

```text
SELECT name, setting, boot_val FROM pg_settings WHERE name = 'max_prepared_transactions';
           name            | setting | boot_val
---------------------------+---------+----------
 max_prepared_transactions | 10      | 0
(1 row)
```

`boot_val = 0`: prepared transactions are forbidden by default; 10 are enabled in the experiment. The two shards are two databases, `shard0` and `shard1`; a transfer of 30 units from account 1 (shard 0) to account 2 (shard 1):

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

Each shard prepared its part and recorded `PREPARE TRANSACTION`; both transactions are visible in `pg_prepared_xacts`. While the decision is pending, **the row lock is held**: a third session (`other`) that wants to change the same row waits. After `COMMIT PREPARED` on both shards the waiting session continued: the balance of shard 0 is 71 (100 − 30 + 1), of shard 1 — 130.

## Does preparation survive a crash?

A prepared transaction is written to disk, so it survives a server restart. Let us check: prepare both parts, **kill the server without a clean stop** (`pg_ctl stop -m immediate`, as in a crash) and start it again:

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

After the crash restart both transactions are in place (`pg_prepared_xacts`), and the row is still locked: the `other` session waits. The decision is taken only by the external coordinator: here `ROLLBACK PREPARED` was executed, and the waiting session finished (balance 100 + 1 = 101, account 2 stayed 100). This is why "forgotten" prepared transactions are dangerous: they hold locks indefinitely.

## Key points

- Atomic commit on several servers is 2PC: voting, then a decision.
- After "yes" a participant may not change its mind; it **blocks** until it learns the decision.
- `PREPARE TRANSACTION` writes the promise to disk (it survives a restart) and holds locks until `COMMIT PREPARED`/`ROLLBACK PREPARED`.
- A forgotten prepared transaction blocks others; it must be monitored.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [PostgreSQL 17: PREPARE TRANSACTION](https://www.postgresql.org/docs/17/sql-prepare-transaction.html)
- [PostgreSQL 17: COMMIT PREPARED](https://www.postgresql.org/docs/17/sql-commit-prepared.html)
- [PostgreSQL 17: pg_prepared_xacts](https://www.postgresql.org/docs/17/view-pg-prepared-xacts.html)
- Corbett et al. Spanner: Google's Globally-Distributed Database, OSDI 2012
- Thomson et al. Calvin: Fast Distributed Transactions for Partitioned Database Systems, SIGMOD 2012
- Garcia-Molina, Salem. Sagas, SIGMOD 1987
- Gray, Lamport. Consensus on Transaction Commit, ACM TODS 2006
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 9 (O'Reilly)
