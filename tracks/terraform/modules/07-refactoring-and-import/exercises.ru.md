---
title: "Упражнения: Рефакторинг и импорт"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Рефакторинг и импорт

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Перенос в модуль

**Задача:** перенести `terraform_data.web` в модуль `site`.

**Ожидаемый результат:** `0 to add, 0 to destroy`.

<details><summary>Подсказка</summary>

Адрес с `module.`.

</details>

<details><summary>Решение</summary>

```hcl
module "site" {
  source = "./modules/site"
}

moved {
  from = terraform_data.web
  to   = module.site.terraform_data.web
}
```

</details>

## 2. 🟡 Чистый импорт

**Задача:** исправить конфигурацию импорта.

**Ожидаемый результат:** в плане нет `replaced`.

<details><summary>Подсказка</summary>

Какой атрибут помечен?

</details>

<details><summary>Решение</summary>

```hcl
resource "random_string" "existing" {
  length = 9
}
```

</details>

## 3. 🔴 Забыть всё

**Задача:** убрать из управления экземпляры `for_each`.

**Ожидаемый результат:** объекты не удаляются.

<details><summary>Подсказка</summary>

`removed` указывает на ресурс без ключа.

</details>

<details><summary>Решение</summary>

```hcl
removed {
  from = terraform_data.by_key

  lifecycle {
    destroy = false
  }
}
```

</details>
