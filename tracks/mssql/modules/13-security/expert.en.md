---
title: "Security: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 13-security
part: 3
tags: [mssql,security,roles,row-level-security,encryption,data-masking]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Security: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Encryption and masking

| Tool | Protects against | Does not protect against |
|---|---|---|
| connection TLS | interception on the network | the server administrator |
| TDE | theft of data, log and backup files | queries through the server; the network channel |
| Always Encrypted | the server and its administrators not seeing values; keys live outside the database | restricts queries on encrypted columns |
| Dynamic Data Masking | casual display of values | **not a protection against deliberate extraction** |

Right after enabling TDE back up the certificate and private key: without them the database cannot be restored.

## The masking trap

```sql
ALTER SECURITY POLICY sec.orders_policy WITH (STATE = OFF);
ALTER TABLE sales.orders ALTER COLUMN card ADD MASKED WITH (FUNCTION = 'partial(0,"XXXX-",4)');
REVOKE SELECT ON sales.orders (card) FROM app_user;
EXECUTE AS USER = 'app_user';
SELECT card FROM sales.orders WHERE id = 1;                      -- XXXX-1111
SELECT COUNT(*) FROM sales.orders WHERE card = '4111111111111111';  -- 1: the value is still testable
REVERT;
```

## SQL injection

Parameterization is mandatory ([module 07](../07-programmability/advanced.en.md)); least privilege limits the damage.

## Principles

- Only the permissions needed.
- Permissions to roles, not people.
- Audit significant actions (SQL Server Audit).
- Prefer domain or Entra ID authentication over passwords in connection strings.

## Trade-offs

RLS moves the rule into the database and applies to every client, but complicates debugging and plans. A check in the application is simpler but can be forgotten in a new query.

## Interview questions

**1. Login versus user?**

<details><summary>Answer</summary>

Server level versus database level.

</details>

**2. `DENY` versus a role's `GRANT`?**

<details><summary>Answer</summary>

`DENY` wins.

</details>

**3. `REVOKE` versus `DENY`?**

<details><summary>Answer</summary>

It removes an assignment instead of forbidding.

</details>

**4. What is ownership chaining?**

<details><summary>Answer</summary>

With a common owner, rights on the object inside a procedure are not checked.

</details>

**5. What does TDE do?**

<details><summary>Answer</summary>

Encrypts data on disk.

</details>

**6. Trick: does masking protect against an administrator or guessing queries?**

<details><summary>Answer</summary>

No.

</details>

**7. What do `FILTER` and `BLOCK` predicates give?**

<details><summary>Answer</summary>

Hiding rows and forbidding writes.

</details>

**8. When is Always Encrypted needed?**

<details><summary>Answer</summary>

When the server must not see the values.

</details>

**9. What do you keep when enabling TDE?**

<details><summary>Answer</summary>

The certificate and private key.

</details>

**10. How do you grant one action?**

<details><summary>Answer</summary>

A procedure and `EXECUTE`.

</details>

## Cheat sheet

- Not `sa`.
- Roles and schemas.
- Parameters, not concatenation.
- Back up keys and certificates.

## Sources

- [Transparent data encryption](https://learn.microsoft.com/sql/relational-databases/security/encryption/transparent-data-encryption?view=sql-server-ver16)
- [Always Encrypted](https://learn.microsoft.com/sql/relational-databases/security/encryption/always-encrypted-database-engine?view=sql-server-ver16)
- [Dynamic data masking](https://learn.microsoft.com/sql/relational-databases/security/dynamic-data-masking?view=sql-server-ver16)
- [SQL Server Audit](https://learn.microsoft.com/sql/relational-databases/security/auditing/sql-server-audit-database-engine?view=sql-server-ver16)

## Related materials

- [Backups](../12-backups-and-recovery/overview.en.md)
