---
title: "Testing and policy"
lang: en
track: terraform
kind: module
doc: overview
slug: 08-testing-and-policy
part: 2
levels: [1, 2, 3, 4]
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2027-01-02
---

# Testing and policy

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Checks from fast to expensive: format, correctness, conditions in code, tests and organisation policies.

## Key ideas

- `validate` does not contact the platform.
- A `precondition` stops a plan with a clear message.
- `terraform test` checks a module.
- Policies set prohibitions for all.

## Minimal example

```bash
terraform fmt -check
terraform validate
terraform test
```

## When you need it

- ✅ Shared modules and infrastructure where an error is costly.
- ❌ Tests repeating the configuration word for word.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | fmt, validate, preconditions, terraform test |
| [2. Advanced](advanced.en.md) | mocks, check blocks, linters |
| [3. Expert](expert.en.md) | policy as code, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 08-testing-and-policy level 5` |
| 6. Tests | not generated yet — `/learn terraform 08-testing-and-policy level 6` |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Before: [05 · Modules](../05-modules/overview.en.md)
- Next: [09 · CI/CD](../09-ci-cd/overview.en.md)
