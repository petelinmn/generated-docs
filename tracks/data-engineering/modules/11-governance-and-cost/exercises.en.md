---
title: "Exercises: Governance and cost"
lang: en
track: data-engineering
kind: module
doc: exercises
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Exercises: Governance and cost

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Normalization

**Task:** make the code the same for different case and spaces.

**Expected result:** `True`.

<details><summary>Hint</summary>

`strip().lower()`.

</details>

<details><summary>Solution</summary>

```python
def stable(email):
    return keyed_hash(email.strip().lower())

print(stable(" Anna@Example.com ") == stable("anna@example.com"))
```

</details>

## 2. 🟡 A mask

**Task:** a function keeping the first letter and the domain.

**Expected result:** `a***@example.com`.

<details><summary>Hint</summary>

`partition`.

</details>

<details><summary>Solution</summary>

```python
def mask(email):
    name, _, domain = email.partition("@")
    return f"{name[:1]}***@{domain}"

print(mask("anna@example.com"))
```

</details>

## 3. 🔴 Small groups

**Task:** do not show cities with fewer than five buyers.

**Expected result:** the rare city is hidden.

<details><summary>Hint</summary>

`HAVING`.

</details>

<details><summary>Solution</summary>

```python
con.execute("CREATE TABLE buyers AS SELECT CASE WHEN i < 2 THEN 'Narva' ELSE 'Riga' END AS city, i AS id FROM range(20) t(i)")
print(con.execute("SELECT city, count(*) FROM buyers GROUP BY city HAVING count(*) >= 5").fetchall())
```

</details>
