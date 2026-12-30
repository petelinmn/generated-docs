---
title: "Квиз: Переменные и выражения"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 03-variables-and-expressions
part: 1
tags: [terraform, variables, outputs, locals, for-each, validation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Переменные и выражения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как задать значение из командной строки?

<details><summary>Ответ</summary>

`-var`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что такое output?

<details><summary>Ответ</summary>

Значение наружу.

</details>

## 3. 🟢 Какой адрес у экземпляра `for_each`?

<details><summary>Ответ</summary>

`имя["ключ"]`.

</details>

## 4. 🟢 Для чего `local`?

<details><summary>Ответ</summary>

Убрать повтор.

</details>

## 5. 🟡 Из списка с `count` убрали средний элемент. Что будет?

<details><summary>Ответ</summary>

Один изменится, последний удалится.

</details>

## 6. 🟡 А с `for_each`?

<details><summary>Ответ</summary>

Удалится только он.

</details>

## 7. 🟡 Что сильнее: `terraform.tfvars` или `-var`?

<details><summary>Ответ</summary>

`-var`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: пароль в `default`

<details><summary>Ответ</summary>

Секрет в git.

</details>

## 9. 🔴 Есть ли `sensitive`-значение в state?

<details><summary>Ответ</summary>

Да, открытым текстом.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как перейти с `count` на `for_each` без пересоздания?

<details><summary>Ответ</summary>

Блоки `moved`.

</details>
