---
title: "HCL и ресурсы: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# HCL и ресурсы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-infrastructure-as-code/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Приложению «Лавки чая» нужна база, а базе — сеть. Порядок создания важен, и записывать его отдельным списком ненадёжно.

К концу модуля читатель умеет читать блоки HCL и понимает, откуда берётся порядок.

## Модель

Рецепт с указанием «соус из этого бульона»: порядок следует из самих ингредиентов.

```mermaid
flowchart RL
  APP["app"] --> DB["database"] --> NET["network"]
  LOGS["logs"]
```

## Основные понятия

**HCL** — язык конфигурации HashiCorp.

**Блок** — `тип "метка" "имя" { ... }`.

**Аргумент** — то, что задаёте вы; **атрибут** — то, что можно прочитать.

**Адрес ресурса** — `тип.имя`.

**Неявная зависимость** — из ссылки; **явная** — через `depends_on`.

**Data source** — чтение существующего объекта.

**`terraform_data`** — встроенный ресурс без внешних объектов, удобен для опытов.

## Четыре ресурса

```hcl
resource "terraform_data" "network" {
  input = "shop-net"
}

resource "terraform_data" "database" {
  input = "db in ${terraform_data.network.output}"
}

resource "terraform_data" "app" {
  input      = "app"
  depends_on = [terraform_data.database]
}

resource "terraform_data" "logs" {
  input = "logs"
}

output "database" {
  value = terraform_data.database.output
}
```

`terraform apply`:

```text
# terraform_data.app will be created
  + resource "terraform_data" "app" {
      + id     = (known after apply)
      + input  = "app"
      + output = (known after apply)
    }

  # terraform_data.database will be created
  + resource "terraform_data" "database" {
      + id     = (known after apply)
      + input  = (known after apply)
      + output = (known after apply)
    }

  # terraform_data.logs will be created
  + resource "terraform_data" "logs" {
      + id     = (known after apply)
      + input  = "logs"
      + output = (known after apply)
    }

  # terraform_data.network will be created
  + resource "terraform_data" "network" {
      + id     = (known after apply)
      + input  = "shop-net"
      + output = (known after apply)
    }

Plan: 4 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + database = (known after apply)
terraform_data.logs: Creating...
terraform_data.network: Creating...
terraform_data.network: Creation complete after 0s [id=1bb1ac9a-eed5-f144-e3eb-fddffc1be249]
terraform_data.logs: Creation complete after 0s [id=4e701ca3-0b0e-c921-325e-ec7f52dc2568]
terraform_data.database: Creating...
terraform_data.database: Creation complete after 0s [id=13017a07-d9a2-fed1-73dd-5cbc07038054]
terraform_data.app: Creating...
terraform_data.app: Creation complete after 0s [id=d1eb6169-230d-a74d-9bd7-d56024d9bb39]

Apply complete! Resources: 4 added, 0 changed, 0 destroyed.

Outputs:

database = "db in shop-net"
```

Разбор:

- `network` и `logs` начали создаваться одновременно: они независимы.
- `database` дождалась сети, потому что ссылается на неё.
- `app` дождался базы из-за `depends_on`.
- Вывод `database` содержит значение из сети.

`terraform graph` печатает зависимости:

```text
digraph G {
  rankdir = "RL";
  node [shape = rect, fontname = "sans-serif"];
  "terraform_data.app" [label="terraform_data.app"];
  "terraform_data.database" [label="terraform_data.database"];
  "terraform_data.logs" [label="terraform_data.logs"];
  "terraform_data.network" [label="terraform_data.network"];
  "terraform_data.app" -> "terraform_data.database";
  "terraform_data.database" -> "terraform_data.network";
}
```

`depends_on` нужен только для скрытых зависимостей, которых не видно по ссылкам. Лишние замедляют и запутывают.

## Когда использовать

| Блок | Когда |
|---|---|
| `resource` | объектом управляет эта конфигурация |
| `data` | объект создан кем-то другим, нужны его свойства |
| `output` | значение нужно человеку или другой конфигурации |
| `provider` | настройка подключения |

## Попробуйте сами

<details>
<summary>Уберите <code>depends_on</code>.</summary>

<code>app</code> будет создаваться параллельно с сетью.

</details>

<details>
<summary>Сделайте, чтобы <code>network</code> ссылалась на <code>app</code>.</summary>

Ошибка «Cycle».

</details>

<details>
<summary>Переставьте блоки в файле.</summary>

Ничего не изменится: порядок в тексте не важен.

</details>

## Ошибки новичка

- ❌ Жёстко записывать идентификаторы вместо ссылок.
- ❌ `depends_on` на всякий случай.
- ❌ `data` для объекта, создаваемого в той же конфигурации.
- ❌ Менять имя блока без `moved`.

## Итоги

- Конфигурация — набор блоков.
- Ссылки строят граф.
- Порядок строк не имеет значения.

**Дальше:** как не копировать значения — [модуль 03](../03-variables-and-expressions/overview.ru.md).

## Связанные материалы

- [Алгоритмы: графы](../../../algorithms/overview.ru.md)

## Источники

- [Terraform: Resources](https://developer.hashicorp.com/terraform/language/resources)
- [Terraform: Data sources](https://developer.hashicorp.com/terraform/language/data-sources)
- [terraform_data](https://developer.hashicorp.com/terraform/language/resources/terraform-data)
