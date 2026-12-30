---
title: "Квиз: Инфраструктура как код"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 01-infrastructure-as-code
part: 1
tags: [terraform, infrastructure-as-code, plan-apply, drift, idempotency]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Инфраструктура как код

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что описывает конфигурация Terraform?

<details><summary>Ответ</summary>

Желаемое состояние.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `plan`?

<details><summary>Ответ</summary>

Показывает будущие изменения.

</details>

## 3. 🟢 Что такое провайдер?

<details><summary>Ответ</summary>

Плагин для платформы.

</details>

## 4. 🟢 Что означает `+`?

<details><summary>Ответ</summary>

Создание.

</details>

## 5. 🟡 Повторный `apply` без изменений?

<details><summary>Ответ</summary>

Ничего не делает.

</details>

## 6. 🟡 Файл изменили руками. Что предложит план?

<details><summary>Ответ</summary>

Вернуть описанное содержимое.

</details>

## 7. 🟡 Что коммитить: lock-файл или state?

<details><summary>Ответ</summary>

Lock-файл.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Код возврата `-detailed-exitcode` при изменениях?

<details><summary>Ответ</summary>

2.

</details>

## 9. 🔴 `apply` упал на середине. Что в state?

<details><summary>Ответ</summary>

Успевшие создаться ресурсы.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как перевести ручной сервер в IaC?

<details><summary>Ответ</summary>

Описать, импортировать, добиться пустого плана.

</details>
