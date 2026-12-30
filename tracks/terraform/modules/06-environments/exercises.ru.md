---
title: "Упражнения: Окружения"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Окружения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Третий workspace

**Задача:** создать `staging` и применить.

**Ожидаемый результат:** `server = "tea-staging"`.

<details><summary>Подсказка</summary>

`workspace new`.

</details>

<details><summary>Решение</summary>

```bash
terraform workspace new staging
terraform apply
```

</details>

## 2. 🟡 Значения в файле

**Задача:** вынести число реплик в `prod.tfvars`.

**Ожидаемый результат:** план с `-var-file` использует 3.

<details><summary>Подсказка</summary>

Переменная `replicas`.

</details>

<details><summary>Решение</summary>

```hcl
variable "replicas" {
  type    = number
  default = 1
}
# prod.tfvars:  replicas = 3
```

</details>

## 3. 🔴 Запрет чужого workspace

**Задача:** разрешить только `dev` и `prod`.

**Ожидаемый результат:** ошибка в `default`.

<details><summary>Подсказка</summary>

`precondition`.

</details>

<details><summary>Решение</summary>

```hcl
resource "terraform_data" "server" {
  input = "tea-${terraform.workspace}"

  lifecycle {
    precondition {
      condition     = contains(["dev", "prod"], terraform.workspace)
      error_message = "Select the dev or prod workspace."
    }
  }
}
```

</details>
