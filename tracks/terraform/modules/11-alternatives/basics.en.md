---
title: "Alternatives: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; other tools from documentation"
status: draft
updated: 2026-12-30
---

# Alternatives: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [modules 01–04](../01-infrastructure-as-code/overview.en.md) · **Time:** ~2 h

## What this module is about

A new Tea Shop team proposes writing infrastructure in TypeScript, the administrator Ansible, and the cloud offers its own language.

By the end you can compare the options by what matters.

## The model

Two questions divide the tools: do they describe the result or steps, and do they remember what they created.

```mermaid
flowchart TB
  Q{"what is managed?"} -->|cloud resources| D["Terraform, OpenTofu, Pulumi, Bicep, CloudFormation"]
  Q -->|inside servers| C["Ansible"]
  Q -->|inside a cluster| K["Kubernetes manifests, Helm"]
```

## Key concepts

**A fork** is an independent continuation of common code.

**BSL** is the Business Source License under which Terraform has been released since 2023; OpenTofu is MPL 2.0.

**A cloud-native tool** comes from the provider itself.

## Comparison

| Tool | Language | State | Platforms |
|---|---|---|---|
| Terraform | HCL | a state file | many providers |
| OpenTofu | HCL | a state file, encryption available | many providers |
| Pulumi | TypeScript, Python, Go, C# | a service or your own backend | many |
| Bicep | Bicep | kept by Azure | Azure |
| CloudFormation / CDK | YAML, JSON / languages | kept by AWS | AWS |
| Ansible | YAML | not kept | servers and services |

> ⚠️ Check: tools other than Terraform were not run here; the information is from documentation.

## One resource in different languages

```bicep
resource storage 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: 'teashopfiles'
  location: resourceGroup().location
  sku: { name: 'Standard_LRS' }
  kind: 'StorageV2'
}
```

```hcl
resource "azurerm_storage_account" "files" {
  name                     = "teashopfiles"
  resource_group_name      = azurerm_resource_group.shop.name
  location                 = azurerm_resource_group.shop.location
  account_tier             = "Standard"
  account_replication_type = "LRS"
}
```

The difference is not in the amount of text: Bicep needs no state but works only with Azure.

## When to use it

| Situation | A sensible choice |
|---|---|
| several platforms, one standard | Terraform or OpenTofu |
| an open licence is required | OpenTofu |
| Azure only | Bicep |
| AWS only | CDK or CloudFormation |
| developers want their language | Pulumi |
| configuring OS and apps on servers | Ansible (with any of the above) |

## Try it yourself

<details>
<summary>What changes if a second cloud is added in a year?</summary>

A native tool will not fit it: keep two or migrate.

</details>

<details>
<summary>Can a Terraform configuration run in OpenTofu?</summary>

Usually yes, but new features diverge; check the plan and back up state.

</details>

<details>
<summary>Why Ansible if there is Terraform?</summary>

Terraform creates the server, Ansible configures inside it.

</details>

## Beginner mistakes

- ❌ Choosing by fashion.
- ❌ Two tools over the same resources.
- ❌ Ignoring the team's skills.
- ❌ Migrating without an import plan.

## Summary

- Platforms, team and licence decide.
- Different tools complement each other.
- A migration is a project.

**Next:** this is the last module of the track. Migration is in [advanced theory](advanced.en.md).

## Related materials

- [Linux](../../../linux/overview.en.md)

## Sources

- [OpenTofu](https://opentofu.org/docs/)
- [Pulumi](https://www.pulumi.com/docs/)
- [Bicep](https://learn.microsoft.com/en-us/azure/azure-resource-manager/bicep/overview)
- [CloudFormation](https://docs.aws.amazon.com/AWSCloudFormation/latest/UserGuide/Welcome.html)
- [Ansible](https://docs.ansible.com/)
- [HashiCorp license change](https://www.hashicorp.com/blog/hashicorp-adopts-business-source-license)
