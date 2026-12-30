---
title: "HCL и ресурсы: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# HCL и ресурсы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Граф

Узлы — ресурсы, провайдеры, переменные; обход параллельный (по умолчанию 10 операций). Удаление идёт в обратном порядке.

## Неизвестные значения

Пока атрибут неизвестен, план не может вычислить всё, что от него зависит; `count` и `for_each` требуют значений, известных при планировании.

## Provisioners

Крайнее средство: их действия не видны в плане.

## Подвохи

- `depends_on` у `data` может откладывать чтение до apply.
- `prevent_destroy` не спасает, если блок удалили из файла.
- `create_before_destroy` конфликтует с уникальными именами.

## Компромиссы

Простота языка против выразительности.

## Code review

Плохо:

```hcl
resource "aws_instance" "app" {
  subnet_id  = "subnet-0a1b2c"
  depends_on = [aws_subnet.main]
}
```

Замечания: идентификатор вписан вручную; зависимость задана отдельно и может разойтись.

Лучше: `subnet_id = aws_subnet.main.id` без `depends_on`. Фрагмент не запускался.

## Чек-лист code review

- Ссылки вместо литералов?
- Оправдан ли `depends_on`?
- Защищены ли данные от удаления?

## Вопросы с собеседований

**1. Что такое адрес ресурса?**

<details><summary>Ответ</summary>

`тип.имя`.

</details>

**2. Откуда порядок создания?**

<details><summary>Ответ</summary>

Из графа ссылок.

</details>

**3. `resource` против `data`?**

<details><summary>Ответ</summary>

Управление против чтения.

</details>

**4. Когда `depends_on`?**

<details><summary>Ответ</summary>

Скрытая зависимость.

</details>

**5. Что при цикле?**

<details><summary>Ответ</summary>

Ошибка.

</details>

**6. Порядок удаления?**

<details><summary>Ответ</summary>

Обратный.

</details>

**7. `create_before_destroy`?**

<details><summary>Ответ</summary>

Замена без простоя, если возможно.

</details>

**8. Что такое unknown?**

<details><summary>Ответ</summary>

Значение, известное после apply.

</details>

**9. Параллелизм по умолчанию?**

<details><summary>Ответ</summary>

10.

</details>

**10. Зачем `terraform_data`?**

<details><summary>Ответ</summary>

Триггеры и опыты без провайдера.

</details>

## Шпаргалка

- Ссылка = зависимость; `depends_on` — исключение.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [lifecycle meta-argument](https://developer.hashicorp.com/terraform/language/meta-arguments/lifecycle)
- [Provider configuration](https://developer.hashicorp.com/terraform/language/providers/configuration)
