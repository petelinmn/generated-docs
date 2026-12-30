---
title: "Упражнения: Инфраструктура как код"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Инфраструктура как код

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Второй файл

**Задача:** добавить ресурс с файлом `about.txt`.

**Ожидаемый результат:** план: 1 to add.

<details><summary>Подсказка</summary>

Копия блока с другим именем.

</details>

<details><summary>Решение</summary>

```hcl
resource "local_file" "about" {
  filename = "${path.module}/about.txt"
  content  = "Tea since 2026\n"
}
```

</details>

## 2. 🟡 Замена

**Задача:** изменить `content` и прочитать план.

**Ожидаемый результат:** `-/+` и `forces replacement`.

<details><summary>Подсказка</summary>

`terraform plan`.

</details>

<details><summary>Решение</summary>

Замените строку приветствия, выполните `terraform plan`: в плане будет `1 to add, 0 to change, 1 to destroy`.

</details>

## 3. 🔴 Только расхождение

**Задача:** удалить `motd.txt` и посмотреть, что заметил Terraform, не предлагая изменений.

**Ожидаемый результат:** сообщение об изменениях вне Terraform.

<details><summary>Подсказка</summary>

`-refresh-only`.

</details>

<details><summary>Решение</summary>

```bash
rm motd.txt
terraform plan -refresh-only
```

</details>
