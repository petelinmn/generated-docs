---
title: "Альтернативы: продвинутая теория"
lang: ru
track: terraform
kind: module
doc: advanced
slug: 11-alternatives
part: 3
tags: [terraform, opentofu, pulumi, bicep, cloudformation, ansible]
versions: "Terraform 1.17; остальные инструменты по документации"
status: draft
updated: 2026-12-30
---

# Альтернативы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Terraform → OpenTofu

Копия state → руководство по миграции для своей версии → `tofu init` → `tofu plan` без изменений.

## На нативный инструмент и обратно

Через импорт и прекращение управления без удаления.

## Сосуществование

Каждым ресурсом управляет один инструмент; значения передают через параметры.

## Частые ошибки

- ❌ Удалить старый стек, удалив вместе с ним ресурсы.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [OpenTofu migration](https://opentofu.org/docs/intro/migration/)
- [CloudFormation: DeletionPolicy](https://docs.aws.amazon.com/AWSCloudFormation/latest/TemplateReference/aws-attribute-deletionpolicy.html)
