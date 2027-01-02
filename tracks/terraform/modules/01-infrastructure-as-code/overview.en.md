---
title: "Infrastructure as code"
lang: en
track: terraform
kind: module
doc: overview
slug: 01-infrastructure-as-code
part: 1
levels: [1, 2, 3, 4]
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Infrastructure as code

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Infrastructure is described in files and a program brings reality to that description. Before changing anything it shows a plan.

## Key ideas

- You describe the result, not the steps.
- `plan` shows changes before making them.
- A repeated `apply` without changes does nothing.
- A manual edit is detected as drift.

## Minimal example

```bash
terraform init
terraform plan
terraform apply
```

## When you need it

- ✅ Infrastructure that must be repeatable and reviewable.
- ❌ A one-off experiment in a cloud console.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | the declarative approach, init, plan, apply, destroy, drift |
| [2. Advanced](advanced.en.md) | the team cycle, exit codes |
| [3. Expert](expert.en.md) | the graph and refresh, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 01-infrastructure-as-code level 5` |
| 6. Tests | not generated yet — `/learn terraform 01-infrastructure-as-code level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Next: [02 · HCL and resources](../02-hcl-and-resources/overview.en.md)
- [Clouds](../../../cloud/overview.en.md), [CI/CD](../../../cicd/overview.en.md)
