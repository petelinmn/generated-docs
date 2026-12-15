---
title: "Detection and monitoring"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 11-detection-and-monitoring
part: 3
levels: [1, 2, 3, 4]
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
versions: "Python 3.14 (модель / model); Falco, SIEM (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Detection and monitoring

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Detection is the ability to notice in time that protection has been bypassed. You need logs (who, what, when, from where), their centralized collection, rules and analytics (a SIEM, runtime detectors like Falco, EDR on hosts), alerts with low noise and people responsible for response. The key metrics are time to detect and alert precision.

## Key ideas

- Logs: sign-ins, privilege escalation, configuration and data changes, network connections.
- Centralized collection to a place the attacker cannot reach.
- Rules: thresholds, event sequences, known-bad patterns (Sigma-like).
- Runtime detectors (Falco) catch suspicious process and container behavior.
- Mapping to tactics and techniques (MITRE ATT&CK) shows coverage gaps.
- Alert quality: too many false ones — people stop reading them.
- Every alert has an owner, a response time and a runbook.

## Minimal example

```text
brute-force sources: ['203.0.113.7'] {'203.0.113.7': 5}
critical: login success after brute force: root from 203.0.113.7 via password
```

## When to use and when not to

- ✅ Any system in production: without observation a breach can last for months.
- ✅ Critical actions: administration, data access, permission changes.
- ❌ Collecting everything without rules and owners: data exists, detection does not.
- ❌ Keeping logs only on the host itself.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | logs, parsing, rules, thresholds |
| [2. Advanced](advanced.en.md) | Falco, a SIEM, EDR, alert quality |
| [3. Expert](expert.en.md) | ATT&CK, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: vulnerability management](../10-vulnerability-management/overview.en.md)
- [Next module: incident response](../12-incident-response/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Host hardening: audit](../02-host-hardening/overview.en.md)
- [Container security](../05-container-security/overview.en.md)
- [Track glossary](../../glossary.en.md)
