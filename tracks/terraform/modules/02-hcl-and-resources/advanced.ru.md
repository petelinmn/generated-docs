---
title: "HCL и ресурсы: продвинутая теория"
lang: ru
track: terraform
kind: module
doc: advanced
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# HCL и ресурсы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## lifecycle

| Аргумент | Действие |
|---|---|
| `create_before_destroy` | сначала новый, потом удалить старый |
| `prevent_destroy` | запретить удаление |
| `ignore_changes` | не считать изменения атрибутов дрейфом |
| `replace_triggered_by` | заменять при изменении другого ресурса |

```hcl
lifecycle {
  prevent_destroy = true
}
```

## Псевдонимы провайдеров

Несколько настроек одного провайдера (например, регионы) различаются `alias`.

## Лучшие практики

- Ссылаться на атрибуты.
- `prevent_destroy` на базах данных.

## Частые ошибки

- ❌ `ignore_changes = all`, скрывающий реальный дрейф.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [lifecycle meta-argument](https://developer.hashicorp.com/terraform/language/meta-arguments/lifecycle)
- [Provider configuration](https://developer.hashicorp.com/terraform/language/providers/configuration)
