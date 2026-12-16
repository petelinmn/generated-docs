---
title: "Incident response: advanced theory"
lang: en
track: observability
kind: module
doc: advanced
slug: 15-incident-response
part: 3
tags: [observability, incidents, postmortem, on-call, runbook]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Incident response: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The order of actions

1. Confirm and estimate the impact.
2. Declare an incident, appoint a commander.
3. **Mitigate**: rollback, switching a flag off, failover, adding resources.
4. Report the state at regular intervals.
5. Find the cause and check recovery by the SLI.
6. Postmortem and tasks.

## Roles

| Role | Does |
|---|---|
| incident commander | coordinates and decides |
| operator | changes the system |
| communicator | informs those concerned |

## What to check first

What changed: rollouts, configuration, flags, load, dependencies, certificates and quotas.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [Google SRE Book: Managing Incidents](https://sre.google/sre-book/managing-incidents/)
- [Google SRE Book: Effective Troubleshooting](https://sre.google/sre-book/effective-troubleshooting/)
- [Google SRE Book: Postmortem Culture](https://sre.google/sre-book/postmortem-culture/)
- [Google SRE Book: Being On-Call](https://sre.google/sre-book/being-on-call/)
