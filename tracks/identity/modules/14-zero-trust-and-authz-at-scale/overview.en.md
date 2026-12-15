---
title: "Zero Trust and authorization at scale"
lang: en
track: identity
kind: module
doc: overview
slug: 14-zero-trust-and-authz-at-scale
part: 3
levels: [1, 2, 3, 4]
tags: [zero-trust, policy-engine, opa, cedar, zanzibar, rebac, pdp-pep, continuous-verification, authorization-at-scale]
versions: "NIST SP 800-207, Python 3.14 (model), OPA and Cedar (concepts)"
status: draft
updated: 2026-12-15
---

# Zero Trust and authorization at scale

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Zero Trust is a principle: network location grants no rights, every request is verified accounting for the subject, the device and the context. At organization scale rules are moved out of code into policy engines (OPA, Cedar), and sharing access to millions of objects is solved by relationship systems in the spirit of Zanzibar. The main difficulties: consistency of the cache and revocation of rights, the availability of the decision point and testing policies.

## Key ideas

- Zero Trust: do not trust by network, verify every request, give the minimum of rights.
- The PDP makes the decision, the PEP enforces it on every request.
- Policies are declarative code outside services: review, tests, audit.
- `permit`/`forbid`: a deny wins, the default is a refusal.
- Zanzibar-style systems: relation tuples, rewrite rules, a fast graph check.
- A cache and replicas can return a stale decision after a right is revoked.
- Continuous verification: the context (risk, device) affects the decision at the moment of the request.

## Minimal example

```python
print(decide(ada, "read", {**doc, "classified": True}, {"managed_device": False, "risk": 10}))
```

```text
DENY (classified-needs-managed-device)
```

## When to use and when not to

- ✅ Many services and rules: a single policy engine.
- ✅ Shared access to millions of objects: relationship systems.
- ✅ Access depends on risk and device state: continuous verification.
- ❌ One monolith with three roles: code and RBAC are enough.
- ❌ A decision cache without invalidation.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | Zero Trust, PDP/PEP, policy engines |
| [2. Advanced](advanced.en.md) | Zanzibar-style systems, continuous verification |
| [3. Expert](expert.en.md) | consistency, mistakes, checklist, interview questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- - Previous module: [OAuth attacks and defences](../13-oauth-attacks-and-defences/overview.en.md)
- - Models: [Authorization models](../05-authorization-models/overview.en.md)
- - Services: [API and service authentication](../10-service-authentication/overview.en.md)
- - Scale: [System design](../../../system-design/overview.en.md)
- - [Track glossary](../../glossary.en.md)
- [Infrastructure security: network security](../../../infrastructure-security/modules/03-network-security/overview.en.md)
