---
title: "16 · Governance: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-08
---

# 16 · Governance: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Limits, pitfalls and retired features.

## Limits and modes

- 10,000 management groups per directory; per scope, 500 policy definitions and 200 assignments.
- `mode: all` checks every resource type and the groups and subscriptions themselves; `indexed` only types that support tags and location. Microsoft recommends `all` in most cases; in the CLI an omitted `mode` equals `indexed`.
- Order on create and update: `disabled` first, then `append`/`modify`, then `deny`, then `audit` — so `modify` can make a request compliant before `deny` checks it.

## What guardrails break

- A region `deny` gets in the way of global resources unless exempted.
- `modify` changes a resource, and your IaC tries to revert it on the next run.
- `ReadOnly` on a group stops automation and scaling.
- A delete lock on a group stops deployment history being cleaned; at 800, new deployments fail.
- Exemptions without expiry pile up and hollow out the rule.

**Azure Blueprints** is retired on 31 January 2027; the replacements are deployment stacks and template specs.

## Equivalents

| Azure | AWS | Google Cloud |
|---|---|---|
| Management groups | Organizations, OUs | organization, folders |
| Subscription | account | project |
| Azure Policy | SCPs, AWS Config | Organization Policy |
| Resource lock | termination protection, object lock | liens |
| Landing zone | Control Tower | Cloud Setup landing zone |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. What inherits down the hierarchy?</summary>

Role and policy assignments, locks.

→ [basics](basics.en.md#hierarchy)

</details>

<details><summary>2. RBAC versus Policy?</summary>

Who may act versus what may be created.

→ [basics](basics.en.md#azure-policy)

</details>

<details><summary>3. Does `deny` apply to the subscription owner?</summary>

Yes.

→ [basics](basics.en.md#azure-policy)

</details>

<details><summary>4. Does a lock protect data in storage?</summary>

No, only the control plane.

→ [basics](basics.en.md#locks)

</details>

<details><summary>5. What does `deployIfNotExists` act with?</summary>

The assignment's managed identity with roles.

→ [advanced](advanced.en.md#effects)

</details>

<details><summary>6. What happens to existing resources under `deny`?</summary>

They remain, marked non-compliant.

→ [advanced](advanced.en.md#when-compliance-is-evaluated)

</details>

<details><summary>7. Are tags case-sensitive?</summary>

Names no, values yes.

→ [advanced](advanced.en.md#tags-and-naming)

</details>

<details><summary>8. What is a landing zone?</summary>

A preconfigured foundation for workloads.

→ [advanced](advanced.en.md#landing-zones)

</details>

<details><summary>9. `all` versus `indexed`?</summary>

All types versus types with tags and location.

→ [expert](expert.en.md#limits-and-modes)

</details>

<details><summary>10. Why can `modify` clash with IaC?</summary>

IaC reverts to its description.

→ [expert](expert.en.md#what-guardrails-break)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [02 · Identity and access](../../modules/02-identity-and-access/overview.en.md)
- [10 · Infrastructure as code](../../modules/10-infrastructure-as-code/overview.en.md)
- [14 · Security](../../modules/14-security/overview.en.md)
- [15 · Cost management](../../modules/15-cost-management/overview.en.md)
- [Kubernetes namespaces and RBAC](../../../kubernetes/modules/10-namespaces-and-rbac/overview.en.md)

## Sources

- [Management groups](https://learn.microsoft.com/en-us/azure/governance/management-groups/overview)
- [Azure Policy](https://learn.microsoft.com/en-us/azure/governance/policy/overview)
- [Policy effects](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/effect-basics)
- [Definition structure](https://learn.microsoft.com/en-us/azure/governance/policy/concepts/definition-structure-basics)
- [Compliance data](https://learn.microsoft.com/en-us/azure/governance/policy/how-to/get-compliance-data)
- [Resource locks](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/lock-resources)
- [Tags](https://learn.microsoft.com/en-us/azure/azure-resource-manager/management/tag-resources)
- [Azure landing zones](https://learn.microsoft.com/en-us/azure/cloud-adoption-framework/ready/landing-zone/)
- [Azure Blueprints](https://learn.microsoft.com/en-us/azure/governance/blueprints/overview)
