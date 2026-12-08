---
title: "16 · Governance: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 16-governance
part: 3
tags: [governance, azure-policy, management-groups, tags, landing-zone]
versions: "Azure Policy; Azure Resource Manager; .NET 11"
status: draft
updated: 2026-12-08
---

# 16 · Governance: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Effects, compliance and rollout.

## Effects

| Effect | What it does |
|---|---|
| `audit` | marks non-compliance |
| `deny` | rejects creation or change |
| `modify`, `append` | alter the request (for example, add a tag) |
| `auditIfNotExists` | checks that a related resource exists |
| `deployIfNotExists` | deploys what is missing |
| `denyAction` | forbids an action, such as deletion |
| `disabled` | turns the rule off |

`modify` and `deployIfNotExists` act through the assignment's managed identity, which needs roles. Several assignments combine as "cumulative most restrictive".

## When compliance is evaluated

A new assignment takes effect in about 5 minutes; the result for a created or changed resource shows in about 15; a full evaluation runs once a day, with an on-demand scan available (`az policy state trigger-scan`). Existing offenders under `deny` remain and are reported non-compliant; they are fixed separately (remediation).

A safe order: `audit` → review the report → agree on exemptions → `deny`. Keep definitions and assignments in a repository and deploy them by pipeline.

> ⚠️ Check: The scan command was not executed.

## Tags and naming

Up to 50 tags per resource, group or subscription; tag names are case-insensitive, **values are case-sensitive**. Resources **do not inherit** group tags — assign a `modify` policy for that. Do not put secrets in tags: they are plain text. Agree on a mandatory minimum (`owner`, `env`, `app`, `cost-center`) and a naming scheme.

## Landing zones

From the Cloud Adoption Framework: one **platform** landing zone (hierarchy, identity, network, monitoring, policies) and **workload** landing zones where teams work within the set guardrails. The point is to hand out a new subscription already configured. For a small organization the full design is excessive: start with a few subscriptions and a small set of policies.

## Related materials

- [Expert theory](expert.en.md)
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
