---
title: "JSON and XML: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 08-json-xml
part: 2
tags: [mssql,json,xml,openjson,computed-column]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# JSON and XML: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## lax and strict modes

A path can state a mode: `lax` (default) returns `NULL` when something is missing, `strict` raises an error.

```sql
SELECT JSON_VALUE(N'{}', '$.zzz');          -- NULL
SELECT JSON_VALUE(N'{}', 'strict $.zzz');   -- error 13608
```

## Reference

| Function | Purpose |
|---|---|
| `ISJSON` | check |
| `JSON_VALUE` | a scalar |
| `JSON_QUERY` | a fragment |
| `JSON_MODIFY` | a modified copy |
| `JSON_PATH_EXISTS` (2022) | does the path exist |
| `JSON_OBJECT`, `JSON_ARRAY` (2022) | building |
| `OPENJSON` | into rows |
| `FOR JSON AUTO / PATH` | from rows |

`type` in `OPENJSON`: 0 null, 1 string, 2 number, 3 boolean, 4 array, 5 object.

## XML

There is a separate `xml` type with its own methods and XML indexes.

```sql
DECLARE @x xml = N'<r><item id="1">A</item><item id="2">B</item></r>';
SELECT @x.value('(/r/item/@id)[2]', 'int'),            -- 2
       @x.value('(/r/item)[1]', 'nvarchar(10)'),       -- A
       @x.exist('/r/item[@id="3"]');                   -- 0
SELECT n.value('@id', 'int'), n.value('.', 'nvarchar(10)')
FROM @x.nodes('/r/item') AS t(n);                      -- (1, A), (2, B)
```

Methods: `value`, `query`, `exist`, `nodes`, `modify`. Build XML with `FOR XML PATH`.

## Gotchas

- `JSON_VALUE` returns at most 4000 characters: a longer value gives `NULL` in lax mode. Use `OPENJSON ... WITH (nvarchar(max))`.
- `JSON_MODIFY` with `NULL` in lax mode **removes** the property.
- The result of `JSON_VALUE` is a string: `CAST` before comparing numbers.
- Nested JSON text gets escaped; wrap it in `JSON_QUERY` to insert it as an object.

## Trade-offs

| | Columns | JSON | XML |
|---|---|---|---|
| schema | rigid | free | can be validated with XSD |
| search | indexes | through computed columns | XML indexes |
| when | core data | rare, varied attributes | integration with XML systems |

## Interview questions

**1. Does SQL Server 2022 have a `json` type?**

<details><summary>Answer</summary>

No, it is stored in `nvarchar`.

</details>

**2. `JSON_VALUE` versus `JSON_QUERY`?**

<details><summary>Answer</summary>

A scalar versus an object or array.

</details>

**3. How do you index a property?**

<details><summary>Answer</summary>

A computed column and an index.

</details>

**4. What does `strict` do?**

<details><summary>Answer</summary>

It turns a missing path into an error.

</details>

**5. Trick: how do you remove a property?**

<details><summary>Answer</summary>

`JSON_MODIFY(..., NULL)` in lax mode.

</details>

**6. What does `OPENJSON ... WITH` give?**

<details><summary>Answer</summary>

Typed columns.

</details>

**7. How do you validate input?**

<details><summary>Answer</summary>

A `CHECK (ISJSON(doc) = 1)` constraint; check structure separately.

</details>

**8. When is JSON a poor choice?**

<details><summary>Answer</summary>

When fields are joined, filtered and constrained.

</details>

**9. Which methods does `xml` have?**

<details><summary>Answer</summary>

`value`, `query`, `exist`, `nodes`, `modify`.

</details>

**10. Why did a long string from `JSON_VALUE` become `NULL`?**

<details><summary>Answer</summary>

The 4000-character limit.

</details>

## Cheat sheet

- Check `ISJSON`.
- Filter by a computed column.
- Long values: `OPENJSON`.

## Sources

- [JSON path expressions](https://learn.microsoft.com/sql/relational-databases/json/json-path-expressions-sql-server?view=sql-server-ver16)
- [JSON_VALUE](https://learn.microsoft.com/sql/t-sql/functions/json-value-transact-sql?view=sql-server-ver16)
- [xml data type methods](https://learn.microsoft.com/sql/t-sql/xml/xml-data-type-methods?view=sql-server-ver16)

## Related materials

- [Performance](../09-performance-plans/overview.en.md)
