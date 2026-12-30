---
title: "Тесты и политики: базовая теория"
lang: ru
track: terraform
kind: module
doc: basics
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Тесты и политики: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 03](../03-variables-and-expressions/overview.ru.md) · **Время:** ~3 ч

## О чём этот модуль

В prod «Лавки чая» уехала одна реплика вместо двух. Синтаксис был верен, план выглядел нормально.

К концу модуля читатель добавляет проверки, которые ловят такие ошибки до применения.

## Модель

Фильтры от крупного к мелкому: чем раньше поймано, тем дешевле.

```mermaid
flowchart LR
  F["fmt"] --> V["validate"] --> P["plan + preconditions"] --> T["terraform test"] --> O["policy check"] --> A["apply"]
```

## Основные понятия

**`validation`** — условие на переменную.

**`precondition` / `postcondition`** — условия на ресурс до и после.

**`terraform test`** — запуски `run` с утверждениями из файлов `*.tftest.hcl`.

**Policy as code** — правила организации, проверяемые программой.

**Линтер** — ищет ошибки и нарушения стиля (`tflint`).

## Конфигурация и тесты

```hcl
variable "environment" {
  type = string
}

variable "replicas" {
  type = number
}

resource "terraform_data" "app" {
  input = { name = "tea-${var.environment}", replicas = var.replicas }

  lifecycle {
    precondition {
      condition     = var.environment != "prod" || var.replicas >= 2
      error_message = "Production needs at least two replicas."
    }
  }
}

output "name" {
  value = terraform_data.app.input.name
}
```

Файл `tests/app.tftest.hcl`:

```hcl
run "name_has_prefix" {
  command = plan

  variables {
    environment = "dev"
    replicas    = 1
  }

  assert {
    condition     = output.name == "tea-dev"
    error_message = "unexpected name"
  }
}

run "prod_needs_two_replicas" {
  command = plan

  variables {
    environment = "prod"
    replicas    = 1
  }

  expect_failures = [terraform_data.app]
}
```

`terraform test`:

```text
tests\app.tftest.hcl... in progress
  run "name_has_prefix"... pass
  run "prod_needs_two_replicas"... pass
tests\app.tftest.hcl... tearing down
tests\app.tftest.hcl... pass

Success! 2 passed, 0 failed.
```

- Первый прогон проверяет имя по плану, ничего не создавая.
- Второй ожидает отказ: тест проходит, потому что условие сработало.

То же условие при обычном планировании:

```text
Planning failed. Terraform encountered an error while generating this plan.

Error: Resource precondition failed

  on main.tf line 14, in resource "terraform_data" "app":
  14:       condition     = var.environment != "prod" || var.replicas >= 2
    ├    │ var.environment is "prod"
    │ var.replicas is 1

Production needs at least two replicas.
```

## Быстрые проверки

`terraform validate`:

```text
Success! The configuration is valid.
```

`terraform fmt -check -diff` на неотформатированном файле (код возврата 3):

```text
extra.tf
--- old/extra.tf
+++ new/extra.tf
@@ -1,3 +1,3 @@
-resource "terraform_data"   "x" {
-    input="1"
+resource "terraform_data" "x" {
+  input = "1"
 }
```

## Когда использовать

| Проверка | Ловит | Нужен доступ к платформе |
|---|---|---|
| `fmt`, `validate` | стиль, синтаксис, типы | нет |
| `validation` | неверные входы | нет |
| `precondition` | нарушенные предположения | при плане |
| `terraform test` с `plan` | логику модуля | обычно да, без моков |
| `terraform test` с `apply` | реальное поведение | да, создаёт ресурсы |
| политики | запреты организации | по плану |

## Попробуйте сами

<details>
<summary>Уберите <code>expect_failures</code> из второго прогона.</summary>

Тест упадёт: условие остановит план.

</details>

<details>
<summary>Замените ожидаемое имя на <code>tea-test</code>.</summary>

Первый прогон упадёт с сообщением <code>unexpected name</code>.

</details>

<details>
<summary>Задайте <code>replicas = 2</code> для prod.</summary>

Условие выполнено, план строится.

</details>

## Ошибки новичка

- ❌ Только `validate` и уверенность в успехе.
- ❌ Тесты с `apply` в боевой подписке.
- ❌ Сообщения об ошибке без объяснения.
- ❌ Отключать проверку, когда она мешает.

## Итоги

- Дешёвые проверки — на каждый коммит.
- Условия живут рядом с ресурсом.
- Тесты защищают общие модули.

**Дальше:** как запускать всё это в конвейере — [модуль 09](../09-ci-cd/overview.ru.md).

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [terraform test](https://developer.hashicorp.com/terraform/language/tests)
- [Custom conditions](https://developer.hashicorp.com/terraform/language/expressions/custom-conditions)
- [validate](https://developer.hashicorp.com/terraform/cli/commands/validate)
