---
title: "Exceptions: expert theory"
lang: en
track: plsql
kind: module
doc: expert
slug: 04-exceptions
part: 1
tags: [plsql, exception, raise-application-error, autonomous-transaction, error-handling, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Exceptions: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Atomicity of a statement and a block

A failed SQL statement is rolled back as a whole, but the earlier statements of the block stay in the transaction. If the exception leaves the outer call, Oracle rolls back everything the call did. If it was caught, the changes stay, and the code decides the fate of the transaction.

## The error stack

```sql
BEGIN
  RAISE_APPLICATION_ERROR(-20001, 'first');
EXCEPTION
  WHEN OTHERS THEN
    RAISE_APPLICATION_ERROR(-20002, 'second');
END;
/
BEGIN
  RAISE_APPLICATION_ERROR(-20001, 'first');
EXCEPTION
  WHEN OTHERS THEN
    RAISE_APPLICATION_ERROR(-20002, 'second', TRUE);
END;
/
```

```text
BEGIN
*
ERROR at line 1:
ORA-20002: second
ORA-06512: at line 5

BEGIN
*
ERROR at line 1:
ORA-20002: second
ORA-06512: at line 5
ORA-20001: first
ORA-06512: at line 2
```

The third argument `TRUE` of `RAISE_APPLICATION_ERROR` keeps the original error in the stack. Without it the cause is lost.

## The scope of a name

```sql
BEGIN
  DECLARE
    e_local EXCEPTION;
  BEGIN
    RAISE e_local;
  END;
EXCEPTION
  WHEN OTHERS THEN DBMS_OUTPUT.PUT_LINE('outside it is only OTHERS: ' || SQLCODE || ' ' || SQLERRM);
END;
/
```

```text
outside it is only OTHERS: 1 User-Defined Exception

PL/SQL procedure successfully completed.
```

A locally declared exception has no name outside its block and is caught only by `OTHERS`: `SQLCODE` 1, `User-Defined Exception`.

## Reference

| Exception | Code | When |
|---|---|---|
| `NO_DATA_FOUND` | ORA-01403 | `SELECT INTO` without rows, access to a missing element |
| `TOO_MANY_ROWS` | ORA-01422 | `SELECT INTO` returned several |
| `DUP_VAL_ON_INDEX` | ORA-00001 | uniqueness violated |
| `ZERO_DIVIDE` | ORA-01476 | division by zero |
| `VALUE_ERROR` | ORA-06502 | conversion or length |
| `INVALID_NUMBER` | ORA-01722 | conversion in SQL |
| `CURSOR_ALREADY_OPEN`, `INVALID_CURSOR` | ORA-06511, ORA-01001 | cursor handling |
| `CASE_NOT_FOUND` | ORA-06592 | `CASE` without a branch |
| `COLLECTION_IS_NULL`, `SUBSCRIPT_BEYOND_COUNT` | ORA-06531, ORA-06533 | collections |

| Tool | Purpose |
|---|---|
| `SQLCODE`, `SQLERRM` | code and text inside a handler |
| `DBMS_UTILITY.FORMAT_ERROR_STACK` | the whole error stack |
| `DBMS_UTILITY.FORMAT_ERROR_BACKTRACE` | the lines where it arose |
| `RAISE;` | pass on |
| `PRAGMA AUTONOMOUS_TRANSACTION` | an independent transaction, for example a log |

`SQLCODE` and `SQLERRM` cannot be used directly in an SQL statement: assign them to a variable or pass as a parameter first.

## Gotchas

### Gotcha 1. `WHEN OTHERS THEN NULL`

The error disappears and the transaction stays half done. The compiler with `PLSQL_WARNINGS` warns PLW-06009.

### Gotcha 2. A handler with `COMMIT`

It commits half of an operation: in the review example money appeared out of nowhere.

### Gotcha 3. A `WHEN NO_DATA_FOUND` handler catches the wrong thing

With several `SELECT INTO` in a block the handler does not know which one failed. Wrap each in its own block.

## Code review checklist

- [ ] No `WHEN OTHERS` without `RAISE` or `RAISE_APPLICATION_ERROR`
- [ ] Handlers do not `COMMIT`
- [ ] Expected errors are caught by name, not through `OTHERS`
- [ ] The log gets the stack and the backtrace
- [ ] Codes −20000…−20999 are not duplicated and are described in one place
- [ ] A reusable procedure does not roll back the caller's transaction

## Code review example 1: a money transfer with "protection" from errors

Bad code (the accounts have 100 and 50):

```sql
CREATE TABLE acc (id NUMBER PRIMARY KEY, balance NUMBER(10,2) NOT NULL CHECK (balance >= 0));
INSERT INTO acc VALUES (1, 100);
INSERT INTO acc VALUES (2, 50);
COMMIT;
```

```sql
CREATE OR REPLACE PROCEDURE transfer(p_from NUMBER, p_to NUMBER, p_amount NUMBER) IS
BEGIN
  UPDATE acc SET balance = balance + p_amount WHERE id = p_to;
  UPDATE acc SET balance = balance - p_amount WHERE id = p_from;
  COMMIT;
EXCEPTION
  WHEN OTHERS THEN
    COMMIT;
END;
/
EXEC transfer(1, 2, 500)
SELECT id, balance FROM acc ORDER BY id;
```

```text
Procedure created.

PL/SQL procedure successfully completed.

        ID    BALANCE
---------- ----------
         1        100
         2        550
```

Comments: the withdrawal failed because of the `CHECK`, but the handler committed the deposit already made: the second account has 550, the first still 100. The caller thinks everything is fine.

Fixed code: no handler and no `COMMIT`.

```sql
UPDATE acc SET balance = CASE id WHEN 1 THEN 100 ELSE 50 END;
COMMIT;
CREATE OR REPLACE PROCEDURE transfer(p_from NUMBER, p_to NUMBER, p_amount NUMBER) IS
  PROCEDURE move(p_id NUMBER, p_delta NUMBER) IS
  BEGIN
    UPDATE acc SET balance = balance + p_delta WHERE id = p_id;
    IF SQL%ROWCOUNT = 0 THEN
      RAISE_APPLICATION_ERROR(-20011, 'no account ' || p_id);
    END IF;
  END;
BEGIN
  move(p_to, p_amount);
  move(p_from, -p_amount);
END;
/
EXEC transfer(1, 2, 500)
SELECT id, balance FROM acc ORDER BY id;
```

```text
2 rows updated.

Commit complete.

Procedure created.

BEGIN transfer(1, 2, 500); END;

*
ERROR at line 1:
ORA-02290: check constraint (LEARN.SYS_C008944) violated
ORA-06512: at "LEARN.TRANSFER", line 4
ORA-06512: at "LEARN.TRANSFER", line 11
ORA-06512: at line 1
Help: https://docs.oracle.com/error-help/db/ora-02290/

        ID    BALANCE
---------- ----------
         1        100
         2         50
```

The error reached the caller and the balances did not change: the whole call was rolled back.

## Interview questions

**1. What happens after an exception in a block?**

<details><summary>Answer</summary>

The rest of the section is skipped and a handler is looked for here and above.

</details>

**2. The code range of `RAISE_APPLICATION_ERROR`?**

<details><summary>Answer</summary>

From −20999 to −20000.

</details>

**3. Why `PRAGMA EXCEPTION_INIT`?**

<details><summary>Answer</summary>

To name an error code and catch it explicitly.

</details>

**4. Where can an error of a variable declaration not be caught?**

<details><summary>Answer</summary>

In the handler of the same block.

</details>

**5. How does `SQLERRM` differ from the backtrace?**

<details><summary>Answer</summary>

The error text against the place where it arose.

</details>

**6. Trick: do changes stay if the exception is caught?**

<details><summary>Answer</summary>

Yes: only the failed statement is rolled back.

</details>

**7. How to log an error to a table if the transaction is rolled back?**

<details><summary>Answer</summary>

With an autonomous transaction.

</details>

**8. Why is `WHEN OTHERS` dangerous?**

<details><summary>Answer</summary>

It hides unexpected errors too, including lack of resources.

</details>

**9. What does `RAISE;` do?**

<details><summary>Answer</summary>

Passes the current exception on with the same stack.

</details>

**10. Can an outer block catch a locally declared exception by name?**

<details><summary>Answer</summary>

No, only through `OTHERS`.

</details>

## Cheat sheet

```text
BEGIN ... EXCEPTION WHEN name THEN ... END;
RAISE_APPLICATION_ERROR(-20000..-20999, msg, TRUE)
PRAGMA EXCEPTION_INIT(name, code)
WHEN OTHERS -> log + RAISE
declaration errors go to the outer block
autonomous transaction for error log
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [PL/SQL Language Reference: Error Handling](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/plsql-error-handling.html)
- [PL/SQL Packages: DBMS_UTILITY](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_UTILITY.html)
