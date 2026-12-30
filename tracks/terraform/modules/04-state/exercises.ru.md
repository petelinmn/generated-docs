---
title: "Упражнения: State"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 04-state
part: 1
tags: [terraform, state, remote-backend, state-locking, secrets]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: State

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Список

**Задача:** вывести адреса и подсчитать ресурсы.

**Ожидаемый результат:** одна строка.

<details><summary>Подсказка</summary>

`state list`.

</details>

<details><summary>Решение</summary>

```bash
terraform state list | wc -l
```

</details>

## 2. 🟡 Замена пароля

**Задача:** пересоздать пароль без правки кода.

**Ожидаемый результат:** `will be replaced, as requested`.

<details><summary>Подсказка</summary>

`-replace`.

</details>

<details><summary>Решение</summary>

```bash
terraform apply -replace=random_password.db
```

</details>

## 3. 🔴 Найти секрет

**Задача:** показать, что пароль читается из файла state.

**Ожидаемый результат:** значение на экране.

<details><summary>Подсказка</summary>

Это JSON.

</details>

<details><summary>Решение</summary>

```bash
grep '"result"' terraform.tfstate
terraform output -raw password
```

</details>
