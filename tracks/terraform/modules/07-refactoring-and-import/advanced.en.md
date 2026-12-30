---
title: "Refactoring and import: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Refactoring and import: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Generating configuration

```bash
terraform plan -generate-config-out=generated.tf
```

Creates a draft for imported resources; it has to be read through.

> ⚠️ Check: generation was not run here.

## Mass import

`import` supports `for_each`.

## Moving into a module

`moved { from = terraform_data.web to = module.site.terraform_data.web }`.

## Chains

Several `moved` apply in order; shared modules keep them.

## Common mistakes

- ❌ Refactoring and attribute changes in one pull request.

## Related materials

- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Generating configuration](https://developer.hashicorp.com/terraform/language/import/generating-configuration)
- [state mv](https://developer.hashicorp.com/terraform/cli/commands/state/mv)
