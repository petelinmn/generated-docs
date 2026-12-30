---
title: "Modules: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Modules: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-variables-and-expressions/overview.en.md) · **Time:** ~3 h

## What this module is about

Every Tea Shop queue needs a dead-letter queue. Copies of blocks drift: one forgot it, another named it differently.

By the end you can write and call your own module.

## The model

A module is a function: parameters, body, returned values.

```mermaid
flowchart TB
  ROOT["root module"] --> A["module.orders"]
  ROOT --> B["module.emails"]
  A --> A1["queue + dead letter"]
  B --> B1["queue + dead letter"]
```

## Key concepts

**The root module** is the folder where Terraform is run.

**A child module** is called by a `module` block.

**`source`** is where to take it: a path, a registry, git.

**An address** looks like `module.orders.terraform_data.queue`.

## Your own module

The file `modules/queue/main.tf`:

```hcl
variable "name" { type = string }
variable "retention_days" {
  type    = number
  default = 4
}

resource "terraform_data" "queue" {
  input = { name = var.name, retention_days = var.retention_days }
}

resource "terraform_data" "dead_letter" {
  input = "${var.name}-dlq"
}

output "name" { value = terraform_data.queue.output.name }
```

The root `main.tf`:

```hcl
module "orders" {
  source = "./modules/queue"
  name   = "orders"
}

module "emails" {
  source         = "./modules/queue"
  name           = "emails"
  retention_days = 1
}

output "queues" {
  value = [module.orders.name, module.emails.name]
}
```

After `init` and `apply`:

```text
# module.emails.terraform_data.dead_letter will be created
  + resource "terraform_data" "dead_letter" {
      + id     = (known after apply)
      + input  = "emails-dlq"
      + output = (known after apply)
    }

  # module.emails.terraform_data.queue will be created
  + resource "terraform_data" "queue" {
      + id     = (known after apply)
      + input  = {
          + name           = "emails"
          + retention_days = 1
        }
      + output = (known after apply)
    }

  # module.orders.terraform_data.dead_letter will be created
  + resource "terraform_data" "dead_letter" {
      + id     = (known after apply)
      + input  = "orders-dlq"
      + output = (known after apply)
    }

  # module.orders.terraform_data.queue will be created
  + resource "terraform_data" "queue" {
      + id     = (known after apply)
      + input  = {
          + name           = "orders"
          + retention_days = 4
        }
      + output = (known after apply)
    }

Plan: 4 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + queues = [
      + (known after apply),
      + (known after apply),
    ]
module.emails.terraform_data.dead_letter: Creating...
module.orders.terraform_data.dead_letter: Creating...
module.emails.terraform_data.queue: Creating...
module.orders.terraform_data.queue: Creating...
module.orders.terraform_data.dead_letter: Creation complete after 0s [id=23fcd4e0-03f4-5305-0640-563db033f352]
module.orders.terraform_data.queue: Creation complete after 0s [id=ea474820-fa66-df82-f6d5-0e383a7a2692]
module.emails.terraform_data.queue: Creation complete after 0s [id=2c32118d-5dc8-cf33-f06f-30a0ae7d2a11]
module.emails.terraform_data.dead_letter: Creation complete after 0s [id=6e463c1e-3112-5688-9ed5-4a26165cdc47]

Apply complete! Resources: 4 added, 0 changed, 0 destroyed.

Outputs:

queues = [
  "orders",
  "emails",
]
```

`terraform state list`:

```text
module.emails.terraform_data.dead_letter
module.emails.terraform_data.queue
module.orders.terraform_data.dead_letter
module.orders.terraform_data.queue
```

Reading it:

- Two calls gave four resources with different addresses.
- `emails` overrides retention, `orders` takes the default.
- The root module sees only a child's outputs, not its resources.

## When to use it

| Source | Example | When |
|---|---|---|
| a local path | `./modules/queue` | inside a repository |
| a registry | `terraform-aws-modules/vpc/aws` + `version` | ready solutions |
| git | `git::https://…?ref=v1.2.0` | company-wide modules |

A module is justified when it hides details and sets rules rather than repeating all provider arguments.

## Try it yourself

<details>
<summary>Rename the call <code>orders</code> to <code>sales</code>.</summary>

Addresses change, resources are recreated without a <code>moved</code> block.

</details>

<details>
<summary>Refer to <code>module.orders.terraform_data.queue</code> from the root.</summary>

An error: only outputs are accessible.

</details>

<details>
<summary>Add <code>for_each</code> to the <code>module</code> block.</summary>

The module is called for every key; the address gets <code>["key"]</code>.

</details>

## Beginner mistakes

- ❌ A module per resource.
- ❌ Dozens of pass-through variables.
- ❌ An unpinned version.
- ❌ A configured `provider` inside a shared module.

## Summary

- A module reuses resources.
- The interface is variables and outputs.
- Versions are pinned.

**Next:** how to serve dev and prod with one configuration — [module 06](../06-environments/overview.en.md).

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Terraform: Modules](https://developer.hashicorp.com/terraform/language/modules)
- [Module sources](https://developer.hashicorp.com/terraform/language/modules/sources)
- [Standard module structure](https://developer.hashicorp.com/terraform/language/modules/develop/structure)
