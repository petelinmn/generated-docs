---
title: "Terraform in CI/CD"
lang: en
track: terraform
kind: module
doc: overview
slug: 09-ci-cd
part: 3
levels: [1, 2, 3, 4]
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Terraform in CI/CD

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A pipeline builds a plan on a pull request and after approval applies exactly that plan with temporary credentials.

## Key ideas

- The plan is reviewed, not only the code.
- The saved plan is applied.
- Long-lived keys are not needed.
- Drift is searched for on a schedule.

## Minimal example

```bash
terraform plan -out=tfplan
terraform apply tfplan
```

## When you need it

- ✅ Infrastructure a team changes.
- ❌ A personal temporary stand.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | a saved plan, exit codes, a stale plan |
| [2. Advanced](advanced.en.md) | OIDC, permissions, a pipeline |
| [3. Expert](expert.en.md) | pipeline security, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 09-ci-cd level 5` |
| 6. Tests | not generated yet — `/learn terraform 09-ci-cd level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [08 · Testing](../08-testing-and-policy/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)
- Next: [10 · At scale](../10-at-scale/overview.en.md)
