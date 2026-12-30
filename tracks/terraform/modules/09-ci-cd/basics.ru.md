---
title: "Terraform в CI/CD: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Terraform в CI/CD: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-state/overview.ru.md), [CI/CD](../../../cicd/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Двое применили изменения с ноутбуков, и второе перетёрло первое. Что именно ушло в prod, никто не видел.

К концу модуля читатель может построить поток «план на ревью → применение того же плана».

## Модель

Подписывают конкретный документ, а не обещание: утверждённый план и есть то, что будет выполнено.

```mermaid
flowchart LR
  PR["pull request"] --> PL["plan -out"] --> RV["review and approval"] --> AP["apply the saved plan"]
  CR["schedule"] --> DR["drift check"]
```

## Основные понятия

**Сохранённый план** — файл с точным набором действий.

**Устаревший план** (stale) — state изменился после его создания.

**OIDC** — получение временных учётных данных по удостоверению конвейера вместо хранимого ключа.

**Защищённое окружение** — ручное одобрение перед применением.

## План как артефакт

```hcl
variable "release" {
  type    = string
  default = "v1"
}

resource "terraform_data" "deploy" {
  input = var.release
}
```

`terraform plan -detailed-exitcode -out=tfplan` при наличии изменений завершается с кодом 2:

```text
# terraform_data.deploy will be created
  + resource "terraform_data" "deploy" {
      + id     = (known after apply)
      + input  = "v1"
      + output = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.

Saved the plan to: tfplan

To perform exactly these actions, run the following command to apply:
    terraform apply "tfplan"
```

После `apply tfplan` тот же запрос завершается с кодом 0:

```text
terraform_data.deploy: Refreshing state... [id=2602a243-b15d-f9a3-f7f0-f13fd718373c]

No changes. Your infrastructure matches the configuration.

Terraform has compared your real infrastructure against your configuration
and found no differences, so no changes are needed.
```

## Устаревший план

Сохранён план на `v2`, затем кто-то применил `v3`. Попытка применить старый:

```text
Error: Saved plan is stale

The given plan file can no longer be applied because the state was changed by
another operation after the plan was created.
```

Terraform не выполняет решения, принятые по старому состоянию. Конвейер должен построить план заново и снова показать его человеку.

## Когда использовать

```yaml
jobs:
  plan:
    permissions: { id-token: write, contents: read }
    steps:
      - uses: actions/checkout@v4
      - uses: hashicorp/setup-terraform@v3
      - run: terraform init
      - run: terraform plan -out=tfplan
      - uses: actions/upload-artifact@v4
        with: { name: tfplan, path: tfplan }
  apply:
    needs: plan
    environment: production
```

> ⚠️ Проверить: workflow — сокращённая схема и не запускался; версии действий сверьте.

| Способ | Когда |
|---|---|
| свой конвейер | уже есть CI и нужна гибкость |
| HCP Terraform, Atlantis, Spacelift | нужны готовые очереди, права и интерфейс |

## Попробуйте сами

<details>
<summary>Примените тот же план-файл дважды.</summary>

Второй раз он устарел.

</details>

<details>
<summary>Выполните <code>plan -detailed-exitcode</code> при ошибке в коде.</summary>

Код 1: скрипт должен отличать его от 2.

</details>

<details>
<summary>Откройте план-файл текстовым редактором.</summary>

Это двоичный архив; в нём есть значения, в том числе секретные.

</details>

## Ошибки новичка

- ❌ `apply -auto-approve` без сохранённого плана после ревью.
- ❌ Ключи администратора в переменных CI.
- ❌ Запуск плана с секретами для чужих pull request.
- ❌ Параллельные запуски на один state.

## Итоги

- План сохраняют и применяют его же.
- Коды 0, 1, 2.
- Временные учётные данные и одобрение.

**Дальше:** что делать, когда план идёт двадцать минут, — [модуль 10](../10-at-scale/overview.ru.md).

## Связанные материалы

- [Identity](../../../identity/overview.ru.md)

## Источники

- [Automating Terraform](https://developer.hashicorp.com/terraform/tutorials/automation/automate-terraform)
- [plan options](https://developer.hashicorp.com/terraform/cli/commands/plan)
- [GitHub: OpenID Connect](https://docs.github.com/en/actions/concepts/security/openid-connect)
