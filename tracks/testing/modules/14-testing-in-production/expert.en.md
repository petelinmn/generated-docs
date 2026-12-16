---
title: "Testing in production: expert theory"
lang: en
track: testing
kind: module
doc: expert
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Testing in production: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What makes checks safe

| Mechanism | What it limits |
|---|---|
| traffic share | the number of affected |
| automatic rollback | duration |
| a flag kill switch | reaction time |
| isolation of test data | data damage |
| SLOs and error budget | overall risk |

## Flag debt

Every flag doubles the code paths. Temporary rollout flags are removed after full enabling, otherwise nobody tests the combinations.

## Reference

| Approach | Risk | When |
|---|---|---|
| feature flag | low with fast switch-off | gradual enabling |
| canary | a share of traffic | a new version |
| blue-green | full switch | fast rollback |
| shadow | no effect on the answer | rewriting logic |
| synthetic | minimal | constant control |
| chaos | controlled | resilience |

Tools: LaunchDarkly, OpenFeature, Argo Rollouts, Flagger, Chaos Mesh, Azure Chaos Studio.

## Gotchas

### Gotcha 1. The built-in `hash()` for a bucket

In Python it differs between processes, so a user "jumps". Take a stable hash.

### Gotcha 2. A shadow write

A shadow call that writes to a database or charges is a real operation.

### Gotcha 3. Only technical metrics

There are no errors but conversion fell: watch business indicators too.

## Code review checklist

- [ ] There is a fast rollback or kill switch
- [ ] Metrics and thresholds are set in advance
- [ ] Rollout is staged
- [ ] Test data is marked
- [ ] Shadow code has no side effects
- [ ] Temporary flags have a removal date

## Interview questions

**1. Why test in production?**

<details><summary>Answer</summary>

Traffic and data cannot be fully reproduced.

</details>

**2. What is a canary?**

<details><summary>Answer</summary>

A new version on a small share of traffic.

</details>

**3. How is blue-green different?**

<details><summary>Answer</summary>

Switching all traffic between two environments.

</details>

**4. What is shadow testing?**

<details><summary>Answer</summary>

New code runs without affecting the answer.

</details>

**5. Trick: does this replace pre-release tests?**

<details><summary>Answer</summary>

No, it is an additional layer.

</details>

**6. What is a feature flag?**

<details><summary>Answer</summary>

A switch of behaviour without a deployment.

</details>

**7. The principle of chaos engineering?**

<details><summary>Answer</summary>

Test a resilience hypothesis with a controlled failure.

</details>

**8. What is synthetic monitoring?**

<details><summary>Answer</summary>

Regular artificial scenarios from outside.

</details>

**9. How to choose the canary share?**

<details><summary>Answer</summary>

So that enough requests accumulate and the risk is acceptable.

</details>

**10. Why is A/B not the same as canary?**

<details><summary>Answer</summary>

Different goals: product and release safety.

</details>

## Cheat sheet

```text
flags: stable hash -> percent rollout, kill switch
canary: compare with baseline, require enough traffic
shadow: compute, compare, never write
chaos: hypothesis, small blast radius, abort button
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Martin Fowler: Canary Release](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Principles of Chaos Engineering](https://principlesofchaos.org/)
- [Google SRE Workbook: Canarying Releases](https://sre.google/workbook/canarying-releases/)
