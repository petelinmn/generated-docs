---
title: "Infrastructure security fundamentals: expert"
lang: en
track: infrastructure-security
kind: module
doc: expert
slug: 01-fundamentals
part: 1
tags: [infrastructure-security, attack-surface, defense-in-depth, least-privilege, shared-responsibility, threat-model, risk]
versions: "Python 3.14 (examples)"
status: draft
updated: 2026-12-15
---

# Infrastructure security fundamentals: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**The Saltzer–Schroeder principles** (a classic of secure system design): economy of mechanism, fail-safe defaults, complete mediation (checking every access), open design, separation of privilege, least privilege, least common mechanism, psychological acceptability. All modern practices (Zero Trust, container isolation, PAM) are applications of them.

**Layer independence.** The formula for independent layers `1 − ∏(1 − pᵢ)` is optimistic: real layers share common causes of failure — one account, one configuration mistake, one vulnerable library. Verified by calculation: a 5% shared weakness lowers the total from 99.9% to 94.9%.

**Risk.** Likelihood × impact is a simplification; it is more useful to account for exploitability, the asset's reachability from the network and the importance of the data. Quantitative methods need data that usually does not exist; a qualitative 1–5 scale is enough for prioritization.

**Shared responsibility.** The exact boundary depends on the service and is described by the provider; a typical mistake is to think that a feature enabled by default (encryption, logs) covers your access configuration.

## Reference

| Principle | Meaning | Example |
|---|---|---|
| a smaller surface | close the unneeded | a DB not on the internet |
| depth | independent layers | network + host + application |
| least privilege | minimum rights and time | a process not as root |
| secure by default | closed until opened | a network without inbound rules |
| separation | environments and duties | separate accounts for prod |
| visibility | logs and alerts | centralized collection |

## Gotchas

### Gotcha 1. Layers are not independent

A shared account or mistake bypasses all layers (verified: 99.9% → 94.9%).

### Gotcha 2. The perimeter is closed, everything inside is open

One entry point gives access to everything; segmentation and checks inside are needed ([Zero Trust](../../../identity/modules/14-zero-trust-and-authz-at-scale/overview.en.md)).

### Gotcha 3. Security "at the end"

Added after launch it is costlier and less complete; build it into the design and the defaults.

### Gotcha 4. The cloud is "secure by itself"

The provider protects its part; an open storage bucket and a wide role are your mistake.

### Gotcha 5. A risk assessment with no action

A register without owners and dates is useless; each item has a responsible person and a date.

### Gotcha 6. A tool instead of a process

A scanner without triaging findings and fixing them does not lower risk.

## Code review checklist

- [ ] There is an inventory of assets and open entry points; the unneeded is closed.
- [ ] Environments are isolated: different accounts, secrets and networks.
- [ ] The protection layers are independent; common points of failure are identified.
- [ ] Rights are minimal and time-limited; administrative actions are accountable.
- [ ] The default configuration is closed; changes go through review.
- [ ] A risk register with owners and dates is kept.
- [ ] There are logs, alerts and a response plan.

## Interview questions

**1. What is the attack surface and how to reduce it?**

<details><summary>Answer</summary>

All reachable points of influence (ports, interfaces, accounts, dependencies); an inventory and closing the unneeded.

</details>

**2. What is defence in depth?**

<details><summary>Answer</summary>

Several independent layers of protection so that the failure of one does not lead to compromise.

</details>

**3. (Trick) (Trick) Three 90% layers give 99.9%. Always?**

<details><summary>Answer</summary>

No: only with independence; a 5% shared weakness lowers the total to 94.9% (verified).

</details>

**4. What is least privilege?**

<details><summary>Answer</summary>

Only the needed rights for the needed time for each subject.

</details>

**5. What does "secure by default" mean?**

<details><summary>Answer</summary>

A new system is closed, access is opened explicitly.

</details>

**6. (Trick) (Trick) Is the cloud provider responsible for the security of your storage?**

<details><summary>Answer</summary>

For the platform — yes; for the access configuration and data — you.

</details>

**7. How is risk assessed?**

<details><summary>Answer</summary>

Likelihood × impact; the register is sorted and the largest is closed.

</details>

**8. Why separate environments?**

<details><summary>Answer</summary>

So that one mistake or compromise does not affect production.

</details>

**9. (Trick) (Trick) Is it enough to close the perimeter?**

<details><summary>Answer</summary>

No: after a breach segmentation and checks inside are needed.

</details>

**10. Name the Saltzer–Schroeder principles.**

<details><summary>Answer</summary>

Economy of mechanism, fail-safe defaults, complete mediation, open design, separation of privilege, least privilege, least common mechanism, psychological acceptability.

</details>

## Cheat sheet

```text
surface ↓   independent layers   minimal rights
secure by default   environments separated
risk = likelihood × impact → register → owners
cloud: your part is configuration, access, data
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [NIST SP 800-53 Rev. 5: Security and Privacy Controls](https://csrc.nist.gov/pubs/sp/800/53/r5/upd1/final)
- [Microsoft: Shared responsibility in the cloud](https://learn.microsoft.com/en-us/azure/security/fundamentals/shared-responsibility)
- [OWASP: Attack Surface Analysis Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Attack_Surface_Analysis_Cheat_Sheet.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
