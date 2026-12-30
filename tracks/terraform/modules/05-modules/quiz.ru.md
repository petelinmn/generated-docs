---
title: "Квиз: Модули"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 05-modules
part: 2
tags: [terraform, modules, reuse, versioning, composition]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Модули

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что является модулем?

<details><summary>Ответ</summary>

Папка с `.tf`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Как передать параметр?

<details><summary>Ответ</summary>

Аргументом блока `module`.

</details>

## 3. 🟢 Как прочитать результат?

<details><summary>Ответ</summary>

`module.имя.output`.

</details>

## 4. 🟢 Какая команда после добавления модуля?

<details><summary>Ответ</summary>

`init`.

</details>

## 5. 🟡 Сколько ресурсов дали два вызова в примере?

<details><summary>Ответ</summary>

Четыре.

</details>

## 6. 🟡 Откуда `retention_days = 4`?

<details><summary>Ответ</summary>

Значение по умолчанию.

</details>

## 7. 🟡 Что значит `~> 5.0`?

<details><summary>Ответ</summary>

Любая 5.x.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: git-источник без `ref`

<details><summary>Ответ</summary>

Версия не зафиксирована.

</details>

## 9. 🔴 Фиксирует ли lock-файл версии модулей?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как переименовать ресурс в общем модуле?

<details><summary>Ответ</summary>

`moved` и новая версия.

</details>
