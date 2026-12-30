---
title: "Переменные и выражения: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Переменные и выражения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-hcl-and-resources/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

«Лавке чая» нужны три очереди и две среды. Копировать блоки значит править всё в нескольких местах. А убрав одну очередь из списка, можно неожиданно изменить соседнюю.

К концу модуля читатель параметризует конфигурацию и выбирает между `count` и `for_each`.

## Модель

Конфигурация похожа на функцию: параметры на входе, локальные значения внутри, результат на выходе.

```mermaid
flowchart LR
  V["variables"] --> L["locals"] --> R["resources"] --> O["outputs"]
```

## Основные понятия

**variable** — входной параметр с типом, значением по умолчанию и проверкой.

**local** — именованное выражение внутри конфигурации.

**output** — значение наружу.

**`count`** — число экземпляров; адрес `имя[0]`.

**`for_each`** — экземпляр на каждый ключ множества или словаря; адрес `имя["ключ"]`.

**`sensitive`** — не показывать значение в выводе.

## Два способа размножить

```hcl
variable "environment" {
  type    = string
  default = "dev"

  validation {
    condition     = contains(["dev", "prod"], var.environment)
    error_message = "environment must be dev or prod."
  }
}

variable "queues" {
  type    = list(string)
  default = ["orders", "emails", "reports"]
}

locals {
  prefix = "tea-${var.environment}"
}

resource "terraform_data" "by_count" {
  count = length(var.queues)
  input = "${local.prefix}-${var.queues[count.index]}"
}

resource "terraform_data" "by_key" {
  for_each = toset(var.queues)
  input    = "${local.prefix}-${each.key}"
}
```

После `apply` созданы шесть ресурсов. Теперь из списка убрана средняя очередь:

```bash
terraform plan -var 'queues=["orders","reports"]'
```

```text
terraform_data.by_count[1]: Refreshing state... [id=8fde7694-ce98-35c6-ba4f-631526b9026c]
terraform_data.by_count[0]: Refreshing state... [id=c50ef7a2-6735-ab33-a435-8a9a0e198af0]
terraform_data.by_key["emails"]: Refreshing state... [id=feeea6a4-daaa-16da-359b-e90f4989a864]
terraform_data.by_key["orders"]: Refreshing state... [id=16223bef-1b8f-8202-6dda-cee9d19f4ba3]
terraform_data.by_count[2]: Refreshing state... [id=9835b22c-c3e1-7d70-43b5-4a32077cbe6d]
terraform_data.by_key["reports"]: Refreshing state... [id=234aae27-8437-bbaa-b517-f674ec376144]

  # terraform_data.by_count[1] will be updated in-place
  ~ resource "terraform_data" "by_count" {
        id     = "8fde7694-ce98-35c6-ba4f-631526b9026c"
      ~ input  = "tea-dev-emails" -> "tea-dev-reports"
      ~ output = "tea-dev-emails" -> (known after apply)
    }

  # terraform_data.by_count[2] will be destroyed
  # (because index [2] is out of range for count)
  - resource "terraform_data" "by_count" {
      - id     = "9835b22c-c3e1-7d70-43b5-4a32077cbe6d" -> null
      - input  = "tea-dev-reports" -> null
      - output = "tea-dev-reports" -> null
    }

  # terraform_data.by_key["emails"] will be destroyed
  # (because key ["emails"] is not in for_each map)
  - resource "terraform_data" "by_key" {
      - id     = "feeea6a4-daaa-16da-359b-e90f4989a864" -> null
      - input  = "tea-dev-emails" -> null
      - output = "tea-dev-emails" -> null
    }

Plan: 0 to add, 1 to change, 2 to destroy.
```

Разбор:

- С `count` элементы сдвинулись: второй «переименован» из emails в reports, а третий удалён.
- С `for_each` удалён ровно `emails`, остальные не тронуты.

С настоящими базами или дисками сдвиг `count` означал бы потерю данных.

## Проверка значения

`terraform plan -var environment=test`:

```text
Planning failed. Terraform encountered an error while generating this plan.

Error: Invalid value for variable

  on main.tf line 1:
   1: variable "environment" {
    ├    │ var.environment is "test"

environment must be dev or prod.

This was checked by the validation rule at main.tf:5,3-13.
```

## Когда использовать

| Задача | Средство |
|---|---|
| включить или выключить ресурс | `count = var.enabled ? 1 : 0` |
| набор именованных объектов | `for_each` |
| повторяющееся выражение | `local` |
| различия сред | переменные и `*.tfvars` |

## Попробуйте сами

<details>
<summary>Уберите из списка последнюю очередь.</summary>

Оба способа удалят только её: сдвига нет.

</details>

<details>
<summary>Добавьте очередь в начало.</summary>

С <code>count</code> изменятся все номера; с <code>for_each</code> добавится один ресурс.

</details>

<details>
<summary>Повторите одно имя в списке.</summary>

<code>toset</code> уберёт дубль для <code>for_each</code>, а <code>count</code> создаст два.

</details>

## Ошибки новичка

- ❌ `count` для списка именованных объектов.
- ❌ Переменные без типа и описания.
- ❌ Секрет в `default`.
- ❌ Считать, что `sensitive` шифрует значение.

## Итоги

- Входы — variables, выходы — outputs.
- `for_each` устойчив к изменению набора.
- Проверки дают понятную ошибку рано.

**Дальше:** где Terraform запоминает, что он создал, — [модуль 04](../04-state/overview.ru.md).

## Связанные материалы

- [PowerShell](../../../powershell/overview.ru.md)

## Источники

- [Input variables](https://developer.hashicorp.com/terraform/language/values/variables)
- [for_each](https://developer.hashicorp.com/terraform/language/meta-arguments/for_each)
- [count](https://developer.hashicorp.com/terraform/language/meta-arguments/count)
