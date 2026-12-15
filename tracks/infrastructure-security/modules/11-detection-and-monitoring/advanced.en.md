---
title: "Detection and monitoring: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 11-detection-and-monitoring
part: 3
tags: [detection, siem, falco, edr, log-analysis, alerting, sigma-rules, brute-force, audit-log, mttd]
versions: "Python 3.14 (модель / model); Falco, SIEM (концепции / concepts)"
status: draft
updated: 2026-12-15
---

# Detection and monitoring: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The detection pipeline

Sources (hosts, cloud, Kubernetes, network, applications) → collection and normalization → storage → rules and analytics → alerts → response ([response](../12-incident-response/overview.en.md)). A common field schema eases rules and search.

## Runtime detectors

Falco observes system calls and kernel events and matches them against rules (a shell in a container, writes to sensitive directories, unexpected connections). An example rule:

```yaml
- rule: Shell spawned in container
  desc: Detect a shell started inside a container
  condition: evt.type = execve and container.id != host and proc.name in (bash, sh)
  output: "Shell in container (user=%user.name container=%container.name cmd=%proc.cmdline)"
  priority: WARNING
  tags: [container, shell]
```

Good rules are close to attack behavior and rarely fire in normal operation; noise is reduced with exceptions for known operations.

## Hosts and network

EDR watches processes and files on endpoints and allows isolating a host. Network logs (flows, DNS, proxy) show contact with external addresses and lateral movement ([network](../03-network-security/overview.en.md)).

## ATT&CK coverage

Map rules to MITRE ATT&CK techniques: gaps in tactics (initial access, persistence, privilege escalation, lateral movement, exfiltration) show what you will not see.

## Alerts

- Every alert is an action: an owner, a deadline, a runbook.
- Severity reflects real damage, not rule convenience.
- Noise is reduced by data (rule precision), not by switching off.
- On-call and escalation are mandatory, otherwise alerts get lost.

## Privacy

Logs may contain personal data and secrets: mask, restrict access and retention.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [Falco: Rules](https://falco.org/docs/concepts/rules/)
- [Sigma: Generic signature format for SIEM](https://github.com/SigmaHQ/sigma-specification)
- [MITRE ATT&CK](https://attack.mitre.org/)
- [NIST SP 800-92: Guide to Computer Security Log Management](https://csrc.nist.gov/pubs/sp/800/92/final)
- [OWASP: Logging Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Logging_Cheat_Sheet.html)
