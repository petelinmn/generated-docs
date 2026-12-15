---
title: "Compliance: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 14-compliance
part: 3
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
versions: "SOC 2, ISO/IEC 27001:2022, CIS Benchmarks (общее описание / general description), Python 3.14"
status: draft
updated: 2026-12-15
---

# Compliance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**Evidence freshness.** Evidence describes a moment: "as of 1 December MFA is on" says nothing about the 15th. So each type of check gets a lifetime: automated — hours or days, manual — a quarter or a year. The model counts age in days against a fixed date (determinism) and gives `stale (N days)` (verified).

**Three control states.** No evidence, stale evidence, fresh evidence — then `pass` or `fail`. For an audit all three matter: "no evidence" equals "does not work".

**Mapping.** A control is linked to requirements of several standards (`shared controls` in the model). This reduces duplication but needs careful mapping and review when new standard versions appear.

**Exceptions.** They keep a reason and an expiry; an expired exception (`EXPIRED`, verified) is an open problem.

**What standards do not say.** They do not guarantee absence of vulnerabilities: this is a check that processes and measures exist at a moment or over an audit period.

> ⚠️ Verify: the SOC 2, ISO/IEC 27001 and CIS requirements are described in general terms, without numbers of specific criteria and clauses (they depend on the version and audit scope), and do not replace an auditor's advice. Check the numbering and count of the ISO/IEC 27001:2022 (Annex A) controls and the SOC 2 trust criteria against the current standard texts. The control model is educational: identifiers like `AC-1` are made up for the example.

## Reference

| Concept | What it is | Example |
|---|---|---|
| a control | a measure with an owner and a check | MFA for administrators |
| evidence | a fresh artifact | a check report with a date |
| mapping | one control — many standards | `shared controls` |
| an exception | a recorded deviation | a reason and an expiry |
| a risk register | threats and decisions | owner, residual risk |
| policy/procedure | a rule/how to do | approved, current |
| audit scope | systems and processes under review | explicitly described |
| continuous compliance | constant automated checks | CI, CSPM |

## Gotchas

### Gotcha 1. "No evidence" means "no"

`VM-1` without evidence does not count even if patches are applied (verified).

### Gotcha 2. Stale evidence

`AC-2` at 178 days > 120 is not accepted (verified); automate and refresh.

### Gotcha 3. Compliance ≠ security

An audit checks measures, not the absence of vulnerabilities; passing an audit and being breached is possible.

### Gotcha 4. Paper security

A policy not followed in practice is the auditor's main finding.

### Gotcha 5. Expired exceptions

The `AC-2` exception expired on 1 November (verified): the control fails again.

### Gotcha 6. Outdated mapping

Standards are updated; review the mapping with new versions.

## Code review checklist

- [ ] Each control has an owner, a way to check and an evidence age limit.
- [ ] Evidence is collected automatically and stored with a date.
- [ ] Controls are mapped to all applicable standards.
- [ ] Exceptions are recorded with a reason and an expiry; expired ones are closed.
- [ ] There is a risk register with owners and decisions.
- [ ] Policies are current and match practice.
- [ ] The audit scope and the systems in it are described.

## Interview questions

**1. What is a control and what is evidence?**

<details><summary>Answer</summary>

A control is a measure with an owner and a check; evidence is a fresh artifact of it working.

</details>

**2. (Trick) (Trick) Patches are applied but there are no reports. Is the control met?**

<details><summary>Answer</summary>

Not for an audit: "no evidence" does not count (`VM-1`).

</details>

**3. Why an evidence age limit?**

<details><summary>Answer</summary>

Evidence describes a moment; stale evidence says nothing about today's state.

</details>

**4. How are automated checks better than manual ones?**

<details><summary>Answer</summary>

Constantly fresh evidence without audit preparation.

</details>

**5. (Trick) (Trick) An organization passed SOC 2. Does that mean it is secure?**

<details><summary>Answer</summary>

No: an audit checks measures and processes, not the absence of vulnerabilities.

</details>

**6. What is control mapping?**

<details><summary>Answer</summary>

One control covers requirements of several standards.

</details>

**7. What to do with an exception?**

<details><summary>Answer</summary>

Record it with a reason and an expiry; treat an expired one as a violation.

</details>

**8. What is a risk register?**

<details><summary>Answer</summary>

A list of risks with an assessment, owner, measures and a decision.

</details>

**9. (Trick) (Trick) What is "paper security"?**

<details><summary>Answer</summary>

Documents exist, practice does not — the main audit finding.

</details>

**10. What is continuous compliance?**

<details><summary>Answer</summary>

Constant automated checks and evidence collection instead of a rush before the audit.

</details>

## Cheat sheet

```text
a control = a measure + owner + check
evidence fresh and dated
no evidence = not met
standards mapping   exceptions with an expiry
continuous compliance   compliance ≠ security
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [AICPA: SOC 2 (Trust Services Criteria)](https://www.aicpa-cima.com/topic/audit-assurance/audit-and-assurance-greater-than-soc-2)
- [ISO/IEC 27001:2022](https://www.iso.org/standard/27001)
- [CIS Controls](https://www.cisecurity.org/controls)
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
