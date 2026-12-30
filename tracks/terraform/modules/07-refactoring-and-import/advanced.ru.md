---
title: "Рефакторинг и импорт: продвинутая теория"
lang: ru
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

# Рефакторинг и импорт: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Генерация конфигурации

```bash
terraform plan -generate-config-out=generated.tf
```

Создаёт черновик для импортируемых ресурсов; его нужно вычитать.

> ⚠️ Проверить: генерация здесь не запускалась.

## Массовый импорт

`import` поддерживает `for_each`.

## Перенос в модуль

`moved { from = terraform_data.web to = module.site.terraform_data.web }`.

## Цепочки

Несколько `moved` применяются по порядку; в общих модулях их сохраняют.

## Частые ошибки

- ❌ Рефакторинг и изменение атрибутов в одном pull request.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Generating configuration](https://developer.hashicorp.com/terraform/language/import/generating-configuration)
- [state mv](https://developer.hashicorp.com/terraform/cli/commands/state/mv)
