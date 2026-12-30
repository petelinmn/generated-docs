---
title: "Квиз: Конвейер и объекты"
lang: ru
track: powershell
kind: module
doc: quiz
slug: 02-pipeline-and-objects
part: 1
tags: [powershell, pipeline, objects, where-object, select-object]
versions: "PowerShell 7.7"
status: draft
updated: 2026-12-30
---

# Квиз: Конвейер и объекты

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что течёт по конвейеру?

<details><summary>Ответ</summary>

Объекты.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Чем отобрать заказы?

<details><summary>Ответ</summary>

`Where-Object`.

</details>

## 3. 🟢 Как добавить столбец суммы?

<details><summary>Ответ</summary>

Вычисляемое свойство.

</details>

## 4. 🟢 Что вернёт `Group-Object`?

<details><summary>Ответ</summary>

Группы с `Count` и `Group`.

</details>

## 5. 🟡 Сколько штук Sencha в примере?

<details><summary>Ответ</summary>

7.

</details>

## 6. 🟡 Что дал `Format-Table` дальше по конвейеру?

<details><summary>Ответ</summary>

Объекты форматирования.

</details>

## 7. 🟡 В каком порядке строки produce/consume?

<details><summary>Ответ</summary>

Чередуются.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Найдите ошибку: `Format-List | Where-Object Name -eq x`

<details><summary>Ответ</summary>

Свойства потеряны.

</details>

## 9. 🔴 Почему прямой конвейер `Invoke-RestMethod` дал 1?

<details><summary>Ответ</summary>

Массив передан целиком.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Как ускорить конвейер по большому каталогу?

<details><summary>Ответ</summary>

Фильтр источника, меньше стадий, `foreach`.

</details>
