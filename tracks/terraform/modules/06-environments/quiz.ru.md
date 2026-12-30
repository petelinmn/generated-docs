---
title: "Квиз: Окружения"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 06-environments
part: 2
tags: [terraform, environments, workspaces, state-isolation]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Окружения

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что разделяют workspaces?

<details><summary>Ответ</summary>

State.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Команда создания?

<details><summary>Ответ</summary>

`workspace new`.

</details>

## 3. 🟢 Что покажет план в новом workspace?

<details><summary>Ответ</summary>

Создание всего.

</details>

## 4. 🟢 Как называется первый workspace?

<details><summary>Ответ</summary>

`default`.

</details>

## 5. 🟡 Что выбрать для prod с отдельными правами?

<details><summary>Ответ</summary>

Отдельный каталог и backend.

</details>

## 6. 🟡 Как передать значения окружения?

<details><summary>Ответ</summary>

`-var-file`.

</details>

## 7. 🟡 Зачем имя окружения в имени ресурса?

<details><summary>Ответ</summary>

Против столкновений.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: один state на dev и prod

<details><summary>Ответ</summary>

Изменение dev рискует prod.

</details>

## 9. 🔴 Где хранится выбранный workspace?

<details><summary>Ответ</summary>

`.terraform/environment`.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Организуйте три окружения

<details><summary>Ответ</summary>

Общий модуль, три корня, свои backend и права, продвижение версии.

</details>
