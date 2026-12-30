---
title: "Exercises: Modules"
lang: en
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

# Exercises: Modules

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 A third queue

**Task:** add a `reports` queue.

**Expected result:** 2 to add.

<details><summary>Hint</summary>

One more `module` block.

</details>

<details><summary>Solution</summary>

```hcl
module "reports" {
  source = "./modules/queue"
  name   = "reports"
}
```

</details>

## 2. 🟡 With for_each

**Task:** describe the queues with one block.

**Expected result:** addresses `module.queue["orders"]`.

<details><summary>Hint</summary>

A map name → retention.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Input validation

**Task:** forbid retention under 1 day.

**Expected result:** an error on 0.

<details><summary>Hint</summary>

`validation` in the module.

</details>

<details><summary>Solution</summary>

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
