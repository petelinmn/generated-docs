---
title: "10 · Infrastructure as code: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 10-infrastructure-as-code
part: 2
tags: [infrastructure-as-code, bicep, arm-templates, terraform, idempotency]
versions: "Bicep; Azure CLI 2.90.0; .NET 11"
status: draft
updated: 2026-12-08
---

# 10 · Infrastructure as code: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Lifecycle and choosing a tool.

## Deployment stacks

An incremental deployment does not delete what you removed from the file. A **deployment stack** remembers the resources it manages and decides what to do with dropped ones:

| `actionOnUnmanage` | Dropped resources |
|---|---|
| `detachAll` (default) | stop being managed but remain |
| `deleteResources` | resources are deleted, groups remain |
| `deleteAll` | resources and groups are deleted |

**Deny settings** (`none`, `denyDelete`, `denyWriteAndDelete`) forbid changing managed resources around the stack; they apply to the control plane only. `deleteAll` with resource groups deletes everything in them — use it deliberately.

> ⚠️ Check: Stacks were not run; value names are spelled differently in CLI and PowerShell.

## Bicep versus Terraform

| | Bicep | Terraform |
|---|---|---|
| Scope | Azure | many providers |
| State | none kept: Azure itself is the source of truth | a state file to secure and back up |
| Preview | what-if | `terraform plan` |
| Manual changes | reflect them in the template | import and update the code |
| Removing dropped items | deployment stacks | `plan` proposes deletion |

A state file may contain secrets: keep it in protected remote storage with locking.

> ⚠️ Check: Terraform was not installed or run; the notes on secrets and state locking are common knowledge and were not checked separately.

## Practice and equivalents

- Pipeline: lint → what-if in the pull request → deploy after approval.
- The pipeline authenticates with [workload identity federation](../02-identity-and-access/expert.en.md), not a secret.
- Different parameters per environment, one template.
- Changes only through code: enforce it with permissions.

| Azure | AWS | Google Cloud |
|---|---|---|
| Bicep, ARM templates | CloudFormation, CDK | Deployment Manager |
| Deployment stacks | CloudFormation stacks | — |

> ⚠️ Check: The mappings are approximate.

## Interview questions

<details><summary>1. What does IaC give?</summary>

Reproducibility, review, recovery.

→ [basics](basics.en.md#why-iac)

</details>

<details><summary>2. What does Bicep compile to?</summary>

An ARM JSON template.

→ [basics](basics.en.md#a-first-bicep-file)

</details>

<details><summary>3. What does `existing` do?</summary>

References a resource without deploying it.

→ [basics](basics.en.md#modules-and-existing-resources)

</details>

<details><summary>4. Is `dependsOn` needed with a symbolic reference?</summary>

No.

→ [advanced](advanced.en.md#dependencies-and-parallelism)

</details>

<details><summary>5. What does `Ignore` mean?</summary>

The resource exists but is not in the file.

→ [advanced](advanced.en.md#what-if)

</details>

<details><summary>6. Does what-if guarantee the outcome?</summary>

No.

→ [advanced](advanced.en.md#what-if)

</details>

<details><summary>7. Does `@secure()` protect derived values?</summary>

No.

→ [advanced](advanced.en.md#secrets-in-parameters)

</details>

<details><summary>8. What does `detachAll` do?</summary>

Stops managing without deleting.

→ [expert](expert.en.md#deployment-stacks)

</details>

<details><summary>9. Where is Bicep's state?</summary>

In Azure itself; there is no file.

→ [expert](expert.en.md#bicep-versus-terraform)

</details>

<details><summary>10. Why is Terraform state risky?</summary>

It may hold secrets and losing it hurts.

→ [expert](expert.en.md#bicep-versus-terraform)

</details>


## Related materials

- [Quiz](quiz.en.md)
- [01 · Cloud and Azure fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [GitOps](../../../cicd/modules/13-gitops/overview.en.md)
- [Helm in Kubernetes](../../../kubernetes/modules/13-helm/overview.en.md)

## Sources

- [Bicep overview](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/overview)
- [Bicep file structure](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/file)
- [Parameters](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/parameters)
- [Modules](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/modules)
- [Existing resources](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/existing-resource)
- [What-if](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/deploy-what-if)
- [Deployment stacks](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/deployment-stacks)
- [Terraform and Bicep](https://learn.microsoft.com/en-us/azure/developer/terraform/comparing-terraform-and-bicep)
