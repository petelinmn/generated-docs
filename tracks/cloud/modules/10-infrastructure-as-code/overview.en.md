---
title: "10 · Infrastructure as code"
lang: en
track: cloud
kind: module
doc: overview
slug: 10-infrastructure-as-code
part: 2
levels: [1, 2, 3, 4]
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-07
---

# 10 · Infrastructure as code

🌐 [Русский](overview.ru.md) · **English**

> Infrastructure as code (IaC) means describing resources in files that are reviewed and applied automatically. Azure's native language for it is Bicep.

## In short

You describe the desired state, not a sequence of actions. The Bicep fragments come from the documentation and were not compiled; the mechanics of dependencies and state comparison are shown with .NET 11 models.

## Key ideas

- The same file yields identical environments.
- Dependencies are inferred from references between resources.
- Look at what-if before applying.
- Bicep keeps no state; Terraform does.
- Manual portal changes drift from the code.

## Minimal example

```console
$ az deployment group what-if --resource-group learn --template-file main.bicep
$ az deployment group create  --resource-group learn --template-file main.bicep
```

## When to use and when not

| Situation | Tool |
|---|---|
| Azure only | Bicep |
| Several clouds and third-party services | Terraform (or OpenTofu) |
| A one-off experiment | portal or CLI, then delete |
| Infrastructure in a general-purpose language | Pulumi |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | why, Bicep: parameters, resources, outputs, modules |
| [2. Advanced theory](advanced.en.md) | dependencies, what-if, stacks, Terraform |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 10-infrastructure-as-code level 5` |
| 6. Tests | not created yet — `/learn cloud 10-infrastructure-as-code level 6` |

## Related materials

- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [GitOps](../../../cicd/modules/13-gitops/overview.en.md)
- [Helm in Kubernetes](../../../kubernetes/modules/13-helm/overview.en.md)
- [Cloud: governance](../16-governance/overview.en.md)
- [Cloud: multicloud and migration](../17-multicloud-and-migration/overview.en.md)
- Configuring the inside of machines: [Ansible](../../../linux/tools/ansible/overview.en.md)
