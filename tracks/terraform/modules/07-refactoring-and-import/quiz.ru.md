---
title: "Квиз: Рефакторинг и импорт"
lang: ru
track: terraform
kind: module
doc: quiz
slug: 07-refactoring-and-import
part: 2
tags: [terraform, refactoring, import, moved, removed, drift]
versions: "Terraform 1.17"
status: draft
updated: 2026-12-30
---

# Квиз: Рефакторинг и импорт

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что сделает переименование блока без `moved`?

<details><summary>Ответ</summary>

Удалит и создаст.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что меняет `moved`?

<details><summary>Ответ</summary>

Адрес в state.

</details>

## 3. 🟢 Что делает `removed` с `destroy = false`?

<details><summary>Ответ</summary>

Забывает объект.

</details>

## 4. 🟢 Что делает `import`?

<details><summary>Ответ</summary>

Берёт объект под управление.

</details>

## 5. 🟡 Что означает `forces replacement`?

<details><summary>Ответ</summary>

Атрибут нельзя изменить на месте.

</details>

## 6. 🟡 Почему в примере импорт предлагал замену?

<details><summary>Ответ</summary>

`special` в коде не совпал.

</details>

## 7. 🟡 Как получить черновик кода?

<details><summary>Ответ</summary>

`-generate-config-out`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: объект импортирован в две конфигурации

<details><summary>Ответ</summary>

Они будут перетягивать его.

</details>

## 9. 🔴 Чем `moved` лучше `state mv`?

<details><summary>Ответ</summary>

Ревью и повторяемость.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Перенесите базу в другой state

<details><summary>Ответ</summary>

Копия state, `removed`, `import`, пустые планы с обеих сторон.

</details>
