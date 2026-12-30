---
title: "Большие конфигурации: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Большие конфигурации: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-state/overview.ru.md), [модуль 07](../07-refactoring-and-import/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В одном state «Лавки чая» сеть, базы и отчёты. Чтобы поправить отчёт, ждут план по всей инфраструктуре и рискуют задеть сеть.

К концу модуля читатель понимает, как делить конфигурацию и чем опасны обходные пути.

## Модель

Переборки на корабле: пробоина в одном отсеке не топит всё.

```mermaid
flowchart TB
  N["state: network"] --> D["state: data"] --> A["state: apps"]
  N --> A
```

## Основные понятия

**Зона поражения** (blast radius) — что может задеть одна ошибка.

**`-target`** — планировать только указанный ресурс и его зависимости.

**`-replace`** — намеренно пересоздать ресурс.

**Параллелизм** — число одновременных операций.

## Всё в одном плане

Три ресурса, изменены сеть и отчёты:

```hcl
resource "terraform_data" "network" {
  input = "net-v2"
}

resource "terraform_data" "app" {
  input = "app on ${terraform_data.network.output}"
}

resource "terraform_data" "reports" {
  input = "reports-v2"
}
```

```text
terraform_data.reports: Refreshing state... [id=128b6228-acb6-3d68-eab5-882df5ae3aa8]
terraform_data.network: Refreshing state... [id=35fe38b3-0823-78be-1188-314503f45905]
terraform_data.app: Refreshing state... [id=7570f6b9-ebd9-b483-442c-b74c14e48441]

  # terraform_data.app will be updated in-place
  ~ resource "terraform_data" "app" {
        id     = "7570f6b9-ebd9-b483-442c-b74c14e48441"
      ~ input  = "app on net-v1" -> (known after apply)
      ~ output = "app on net-v1" -> (known after apply)
    }

  # terraform_data.network will be updated in-place
  ~ resource "terraform_data" "network" {
        id     = "35fe38b3-0823-78be-1188-314503f45905"
      ~ input  = "net-v1" -> "net-v2"
      ~ output = "net-v1" -> (known after apply)
    }

  # terraform_data.reports will be updated in-place
  ~ resource "terraform_data" "reports" {
        id     = "128b6228-acb6-3d68-eab5-882df5ae3aa8"
      ~ input  = "reports-v1" -> "reports-v2"
      ~ output = "reports-v1" -> (known after apply)
    }

Plan: 0 to add, 3 to change, 0 to destroy.
```

Сеть тянет за собой приложение, отчёты независимы — готовый кандидат на отдельный state.

## -target

`terraform plan -target=terraform_data.reports`:

```text
terraform_data.reports: Refreshing state... [id=128b6228-acb6-3d68-eab5-882df5ae3aa8]

  # terraform_data.reports will be updated in-place
  ~ resource "terraform_data" "reports" {
        id     = "128b6228-acb6-3d68-eab5-882df5ae3aa8"
      ~ input  = "reports-v1" -> "reports-v2"
      ~ output = "reports-v1" -> (known after apply)
    }

Plan: 0 to add, 1 to change, 0 to destroy.

Warning: Resource targeting is in effect

You are creating a plan with the -target option, which means that the result
of this plan may not represent all of the changes requested by the current
configuration.

The -target option is not for routine use, and is provided only for
exceptional situations such as recovering from errors or mistakes, or when
Terraform specifically suggests to use it as part of an error message.
```

Предупреждение не формально: изменения сети остались невыполненными, и state описывает смесь.

## -replace

```text
terraform_data.network: Refreshing state... [id=35fe38b3-0823-78be-1188-314503f45905]
terraform_data.reports: Refreshing state... [id=128b6228-acb6-3d68-eab5-882df5ae3aa8]
terraform_data.app: Refreshing state... [id=7570f6b9-ebd9-b483-442c-b74c14e48441]

  # terraform_data.app will be updated in-place
  ~ resource "terraform_data" "app" {
        id     = "7570f6b9-ebd9-b483-442c-b74c14e48441"
      ~ input  = "app on net-v1" -> (known after apply)
      ~ output = "app on net-v1" -> (known after apply)
    }

  # terraform_data.network will be updated in-place
  ~ resource "terraform_data" "network" {
        id     = "35fe38b3-0823-78be-1188-314503f45905"
      ~ input  = "net-v1" -> "net-v2"
      ~ output = "net-v1" -> (known after apply)
    }

  # terraform_data.reports will be replaced, as requested
-/+ resource "terraform_data" "reports" {
      ~ id     = "128b6228-acb6-3d68-eab5-882df5ae3aa8" -> (known after apply)
      ~ input  = "reports-v1" -> "reports-v2"
      ~ output = "reports-v1" -> (known after apply)
    }

Plan: 1 to add, 2 to change, 1 to destroy.
```

`-replace` пересоздаёт указанный ресурс, остальной план остаётся полным.

## Когда использовать

| Граница деления | Пример |
|---|---|
| частота изменений | сеть — редко, приложения — ежедневно |
| команда-владелец | платформа и продукт |
| окружение | dev и prod |
| риск | данные отдельно от вычислений |

Связи между частями: значения из реестра параметров, `data` sources или `terraform_remote_state`.

## Попробуйте сами

<details>
<summary>Укажите <code>-target=terraform_data.app</code>.</summary>

В план войдут приложение и сеть, от которой оно зависит.

</details>

<details>
<summary>Добавьте <code>-refresh=false</code>.</summary>

План быстрее, но не заметит дрейф.

</details>

<details>
<summary>Задайте <code>-parallelism=1</code>.</summary>

Операции пойдут по одной.

</details>

## Ошибки новичка

- ❌ `-target` как обычный способ работы.
- ❌ Один state на всю компанию.
- ❌ Дробление на сотни state без автоматизации.
- ❌ Обновить все провайдеры разом перед релизом.

## Итоги

- Размер state влияет на скорость и риск.
- Делят по жизненному циклу.
- Обходные флаги — исключение.

**Дальше:** какие есть другие инструменты — [модуль 11](../11-alternatives/overview.ru.md).

## Связанные материалы

- [Микросервисы](../../../microservices/overview.ru.md)

## Источники

- [Resource targeting](https://developer.hashicorp.com/terraform/cli/commands/plan#resource-targeting)
- [Replacing resources](https://developer.hashicorp.com/terraform/cli/commands/plan#replace-address)
- [remote_state data source](https://developer.hashicorp.com/terraform/language/state/remote-state-data)
