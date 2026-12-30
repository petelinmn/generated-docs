---
title: "Упражнения: Тесты и политики"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Тесты и политики

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Проверка входа

**Задача:** запретить `replicas < 1`.

**Ожидаемый результат:** ошибка при 0.

<details><summary>Подсказка</summary>

`validation`.

</details>

<details><summary>Решение</summary>

```hcl
validation {
  condition     = var.replicas >= 1
  error_message = "replicas must be at least 1."
}
```

</details>

## 2. 🟡 Тест на dev

**Задача:** проверить, что в dev хватает одной реплики.

**Ожидаемый результат:** прогон проходит.

<details><summary>Подсказка</summary>

`assert` на `input.replicas`.

</details>

<details><summary>Решение</summary>

```hcl
run "dev_allows_one_replica" {
  command = plan

  variables {
    environment = "dev"
    replicas    = 1
  }

  assert {
    condition     = terraform_data.app.input.replicas == 1
    error_message = "replica count changed"
  }
}
```

</details>

## 3. 🔴 Отказ на переменной

**Задача:** протестировать `validation` из первого упражнения.

**Ожидаемый результат:** прогон проходит.

<details><summary>Подсказка</summary>

`expect_failures = [var.replicas]`.

</details>

<details><summary>Решение</summary>

```hcl
run "zero_replicas_rejected" {
  command = plan

  variables {
    environment = "dev"
    replicas    = 0
  }

  expect_failures = [var.replicas]
}
```

</details>
