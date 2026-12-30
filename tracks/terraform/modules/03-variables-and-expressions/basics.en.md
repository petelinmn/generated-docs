---
title: "Variables and expressions: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Variables and expressions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 02](../02-hcl-and-resources/overview.en.md) · **Time:** ~3 h

## What this module is about

The Tea Shop needs three queues and two environments. Copying blocks means editing several places. And removing one queue from a list may unexpectedly change its neighbour.

By the end you can parameterise a configuration and choose between `count` and `for_each`.

## The model

A configuration resembles a function: parameters in, local values inside, a result out.

```mermaid
flowchart LR
  V["variables"] --> L["locals"] --> R["resources"] --> O["outputs"]
```

## Key concepts

**A variable** is an input parameter with a type, a default and validation.

**A local** is a named expression inside a configuration.

**An output** is a value exposed.

**`count`** is a number of instances; the address is `name[0]`.

**`for_each`** is an instance per key of a set or map; the address is `name["key"]`.

**`sensitive`** hides a value in output.

## Two ways to multiply

```hcl
variable "environment" {
  type    = string
  default = "dev"

  validation {
    condition     = contains(["dev", "prod"], var.environment)
    error_message = "environment must be dev or prod."
  }
}

variable "queues" {
  type    = list(string)
  default = ["orders", "emails", "reports"]
}

locals {
  prefix = "tea-${var.environment}"
}

resource "terraform_data" "by_count" {
  count = length(var.queues)
  input = "${local.prefix}-${var.queues[count.index]}"
}

resource "terraform_data" "by_key" {
  for_each = toset(var.queues)
  input    = "${local.prefix}-${each.key}"
}
```

After `apply` six resources exist. Now the middle queue is removed from the list:

```bash
terraform plan -var 'queues=["orders","reports"]'
```

```text
terraform_data.by_count[1]: Refreshing state... [id=8fde7694-ce98-35c6-ba4f-631526b9026c]
terraform_data.by_count[0]: Refreshing state... [id=c50ef7a2-6735-ab33-a435-8a9a0e198af0]
terraform_data.by_key["emails"]: Refreshing state... [id=feeea6a4-daaa-16da-359b-e90f4989a864]
terraform_data.by_key["orders"]: Refreshing state... [id=16223bef-1b8f-8202-6dda-cee9d19f4ba3]
terraform_data.by_count[2]: Refreshing state... [id=9835b22c-c3e1-7d70-43b5-4a32077cbe6d]
terraform_data.by_key["reports"]: Refreshing state... [id=234aae27-8437-bbaa-b517-f674ec376144]

  # terraform_data.by_count[1] will be updated in-place
  ~ resource "terraform_data" "by_count" {
        id     = "8fde7694-ce98-35c6-ba4f-631526b9026c"
      ~ input  = "tea-dev-emails" -> "tea-dev-reports"
      ~ output = "tea-dev-emails" -> (known after apply)
    }

  # terraform_data.by_count[2] will be destroyed
  # (because index [2] is out of range for count)
  - resource "terraform_data" "by_count" {
      - id     = "9835b22c-c3e1-7d70-43b5-4a32077cbe6d" -> null
      - input  = "tea-dev-reports" -> null
      - output = "tea-dev-reports" -> null
    }

  # terraform_data.by_key["emails"] will be destroyed
  # (because key ["emails"] is not in for_each map)
  - resource "terraform_data" "by_key" {
      - id     = "feeea6a4-daaa-16da-359b-e90f4989a864" -> null
      - input  = "tea-dev-emails" -> null
      - output = "tea-dev-emails" -> null
    }

Plan: 0 to add, 1 to change, 2 to destroy.
```

Reading it:

- With `count` elements shifted: the second is "renamed" from emails to reports and the third is destroyed.
- With `for_each` exactly `emails` is destroyed, the others are untouched.

With real databases or disks a `count` shift would mean data loss.

## Value validation

`terraform plan -var environment=test`:

```text
Planning failed. Terraform encountered an error while generating this plan.

Error: Invalid value for variable

  on main.tf line 1:
   1: variable "environment" {
    ├    │ var.environment is "test"

environment must be dev or prod.

This was checked by the validation rule at main.tf:5,3-13.
```

## When to use it

| Task | Means |
|---|---|
| switch a resource on or off | `count = var.enabled ? 1 : 0` |
| a set of named objects | `for_each` |
| a repeated expression | `local` |
| environment differences | variables and `*.tfvars` |

## Try it yourself

<details>
<summary>Remove the last queue from the list.</summary>

Both ways destroy only it: there is no shift.

</details>

<details>
<summary>Add a queue at the start.</summary>

With <code>count</code> all numbers change; with <code>for_each</code> one resource is added.

</details>

<details>
<summary>Repeat a name in the list.</summary>

<code>toset</code> removes the duplicate for <code>for_each</code>, while <code>count</code> creates two.

</details>

## Beginner mistakes

- ❌ `count` for a list of named objects.
- ❌ Variables without type and description.
- ❌ A secret in `default`.
- ❌ Thinking `sensitive` encrypts a value.

## Summary

- Inputs are variables, exits are outputs.
- `for_each` is stable against a changing set.
- Validations give a clear error early.

**Next:** where Terraform remembers what it created — [module 04](../04-state/overview.en.md).

## Related materials

- [PowerShell](../../../powershell/overview.en.md)

## Sources

- [Input variables](https://developer.hashicorp.com/terraform/language/values/variables)
- [for_each](https://developer.hashicorp.com/terraform/language/meta-arguments/for_each)
- [count](https://developer.hashicorp.com/terraform/language/meta-arguments/count)
