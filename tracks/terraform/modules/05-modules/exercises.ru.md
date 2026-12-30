---
title: "Упражнения: Модули"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Модули

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Третья очередь

**Задача:** добавить очередь `reports`.

**Ожидаемый результат:** 2 to add.

<details><summary>Подсказка</summary>

Ещё один блок `module`.

</details>

<details><summary>Решение</summary>

```hcl
module "reports" {
  source = "./modules/queue"
  name   = "reports"
}
```

</details>

## 2. 🟡 Через for_each

**Задача:** описать очереди одним блоком.

**Ожидаемый результат:** адреса `module.queue["orders"]`.

<details><summary>Подсказка</summary>

Словарь имя → срок.

</details>

<details><summary>Решение</summary>

```hcl
module "queue" {
  source         = "./modules/queue"
  for_each       = { orders = 4, emails = 1 }
  name           = each.key
  retention_days = each.value
}

output "queues" {
  value = [for q in module.queue : q.name]
}
```

</details>

## 3. 🔴 Проверка входа

**Задача:** запретить срок меньше 1 дня.

**Ожидаемый результат:** ошибка при 0.

<details><summary>Подсказка</summary>

`validation` в модуле.

</details>

<details><summary>Решение</summary>

```hcl
variable "retention_days" {
  type    = number
  default = 4

  validation {
    condition     = var.retention_days >= 1
    error_message = "retention must be at least one day."
  }
}
```

</details>
