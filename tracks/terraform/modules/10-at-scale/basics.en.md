---
title: "At scale: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# At scale: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-state/overview.en.md), [module 07](../07-refactoring-and-import/overview.en.md) · **Time:** ~3 h

## What this module is about

One Tea Shop state holds the network, databases and reports. To fix a report one waits for a plan over everything and risks touching the network.

By the end you understand how to split a configuration and why shortcuts are dangerous.

## The model

Bulkheads on a ship: a hole in one compartment does not sink everything.

```mermaid
flowchart TB
  N["state: network"] --> D["state: data"] --> A["state: apps"]
  N --> A
```

## Key concepts

**Blast radius** is what one mistake can affect.

**`-target`** plans only the given resource and its dependencies.

**`-replace`** deliberately recreates a resource.

**Parallelism** is the number of simultaneous operations.

## Everything in one plan

Three resources, the network and reports are changed:

```hcl
resource "terraform_data" "network" {
  input = "net-v2"
}

resource "terraform_data" "app" {
  input = "app on ${terraform_data.network.output}"
}

resource "terraform_data" "reports" {
  input = "reports-v2"
}
```

```text
terraform_data.reports: Refreshing state... [id=128b6228-acb6-3d68-eab5-882df5ae3aa8]
terraform_data.network: Refreshing state... [id=35fe38b3-0823-78be-1188-314503f45905]
terraform_data.app: Refreshing state... [id=7570f6b9-ebd9-b483-442c-b74c14e48441]

  # terraform_data.app will be updated in-place
  ~ resource "terraform_data" "app" {
        id     = "7570f6b9-ebd9-b483-442c-b74c14e48441"
      ~ input  = "app on net-v1" -> (known after apply)
      ~ output = "app on net-v1" -> (known after apply)
    }

  # terraform_data.network will be updated in-place
  ~ resource "terraform_data" "network" {
        id     = "35fe38b3-0823-78be-1188-314503f45905"
      ~ input  = "net-v1" -> "net-v2"
      ~ output = "net-v1" -> (known after apply)
    }

  # terraform_data.reports will be updated in-place
  ~ resource "terraform_data" "reports" {
        id     = "128b6228-acb6-3d68-eab5-882df5ae3aa8"
      ~ input  = "reports-v1" -> "reports-v2"
      ~ output = "reports-v1" -> (known after apply)
    }

Plan: 0 to add, 3 to change, 0 to destroy.
```

The network drags the app along, reports are independent — a ready candidate for a separate state.

## -target

`terraform plan -target=terraform_data.reports`:

```text
terraform_data.reports: Refreshing state... [id=128b6228-acb6-3d68-eab5-882df5ae3aa8]

  # terraform_data.reports will be updated in-place
  ~ resource "terraform_data" "reports" {
        id     = "128b6228-acb6-3d68-eab5-882df5ae3aa8"
      ~ input  = "reports-v1" -> "reports-v2"
      ~ output = "reports-v1" -> (known after apply)
    }

Plan: 0 to add, 1 to change, 0 to destroy.

Warning: Resource targeting is in effect

You are creating a plan with the -target option, which means that the result
of this plan may not represent all of the changes requested by the current
configuration.

The -target option is not for routine use, and is provided only for
exceptional situations such as recovering from errors or mistakes, or when
Terraform specifically suggests to use it as part of an error message.
```

The warning is not a formality: network changes stayed undone and state describes a mixture.

## -replace

```text
terraform_data.network: Refreshing state... [id=35fe38b3-0823-78be-1188-314503f45905]
terraform_data.reports: Refreshing state... [id=128b6228-acb6-3d68-eab5-882df5ae3aa8]
terraform_data.app: Refreshing state... [id=7570f6b9-ebd9-b483-442c-b74c14e48441]

  # terraform_data.app will be updated in-place
  ~ resource "terraform_data" "app" {
        id     = "7570f6b9-ebd9-b483-442c-b74c14e48441"
      ~ input  = "app on net-v1" -> (known after apply)
      ~ output = "app on net-v1" -> (known after apply)
    }

  # terraform_data.network will be updated in-place
  ~ resource "terraform_data" "network" {
        id     = "35fe38b3-0823-78be-1188-314503f45905"
      ~ input  = "net-v1" -> "net-v2"
      ~ output = "net-v1" -> (known after apply)
    }

  # terraform_data.reports will be replaced, as requested
-/+ resource "terraform_data" "reports" {
      ~ id     = "128b6228-acb6-3d68-eab5-882df5ae3aa8" -> (known after apply)
      ~ input  = "reports-v1" -> "reports-v2"
      ~ output = "reports-v1" -> (known after apply)
    }

Plan: 1 to add, 2 to change, 1 to destroy.
```

`-replace` recreates the given resource while the rest of the plan stays full.

## When to use it

| Splitting boundary | Example |
|---|---|
| rate of change | network rarely, applications daily |
| owning team | platform and product |
| environment | dev and prod |
| risk | data apart from compute |

Links between parts: values from a parameter store, `data` sources or `terraform_remote_state`.

## Try it yourself

<details>
<summary>Give <code>-target=terraform_data.app</code>.</summary>

The plan includes the app and the network it depends on.

</details>

<details>
<summary>Add <code>-refresh=false</code>.</summary>

The plan is faster but misses drift.

</details>

<details>
<summary>Set <code>-parallelism=1</code>.</summary>

Operations go one at a time.

</details>

## Beginner mistakes

- ❌ `-target` as the normal way of working.
- ❌ One state for the whole company.
- ❌ Splitting into hundreds of states without automation.
- ❌ Upgrading all providers at once before a release.

## Summary

- State size affects speed and risk.
- Split by life cycle.
- Shortcut flags are an exception.

**Next:** what other tools exist — [module 11](../11-alternatives/overview.en.md).

## Related materials

- [Microservices](../../../microservices/overview.en.md)

## Sources

- [Resource targeting](https://developer.hashicorp.com/terraform/cli/commands/plan#resource-targeting)
- [Replacing resources](https://developer.hashicorp.com/terraform/cli/commands/plan#replace-address)
- [remote_state data source](https://developer.hashicorp.com/terraform/language/state/remote-state-data)
