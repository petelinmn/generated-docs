---
title: "Упражнения: Большие конфигурации"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Большие конфигурации

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Замена

**Задача:** пересоздать только сеть и прочитать, кого это задевает.

**Ожидаемый результат:** app тоже в плане.

<details><summary>Подсказка</summary>

`-replace`.

</details>

<details><summary>Решение</summary>

```bash
terraform plan -replace=terraform_data.network
```

</details>

## 2. 🟡 Вынести отчёты

**Задача:** перенести `reports` в другую конфигурацию без пересоздания (в старой).

**Ожидаемый результат:** объект не удаляется.

<details><summary>Подсказка</summary>

`removed`.

</details>

<details><summary>Решение</summary>

```hcl
removed {
  from = terraform_data.reports

  lifecycle {
    destroy = false
  }
}
```

</details>

## 3. 🔴 Передать значение

**Задача:** прочитать имя сети из другого локального state.

**Ожидаемый результат:** значение output.

<details><summary>Подсказка</summary>

`terraform_remote_state` с backend `local`.

</details>

<details><summary>Решение</summary>

```hcl
data "terraform_remote_state" "network" {
  backend = "local"
  config  = { path = "../network/terraform.tfstate" }
}

output "network" {
  value = data.terraform_remote_state.network.outputs.name
}
```

</details>
