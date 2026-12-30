---
title: "Governance and cost: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Governance and cost: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Anonymity

Removing names does not make data anonymous: a combination of rare traits points to a person. Techniques: aggregation, k-anonymity, differential privacy.

## Keys

Kept in a secrets manager with access separate from the data; rotation requires recomputation or a key version next to the code.

## Crypto-shredding

Encrypting each person's data with their own key: deleting the key makes copies unreadable.

## Organization

A central team versus data mesh: ownership by domains under common rules.

## Gotchas

- Personal data in logs and free-text fields.
- A short truncated hash gives collisions.
- An aggregate over a group of one reveals them.
- A date partition does not help without a filter on it.
- The deleted lives on in old versions and copies.

## Trade-offs

Freedom of analytics against risk and the cost of control.

## Code review

Bad:

```python
df["user"] = df.email.map(lambda e: hashlib.md5(e.encode()).hexdigest())
log.info("loaded %s", df.head())
```

Comments: a keyless hash is revealed; personal data in a log.

Better: HMAC with a key from a secrets store, normalization, log only counts.

## Code review checklist

- What personal data appeared?
- Is it needed at all?
- Is it absent from logs and copies?
- Are there an owner and a retention period?

## Interview questions

**1. What is a data catalog?**

<details><summary>Answer</summary>

A description of datasets and owners.

</details>

**2. Pseudonymization versus anonymization?**

<details><summary>Answer</summary>

Reversible with extra information versus irreversible.

</details>

**3. Why HMAC and not SHA-256?**

<details><summary>Answer</summary>

Without the key it cannot be brute-forced.

</details>

**4. Least privilege?**

<details><summary>Answer</summary>

Only what is needed.

</details>

**5. How to delete a user from a lake?**

<details><summary>Answer</summary>

Find by lineage, delete, clean old versions.

</details>

**6. What lowers the cost of a query?**

<details><summary>Answer</summary>

Fewer partitions and columns read.

</details>

**7. What is retention?**

<details><summary>Answer</summary>

When to delete.

</details>

**8. Why cost tags?**

<details><summary>Answer</summary>

To tie to owners.

</details>

**9. What is data mesh?**

<details><summary>Answer</summary>

Data ownership by domains.

</details>

**10. Crypto-shredding?**

<details><summary>Answer</summary>

Deleting a key instead of data.

</details>

**11. Where does PII hide?**

<details><summary>Answer</summary>

Logs, comments, exports.

</details>

## Cheat sheet

- Owner → classification → access → retention → cost.

## Related materials

- [Cryptography](../../../cryptography/overview.en.md)

## Sources

- [NIST SP 800-188: De-identifying government datasets](https://csrc.nist.gov/pubs/sp/800/188/final)
- [OWASP: Logging cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
