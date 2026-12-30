---
title: "Рефакторинг и импорт: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Рефакторинг и импорт: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-state/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Ресурс `web` решили назвать `frontend`. Правка одной строки, а план предлагает удалить сервер и создать новый. Ещё есть база, созданная когда-то руками, и ею тоже нужно управлять из кода.

К концу модуля читатель переименовывает, забывает и импортирует ресурсы без простоев.

## Модель

Переезд записи в инвентарной книге: вещь не двигается, меняется строка о ней.

```mermaid
flowchart LR
  M["moved: change address"] --> S["state"]
  I["import: add a record"] --> S
  R["removed: drop a record"] --> S
  S -.-> O["real objects stay"]
```

## Основные понятия

**Рефакторинг** — изменение кода без изменения инфраструктуры.

**`moved`** — объявление нового адреса прежнего объекта.

**`removed`** — прекращение управления.

**`import`** — привязка существующего объекта к блоку ресурса.

**`forces replacement`** — изменение атрибута, требующее пересоздания.

## Переименование

Был ресурс `terraform_data.web`, блок переименован в `frontend`:

```text
terraform_data.web: Refreshing state... [id=d361de1c-998b-8245-fe91-1c44b251521b]

  # terraform_data.frontend will be created
  + resource "terraform_data" "frontend" {
      + id     = (known after apply)
      + input  = "web server"
      + output = (known after apply)
    }

  # terraform_data.web will be destroyed
  # (because terraform_data.web is not in configuration)
  - resource "terraform_data" "web" {
      - id     = "d361de1c-998b-8245-fe91-1c44b251521b" -> null
      - input  = "web server" -> null
      - output = "web server" -> null
    }

Plan: 1 to add, 0 to change, 1 to destroy.
```

Для Terraform это два разных объекта. С добавленным блоком `moved`:

```hcl
moved {
  from = terraform_data.web
  to   = terraform_data.frontend
}
```

```text
terraform_data.frontend: Refreshing state... [id=d361de1c-998b-8245-fe91-1c44b251521b]

  # terraform_data.web has moved to terraform_data.frontend
    resource "terraform_data" "frontend" {
        id     = "d361de1c-998b-8245-fe91-1c44b251521b"
        # (2 unchanged attributes hidden)
    }

Plan: 0 to add, 0 to change, 0 to destroy.
```

Изменений объектов нет, меняется только адрес.

## Перестать управлять

```hcl
removed {
  from = terraform_data.frontend

  lifecycle {
    destroy = false
  }
}
```

```text
# terraform_data.frontend will no longer be managed by Terraform, but will not be destroyed
 # (destroy = false is set in the configuration)
 . resource "terraform_data" "frontend" {
        id     = "d361de1c-998b-8245-fe91-1c44b251521b"
        # (2 unchanged attributes hidden)
    }

Plan: 0 to add, 0 to change, 0 to destroy.

Warning: Some objects will no longer be managed by Terraform

If you apply this plan, Terraform will discard its tracking information for
the following objects, but it will not delete them:
 - terraform_data.frontend

After applying this plan, Terraform will no longer manage these objects. You
will need to import them into Terraform to manage them again.

Apply complete! Resources: 0 added, 0 changed, 0 destroyed.
```

## Импорт

Есть объект с идентификатором `teashop42`. Конфигурация описывает его неполно:

```hcl
import {
  to = random_string.existing
  id = "teashop42"
}

resource "random_string" "existing" {
  length  = 9
  special = false
}
```

```text
random_string.existing: Preparing import... [id=teashop42]
random_string.existing: Refreshing state... [id=teashop42]

  # random_string.existing must be replaced
  # (imported from "teashop42")
  # Warning: this will destroy the imported resource
-/+ resource "random_string" "existing" {
      ~ id          = "teashop42" -> (known after apply)
        length      = 9
        lower       = true
        min_lower   = 0
        min_numeric = 0
        min_special = 0
        min_upper   = 0
        number      = true
        numeric     = true
      ~ result      = "teashop42" -> (known after apply)
      ~ special     = true -> false # forces replacement
        upper       = true
    }

Plan: 1 to import, 1 to add, 0 to change, 1 to destroy.
```

Разбор: импорт прочитал `special = true`, а в коде `false` — и это требует замены. План предупреждает, что импортированный объект будет уничтожен. Конфигурацию нужно править, пока план не покажет только `to import`.

## Когда использовать

| Задача | Средство |
|---|---|
| переименовать, перенести в модуль | `moved` |
| передать объект другой конфигурации | `removed` там, `import` здесь |
| взять ручной ресурс | `import` |
| разовая правка state | `state mv` / `state rm` |

## Попробуйте сами

<details>
<summary>Поставьте <code>destroy = true</code> в <code>removed</code>.</summary>

Объект будет удалён, а не забыт.

</details>

<details>
<summary>Уберите <code>special = false</code> из импорта.</summary>

Значение по умолчанию <code>true</code> совпадёт с прочитанным, замены не потребуется.

</details>

<details>
<summary>Удалите блок <code>moved</code> после применения.</summary>

Для этого state ничего не изменится; но другим копиям, не применявшим его, переименование снова покажется заменой.

</details>

## Ошибки новичка

- ❌ Применить план с `destroy` после «простого переименования».
- ❌ Импорт без проверки плана.
- ❌ Один объект в двух state.
- ❌ `removed` без `destroy = false`, когда объект нужен.

## Итоги

- `moved` сохраняет объект.
- `removed` и `import` меняют, кто им управляет.
- Читать план до пустого списка замен.

**Дальше:** как поймать ошибку до применения — [модуль 08](../08-testing-and-policy/overview.ru.md).

## Связанные материалы

- [Git](../../../git/overview.ru.md)

## Источники

- [Refactoring: moved](https://developer.hashicorp.com/terraform/language/modules/develop/refactoring)
- [removed](https://developer.hashicorp.com/terraform/language/resources/syntax#removing-resources)
- [import](https://developer.hashicorp.com/terraform/language/import)
