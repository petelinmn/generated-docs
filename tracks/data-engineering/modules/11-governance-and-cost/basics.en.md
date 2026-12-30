---
title: "Governance and cost: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Governance and cost: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-data-warehouse-modeling/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop warehouse has three hundred tables. A new analyst chooses between `sales`, `sales_v2` and `sales_final`. Email addresses are visible to all. The cloud bill has doubled and nobody knows why.

By the end you can bring basic order: owners and descriptions, access restriction, protection of personal data and cost control.

## The model

A library: the catalogue says what there is and where; departments have keepers; some holdings are not lent to all; old ones are written off by rules; floor space is paid for.

```mermaid
flowchart LR
  C["catalog: what and whose"] --> A["access: who may see"] --> R["retention: how long"] --> M["cost: what it takes"]
```

## Key concepts

**A data catalog** is a list of datasets with descriptions, owners and origin.

**An owner** answers for the meaning and quality of a dataset.

**Personal data** (PII) is anything that identifies a person directly or together with other information.

**Least privilege** is access only to what the work needs.

**Masking** shows part of a value. **Pseudonymization** replaces an identifier with a stable code, keeping the ability to join tables.

**Retention** is after how long data is deleted.

## Protecting an identifier and the price of reading

```python
import hashlib, hmac, os, tempfile
import duckdb

KEY = b"keep-this-in-a-secret-store"
emails = ["anna@example.com", "boris@example.com"]

def plain_hash(value):
    return hashlib.sha256(value.encode()).hexdigest()[:12]

def keyed_hash(value):
    return hmac.new(KEY, value.encode(), hashlib.sha256).hexdigest()[:12]

# anyone who can guess the address can reverse a plain hash
guess = "anna@example.com"
print("plain hash found by guessing:", plain_hash(guess) == plain_hash(emails[0]))
print("keyed values:", [keyed_hash(e) for e in emails])
print("same person joins across tables:", keyed_hash("anna@example.com") == keyed_hash(emails[0]))

# cost: how much is read with and without partitions
os.chdir(tempfile.mkdtemp())
con = duckdb.connect()
con.execute("""COPY (SELECT i AS id, DATE '2026-01-01' + CAST(i % 90 AS INTEGER) AS day, i % 100 AS total
    FROM range(900000) t(i)) TO 'sales' (FORMAT parquet, PARTITION_BY (day))""")
sizes = {d: sum(os.path.getsize(os.path.join("sales", d, f)) for f in os.listdir(os.path.join("sales", d)))
         for d in os.listdir("sales")}
print("partitions:", len(sizes))
print(f"one day is {100 * sizes['day=2026-03-01'] / sum(sizes.values()):.1f}% of the bytes")
```

```text
plain hash found by guessing: True
keyed values: ['ce1c0bf43e70', 'db6d72f51be5']
same person joins across tables: True
partitions: 90
one day is 1.1% of the bytes
```

Reading it:

- A plain SHA-256 of an address is revealed by trying: it is enough to guess the address and compare. Lists of leaked addresses make this wholesale.
- An HMAC with a secret key cannot be reproduced without the key, and equal addresses give equal codes, so joins work.
- Pseudonymized data remains personal: the key holder can map it to people.
- Of 90 partitions a query for one day reads about 1% of the bytes. Without a date filter — everything.

## What spending consists of

| Item | What reduces it |
|---|---|
| storage | retention, removing copies, compression |
| computation | partition filter, only needed columns, incrementality |
| idle time | auto-stopping clusters |
| transfer between regions | keep computation near data |

Start by measuring: which queries and tables make the bulk of the bill.

## Access levels

| Layer | Who |
|---|---|
| raw data with PII | the pipeline and a few engineers |
| cleaned, pseudonymized | analysts |
| aggregated marts | all employees |

Rights are given to roles, not people, and reviewed periodically.

> ⚠️ Check: legal requirements (for example GDPR) depend on the country and case; engineering techniques are described here, not legal duties.

## What to do when

A small team needs descriptions in a repository, roles and a budget with a notification. A separate catalog (DataHub, OpenMetadata) pays off when finding data has become a noticeable problem.

## Try it yourself

<details>
<summary>Change <code>KEY</code> and compute codes again.</summary>

The codes change: old and new tables no longer join. A key change has to be planned.

</details>

<details>
<summary>Write the address as <code>Anna@Example.com</code>.</summary>

A different code. Values must be brought to one form before hashing.

</details>

<details>
<summary>Partition by <code>id</code> instead of day.</summary>

There would be hundreds of thousands of tiny directories: writing and reading become very slow. Do not run it at this volume.

</details>

## Beginner mistakes

- ❌ A keyless hash as "anonymization".
- ❌ Production personal data in a test environment.
- ❌ Keeping everything forever.
- ❌ Tables without an owner.
- ❌ Learning about spending from the bill.

## Summary

- An owner and a description for every dataset.
- Access by roles and minimum.
- Identifiers under a key, and better not collected.
- Spending is measured and tied to owners.

This is the last module of the track. Masking and deletion on request are in [advanced theory](advanced.en.md).

## Related materials

- [Identity](../../../identity/overview.en.md)

## Sources

- [Python: hmac](https://docs.python.org/3/library/hmac.html)
- [ICO: Pseudonymisation](https://ico.org.uk/for-organisations/uk-gdpr-guidance-and-resources/data-sharing/anonymisation/pseudonymisation/)
- [DuckDB: Partitioned writes](https://duckdb.org/docs/stable/data/partitioning/partitioned_writes)
