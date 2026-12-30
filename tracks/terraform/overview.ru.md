---
title: "Terraform и инфраструктура как код"
lang: ru
track: terraform
kind: track
doc: overview
slug: terraform
tags: [terraform, infrastructure-as-code, hcl, state]
versions: "Terraform 1.17"
default_level: 4
status: draft
updated: 2026-12-30
---

# Terraform и инфраструктура как код

🌐 **Русский** · [English](overview.en.md)

## Коротко

Инфраструктура как код описывает серверы, сети и сервисы в файлах: изменения проходят ревью и повторяются одинаково. Terraform сравнивает описание с сохранённым состоянием и строит план действий. Открытый форк OpenTofu разбирается там, где поведение различается.

## Как читать трек

Модули читаются по порядку: в каждом сначала `basics`, затем по желанию `advanced`, `expert`, квиз и упражнения. Сквозной пример — инфраструктура интернет-магазина «Лавка чая». Опыты не требуют облака: хватает Terraform CLI, встроенного ресурса `terraform_data` и провайдеров `local` и `random`. Незнакомые понятия объясняет [словарь трека](glossary.ru.md).

## Окружение

| Что | Инструмент |
|---|---|
| Язык и среда | Terraform или OpenTofu CLI |
| Инструменты | провайдеры `local` и `docker` для опытов без облака; LocalStack и эмуляторы — где уместно |
| Тесты | `terraform validate`, `terraform test` |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Инфраструктура как код](modules/01-infrastructure-as-code/overview.ru.md) — декларативный подход, `init`, `plan`, `apply`, `destroy`
- [02 · HCL и ресурсы](modules/02-hcl-and-resources/overview.ru.md) — блоки, провайдеры, ресурсы, источники данных, зависимости
- [03 · Переменные и выражения](modules/03-variables-and-expressions/overview.ru.md) — variables, outputs, locals, функции, `for_each` и `count`
- [04 · State](modules/04-state/overview.ru.md) — зачем нужен, удалённое хранение, блокировки, секреты в state

### Часть 2. Продвинутые темы

- [05 · Модули](modules/05-modules/overview.ru.md) — структура, версии, реестр, композиция
- [06 · Окружения](modules/06-environments/overview.ru.md) — workspaces, каталоги, раздельные state
- [07 · Рефакторинг и импорт](modules/07-refactoring-and-import/overview.ru.md) — `moved`, `import`, `removed`, дрейф
- [08 · Тесты и политики](modules/08-testing-and-policy/overview.ru.md) — `validate`, `terraform test`, линтеры, policy as code

### Часть 3. Темы для опытных

- [09 · Terraform в CI/CD](modules/09-ci-cd/overview.ru.md) — план в pull request, доступ без долгих ключей, применение
- [10 · Большие конфигурации](modules/10-at-scale/overview.ru.md) — разделение state, время плана, обновление провайдеров
- [11 · Альтернативы](modules/11-alternatives/overview.ru.md) — OpenTofu, Pulumi, Bicep, CloudFormation, Ansible

## Связанные треки

- [Облака](../cloud/overview.ru.md) — то, что чаще всего описывают
- [Docker](../docker/overview.ru.md) — локальные опыты
- [Kubernetes](../kubernetes/overview.ru.md) — соседний декларативный подход
- [CI/CD](../cicd/overview.ru.md) — план и применение в конвейере

## Источники

- [Terraform language](https://developer.hashicorp.com/terraform/language)
- [Terraform CLI](https://developer.hashicorp.com/terraform/cli)
- [OpenTofu documentation](https://opentofu.org/docs/)
