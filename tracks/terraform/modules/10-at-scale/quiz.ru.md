---
title: "Квиз: Большие конфигурации"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 10-at-scale
part: 3
tags: [terraform, state-splitting, performance, provider-upgrades]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Большие конфигурации

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое зона поражения?

<details><summary>Ответ</summary>

Что заденет ошибка.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что делает `-replace`?

<details><summary>Ответ</summary>

Пересоздаёт ресурс.

</details>

## 3. 🟢 Как обновить провайдеры?

<details><summary>Ответ</summary>

`init -upgrade`.

</details>

## 4. 🟢 Что ограничивает параллелизм?

<details><summary>Ответ</summary>

Одновременные операции.

</details>

## 5. 🟡 Что попадёт в план с `-target=app`?

<details><summary>Ответ</summary>

app и network.

</details>

## 6. 🟡 Почему Terraform предупреждает о `-target`?

<details><summary>Ответ</summary>

План неполон.

</details>

## 7. 🟡 Что отделить первым в примере?

<details><summary>Ответ</summary>

reports.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: `-lock=false` в CI

<details><summary>Ответ</summary>

Возможна порча state.

</details>

## 9. 🔴 Знает ли Terraform порядок между state?

<details><summary>Ответ</summary>

Нет.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 План идёт 20 минут. Что делать?

<details><summary>Ответ</summary>

Измерить, убрать лишние data, разделить state.

</details>
