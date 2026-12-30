---
title: "Governance and cost: advanced"
lang: en
track: data-engineering
kind: module
doc: advanced
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Governance and cost: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Restricting rows and columns

```sql
CREATE VIEW customers_masked AS
SELECT id, city, substr(email, 1, 1) || '***' AS email FROM customers;
```

Rights are granted on the view, not the table. Many warehouses have built-in policies.

## Retention

By partitions: delete older than N; consider copies, exports, backups and old table versions.

## Deletion on request

Lineage shows where a person's data went. It is simpler when direct identifiers lie in one table and others refer to a surrogate key.

## Cost accounting

Tags by team and pipeline, budgets and notifications, a ranking of expensive queries.

## Best practices

- Descriptions and PII tags next to model code.
- Access review on a schedule.

## Common mistakes

- ❌ Exports into personal files that drop out of accounting.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [PostgreSQL: Row security policies](https://www.postgresql.org/docs/current/ddl-rowsecurity.html)
- [FinOps Foundation: Framework](https://www.finops.org/framework/)
