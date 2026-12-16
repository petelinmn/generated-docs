---
title: "Transactions in PL/SQL: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 11-transactions-in-plsql
part: 3
tags: [plsql, transaction, savepoint, autonomous-transaction, deadlock, optimistic-locking, retry]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Transactions in PL/SQL: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What an autonomous transaction sees

```sql
UPDATE acc SET balance = 777 WHERE id = 1;
DECLARE
  PROCEDURE look IS
    PRAGMA AUTONOMOUS_TRANSACTION;
    v NUMBER;
  BEGIN
    SELECT balance INTO v FROM acc WHERE id = 1;
    DBMS_OUTPUT.PUT_LINE('autonomous transaction sees ' || v);
    COMMIT;
  END;
BEGIN
  look;
END;
/
ROLLBACK;
```

```text
1 row updated.

autonomous transaction sees 100

PL/SQL procedure successfully completed.

Rollback complete.
```

It is a separate transaction: uncommitted changes of the caller are invisible to it, and its `COMMIT` does not depend on the caller's outcome. It suits an error log, not business data.

## `SERIALIZABLE` and retry

```sql
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
DECLARE
  v NUMBER;
  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    UPDATE acc SET balance = balance + 1 WHERE id = 2;
    COMMIT;
  END;
BEGIN
  SELECT balance INTO v FROM acc WHERE id = 2;
  other_session;
  UPDATE acc SET balance = v - 10 WHERE id = 2;
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE(SUBSTR(SQLERRM, 1, 80));
END;
/
ROLLBACK;
```

```text
Transaction set.

ORA-08177: can't serialize access for this transaction

PL/SQL procedure successfully completed.

Rollback complete.
```

The row changed after the transaction began: ORA-08177. The right reaction is to roll back and repeat the **whole** transaction:

```sql
DECLARE
  e_serialize EXCEPTION;
  PRAGMA EXCEPTION_INIT(e_serialize, -8177);
  v_attempt PLS_INTEGER := 0;

  PROCEDURE other_session IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    UPDATE acc SET balance = balance + 1 WHERE id = 2;
    COMMIT;
  END;

  PROCEDURE debit(p_amount NUMBER) IS
    v NUMBER;
  BEGIN
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    SELECT balance INTO v FROM acc WHERE id = 2;
    IF v_attempt = 1 THEN
      other_session;  -- a concurrent change, only on the first attempt
    END IF;
    UPDATE acc SET balance = v - p_amount WHERE id = 2;
    COMMIT;
  END;
BEGIN
  LOOP
    v_attempt := v_attempt + 1;
    BEGIN
      debit(10);
      DBMS_OUTPUT.PUT_LINE('done on attempt ' || v_attempt);
      EXIT;
    EXCEPTION
      WHEN e_serialize THEN
        ROLLBACK;
        DBMS_OUTPUT.PUT_LINE('attempt ' || v_attempt || ' failed: ORA-08177');
        IF v_attempt >= 3 THEN RAISE; END IF;
    END;
  END LOOP;
END;
/
SELECT balance FROM acc WHERE id = 2;
```

```text
attempt 1 failed: ORA-08177
done on attempt 2

PL/SQL procedure successfully completed.

   BALANCE
----------
        42
```

The number of attempts is limited, and the whole operation is repeated with its read: repeating only the `UPDATE` would write a stale value.

## Restrictions on `COMMIT`

`COMMIT` is not available in a trigger or in a function called from DML. DDL commits implicitly. A commit inside a distributed transaction from a remote call is forbidden too.

## Reference

| Statement | What it does |
|---|---|
| `COMMIT` | commits and releases locks |
| `ROLLBACK` | undoes everything |
| `SAVEPOINT x`, `ROLLBACK TO x` | partial rollback |
| `SET TRANSACTION ISOLATION LEVEL SERIALIZABLE` | one snapshot for the transaction |
| `SET TRANSACTION READ ONLY` | consistent reading |
| `FOR UPDATE [NOWAIT, WAIT n, SKIP LOCKED]` | row locks |
| `PRAGMA AUTONOMOUS_TRANSACTION` | an independent transaction |

| Error | Meaning | Action |
|---|---|---|
| ORA-00054 | resource busy | retry later |
| ORA-00060 | deadlock | roll back and repeat the transaction |
| ORA-08177 | cannot serialize | roll back and repeat |
| ORA-01555 | snapshot too old | shorten the query, enlarge undo |

## Gotchas

### Gotcha 1. Catching leaves half

See the `swallow` example: atomicity of a call works only for an **unhandled** error.

### Gotcha 2. The transaction survives a deadlock

Only the statement is undone; without `ROLLBACK` the locks stay.

### Gotcha 3. `ROLLBACK TO` does not release waiters

A session already queued for a row may keep waiting for the end of the whole transaction.

## Code review checklist

- [ ] Only the top-level caller commits
- [ ] No handlers that leave half an operation
- [ ] Partial rollback goes through `SAVEPOINT`
- [ ] Rows are locked in one order
- [ ] There is a bounded retry for ORA-00060 and ORA-08177
- [ ] Autonomous transactions are for logs only

## Interview questions

**1. Who should `COMMIT`?**

<details><summary>Answer</summary>

The code that knows the boundary of the business operation.

</details>

**2. What is rolled back on an unhandled error in a procedure?**

<details><summary>Answer</summary>

The changes of that call, not the whole transaction.

</details>

**3. What is a `SAVEPOINT`?**

<details><summary>Answer</summary>

A mark for a partial rollback.

</details>

**4. Trick: does a deadlock roll back the transaction?**

<details><summary>Answer</summary>

No, only the statement.

</details>

**5. What is an autonomous transaction?**

<details><summary>Answer</summary>

An independent transaction inside another.

</details>

**6. Why is `COMMIT` in a loop dangerous?**

<details><summary>Answer</summary>

Atomicity is lost, ORA-01555 and ORA-01002 are possible.

</details>

**7. Optimistic against pessimistic locking?**

<details><summary>Answer</summary>

Checking a version on write against taking the row in advance.

</details>

**8. What to do on ORA-08177?**

<details><summary>Answer</summary>

Repeat the whole transaction.

</details>

**9. Why `SKIP LOCKED`?**

<details><summary>Answer</summary>

Draining a queue with several workers.

</details>

**10. How to avoid deadlocks?**

<details><summary>Answer</summary>

Take locks in one order and keep transactions short.

</details>

## Cheat sheet

```text
no COMMIT inside reusable code
unhandled error: the call is undone
handled error: you decide -> ROLLBACK TO / RAISE
retry the whole transaction (ORA-00060, ORA-08177)
autonomous = logging only
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Transaction Processing and Control](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/static-sql.html)
- [Database Concepts: Data Concurrency and Consistency](https://docs.oracle.com/en/database/oracle/oracle-database/26/cncpt/data-concurrency-and-consistency.html)
