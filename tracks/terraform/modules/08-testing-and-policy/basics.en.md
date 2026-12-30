---
title: "Testing and policy: basics"
lang: en
track: terraform
kind: module
doc: basics
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Testing and policy: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [module 03](../03-variables-and-expressions/overview.en.md) · **Time:** ~3 h

## What this module is about

One replica went to Tea Shop production instead of two. The syntax was right and the plan looked normal.

By the end you can add checks that catch such errors before applying.

## The model

Filters from coarse to fine: the earlier something is caught, the cheaper.

```mermaid
flowchart LR
  F["fmt"] --> V["validate"] --> P["plan + preconditions"] --> T["terraform test"] --> O["policy check"] --> A["apply"]
```

## Key concepts

**`validation`** is a condition on a variable.

**`precondition` / `postcondition`** are conditions on a resource before and after.

**`terraform test`** runs `run` blocks with assertions from `*.tftest.hcl` files.

**Policy as code** is organisation rules checked by a program.

**A linter** finds errors and style violations (`tflint`).

## Configuration and tests

```hcl
variable "environment" {
  type = string
}

variable "replicas" {
  type = number
}

resource "terraform_data" "app" {
  input = { name = "tea-${var.environment}", replicas = var.replicas }

  lifecycle {
    precondition {
      condition     = var.environment != "prod" || var.replicas >= 2
      error_message = "Production needs at least two replicas."
    }
  }
}

output "name" {
  value = terraform_data.app.input.name
}
```

The file `tests/app.tftest.hcl`:

```hcl
run "name_has_prefix" {
  command = plan

  variables {
    environment = "dev"
    replicas    = 1
  }

  assert {
    condition     = output.name == "tea-dev"
    error_message = "unexpected name"
  }
}

run "prod_needs_two_replicas" {
  command = plan

  variables {
    environment = "prod"
    replicas    = 1
  }

  expect_failures = [terraform_data.app]
}
```

`terraform test`:

```text
tests\app.tftest.hcl... in progress
  run "name_has_prefix"... pass
  run "prod_needs_two_replicas"... pass
tests\app.tftest.hcl... tearing down
tests\app.tftest.hcl... pass

Success! 2 passed, 0 failed.
```

- The first run checks the name from a plan, creating nothing.
- The second expects a failure: the test passes because the condition fired.

The same condition in ordinary planning:

```text
Planning failed. Terraform encountered an error while generating this plan.

Error: Resource precondition failed

  on main.tf line 14, in resource "terraform_data" "app":
  14:       condition     = var.environment != "prod" || var.replicas >= 2
    ├    │ var.environment is "prod"
    │ var.replicas is 1

Production needs at least two replicas.
```

## Fast checks

`terraform validate`:

```text
Success! The configuration is valid.
```

`terraform fmt -check -diff` on an unformatted file (exit code 3):

```text
extra.tf
--- old/extra.tf
+++ new/extra.tf
@@ -1,3 +1,3 @@
-resource "terraform_data"   "x" {
-    input="1"
+resource "terraform_data" "x" {
+  input = "1"
 }
```

## When to use it

| Check | Catches | Platform access needed |
|---|---|---|
| `fmt`, `validate` | style, syntax, types | no |
| `validation` | wrong inputs | no |
| `precondition` | broken assumptions | at planning |
| `terraform test` with `plan` | module logic | usually yes, without mocks |
| `terraform test` with `apply` | real behaviour | yes, creates resources |
| policies | organisation prohibitions | from a plan |

## Try it yourself

<details>
<summary>Remove <code>expect_failures</code> from the second run.</summary>

The test fails: the condition stops the plan.

</details>

<details>
<summary>Change the expected name to <code>tea-test</code>.</summary>

The first run fails with <code>unexpected name</code>.

</details>

<details>
<summary>Set <code>replicas = 2</code> for prod.</summary>

The condition holds, the plan is built.

</details>

## Beginner mistakes

- ❌ Only `validate` and confidence in success.
- ❌ Tests with `apply` in a production subscription.
- ❌ Error messages without explanation.
- ❌ Disabling a check when it gets in the way.

## Summary

- Cheap checks on every commit.
- Conditions live next to the resource.
- Tests protect shared modules.

**Next:** how to run all this in a pipeline — [module 09](../09-ci-cd/overview.en.md).

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [terraform test](https://developer.hashicorp.com/terraform/language/tests)
- [Custom conditions](https://developer.hashicorp.com/terraform/language/expressions/custom-conditions)
- [validate](https://developer.hashicorp.com/terraform/cli/commands/validate)
