---
title: "Payment system: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: payment-system
part: 3
tags: [payments,idempotency,ledger,reconciliation,state-machine,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Payment system: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Reconciliation

Even with perfect code records drift apart: lost notifications, manual operations at the provider, bugs. Compare your records with its report regularly:

```csharp
public static class Reconciliation
{
    public static IReadOnlyList<Difference> Compare(IEnumerable<Record> ours, IEnumerable<Record> theirs)
    {
        var mine = ours.ToDictionary(r => r.Reference, r => r.AmountCents);
        var report = theirs.ToDictionary(r => r.Reference, r => r.AmountCents);

        return mine.Keys.Union(report.Keys)
            .Order(StringComparer.Ordinal)
            .Select(k => new Difference(
                k,
                mine.TryGetValue(k, out var a) ? a : null,
                report.TryGetValue(k, out var b) ? b : null))
            .Where(d => d.Ours != d.Theirs)
            .ToList();
    }
}
```

[Ex04_Reconciliation.cs](code/Examples/Ex04_Reconciliation.cs)

A difference is a case to investigate, not a reason to quietly fix your data.

## Scale and contention

A balance recomputed from all entries does not scale: keep snapshots or a balance row updated in the same transaction. Split a hot account (a marketplace's, say) into several sub-accounts.

## Failures

| Failure | Response |
|---|---|
| provider reply lost | state "unknown", query the status with the same key |
| webhook never arrives | polling and reconciliation |
| webhook twice | state machine and a unique `transaction_id` |
| database down | do not accept payments: refusing beats losing |

## Interview questions

**1. How do you avoid charging twice?**

<details><summary>Answer</summary>

An idempotency key on every hop, including the provider call; unique indexes.

</details>

**2. Why double entry?**

<details><summary>Answer</summary>

Money neither appears nor disappears; a mismatch is visible at once.

</details>

**3. What do you do on a timeout?**

<details><summary>Answer</summary>

Do not treat it as failure; find out the status.

</details>

**4. Trick: is reconciliation needed if you have webhooks?**

<details><summary>Answer</summary>

Yes.

</details>

## Related materials

- [Distributed transactions](../../modules/10-distributed-transactions/overview.en.md)
- [Security](../../modules/15-security-architecture/overview.en.md)

## Sources

- [PCI Security Standards Council](https://www.pcisecuritystandards.org/)
