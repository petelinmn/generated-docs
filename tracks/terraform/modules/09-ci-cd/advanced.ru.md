---
title: "Terraform в CI/CD: продвинутая теория"
lang: ru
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

# Terraform в CI/CD: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Переменные для автоматизации

`TF_IN_AUTOMATION`, `TF_INPUT=0`, `-lock-timeout=5m`.

## Разделение прав

Плану — только чтение, применению — запись, и только из защищённой ветки.

## Показ плана

```bash
terraform show -no-color tfplan
```

## Дрейф

Запуск по расписанию с `-detailed-exitcode` и уведомлением при 2.

## Частые ошибки

- ❌ Кэшировать `.terraform` между разными проектами.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Environment variables](https://developer.hashicorp.com/terraform/cli/config/environment-variables)
- [show](https://developer.hashicorp.com/terraform/cli/commands/show)
