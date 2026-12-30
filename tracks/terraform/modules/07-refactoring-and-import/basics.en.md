---
title: "Refactoring and import: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Refactoring and import: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-state/overview.en.md) · **Time:** ~3 h

## What this module is about

The `web` resource was to be renamed `frontend`. A one-line edit, yet the plan offers to destroy the server and create a new one. There is also a database once made by hand that must be managed from code.

By the end you can rename, forget and import resources without downtime.

## The model

Moving an entry in an inventory book: the thing does not move, its line changes.

```mermaid
flowchart LR
  M["moved: change address"] --> S["state"]
  I["import: add a record"] --> S
  R["removed: drop a record"] --> S
  S -.-> O["real objects stay"]
```

## Key concepts

**Refactoring** is changing code without changing infrastructure.

**`moved`** declares a new address of the same object.

**`removed`** ends management.

**`import`** binds an existing object to a resource block.

**`forces replacement`** is an attribute change that requires recreation.

## Renaming

There was `terraform_data.web`, the block is renamed to `frontend`:

```text
terraform_data.web: Refreshing state... [id=d361de1c-998b-8245-fe91-1c44b251521b]

  # terraform_data.frontend will be created
  + resource "terraform_data" "frontend" {
      + id     = (known after apply)
      + input  = "web server"
      + output = (known after apply)
    }

  # terraform_data.web will be destroyed
  # (because terraform_data.web is not in configuration)
  - resource "terraform_data" "web" {
      - id     = "d361de1c-998b-8245-fe91-1c44b251521b" -> null
      - input  = "web server" -> null
      - output = "web server" -> null
    }

Plan: 1 to add, 0 to change, 1 to destroy.
```

To Terraform these are two different objects. With a `moved` block added:

```hcl
moved {
  from = terraform_data.web
  to   = terraform_data.frontend
}
```

```text
terraform_data.frontend: Refreshing state... [id=d361de1c-998b-8245-fe91-1c44b251521b]

  # terraform_data.web has moved to terraform_data.frontend
    resource "terraform_data" "frontend" {
        id     = "d361de1c-998b-8245-fe91-1c44b251521b"
        # (2 unchanged attributes hidden)
    }

Plan: 0 to add, 0 to change, 0 to destroy.
```

No object changes, only the address.

## Stop managing

```hcl
removed {
  from = terraform_data.frontend

  lifecycle {
    destroy = false
  }
}
```

```text
# terraform_data.frontend will no longer be managed by Terraform, but will not be destroyed
 # (destroy = false is set in the configuration)
 . resource "terraform_data" "frontend" {
        id     = "d361de1c-998b-8245-fe91-1c44b251521b"
        # (2 unchanged attributes hidden)
    }

Plan: 0 to add, 0 to change, 0 to destroy.

Warning: Some objects will no longer be managed by Terraform

If you apply this plan, Terraform will discard its tracking information for
the following objects, but it will not delete them:
 - terraform_data.frontend

After applying this plan, Terraform will no longer manage these objects. You
will need to import them into Terraform to manage them again.

Apply complete! Resources: 0 added, 0 changed, 0 destroyed.
```

## Import

There is an object with identifier `teashop42`. The configuration describes it incompletely:

```hcl
import {
  to = random_string.existing
  id = "teashop42"
}

resource "random_string" "existing" {
  length  = 9
  special = false
}
```

```text
random_string.existing: Preparing import... [id=teashop42]
random_string.existing: Refreshing state... [id=teashop42]

  # random_string.existing must be replaced
  # (imported from "teashop42")
  # Warning: this will destroy the imported resource
-/+ resource "random_string" "existing" {
      ~ id          = "teashop42" -> (known after apply)
        length      = 9
        lower       = true
        min_lower   = 0
        min_numeric = 0
        min_special = 0
        min_upper   = 0
        number      = true
        numeric     = true
      ~ result      = "teashop42" -> (known after apply)
      ~ special     = true -> false # forces replacement
        upper       = true
    }

Plan: 1 to import, 1 to add, 0 to change, 1 to destroy.
```

Reading it: the import read `special = true` while the code says `false` — and that requires replacement. The plan warns that the imported object will be destroyed. The configuration must be edited until the plan shows only `to import`.

## When to use it

| Task | Means |
|---|---|
| rename, move into a module | `moved` |
| hand an object to another configuration | `removed` there, `import` here |
| adopt a manual resource | `import` |
| a one-off state edit | `state mv` / `state rm` |

## Try it yourself

<details>
<summary>Set <code>destroy = true</code> in <code>removed</code>.</summary>

The object is destroyed, not forgotten.

</details>

<details>
<summary>Remove <code>special = false</code> from the import.</summary>

The default <code>true</code> matches what was read, no replacement is needed.

</details>

<details>
<summary>Delete the <code>moved</code> block after applying.</summary>

Nothing changes for this state; but other copies that did not apply it see a replacement again.

</details>

## Beginner mistakes

- ❌ Applying a plan with `destroy` after a "simple rename".
- ❌ An import without checking the plan.
- ❌ One object in two states.
- ❌ `removed` without `destroy = false` when the object is needed.

## Summary

- `moved` keeps the object.
- `removed` and `import` change who manages it.
- Read the plan until no replacements remain.

**Next:** how to catch an error before applying — [module 08](../08-testing-and-policy/overview.en.md).

## Related materials

- [Git](../../../git/overview.en.md)

## Sources

- [Refactoring: moved](https://developer.hashicorp.com/terraform/language/modules/develop/refactoring)
- [removed](https://developer.hashicorp.com/terraform/language/resources/syntax#removing-resources)
- [import](https://developer.hashicorp.com/terraform/language/import)
