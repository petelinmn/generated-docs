---
title: "Квиз: Свои элементы управления"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 15-custom-controls
part: 3
tags: [wpf, custom-control, user-control, generic-xaml, automation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Свои элементы управления

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что выбрать для повторяющегося блока из готовых элементов своего приложения?

<details><summary>Ответ</summary>

`UserControl`. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Как объявить свойство, принимающее привязку?

<details><summary>Ответ</summary>

`DependencyProperty.Register`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Чем плох `DataContext = this` в `UserControl`?

<details><summary>Ответ</summary>

Привязки снаружи ищут свойства в самом элементе. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 У какого из двух можно заменить вид?

<details><summary>Ответ</summary>

Custom control. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Где лежит стиль по умолчанию custom control?

<details><summary>Ответ</summary>

`Themes/Generic.xaml`. → [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Зачем отписываться в `OnApplyTemplate`?

<details><summary>Ответ</summary>

Шаблон может смениться. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Шаблон без `PART_Increase`. Что должен делать элемент?

<details><summary>Ответ</summary>

Работать без него. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Чем задавать `Value` изнутри?

<details><summary>Ответ</summary>

`SetCurrentValue`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что говорит `ThemeInfo`?

<details><summary>Ответ</summary>

Где искать словари темы. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Значение 2 в разметке, `SetCurrentValue(5)`, максимум 3 и снова 100. Что в `Value`?

<details><summary>Ответ</summary>

2 — вернулось базовое. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Что нужно для доступности своего числового элемента?

<details><summary>Ключевые пункты ответа</summary>

- `OnCreateAutomationPeer`;
- паттерн значения;
- имя элемента.

</details>
