---
title: "Infrastructure as code: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Infrastructure as code: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## The team cycle

A branch → a change → `fmt` and `validate` → a plan in the pull request → review → apply.

## Project files

| File or folder | In git |
|---|---|
| `*.tf` | yes |
| `.terraform.lock.hcl` | yes: pins provider versions |
| `.terraform/` | no |
| `*.tfstate` | no |
| `*.tfvars` with secrets | no |

## Exit codes

`plan -detailed-exitcode`: 0 no changes, 1 error, 2 there are changes.

## Best practices

- Pin `required_version` and provider versions.
- Small changes.

## Common mistakes

- ❌ Treating `-/+` as harmless: it is deletion and creation.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Dependency lock file](https://developer.hashicorp.com/terraform/language/files/dependency-lock)
- [Terraform CLI: init](https://developer.hashicorp.com/terraform/cli/commands/init)
