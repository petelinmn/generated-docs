---
title: "Окружения: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Окружения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 04](../04-state/overview.ru.md), [модуль 05](../05-modules/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

Изменение проверяли «прямо на проде», потому что тестовой копии не было. Теперь нужны dev и prod из одного кода, и так, чтобы их нельзя было перепутать.

К концу модуля читатель выбирает способ разделения окружений.

## Модель

Один чертёж — два дома, и у каждого своя домовая книга.

```mermaid
flowchart LR
  C["one configuration"] --> D["state: dev"] --> RD["dev resources"]
  C --> P["state: prod"] --> RP["prod resources"]
```

## Основные понятия

**Окружение** — независимая копия: dev, staging, prod.

**Workspace** — именованный отдельный state у той же конфигурации.

**`terraform.workspace`** — имя текущего.

**tfvars** — файл со значениями переменных окружения.

## Workspaces

```hcl
resource "terraform_data" "server" {
  input = "tea-${terraform.workspace}"
}

output "server" {
  value = terraform_data.server.output
}
```

После `apply` в `default` создаётся workspace `prod`:

```text
Created and switched to workspace "prod"!

You're now on a new, empty workspace. Workspaces isolate their state,
so if you run "terraform plan" Terraform will not see any existing state
for this configuration.
```

`terraform plan`:

```text
# terraform_data.server will be created
  + resource "terraform_data" "server" {
      + id     = (known after apply)
      + input  = "tea-prod"
      + output = (known after apply)
    }

Plan: 1 to add, 0 to change, 0 to destroy.

Changes to Outputs:
  + server = (known after apply)
```

Список:

```text
default
* prod
```

Разбор: в новом workspace state пуст, поэтому план создаёт ресурс заново с другим именем. Ресурс из `default` не затронут. Локально state лежат рядом:

```text
terraform.tfstate.d:
prod

terraform.tfstate.d/prod:
terraform.tfstate
```

Опасность: выбранный workspace виден только в `workspace show` и в значениях плана. Забыв переключиться, изменение применяют не туда.

## Каталоги

```text
modules/shop/
envs/dev/main.tf     # module "shop" { source = "../../modules/shop" }, dev backend
envs/prod/main.tf    # the same module, prod backend
```

У каждого каталога свой backend и свои права.

## Когда использовать

| | Workspaces | Каталоги |
|---|---|---|
| код | один | общий модуль + тонкие корни |
| доступ | общий backend | раздельный |
| риск перепутать | выше | ниже |
| подходит | временные копии для веток | постоянные dev и prod |

## Попробуйте сами

<details>
<summary>Переключитесь на <code>default</code> и выполните <code>plan</code>.</summary>

Изменений нет: там всё уже создано.

</details>

<details>
<summary>Попробуйте удалить workspace <code>prod</code> с ресурсами.</summary>

Terraform откажет без <code>-force</code>.

</details>

<details>
<summary>Уберите <code>terraform.workspace</code> из имени.</summary>

Объекты разных окружений получат одно имя и в настоящем облаке столкнутся.

</details>

## Ошибки новичка

- ❌ Одно имя ресурса во всех окружениях.
- ❌ Prod и dev в одном state.
- ❌ Условия `terraform.workspace == "prod"` по всему коду.
- ❌ Одинаковые права на все окружения.

## Итоги

- Отдельный state на окружение.
- Различия — в значениях, а не в коде.
- Prod изолируют и по доступу.

**Дальше:** как менять структуру кода, не пересоздавая ресурсы, — [модуль 07](../07-refactoring-and-import/overview.ru.md).

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Terraform: Workspaces](https://developer.hashicorp.com/terraform/language/state/workspaces)
- [Managing workspaces](https://developer.hashicorp.com/terraform/cli/workspaces)
