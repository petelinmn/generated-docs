---
title: "Environments: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Environments: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 04](../04-state/overview.en.md), [module 05](../05-modules/overview.en.md) · **Time:** ~3 h

## What this module is about

A change was tried "right on production" because there was no test copy. Now dev and prod are needed from one code, and impossible to confuse.

By the end you can choose how to separate environments.

## The model

One blueprint — two houses, each with its own record book.

```mermaid
flowchart LR
  C["one configuration"] --> D["state: dev"] --> RD["dev resources"]
  C --> P["state: prod"] --> RP["prod resources"]
```

## Key concepts

**An environment** is an independent copy: dev, staging, prod.

**A workspace** is a named separate state of the same configuration.

**`terraform.workspace`** is the current name.

**tfvars** is a file of variable values for an environment.

## Workspaces

```hcl
resource "terraform_data" "server" {
  input = "tea-${terraform.workspace}"
}

output "server" {
  value = terraform_data.server.output
}
```

After `apply` in `default` a `prod` workspace is created:

```text
Created and switched to workspace "prod"!

You're now on a new, empty workspace. Workspaces isolate their state,
so if you run "terraform plan" Terraform will not see any existing state
for this configuration.
```

`terraform plan`:

```text
# terraform_data.server will be created
  + resource "terraform_data" "server" {
      + id     = (known after apply)
      + input  = "tea-prod"
      + output = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + server = (known after apply)
```

The list:

```text
default
* prod
```

Reading it: state is empty in a new workspace, so the plan creates the resource anew under another name. The resource of `default` is untouched. Locally the states lie side by side:

```text
terraform.tfstate.d:
prod

terraform.tfstate.d/prod:
terraform.tfstate
```

The danger: the selected workspace is visible only in `workspace show` and in plan values. Forget to switch and the change goes to the wrong place.

## Directories

```text
modules/shop/
envs/dev/main.tf     # module "shop" { source = "../../modules/shop" }, dev backend
envs/prod/main.tf    # the same module, prod backend
```

Each directory has its own backend and rights.

## When to use it

| | Workspaces | Directories |
|---|---|---|
| code | one | a shared module + thin roots |
| access | a common backend | separate |
| risk of confusion | higher | lower |
| fits | temporary copies for branches | permanent dev and prod |

## Try it yourself

<details>
<summary>Switch to <code>default</code> and run <code>plan</code>.</summary>

No changes: everything is created there.

</details>

<details>
<summary>Try to delete the <code>prod</code> workspace with resources.</summary>

Terraform refuses without <code>-force</code>.

</details>

<details>
<summary>Remove <code>terraform.workspace</code> from the name.</summary>

Objects of different environments get one name and clash in a real cloud.

</details>

## Beginner mistakes

- ❌ One resource name in all environments.
- ❌ Prod and dev in one state.
- ❌ Conditions `terraform.workspace == "prod"` all over the code.
- ❌ The same rights for all environments.

## Summary

- A separate state per environment.
- Differences live in values, not in code.
- Prod is isolated by access too.

**Next:** how to change code structure without recreating resources — [module 07](../07-refactoring-and-import/overview.en.md).

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Terraform: Workspaces](https://developer.hashicorp.com/terraform/language/state/workspaces)
- [Managing workspaces](https://developer.hashicorp.com/terraform/cli/workspaces)
