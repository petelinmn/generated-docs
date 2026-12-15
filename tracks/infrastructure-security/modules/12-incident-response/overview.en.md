---
title: "Incident response"
lang: en
track: infrastructure-security
kind: module
doc: overview
slug: 12-incident-response
part: 3
levels: [1, 2, 3, 4]
tags: [incident-response, forensics, containment, eradication, postmortem, evidence, chain-of-custody, runbook, mttr]
versions: "NIST SP 800-61, Python 3.14"
status: draft
updated: 2026-12-15
---

# Incident response

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Incident response is a prepared order of actions when protection has already been bypassed: preparation, detection and assessment, containment, eradication, recovery and review. The goal is to stop damage quickly, not lose evidence, return the service in a clean state and extract lessons. Response is rehearsed in advance: improvising at the moment of an incident is too late.

## Key ideas

- Preparation: a plan, roles, communication channels, tools and drills.
- Severity assessment decides whom to raise and how fast.
- Containment: isolate without destroying evidence (snapshots, images).
- Eradication: remove the attacker's access, close the hole, rotate credentials.
- Recovery from a clean state and watching for recurrence.
- Evidence is recorded with a chain of custody and hashes.
- A blameless review: causes, time, actions and improvements.

## Minimal example

```text
chain: intact | entries: 3
after edit: broken at entry 1
```

## When to use and when not to

- ✅ Any organization with services in production: incidents are inevitable.
- ✅ A compromise, a secret or data leak is detected.
- ❌ Immediately "cleaning" and rebooting a node: evidence and cause are lost.
- ❌ Looking for someone to blame instead of the cause.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | phases, roles, severity |
| [2. Advanced](advanced.en.md) | evidence, timeline, intervals |
| [3. Expert](expert.en.md) | review, communications, gotchas, checklist |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: detection and monitoring](../11-detection-and-monitoring/overview.en.md)
- [Next module: PKI operations](../13-pki-operations/overview.en.md)
- [Secrets management: a leak](../04-secrets-management/overview.en.md)
- [Host hardening](../02-host-hardening/overview.en.md)
- [Observability](../../../observability/overview.en.md)
- [Track glossary](../../glossary.en.md)
