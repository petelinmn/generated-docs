---
title: "HCL and resources"
lang: en
track: terraform
kind: module
doc: overview
slug: 02-hcl-and-resources
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# HCL and resources

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A Terraform configuration consists of blocks in the HCL language. References between blocks set the creation order.

## Key ideas

- A block has a type, labels and a body.
- A reference to an attribute creates a dependency.
- Independent resources are created in parallel.
- `data` only reads.

## Minimal example

```hcl
resource "terraform_data" "database" {
  input = terraform_data.network.output
}
```

## When you need it

- ✅ Any Terraform configuration.
- ❌ Complex program logic — HCL is not meant for it.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | blocks, references, dependencies, the graph, data sources |
| [2. Advanced](advanced.en.md) | lifecycle, timeouts |
| [3. Expert](expert.en.md) | graph building, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 02-hcl-and-resources level 5` |
| 6. Tests | not generated yet — `/learn terraform 02-hcl-and-resources level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [01](../01-infrastructure-as-code/overview.en.md)
- Next: [03 · Variables](../03-variables-and-expressions/overview.en.md)
