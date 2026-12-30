---
title: "Инфраструктура как код: продвинутая теория"
lang: ru
track: terraform
kind: module
doc: advanced
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Инфраструктура как код: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Цикл работы в команде

Ветка → изменение → `fmt` и `validate` → план в pull request → ревью → применение.

## Файлы проекта

| Файл или папка | В git |
|---|---|
| `*.tf` | да |
| `.terraform.lock.hcl` | да: фиксирует версии провайдеров |
| `.terraform/` | нет |
| `*.tfstate` | нет |
| `*.tfvars` с секретами | нет |

## Коды возврата

`plan -detailed-exitcode`: 0 — изменений нет, 1 — ошибка, 2 — есть изменения.

## Лучшие практики

- Зафиксировать `required_version` и версии провайдеров.
- Маленькие изменения.

## Частые ошибки

- ❌ Считать символ `-/+` безобидным: это удаление и создание.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Dependency lock file](https://developer.hashicorp.com/terraform/language/files/dependency-lock)
- [Terraform CLI: init](https://developer.hashicorp.com/terraform/cli/commands/init)
