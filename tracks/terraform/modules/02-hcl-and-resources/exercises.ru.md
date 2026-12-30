---
title: "Упражнения: HCL и ресурсы"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: HCL и ресурсы

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Ещё звено

**Задача:** добавить `monitoring`, зависящий от `app`.

**Ожидаемый результат:** создаётся последним.

<details><summary>Подсказка</summary>

Ссылка на `output`.

</details>

<details><summary>Решение</summary>

```hcl
resource "terraform_data" "monitoring" {
  input = "watching ${terraform_data.app.output}"
}
```

</details>

## 2. 🟡 Ещё один output

**Задача:** вывести `id` сети.

**Ожидаемый результат:** значение после apply.

<details><summary>Подсказка</summary>

Атрибут `id`.

</details>

<details><summary>Решение</summary>

```hcl
output "network_id" {
  value = terraform_data.network.id
}
```

</details>

## 3. 🔴 Замена по триггеру

**Задача:** заменять `app` при изменении сети.

**Ожидаемый результат:** `-/+` у `app`.

<details><summary>Подсказка</summary>

`replace_triggered_by`.

</details>

<details><summary>Решение</summary>

```hcl
resource "terraform_data" "app" {
  input      = "app"
  depends_on = [terraform_data.database]

  lifecycle {
    replace_triggered_by = [terraform_data.network]
  }
}
```

</details>
