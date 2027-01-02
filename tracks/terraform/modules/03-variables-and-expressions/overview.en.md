---
title: "Variables and expressions"
lang: en
track: terraform
kind: module
doc: overview
slug: 03-variables-and-expressions
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Variables and expressions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Variables make a configuration adjustable, locals remove repetition, `count` and `for_each` create several instances.

## Key ideas

- A variable is an input, an output is an exit.
- Value validation catches an error before planning.
- `count` addresses by number, `for_each` by key.

## Minimal example

```hcl
resource "terraform_data" "queue" {
  for_each = toset(var.queues)
  input    = each.key
}
```

## When you need it

- ✅ One configuration for several environments and objects.
- ❌ A variable for a value that never changes.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | variables, locals, outputs, count and for_each |
| [2. Advanced](advanced.en.md) | types, functions, for expressions |
| [3. Expert](expert.en.md) | value precedence, sensitive, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 03-variables-and-expressions level 5` |
| 6. Tests | not generated yet — `/learn terraform 03-variables-and-expressions level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [02](../02-hcl-and-resources/overview.en.md)
- Next: [04 · State](../04-state/overview.en.md)
