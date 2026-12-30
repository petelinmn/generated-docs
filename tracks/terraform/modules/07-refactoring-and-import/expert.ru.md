---
title: "Рефакторинг и импорт: экспертная теория"
lang: ru
track: terraform
kind: module
doc: expert
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Рефакторинг и импорт: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Разделение state

В исходной конфигурации `removed` с `destroy = false`, в новой `import`. Сначала копия state.

## Дрейф

`plan -refresh-only` показывает расхождения; принять их в state — `apply -refresh-only`; исправить реальность — обычный `apply`.

## Подвохи

- `moved` между разными типами работает, только если провайдер это поддерживает.
- Формат `id` у каждого ресурса свой.
- Не все ресурсы можно импортировать.
- Секреты и write-only значения импорт не восстанавливает.

## Компромиссы

Описать существующее долго, но пересоздание рискованнее.

## Code review

Плохо:

```text
Plan: 12 to add, 0 to change, 12 to destroy.
PR title: "rename modules, no functional changes"
```

Замечания: заявлено «без изменений», а план всё пересоздаёт.

Лучше: добавить `moved` и добиться `0 to add, 0 to destroy`.

## Чек-лист code review

- Есть ли удаления и замены в плане рефакторинга?
- Сделана ли копия state?
- Нет ли объекта в двух state?

## Вопросы с собеседований

**1. Что делает `moved`?**

<details><summary>Ответ</summary>

Меняет адрес без изменения объекта.

</details>

**2. Без него?**

<details><summary>Ответ</summary>

Удаление и создание.

</details>

**3. `removed`?**

<details><summary>Ответ</summary>

Прекращает управление.

</details>

**4. Что делает `import`?**

<details><summary>Ответ</summary>

Привязывает существующий объект.

</details>

**5. Почему импорт может требовать замены?**

<details><summary>Ответ</summary>

Код не совпадает с объектом.

</details>

**6. Что такое дрейф?**

<details><summary>Ответ</summary>

Расхождение реальности и кода.

</details>

**7. `refresh-only`?**

<details><summary>Ответ</summary>

Только сверка state.

</details>

**8. `moved` против `state mv`?**

<details><summary>Ответ</summary>

Виден в ревью и применяется всем.

</details>

**9. Как разделить state?**

<details><summary>Ответ</summary>

`removed` + `import`.

</details>

**10. Что проверить после?**

<details><summary>Ответ</summary>

Пустой план.

</details>

## Шпаргалка

- `moved` / `removed` / `import`, затем план без замен.

## Связанные материалы

- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Generating configuration](https://developer.hashicorp.com/terraform/language/import/generating-configuration)
- [state mv](https://developer.hashicorp.com/terraform/cli/commands/state/mv)
