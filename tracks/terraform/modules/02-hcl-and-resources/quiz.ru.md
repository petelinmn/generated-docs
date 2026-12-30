---
title: "Квиз: HCL и ресурсы"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 02-hcl-and-resources
part: 1
tags: [terraform, hcl, resources, data-sources, dependency-graph]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: HCL и ресурсы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Из чего состоит конфигурация?

<details><summary>Ответ</summary>

Из блоков.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что создаёт зависимость?

<details><summary>Ответ</summary>

Ссылка на атрибут.

</details>

## 3. 🟢 Важен ли порядок блоков?

<details><summary>Ответ</summary>

Нет.

</details>

## 4. 🟢 Что делает `data`?

<details><summary>Ответ</summary>

Читает.

</details>

## 5. 🟡 Какие ресурсы примера создаются первыми?

<details><summary>Ответ</summary>

`network` и `logs`.

</details>

## 6. 🟡 Зачем `output`?

<details><summary>Ответ</summary>

Отдать значение наружу.

</details>

## 7. 🟡 Что делает `prevent_destroy`?

<details><summary>Ответ</summary>

Останавливает план, удаляющий ресурс.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: `ignore_changes = all`

<details><summary>Ответ</summary>

Дрейф перестанет замечаться.

</details>

## 9. 🔴 Почему `count` не может зависеть от неизвестного значения?

<details><summary>Ответ</summary>

Число экземпляров нужно при планировании.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 База пересоздаётся из-за смены атрибута. Что делать?

<details><summary>Ответ</summary>

Прочитать `forces replacement`, защитить, сделать копию, спланировать перенос.

</details>
