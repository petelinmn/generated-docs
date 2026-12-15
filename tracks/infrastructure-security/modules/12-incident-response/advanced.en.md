---
title: "Incident response: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 12-incident-response
part: 3
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
versions: "NIST SP 800-61, Python 3.14"
status: draft
updated: 2026-12-15
---

# Incident response: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Roles and communications

- The **incident commander** makes decisions and coordinates.
- **Technical specialists** investigate and eradicate.
- **Communications** inform management, customers, regulators; one channel, one set of facts.
- **Legal/compliance** determine notification duties.
Messages are sent over a backup channel: the main one may be compromised.

## Containment in practice

Short-term — isolate the host (network, security group), revoke sessions and keys ([secrets](../04-secrets-management/overview.en.md)); long-term — replace systems. Do not power off a node at once: memory holds evidence. Credential compromise — rotate all affected ones and look for side access.

## Forensics

Order of volatility: memory and network connections first, then disk, then logs. Work with copies, compute hashes, keep a chain of custody (who, when, what) — as in the model. Cloud: disk snapshots and preserving logs before deletion ([cloud](../07-cloud-security/overview.en.md)).

## Eradication and recovery

Restore from a known clean image rather than "treating" the node ([host hardening](../02-host-hardening/overview.en.md)); close the vulnerability that was used; heightened watching for the attacker's return ([detection](../11-detection-and-monitoring/overview.en.md)).

## A blameless review

A document: timeline, cause (including systemic factors), what worked and what did not, actions with owners and deadlines. The goal is to improve the system, not to punish.

## Drills

Scenario exercises (a key leak, ransomware, an account compromise) reveal gaps in plans and tools before a real incident.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [NIST SP 800-61 Rev. 2: Computer Security Incident Handling Guide](https://csrc.nist.gov/pubs/sp/800/61/r2/final)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [SANS: Incident Handler's Handbook](https://www.sans.org/white-papers/33901/)
- [RFC 3227: Guidelines for Evidence Collection and Archiving](https://www.rfc-editor.org/rfc/rfc3227)
- [Python: hashlib](https://docs.python.org/3/library/hashlib.html)
