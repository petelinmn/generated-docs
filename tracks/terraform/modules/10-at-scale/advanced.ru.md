---
title: "Большие конфигурации: продвинутая теория"
lang: ru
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

# Большие конфигурации: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Обновление провайдеров

```bash
terraform init -upgrade
git diff .terraform.lock.hcl
terraform plan
```

Мажорные версии — по одной, с чтением руководства по обновлению.

## Производительность

Кэш плагинов (`TF_PLUGIN_CACHE_DIR`), меньше `data` sources, деление state.

## Диагностика

`TF_LOG=DEBUG` показывает обращения провайдеров.

## Частые ошибки

- ❌ `-lock=false`, чтобы «не ждать».

## Связанные материалы

- [Observability](../../../observability/overview.ru.md)

## Источники

- [Debugging](https://developer.hashicorp.com/terraform/internals/debugging)
- [CLI configuration: plugin cache](https://developer.hashicorp.com/terraform/cli/config/config-file)
