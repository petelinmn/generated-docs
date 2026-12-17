---
title: "02 · Withdrawing money"
lang: en
track: postgresql
kind: code-review
doc: task
slug: 02-withdraw-money
part: 2
tags: [code-review]
versions: "PostgreSQL 17 (postgres:17-alpine), psycopg 3"
status: draft
updated: 2026-12-16
---


# 02 · Withdrawing money 🟡

🌐 [Русский](02-withdraw-money.ru.md) · **English**

**[All tasks](overview.en.md)**

## PR context

A service withdraws money from an account. It runs three queries in a row, each as a separate statement (autocommit mode, no `BEGIN`). The tables:

```sql
accounts(id, balance numeric CHECK (balance >= 0))
ledger(id, account_id, amount)     -- the operation journal; no foreign key to accounts (an old table)
```

Requirements:

- Only a positive amount can be withdrawn, and only if there is enough money.
- Two simultaneous withdrawals must not spend together more than the account holds.
- Every withdrawal leaves a journal record, and the journal does not diverge from the account.

The service itself checks that `balance >= amount` and calculates `new_balance = balance - amount`.

## Code

`withdraw_money.sql`:

```sql
-- 1. The service reads the balance and checks that it covers the amount.
SELECT balance FROM accounts WHERE id = %(id)s;

-- 2. The service writes the new balance it has calculated (balance - amount).
UPDATE accounts SET balance = %(new_balance)s WHERE id = %(id)s;

-- 3. The service records the operation.
INSERT INTO ledger (account_id, amount) VALUES (%(id)s, -%(amount)s);
```

## How to work through it

Write your comments the way you would leave them in the PR: the line, what will happen, how serious it is, how to fix it. Only then open the walkthrough.

## Walkthrough

<details><summary>How many problems there are</summary>

**3 problems:** 1 blocker and 2 important. There is also one place that looks suspicious but is correct.

</details>

<details><summary>Problem 1</summary>

**Line 1 · important · nobody checks that the amount is positive**

The requirement is to withdraw only a positive amount. For `amount = -50` the "is there enough money" check passes, `new_balance = 150` and the "withdrawal" turns into a deposit with a negative journal entry. The `amount > 0` check must be in the database (in the `WHERE`), not only in the client.

**PR comment:** "Add `amount > 0` to the condition"

</details>

<details><summary>Problem 2</summary>

**Line 2 · blocker · the check and the write are separated: a lost update**

Between the `SELECT` and the `UPDATE` another session reads the same old value. Both see `100`, both withdraw `80` and write the absolute `new_balance = 20`: `80` left the account while the journal says `160`. `READ COMMITTED` does not protect from this, and neither does `CHECK (balance >= 0)`: both results are valid. It needs one atomic `UPDATE ... SET balance = balance - $1 WHERE ... AND balance >= $1` (or `SELECT ... FOR UPDATE` inside a transaction).

**PR comment:** "Blocker: subtract in the `UPDATE` itself, guarded by `WHERE balance >= ...`"

</details>

<details><summary>Problem 3</summary>

**Line 7 · important · the debit and the journal record are not atomic**

Three statements in autocommit mode are three independent transactions. If the service crashes after the `UPDATE`, or the journal table is unavailable, the money is withdrawn without a record and the journal diverges from the account, which the requirements forbid directly. Use either one transaction (`BEGIN ... COMMIT`) or one statement with a CTE `WITH debited AS (UPDATE ... RETURNING ...) INSERT ...`.

**PR comment:** "Make the debit and the journal one transaction"

</details>

<details><summary>Traps: what is fine here</summary>

**Line 8.** The values are driver parameters (`%(id)s`), not concatenated into a string, so there is no SQL injection here. The only remark on this line is atomicity, already counted.

</details>

<details><summary>Comments that do not count</summary>

The missing foreign key `ledger.account_id → accounts.id` is worth mentioning, but it is an old table outside the PR.

</details>

<details><summary>Fixed code and tests</summary>

The tests show the problems on the original code and check the fixes: [code/fixed/withdraw_money.sql](code/fixed/withdraw_money.sql), [code/tests/test_withdraw_money.py](code/tests/test_withdraw_money.py).

```bash
cd tracks/postgresql/code-review/code
uv run pytest tests/test_withdraw_money.py
```

</details>

<details><summary>Related materials</summary>

- [Transactions](../modules/06-transactions/overview.en.md)

</details>

<details><summary>Sources</summary>

- [PostgreSQL: Transaction isolation (Read Committed)](https://www.postgresql.org/docs/17/transaction-iso.html#XACT-READ-COMMITTED)
- [PostgreSQL: Explicit locking (row-level locks)](https://www.postgresql.org/docs/17/explicit-locking.html#LOCKING-ROWS)
- [PostgreSQL: WITH queries (data-modifying statements)](https://www.postgresql.org/docs/17/queries-with.html#QUERIES-WITH-MODIFYING)

</details>
