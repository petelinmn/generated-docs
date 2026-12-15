---
title: "Infrastructure security fundamentals"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 01-fundamentals
part: 1
levels: [1, 2, 3, 4]
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
versions: "Python 3.14 (examples)"
status: draft
updated: 2026-12-15
---

# Infrastructure security fundamentals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Infrastructure security protects the environment applications run in: servers, networks, containers, clusters, cloud accounts and delivery pipelines. Its foundation is not a set of tools but a few principles: reduce the attack surface, build defence in depth (several independent layers), grant the minimum of rights, understand the boundary of responsibility with the provider and manage risk by priority rather than by fear.

## Key ideas

- The attack surface is everything reachable: ports, interfaces, accounts, dependencies; close what is not needed.
- Defence in depth: several layers, the failure of one does not lead to compromise.
- The layers must be independent: a shared weakness (a stolen admin account) defeats them all at once.
- Least privilege: every user, process and service has only the needed rights.
- Shared responsibility: the provider is responsible for one thing, you for another; the boundary depends on the model (IaaS, PaaS, SaaS).
- Risk = likelihood × impact; the biggest is closed first.
- Security is a process: updates, monitoring, response, not a one-off configuration.

## Minimal example

```python
threats = [("SSH with passwords on the internet", 5, 4), ("Container runs as root", 4, 3)]
for name, l, i in sorted(threats, key=lambda t: -t[1] * t[2]):
    print(l * i, name)
```

```text
20 SSH with passwords on the internet
12 Container runs as root
```

## When to use and when not to

- ✅ Any environment with servers, containers or a cloud: the principles apply everywhere.
- ✅ Before choosing tools: risks and the attack surface first.
- ❌ Buying a tool "against everything" without knowing your risks.
- ❌ Assuming the cloud ensures the security of your configuration by itself.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the attack surface, risk, defence in depth |
| [2. Advanced](advanced.en.md) | least privilege, shared responsibility |
| [3. Expert](expert.en.md) | the threat model, gotchas, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: Linux host hardening](../02-host-hardening/overview.en.md)
- [Application security basics](../../../application-security/modules/01-security-basics/overview.en.md)
- [Linux](../../../linux/overview.en.md)
- [Identity: least privilege](../../../identity/modules/05-authorization-models/overview.en.md)
- [Track glossary](../../glossary.en.md)
