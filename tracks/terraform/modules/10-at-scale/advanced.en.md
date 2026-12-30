---
title: "At scale: advanced"
lang: en
track: terraform
kind: module
doc: advanced
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# At scale: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Upgrading providers

```bash
terraform init -upgrade
git diff .terraform.lock.hcl
terraform plan
```

Major versions one at a time, reading the upgrade guide.

## Performance

A plugin cache (`TF_PLUGIN_CACHE_DIR`), fewer `data` sources, splitting state.

## Diagnosis

`TF_LOG=DEBUG` shows provider calls.

## Common mistakes

- ❌ `-lock=false` to "avoid waiting".

## Related materials

- [Observability](../../../observability/overview.en.md)

## Sources

- [Debugging](https://developer.hashicorp.com/terraform/internals/debugging)
- [CLI configuration: plugin cache](https://developer.hashicorp.com/terraform/cli/config/config-file)
