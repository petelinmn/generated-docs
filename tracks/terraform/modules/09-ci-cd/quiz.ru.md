---
title: "Квиз: Terraform в CI/CD"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 09-ci-cd
part: 3
tags: [terraform, ci-cd, plan-review, oidc, automation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Terraform в CI/CD

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что сохраняет `-out`?

<details><summary>Ответ</summary>

План.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Код при изменениях?

<details><summary>Ответ</summary>

2.

</details>

## 3. 🟢 Что даёт OIDC?

<details><summary>Ответ</summary>

Временные учётные данные.

</details>

## 4. 🟢 Что делают на pull request?

<details><summary>Ответ</summary>

План и проверки.

</details>

## 5. 🟡 Почему старый план отклонён?

<details><summary>Ответ</summary>

State изменился.

</details>

## 6. 🟡 Что делать после этого?

<details><summary>Ответ</summary>

Построить новый и проверить.

</details>

## 7. 🟡 Нужны ли плану права записи?

<details><summary>Ответ</summary>

Обычно нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: ключ администратора в `pull_request_target`

<details><summary>Ответ</summary>

Чужой код получает секрет.

</details>

## 9. 🔴 Почему план-файл секретен?

<details><summary>Ответ</summary>

Содержит значения.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Спроектируйте конвейер

<details><summary>Ответ</summary>

Проверки, план-артефакт, одобрение, применение, дрейф, OIDC.

</details>
