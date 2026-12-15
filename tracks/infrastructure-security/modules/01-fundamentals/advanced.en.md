---
title: "Infrastructure security fundamentals: advanced"
lang: en
track: infrastructure-security
kind: module
doc: advanced
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
versions: "Python 3.14 (examples)"
status: draft
updated: 2026-12-15
---

# Infrastructure security fundamentals: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The threat model

A practical order: (1) what we protect (assets), (2) from whom (adversaries and their capabilities), (3) how they can attack (paths), (4) what is already in place (measures), (5) what to add by priority. STRIDE is used to classify threats (spoofing, tampering, repudiation, information disclosure, denial of service, elevation of privilege), but the main thing is to bring the threats to a register with priorities, as in the example.

## Vulnerability and configuration management

The surface grows with every dependency and service. You need: an inventory of assets, baseline (reference) configurations, regular updates, deviation checks ([host hardening](../02-host-hardening/advanced.en.md), [vulnerabilities](../10-vulnerability-management/overview.en.md)).

## Secure by default

A new environment is created already closed: a network without inbound rules, accounts without rights, encryption on. Things are opened explicitly and the reason recorded. This is cheaper than hunting for what was left open.

## Separation of duties and environments

Development, test and production environments are isolated: different accounts, secrets, networks. An administrator who grants rights must not approve them alone. This way one mistake or one attacker does not get everything.

## Monitoring and response

Prevention is never complete: logs, alerts and a response plan are needed ([detection](../11-detection-and-monitoring/overview.en.md), [incident response](../12-incident-response/overview.en.md)). The faster the detection, the smaller the damage.

## Security as a process

Regular updates, configuration checks, access review ([identity lifecycle](../../../identity/modules/15-identity-lifecycle/overview.en.md)), exercises. Measure: the time to fix critical vulnerabilities, the share of unpatched systems, the number of ports open to the outside.

## Related materials

- [Basics](basics.en.md), [expert](expert.en.md).

## Sources

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [Microsoft: Shared responsibility in the cloud](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [OWASP: Attack Surface Analysis Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Attack_Surface_Analysis_Cheat_Sheet.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
