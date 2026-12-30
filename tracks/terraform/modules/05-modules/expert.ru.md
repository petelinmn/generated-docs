---
title: "Модули: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Модули: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Проектирование интерфейса

Мало обязательных входов, разумные значения по умолчанию, объекты с `optional`, проверки; outputs — то, что нужно потребителю.

## Совместимость

Переименование ресурса внутри модуля ломает потребителей: добавляют `moved` и повышают версию.

## Lock-файл

`.terraform.lock.hcl` фиксирует провайдеры, но не модули из реестра.

## Подвохи

- `depends_on` на модуле откладывает все его `data`.
- Относительные пути внутри модуля — через `path.module`.
- Локальный модуль не имеет `version`.

## Компромиссы

Единообразие против гибкости.

## Code review

Плохо:

```hcl
module "vpc" {
  source = "git::https://example.com/modules.git//vpc"
}
```

Замечания: нет фиксации версии: код изменится сам.

Лучше: добавить `?ref=v1.2.0`. Фрагмент не запускался.

## Чек-лист code review

- Зафиксирована ли версия?
- Нужен ли модуль вообще?
- Есть ли `moved` при переименованиях?

## Вопросы с собеседований

**1. Что такое модуль?**

<details><summary>Ответ</summary>

Папка конфигурации.

</details>

**2. Корневой против дочернего?**

<details><summary>Ответ</summary>

Где запускают против вызываемого.

</details>

**3. Как получить значение из модуля?**

<details><summary>Ответ</summary>

Через output.

</details>

**4. Адрес ресурса в модуле?**

<details><summary>Ответ</summary>

`module.имя.тип.имя`.

</details>

**5. Зачем фиксировать версию?**

<details><summary>Ответ</summary>

Повторяемость.

</details>

**6. Что делает `~> 5.0`?**

<details><summary>Ответ</summary>

Допускает 5.x.

</details>

**7. Где настраивать провайдер?**

<details><summary>Ответ</summary>

В корне.

</details>

**8. Можно `for_each` на модуле?**

<details><summary>Ответ</summary>

Да.

</details>

**9. Что такое `path.module`?**

<details><summary>Ответ</summary>

Путь папки модуля.

</details>

**10. Когда модуль вреден?**

<details><summary>Ответ</summary>

Когда только пробрасывает аргументы.

</details>

## Шпаргалка

- Малый интерфейс, фиксированная версия, `moved` при изменениях.

## Связанные материалы

- [Облака](../../../cloud/overview.ru.md)

## Источники

- [Version constraints](https://developer.hashicorp.com/terraform/language/expressions/version-constraints)
- [Providers within modules](https://developer.hashicorp.com/terraform/language/modules/develop/providers)
