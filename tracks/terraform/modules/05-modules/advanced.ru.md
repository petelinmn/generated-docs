---
title: "Модули: продвинутая теория"
lang: ru
track: terraform
kind: module
doc: advanced
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Модули: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Структура

`main.tf`, `variables.tf`, `outputs.tf`, `versions.tf`, `README.md`, `examples/`.

## Версии

`version = "~> 5.0"` допускает 5.x. После изменения источника нужен `init`; обновление — `init -upgrade`.

## Композиция

Модули принимают идентификаторы друг друга из корня; глубокая вложенность затрудняет понимание.

## Провайдеры

Общий модуль объявляет `required_providers`, а настраивает провайдер вызывающий.

## Частые ошибки

- ❌ `count` на модуле с собственным блоком `provider`: не работает.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [Version constraints](https://developer.hashicorp.com/terraform/language/expressions/version-constraints)
- [Providers within modules](https://developer.hashicorp.com/terraform/language/modules/develop/providers)
