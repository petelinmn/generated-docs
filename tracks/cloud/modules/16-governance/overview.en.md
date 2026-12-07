---
title: "16 · Governance"
lang: en
track: cloud
kind: module
doc: overview
slug: 16-governance
part: 3
levels: [1, 2, 3, 4]
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-07
---

# 16 · Governance

🌐 [Русский](overview.ru.md) · **English**

> With many teams and subscriptions, rules cannot live in people's heads. Management groups give the hierarchy, RBAC answers "who may", Azure Policy "what may be created", and a landing zone provides a ready foundation.

## In short

An Azure Policy rule was evaluated by a small C# model of our own, not by the service. No management groups, policies or locks were created.

## Key ideas

- Policies and roles inherit down the hierarchy.
- RBAC restricts people, Policy restricts resource properties.
- Start a new policy with `audit`, then `deny`.
- `deny` does not fix what already exists.
- A lock protects the resource, not the data inside.

## Minimal example

```text
Tenant root group
├── Platform            identity, connectivity, management subscriptions
└── Workloads
    ├── Corp            internal applications
    └── Online          internet-facing applications
        └── subscription → resource group → resources
```

## When to use and when not

| Need | Means |
|---|---|
| Who may act | RBAC |
| Which resources and settings are acceptable | Azure Policy |
| Prevent deleting something important | a resource lock |
| Find the owner and the spend | tags |
| One foundation for new teams | a landing zone |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | hierarchy, roles and policies, locks |
| [2. Advanced theory](advanced.en.md) | effects, compliance, tags, landing zones |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 16-governance level 5` |
| 6. Tests | not created yet — `/learn cloud 16-governance level 6` |

## Related materials

- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [10 · Infrastructure as code](../../modules/10-infrastructure-as-code/overview.en.md)
- [14 · Security](../../modules/14-security/overview.en.md)
- [15 · Cost management](../../modules/15-cost-management/overview.en.md)
- [Kubernetes namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)
