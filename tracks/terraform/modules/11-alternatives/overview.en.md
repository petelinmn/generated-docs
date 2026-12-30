---
title: "Alternatives"
lang: en
track: terraform
kind: module
doc: overview
slug: 11-alternatives
part: 3
levels: [1, 2, 3, 4]
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; other tools from documentation"
status: draft
updated: 2026-12-30
---

# Alternatives

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

There are several infrastructure-as-code tools. They differ in language, state storage, platform coverage and licence.

## Key ideas

- Choose by platforms and team.
- OpenTofu is an open fork of Terraform.
- Ansible configures, it does not track resources.
- Switching is expensive.

## Minimal example

```bash
tofu init && tofu plan
```

## When you need it

- ✅ Choosing a tool for a new project.
- ❌ Rewriting what works for fashion.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | OpenTofu, Pulumi, Bicep, CloudFormation, Ansible and choosing |
| [2. Advanced](advanced.en.md) | migration |
| [3. Expert](expert.en.md) | criteria and trade-offs, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn terraform 11-alternatives level 5` |
| 6. Tests | not generated yet — `/learn terraform 11-alternatives level 6` |

## Related materials

- Before: [01](../01-infrastructure-as-code/overview.en.md)
- [Clouds](../../../cloud/overview.en.md), [Kubernetes](../../../kubernetes/overview.en.md)
