---
title: "Modules"
lang: en
track: terraform
kind: module
doc: overview
slug: 05-modules
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Modules

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A module is a folder of configuration called with parameters. It reuses proven sets of resources.

## Key ideas

- Any folder with `.tf` is a module.
- Variables are the interface, outputs the result.
- External modules are pinned by version.

## Minimal example

```hcl
module "orders" {
  source = "./modules/queue"
  name   = "orders"
}
```

## When you need it

- ✅ A repeated set of related resources.
- ❌ A wrapper around one resource with no added value.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a local module, inputs and outputs, addresses |
| [2. Advanced](advanced.en.md) | sources and versions, composition |
| [3. Expert](expert.en.md) | interface design, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 05-modules level 5` |
| 6. Tests | not generated yet — `/learn terraform 05-modules level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [03](../03-variables-and-expressions/overview.en.md)
- Next: [06 · Environments](../06-environments/overview.en.md)
