---
title: "Environments: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Environments: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Values per environment

```bash
terraform plan -var-file=prod.tfvars
```

## Partial backend configuration

```bash
terraform init -backend-config=prod.tfbackend
```

## Isolation

Separate subscriptions or accounts for prod and the rest.

## Promoting changes

One and the same module version goes dev → staging → prod.

## Common mistakes

- ❌ Switching backends in one directory without `-reconfigure` and getting lost in migration.

## Related materials

- [Clouds](../../../cloud/overview.en.md)

## Sources

- [Backend configuration](https://developer.hashicorp.com/terraform/language/backend)
- [Variable definition files](https://developer.hashicorp.com/terraform/language/values/variables)
