---
title: "Dependencies and supply chain: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Dependencies and supply chain: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** a package manager (NuGet, pip, npm) · **Time:** ~1.5 h

## Why it matters

One added package pulls others with it. A mistake in any of them runs inside your process with its rights.

## Terms

| Term | What it is |
|---|---|
| CVE | identifier of a particular vulnerability |
| advisory | description: affected and fixed versions |
| CVSS | severity score |
| direct dependency | listed in the project |
| transitive | came through another package |

## A check during restore

By default NuGet checks packages on `restore` and warns:

```text
NU1903: Package 'Newtonsoft.Json' 12.0.1 has a known high severity vulnerability, https://github.com/advisories/GHSA-5crp-9r3c-p9vr
```

| Code | Severity |
|---|---|
| NU1901 | low |
| NU1902 | moderate |
| NU1903 | high |
| NU1904 | critical |

For projects targeting `net10.0` and later, transitive packages are checked too. Other ecosystems have `npm audit` and `pip-audit`.

## What to do with a finding

1. Update the package to the fixed version.
2. If there is no fix, check whether the vulnerable part is used, restrict the input or replace the package.
3. Record the decision and a review date.

## Beginner mistakes

- ❌ Ignoring warnings because "it works anyway" → ✅ fix them or accept them with a reason.
- ❌ Copying a package name from a random article → ✅ check the author and repository.
- ❌ Not updating for years → ✅ small regular updates.

## Related materials

- [Quality gates and dependency scanning](../../../cicd/modules/09-quality-gates/overview.en.md)

## Sources

- [Microsoft: Auditing package dependencies](https://learn.microsoft.com/en-us/nuget/concepts/auditing-packages)
- [OWASP Top 10:2025, A03](https://top10.owasp.org/2025/A03_2025-Software_Supply_Chain_Failures)
