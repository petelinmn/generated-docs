---
title: "Compliance: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 14-compliance
part: 3
tags: [compliance, soc2, iso-27001, cis-benchmark, audit-evidence, controls, continuous-compliance, risk-register, policy]
versions: "SOC 2, ISO/IEC 27001:2022, CIS Benchmarks (общее описание / general description), Python 3.14"
status: draft
updated: 2026-12-15
---

# Compliance: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [infrastructure security fundamentals](../01-fundamentals/basics.en.md), [host hardening](../02-host-hardening/basics.en.md) · **Time:** ~2 h

The model is written in Python 3.14 with a fixed date so that the result is deterministic; the output was copied from the run.

## What the standards require

- **SOC 2** — an auditor's report that the organization's measures meet the trust criteria (security is the mandatory category; there are others: availability, processing integrity, confidentiality, privacy).
- **ISO/IEC 27001** — an information security management system (ISMS): processes, risk assessment, a set of measures (Annex A), certification.
- **CIS Benchmarks and Controls** — detailed lists of settings and practices that checks rely on ([host hardening](../02-host-hardening/basics.en.md)).
Each standard describes "what" but not "how": the way is yours to choose.

## A control and evidence

A control is a measure with an owner and a way to check it; evidence is a fresh artifact that it works.

```python
TODAY = date(2026, 12, 15)   # fixed for determinism

CONTROLS = {
    "AC-1": {"title": "MFA for administrators", "owner": "it", "check": "auto"},
    "AC-2": {"title": "Quarterly access review", "owner": "security", "check": "manual"},
    "CM-1": {"title": "Encrypted storage", "owner": "platform", "check": "auto"},
    "VM-1": {"title": "Critical patches in 7 days", "owner": "platform", "check": "auto"},
    "IR-1": {"title": "Incident drill yearly", "owner": "security", "check": "manual"},
}
FRAMEWORKS = {
    "soc2-like": ["AC-1", "AC-2", "CM-1", "VM-1", "IR-1"],
    "iso-like": ["AC-1", "CM-1", "IR-1"],
}
EVIDENCE = {
    "AC-1": {"date": date(2026, 12, 10), "result": "pass"},
    "AC-2": {"date": date(2026, 6, 20), "result": "pass"},
    "CM-1": {"date": date(2026, 12, 14), "result": "fail"},
    "IR-1": {"date": date(2026, 9, 2), "result": "pass"},
}
MAX_AGE = {"auto": 7, "manual": 120}   # days an evidence item stays fresh
```

Freshness: an automated check lives a week, a manual one 120 days.

```python
def status(cid):
    ev = EVIDENCE.get(cid)
    if ev is None:
        return "no evidence"
    age = (TODAY - ev["date"]).days
    if age > MAX_AGE[CONTROLS[cid]["check"]]:
        return f"stale ({age} days)"
    return ev["result"]

for cid in CONTROLS:
    print(f"{cid} {CONTROLS[cid]['title']:30} {status(cid)}")
```

```text
AC-1 MFA for administrators         pass
AC-2 Quarterly access review        stale (178 days)
CM-1 Encrypted storage              fail
VM-1 Critical patches in 7 days     no evidence
IR-1 Incident drill yearly          pass
```

- `AC-1` and `IR-1`: fresh positive results;
- `AC-2`: the manual check is stale (178 days > 120);
- `CM-1`: a fresh result, but the check failed;
- `VM-1`: no evidence at all.

## Audit readiness

```python
def readiness(fw):
    items = [status(c) for c in FRAMEWORKS[fw]]
    return sum(s == "pass" for s in items), len(items)

for fw in FRAMEWORKS:
    ok, n = readiness(fw)
    print(f"{fw}: {ok}/{n} controls with fresh passing evidence")
```

```text
soc2-like: 2/5 controls with fresh passing evidence
iso-like: 2/3 controls with fresh passing evidence
```

## One control — several standards

```python
# one control, several frameworks: reuse evidence
reuse = {c: [fw for fw, cs in FRAMEWORKS.items() if c in cs] for c in CONTROLS}
print("shared controls:", [c for c, fws in reuse.items() if len(fws) > 1])
```

```text
shared controls: ['AC-1', 'CM-1', 'IR-1']
```

A single set of measures with mapping removes duplicate work.

## Exceptions

```python
# exceptions must expire
EXC = [{"control": "CM-1", "until": date(2026, 12, 31), "reason": "legacy volume, migration planned"},
       {"control": "AC-2", "until": date(2026, 11, 1), "reason": "reviewer on leave"}]
for e in EXC:
    print(e["control"], "exception", "active" if e["until"] >= TODAY else "EXPIRED", "until", e["until"])
```

```text
CM-1 exception active until 2026-12-31
AC-2 exception EXPIRED until 2026-11-01
```

An exception without an expiry is a hidden violation: an expired one counts as a failed control.

> ⚠️ Verify: the SOC 2, ISO/IEC 27001 and CIS requirements are described in general terms, without numbers of specific criteria and clauses (they depend on the version and audit scope), and do not replace an auditor's advice. Check the numbering and count of the ISO/IEC 27001:2022 (Annex A) controls and the SOC 2 trust criteria against the current standard texts. The control model is educational: identifiers like `AC-1` are made up for the example.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [AICPA: SOC 2 (Trust Services Criteria)](https://www.aicpa-cima.com/topic/audit-assurance/audit-and-assurance-greater-than-soc-2)
- [ISO/IEC 27001:2022](https://www.iso.org/standard/27001)
- [CIS Controls](https://www.cisecurity.org/controls)
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework)
- [CIS Benchmarks](https://www.cisecurity.org/cis-benchmarks)
