---
title: "Окружения: продвинутая теория"
lang: ru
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

# Окружения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Значения по окружениям

```bash
terraform plan -var-file=prod.tfvars
```

## Частичная конфигурация backend

```bash
terraform init -backend-config=prod.tfbackend
```

## Изоляция

Разные подписки или аккаунты для prod и остальных.

## Продвижение изменений

Одна и та же версия модуля проходит dev → staging → prod.

## Частые ошибки

- ❌ Переключать backend в одном каталоге без `-reconfigure` и запутаться в миграции.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [Backend configuration](https://developer.hashicorp.com/terraform/language/backend)
- [Variable definition files](https://developer.hashicorp.com/terraform/language/values/variables)
