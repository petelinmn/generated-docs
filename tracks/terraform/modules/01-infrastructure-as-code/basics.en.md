---
title: "Infrastructure as code: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Infrastructure as code: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** the command line · **Time:** ~3 h

## What this module is about

The Tea Shop server was configured by hand for a year. Nobody can repeat it on a test machine: the steps are not written down and some settings were made in a web console.

By the end you can describe a simple resource, read a plan and understand what will change.

## The model

A thermostat: you set the wanted temperature, not "heat for 10 minutes". The device itself compares the wanted with the actual.

```mermaid
flowchart LR
  C["configuration: what I want"] --> P["plan: the difference"]
  R["real infrastructure"] --> P
  S["state: what Terraform created"] --> P
  P --> A["apply"] --> R
```

## Key concepts

**Infrastructure as code** (IaC) is describing infrastructure in files under version control.

**The declarative approach** describes the end state; the tool chooses the order of actions.

**A resource** is one managed object: a file, a server, a database, a DNS record.

**A provider** is a plugin that can work with a particular platform.

**A plan** is the list of what will be created, changed and destroyed.

**State** is Terraform's records of the objects it created.

**Drift** is a divergence of reality from the description.

## The first resource

No cloud is needed: the `local` provider manages files. Save the configuration to `main.tf` in an empty folder.

```hcl
terraform {
  required_providers {
    local = { source = "hashicorp/local", version = "~> 2.5" }
  }
}

resource "local_file" "motd" {
  filename = "${path.module}/motd.txt"
  content  = "Welcome to the Tea Shop\n"
}
```

`terraform init` downloads the provider. Then `terraform plan`:

```text
# local_file.motd will be created
  + resource "local_file" "motd" {
      + content              = <<-EOT
            Welcome to the Tea Shop
        EOT
      + directory_permission = "0777"
      + file_permission      = "0777"
      + filename             = "./motd.txt"
      + id                   = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.
```

Reading it:

- `+` means creation.
- `(known after apply)` — the value appears only after creation.
- The last line is the summary: 1 to add, 0 to change, 0 to destroy.

`terraform apply` executes the plan after confirmation. A repeated `plan`:

```text
local_file.motd: Refreshing state... [id=5c76498bbc0c39eaccac2aafcb38f8bb85e628a4]

No changes. Your infrastructure matches the configuration.

Terraform has compared your real infrastructure against your configuration
and found no differences, so no changes are needed.
```

## Drift

The file was edited by hand. `plan` again:

```text
local_file.motd: Refreshing state... [id=5c76498bbc0c39eaccac2aafcb38f8bb85e628a4]

  # local_file.motd will be created
  + resource "local_file" "motd" {
      + content              = <<-EOT
            Welcome to the Tea Shop
        EOT
      + directory_permission = "0777"
      + file_permission      = "0777"
      + filename             = "./motd.txt"
      + id                   = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.
```

The `local` provider considers a file with other content absent and offers to create it anew. `apply` brings back the described content: the manual edit is lost. Other providers more often show an in-place update (`~`).

`terraform destroy` removes everything described and recorded in state.

## When to use it

| Approach | Fits | Does not fit |
|---|---|---|
| cloud console | learning, a one-off try | repeatable environments |
| CLI scripts | simple one-off actions | changing and removing the existing |
| Terraform | many linked resources, several platforms | configuring a server's contents |
| Ansible | configuration inside a server | tracking created resources |
| Kubernetes manifests | objects inside a cluster | the cluster itself and the network around |

## Try it yourself

<details>
<summary>Run <code>apply</code> twice.</summary>

The second time says "No changes".

</details>

<details>
<summary>Change <code>content</code> in the configuration.</summary>

The plan shows a replacement of the file (<code>-/+</code>): the content of this resource cannot be changed in place.

</details>

<details>
<summary>Delete the resource block from the file.</summary>

The plan offers to delete the file: it is in state but not in the description.

</details>

## Beginner mistakes

- ❌ `apply` without reading the plan.
- ❌ Editing by hand what Terraform manages.
- ❌ Committing `terraform.tfstate` and the `.terraform` folder.
- ❌ Deleting state and expecting Terraform to "remember" resources.

## Summary

- The description is the wanted state.
- Plan first, then apply.
- Manual edits are overwritten.

**Next:** how to link resources to each other — [module 02](../02-hcl-and-resources/overview.en.md).

## Related materials

- [Docker](../../../docker/overview.en.md)

## Sources

- [Terraform: What is Terraform](https://developer.hashicorp.com/terraform/intro)
- [Terraform CLI: plan](https://developer.hashicorp.com/terraform/cli/commands/plan)
- [local provider](https://registry.terraform.io/providers/hashicorp/local/latest/docs)
