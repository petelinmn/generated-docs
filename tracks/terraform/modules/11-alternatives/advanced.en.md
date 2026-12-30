---
title: "Alternatives: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; other tools from documentation"
status: draft
updated: 2026-12-30
---

# Alternatives: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Terraform → OpenTofu

Back up state → the migration guide for your version → `tofu init` → `tofu plan` with no changes.

## To a native tool and back

Through import and ending management without deletion.

## Coexistence

Each resource is managed by one tool; values are passed through parameters.

## Common mistakes

- ❌ Deleting an old stack and its resources with it.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [OpenTofu migration](https://opentofu.org/docs/intro/migration/)
- [CloudFormation: DeletionPolicy](https://docs.aws.amazon.com/AWSCloudFormation/latest/TemplateReference/aws-attribute-deletionpolicy.html)
