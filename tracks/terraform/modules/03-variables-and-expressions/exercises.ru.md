---
title: "Упражнения: Переменные и выражения"
lang: ru
track: terraform
kind: module
doc: exercises
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Упражнения: Переменные и выражения

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Новая проверка

**Задача:** запретить пустой список очередей.

**Ожидаемый результат:** ошибка на `-var 'queues=[]'`.

<details><summary>Подсказка</summary>

`length`.

</details>

<details><summary>Решение</summary>

```hcl
validation {
  condition     = length(var.queues) > 0
  error_message = "at least one queue is required."
}
```

</details>

## 2. 🟡 Output-словарь

**Задача:** вывести имя → значение для `by_key`.

**Ожидаемый результат:** словарь из трёх пар.

<details><summary>Подсказка</summary>

`for`.

</details>

<details><summary>Решение</summary>

```hcl
output "queues" {
  value = { for name, q in terraform_data.by_key : name => q.output }
}
```

</details>

## 3. 🔴 Переезд на ключи

**Задача:** перенести `by_count[0]` в `by_key` без пересоздания.

**Ожидаемый результат:** в плане «has moved to».

<details><summary>Подсказка</summary>

Блок `moved`; `by_key["orders"]` не должен уже существовать.

</details>

<details><summary>Решение</summary>

В конфигурации без `by_key`: переименуйте ресурс в `by_key` с `for_each` и добавьте

```hcl
moved {
  from = terraform_data.by_count[0]
  to   = terraform_data.by_key["orders"]
}
```

</details>
