---
title: "Переменные и выражения: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Переменные и выражения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## sensitive и ephemeral

`sensitive` скрывает вывод, но значение лежит в state. Ephemeral-значения и write-only аргументы позволяют не сохранять секрет.

> ⚠️ Проверить: ephemeral-ресурсы и write-only аргументы здесь не запускались.

## Миграция count → for_each

Нужны блоки `moved` на каждый экземпляр, иначе ресурсы будут пересозданы.

## Подвохи

- `toset` теряет порядок и дубли.
- Значение по умолчанию `null` отличается от пустой строки.
- `for_each` не принимает sensitive-значения как ключи.
- Числа в ключах словаря становятся строками.

## Компромиссы

Гибкость против читаемости.

## Code review

Плохо:

```hcl
variable "db_password" { default = "secret123" }
resource "aws_db_instance" "db" {
  count = length(var.databases)
}
```

Замечания: секрет в коде; `count` по списку баз.

Лучше: секрет из хранилища секретов, `for_each` по именам. Фрагмент не запускался.

## Чек-лист code review

- Есть ли типы и описания?
- Нет ли секретов в коде и tfvars?
- Устойчивы ли адреса экземпляров?

## Вопросы с собеседований

**1. `variable` против `local`?**

<details><summary>Ответ</summary>

Вход против внутреннего значения.

</details>

**2. `count` против `for_each`?**

<details><summary>Ответ</summary>

Номер против ключа.

</details>

**3. Почему сдвиг опасен?**

<details><summary>Ответ</summary>

Изменяются и удаляются не те объекты.

</details>

**4. Что делает `sensitive`?**

<details><summary>Ответ</summary>

Скрывает в выводе.

</details>

**5. Как передать значение из окружения?**

<details><summary>Ответ</summary>

`TF_VAR_имя`.

</details>

**6. Приоритет `-var`?**

<details><summary>Ответ</summary>

Высший.

</details>

**7. Зачем validation?**

<details><summary>Ответ</summary>

Ранняя понятная ошибка.

</details>

**8. Как включать ресурс условно?**

<details><summary>Ответ</summary>

`count` 0 или 1.

</details>

**9. Что такое `for`-выражение?**

<details><summary>Ответ</summary>

Преобразование коллекции.

</details>

**10. Где проверить выражение?**

<details><summary>Ответ</summary>

`terraform console`.

</details>

## Шпаргалка

- Именованные объекты — `for_each`; переключатель — `count`.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Expressions](https://developer.hashicorp.com/terraform/language/expressions)
- [Functions](https://developer.hashicorp.com/terraform/language/functions)
