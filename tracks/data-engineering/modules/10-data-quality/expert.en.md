---
title: "Data quality: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 10-data-quality
part: 3
tags: [data-engineering, data-quality, data-contracts, data-observability, data-testing]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data quality: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Priorities

Check first what decisions are made from. Data SLOs: freshness, completeness, share of days without incidents.

## Incidents

Detect → stop spreading → assess affected reports by lineage → fix and recompute → review causes.

## Reconciliation

Counts and sums by period, checksums by key.

## Gotchas

- `NULL` passes neither `< 0` nor `>= 0`.
- `unique` does not count `NULL` duplicates.
- A check on a sample misses the rare.
- Freshness by load time hides old data.
- Thresholds age as the business grows.

## Trade-offs

Strictness against availability: a stopped pipeline is damage too.

## Code review

Bad:

```python
df = df.dropna()
df = df[df.total >= 0]
publish(df)
```

Comments: rows vanish without a trace; an empty result gets published.

Better: bad ones into quarantine with a reason, check the share and volume, then publish.

## Code review checklist

- What is checked and what is not?
- Is volume checked?
- What happens on failure?
- Who gets the signal?

## Interview questions

**1. Quality dimensions?**

<details><summary>Answer</summary>

Uniqueness, completeness, validity, consistency, freshness.

</details>

**2. Why is a green pipeline not enough?**

<details><summary>Answer</summary>

It checks execution, not content.

</details>

**3. The blind spot of row checks?**

<details><summary>Answer</summary>

Empty data.

</details>

**4. What is a contract?**

<details><summary>Answer</summary>

The producer's guarantees.

</details>

**5. Quarantine?**

<details><summary>Answer</summary>

Set-aside bad rows.

</details>

**6. Write–audit–publish?**

<details><summary>Answer</summary>

Checking before publication.

</details>

**7. How to set a volume threshold?**

<details><summary>Answer</summary>

From history with seasonality.

</details>

**8. Who owns quality?**

<details><summary>Answer</summary>

An assigned dataset owner, usually the producer.

</details>

**9. How to fight alert fatigue?**

<details><summary>Answer</summary>

Separate severity, delete useless ones.

</details>

**10. Why lineage in an incident?**

<details><summary>Answer</summary>

To find what is affected.

</details>

**11. Checking `NULL`?**

<details><summary>Answer</summary>

Only `IS NULL`.

</details>

## Cheat sheet

- Key, gaps, range, links, freshness, volume — and an action.

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [Google SRE: Service level objectives](https://sre.google/sre-book/service-level-objectives/)
- [dbt: Source freshness](https://docs.getdbt.com/docs/deploy/source-freshness)
