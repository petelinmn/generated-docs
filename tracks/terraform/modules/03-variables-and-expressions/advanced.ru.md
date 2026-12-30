---
title: "Переменные и выражения: продвинутая теория"
lang: ru
track: terraform
kind: module
doc: advanced
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Переменные и выражения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Типы

`string`, `number`, `bool`, `list`, `set`, `map`, `object`, `tuple`. `object` может иметь необязательные поля: `optional(number, 4)`.

## Выражения

```hcl
locals {
  names = [for q in var.queues : upper(q) if q != "reports"]
  by_name = { for q in var.queues : q => "${local.prefix}-${q}" }
}
```

## dynamic-блоки

Повторяют вложенные блоки по коллекции; злоупотребление делает код нечитаемым.

## Приоритет значений

От низшего: `default` → `TF_VAR_…` → `terraform.tfvars` → `*.auto.tfvars` → `-var` и `-var-file` в порядке командной строки.

## Лучшие практики

- `terraform console` для проверки выражений.

## Частые ошибки

- ❌ `for_each` по значениям, неизвестным до apply.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Expressions](https://developer.hashicorp.com/terraform/language/expressions)
- [Functions](https://developer.hashicorp.com/terraform/language/functions)
