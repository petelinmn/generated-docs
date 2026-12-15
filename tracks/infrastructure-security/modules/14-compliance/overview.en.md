---
title: "Compliance"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 14-compliance
part: 3
levels: [1, 2, 3, 4]
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
versions: "SOC 2, ISO/IEC 27001:2022, CIS Benchmarks (общее описание / general description), Python 3.14"
status: draft
updated: 2026-12-15
---

# Compliance

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Compliance is the ability to prove that security measures exist and work, by the requirements of a standard or law (SOC 2, ISO/IEC 27001, CIS, etc.). It is not a replacement for security but its verifiable confirmation: controls with owners, regular evidence, an audit. The best way is continuous compliance: checks are automatic and evidence is collected by itself, not in a panic before the audit.

## Key ideas

- A control is a specific measure with an owner and a way to check it.
- Evidence is a fresh artifact: a check result, a configuration snapshot, a log entry.
- One control covers requirements of several standards (mapping).
- Automated checks give fresh evidence; manual ones have an age limit.
- Exceptions are recorded with a reason and an expiry; expired ones count as violations.
- A risk register links measures with threats and priorities.
- Compliance ≠ security: you can pass an audit and still be vulnerable.

## Minimal example

```text
AC-1 MFA for administrators         pass
CM-1 Encrypted storage              fail
```

## When to use and when not to

- ✅ Selling to enterprise customers, regulated industries, audit requests.
- ✅ A single picture of measures and evidence for several standards is needed.
- ❌ Fitting a system to a checklist without reducing real risk.
- ❌ Collecting evidence by hand before the audit.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | controls, evidence, freshness, exceptions |
| [2. Advanced](advanced.en.md) | mapping standards, audit, continuous compliance |
| [3. Expert](expert.en.md) | gotchas, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: PKI operations](../13-pki-operations/overview.en.md)
- [Infrastructure security fundamentals](../01-fundamentals/overview.en.md)
- [Vulnerability management](../10-vulnerability-management/overview.en.md)
- [Host hardening: CIS](../02-host-hardening/overview.en.md)
- [Application security](../../../application-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
