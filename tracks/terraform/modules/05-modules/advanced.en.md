---
title: "Modules: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Modules: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Structure

`main.tf`, `variables.tf`, `outputs.tf`, `versions.tf`, `README.md`, `examples/`.

## Versions

`version = "~> 5.0"` allows 5.x. After changing a source `init` is needed; upgrading is `init -upgrade`.

## Composition

Modules receive each other's identifiers from the root; deep nesting hinders understanding.

## Providers

A shared module declares `required_providers`, the caller configures the provider.

## Common mistakes

- ❌ `count` on a module with its own `provider` block: it does not work.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [Version constraints](https://developer.hashicorp.com/terraform/language/expressions/version-constraints)
- [Providers within modules](https://developer.hashicorp.com/terraform/language/modules/develop/providers)
