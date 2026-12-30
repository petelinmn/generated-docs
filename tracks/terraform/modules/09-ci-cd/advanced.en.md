---
title: "Terraform in CI/CD: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Terraform in CI/CD: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Variables for automation

`TF_IN_AUTOMATION`, `TF_INPUT=0`, `-lock-timeout=5m`.

## Separating rights

Read-only for planning, write for applying and only from a protected branch.

## Showing a plan

```bash
terraform show -no-color tfplan
```

## Drift

A scheduled run with `-detailed-exitcode` and a notification on 2.

## Common mistakes

- ❌ Caching `.terraform` between different projects.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Environment variables](https://developer.hashicorp.com/terraform/cli/config/environment-variables)
- [show](https://developer.hashicorp.com/terraform/cli/commands/show)
