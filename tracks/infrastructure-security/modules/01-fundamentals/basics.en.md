---
title: "Infrastructure security fundamentals: basics"
lang: en
track: infrastructure-security
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
versions: "Python 3.14 (examples)"
status: draft
updated: 2026-12-15
---

# Infrastructure security fundamentals: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Linux](../../../linux/overview.en.md), [networks](../../../networks/overview.en.md) · **Time:** ~1 h

## The attack surface

The attack surface is all the points through which a system can be affected: open ports, web interfaces, APIs, accounts, dependencies, build processes. The smaller it is, the fewer options the attacker has. The basic action is an inventory and closing the unneeded.

Verified by running (Python 3.14): a learning count — how many entry points remain when only the needed ones are open.

```python
exposed = {"ssh:22", "http:80", "https:443", "postgres:5432", "redis:6379", "node-exporter:9100"}
needed = {"https:443", "ssh:22"}
print("exposed:", len(exposed), "| after closing the unneeded:", len(exposed & needed), "| closed:", sorted(exposed - needed))
```

```text
exposed: 6 | after closing the unneeded: 2 | closed: ['http:80', 'node-exporter:9100', 'postgres:5432', 'redis:6379']
```

A database and a cache must not be reachable from the internet, nor must service metric exporters.

## Risk and priorities

Risk is assessed as likelihood × impact. A threat model starts with a register: what can happen, how likely, how costly. Verified by running:

```python
threats = [
    ("SSH exposed to the internet with passwords", 5, 4),
    ("Container runs as root", 4, 3),
    ("Secrets in the Git history", 3, 5),
    ("Unpatched library with a known CVE", 4, 4),
    ("Admin console on a public IP", 3, 5),
]
for name, l, i in sorted(threats, key=lambda t: -t[1] * t[2]):
    print(f"{l * i:>2}  {name}")
```

```text
20  SSH exposed to the internet with passwords
16  Unpatched library with a known CVE
15  Secrets in the Git history
15  Admin console on a public IP
12  Container runs as root
```

Items with the highest value are closed first. The estimates are subjective: consistency matters, not an "exact number".

## Defence in depth

One layer can always fail: a configuration mistake, a zero-day, a stolen password. Several layers (network → host → container → application → data → monitoring) make a successful attack much less likely. But the layers must be **independent**. Verified by calculation:

```python
layers = [0.90, 0.90, 0.90]                       # each layer stops 90% of attempts on its own
independent = 1.0
for p in layers: independent *= (1 - p)
print(f"independent layers: {1 - independent:.3%} stopped")
# the same weakness (say a stolen admin credential) defeats every layer at once
shared_failure = 0.05
correlated = 1 - (shared_failure + (1 - shared_failure) * independent)
print(f"with a 5% shared weakness: {correlated:.3%} stopped")
```

```text
independent layers: 99.900% stopped
with a 5% shared weakness: 94.905% stopped
```

Three independent layers of 90% give 99.9%. But if one shared weakness (say a stolen admin password) bypasses all the layers, the total falls to 94.9%: common causes of failure matter more than the number of layers.

## Least privilege

Every user, process, container and service gets only the needed rights and only for the needed time: a process not as root, a service with access to one database rather than all ([authorization models](../../../identity/modules/05-authorization-models/basics.en.md)). The damage from a compromise is limited by the rights of what was compromised.

## Shared responsibility

In the cloud the provider protects its part (physical data centres, the hypervisor, often the platform) and you protect yours: configuration, accounts and access, data, code. The "higher" the model (IaaS → PaaS → SaaS), the more the provider takes on, but data, identities and access remain yours.

## Related materials

- [Advanced](advanced.en.md), [expert](expert.en.md).

## Sources

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [Microsoft: Shared responsibility in the cloud](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [OWASP: Attack Surface Analysis Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Attack_Surface_Analysis_Cheat_Sheet.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
