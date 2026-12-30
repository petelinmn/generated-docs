---
title: "Variables and expressions: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Variables and expressions: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Types

`string`, `number`, `bool`, `list`, `set`, `map`, `object`, `tuple`. An `object` may have optional fields: `optional(number, 4)`.

## Expressions

```hcl
locals {
  names = [for q in var.queues : upper(q) if q != "reports"]
  by_name = { for q in var.queues : q => "${local.prefix}-${q}" }
}
```

## dynamic blocks

Repeat nested blocks over a collection; overuse makes code unreadable.

## Value precedence

From lowest: `default` → `TF_VAR_…` → `terraform.tfvars` → `*.auto.tfvars` → `-var` and `-var-file` in command line order.

## Best practices

- `terraform console` to check expressions.

## Common mistakes

- ❌ `for_each` over values unknown until apply.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Expressions](https://developer.hashicorp.com/terraform/language/expressions)
- [Functions](https://developer.hashicorp.com/terraform/language/functions)
