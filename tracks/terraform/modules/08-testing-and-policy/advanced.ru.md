---
title: "Тесты и политики: продвинутая теория"
lang: ru
track: terraform
kind: module
doc: advanced
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Тесты и политики: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Моки

`mock_provider` подменяет провайдер, чтобы тестировать без облака.

```hcl
mock_provider "aws" {}
```

> ⚠️ Проверить: моки здесь не запускались.

## check-блоки

Проверяют после применения и предупреждают, не останавливая.

## Линтеры и сканеры

`tflint` — ошибки провайдеров; Trivy, Checkov — небезопасные настройки.

## Частые ошибки

- ❌ Тест, оставляющий ресурсы после сбоя и никем не проверяемый.

## Связанные материалы

- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)

## Источники

- [Mocks](https://developer.hashicorp.com/terraform/language/tests/mocking)
- [check blocks](https://developer.hashicorp.com/terraform/language/block/check)
- [TFLint](https://github.com/terraform-linters/tflint)
