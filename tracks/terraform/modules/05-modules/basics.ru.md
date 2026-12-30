---
title: "Модули: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Модули: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-variables-and-expressions/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Каждой очереди «Лавки чая» нужна очередь недоставленных сообщений. Копии блоков расходятся: в одной забыли, в другой другое имя.

К концу модуля читатель пишет и вызывает свой модуль.

## Модель

Модуль — функция: параметры, тело, возвращаемые значения.

```mermaid
flowchart TB
  ROOT["root module"] --> A["module.orders"]
  ROOT --> B["module.emails"]
  A --> A1["queue + dead letter"]
  B --> B1["queue + dead letter"]
```

## Основные понятия

**Корневой модуль** — папка, где запускают Terraform.

**Дочерний модуль** — вызванный блоком `module`.

**`source`** — откуда взять: путь, реестр, git.

**Адрес** — `module.orders.terraform_data.queue`.

## Свой модуль

Файл `modules/queue/main.tf`:

```hcl
variable "name" { type = string }
variable "retention_days" {
  type    = number
  default = 4
}

resource "terraform_data" "queue" {
  input = { name = var.name, retention_days = var.retention_days }
}

resource "terraform_data" "dead_letter" {
  input = "${var.name}-dlq"
}

output "name" { value = terraform_data.queue.output.name }
```

Корневой `main.tf`:

```hcl
module "orders" {
  source = "./modules/queue"
  name   = "orders"
}

module "emails" {
  source         = "./modules/queue"
  name           = "emails"
  retention_days = 1
}

output "queues" {
  value = [module.orders.name, module.emails.name]
}
```

После `init` и `apply`:

```text
# module.emails.terraform_data.dead_letter will be created
  + resource "terraform_data" "dead_letter" {
      + id     = (known after apply)
      + input  = "emails-dlq"
      + output = (known after apply)
    }

  # module.emails.terraform_data.queue will be created
  + resource "terraform_data" "queue" {
      + id     = (known after apply)
      + input  = {
          + name           = "emails"
          + retention_days = 1
        }
      + output = (known after apply)
    }

  # module.orders.terraform_data.dead_letter will be created
  + resource "terraform_data" "dead_letter" {
      + id     = (known after apply)
      + input  = "orders-dlq"
      + output = (known after apply)
    }

  # module.orders.terraform_data.queue will be created
  + resource "terraform_data" "queue" {
      + id     = (known after apply)
      + input  = {
          + name           = "orders"
          + retention_days = 4
        }
      + output = (known after apply)
    }

Plan: 4 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + queues = [
      + (known after apply),
      + (known after apply),
    ]
module.emails.terraform_data.dead_letter: Creating...
module.orders.terraform_data.dead_letter: Creating...
module.emails.terraform_data.queue: Creating...
module.orders.terraform_data.queue: Creating...
module.orders.terraform_data.dead_letter: Creation complete after 0s [id=23fcd4e0-03f4-5305-0640-563db033f352]
module.orders.terraform_data.queue: Creation complete after 0s [id=ea474820-fa66-df82-f6d5-0e383a7a2692]
module.emails.terraform_data.queue: Creation complete after 0s [id=2c32118d-5dc8-cf33-f06f-30a0ae7d2a11]
module.emails.terraform_data.dead_letter: Creation complete after 0s [id=6e463c1e-3112-5688-9ed5-4a26165cdc47]

Apply complete! Resources: 4 added, 0 changed, 0 destroyed.

Outputs:

queues = [
  "orders",
  "emails",
]
```

`terraform state list`:

```text
module.emails.terraform_data.dead_letter
module.emails.terraform_data.queue
module.orders.terraform_data.dead_letter
module.orders.terraform_data.queue
```

Разбор:

- Два вызова дали четыре ресурса с разными адресами.
- У `emails` переопределён срок хранения, у `orders` взят по умолчанию.
- Корневой модуль видит только outputs дочернего, не его ресурсы.

## Когда использовать

| Источник | Пример | Когда |
|---|---|---|
| локальный путь | `./modules/queue` | внутри репозитория |
| реестр | `terraform-aws-modules/vpc/aws` + `version` | готовые решения |
| git | `git::https://…?ref=v1.2.0` | общие модули компании |

Модуль оправдан, когда он скрывает детали и задаёт правила, а не повторяет все аргументы провайдера.

## Попробуйте сами

<details>
<summary>Переименуйте вызов <code>orders</code> в <code>sales</code>.</summary>

Адреса изменятся, ресурсы будут пересозданы без блока <code>moved</code>.

</details>

<details>
<summary>Обратитесь к <code>module.orders.terraform_data.queue</code> из корня.</summary>

Ошибка: доступны только outputs.

</details>

<details>
<summary>Добавьте <code>for_each</code> к блоку <code>module</code>.</summary>

Модуль вызовется для каждого ключа; адрес получит <code>["ключ"]</code>.

</details>

## Ошибки новичка

- ❌ Модуль на каждый ресурс.
- ❌ Десятки переменных-пробросов.
- ❌ Версия не зафиксирована.
- ❌ `provider` с настройками внутри общего модуля.

## Итоги

- Модуль переиспользует ресурсы.
- Интерфейс — переменные и outputs.
- Версии фиксируются.

**Дальше:** как одной конфигурацией обслуживать dev и prod — [модуль 06](../06-environments/overview.ru.md).

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Terraform: Modules](https://developer.hashicorp.com/terraform/language/modules)
- [Module sources](https://developer.hashicorp.com/terraform/language/modules/sources)
- [Standard module structure](https://developer.hashicorp.com/terraform/language/modules/develop/structure)
