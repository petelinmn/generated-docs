---
title: "Тесты и политики: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 08-testing-and-policy
part: 2
tags: [terraform, testing, validation, policy-as-code, linting]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Тесты и политики: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Политики

OPA/Conftest проверяют JSON плана (`terraform show -json plan`), Sentinel — в HCP Terraform.

```rego
deny[msg] {
  rc := input.resource_changes[_]
  rc.change.actions[_] == "delete"
  rc.type == "aws_db_instance"
  msg := sprintf("database deletion: %s", [rc.address])
}
```

> ⚠️ Проверить: политика не запускалась; синтаксис зависит от версии OPA.

## Подвохи

- Условие с неизвестным значением проверяется только при apply.
- `check` не блокирует.
- Прогоны в одном файле делят state по порядку.

## Компромиссы

Скорость обратной связи против реалистичности.

## Code review

Плохо:

```hcl
condition     = var.replicas >= 2
error_message = "Invalid."
```

Замечания: запрещает и dev с одной репликой; сообщение ничего не объясняет.

Лучше: условие для prod и сообщение «Production needs at least two replicas.».

## Чек-лист code review

- Есть ли проверка на дорогую ошибку?
- Понятно ли сообщение?
- Не создают ли тесты ресурсы там, где нельзя?

## Вопросы с собеседований

**1. Что проверяет `validate`?**

<details><summary>Ответ</summary>

Синтаксис и согласованность.

</details>

**2. `validation` против `precondition`?**

<details><summary>Ответ</summary>

Переменная против ресурса.

</details>

**3. Что такое `expect_failures`?**

<details><summary>Ответ</summary>

Ожидаемый отказ.

</details>

**4. Создаёт ли `command = plan` ресурсы?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. А `apply`?**

<details><summary>Ответ</summary>

Да, и удаляет после.

</details>

**6. Зачем моки?**

<details><summary>Ответ</summary>

Без облака.

</details>

**7. `check` блокирует?**

<details><summary>Ответ</summary>

Нет.

</details>

**8. Что такое policy as code?**

<details><summary>Ответ</summary>

Правила программой.

</details>

**9. Откуда политика берёт данные?**

<details><summary>Ответ</summary>

JSON плана.

</details>

**10. Что запускать на каждый коммит?**

<details><summary>Ответ</summary>

`fmt`, `validate`, линтер.

</details>

## Шпаргалка

- `fmt` → `validate` → условия → `test` → политики.

## Связанные материалы

- [Безопасность инфраструктуры](../../../infrastructure-security/overview.ru.md)

## Источники

- [Mocks](https://developer.hashicorp.com/terraform/language/tests/mocking)
- [check blocks](https://developer.hashicorp.com/terraform/language/block/check)
- [TFLint](https://github.com/terraform-linters/tflint)
