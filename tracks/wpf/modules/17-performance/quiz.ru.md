---
title: "Квиз: Производительность"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 17-performance
part: 3
tags: [wpf, performance, memory-leak, virtualization, freezable]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Лямбда подписана на событие синглтона и захватила элемент. Соберётся ли он?

<details><summary>Ответ</summary>

Нет. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что не удерживает подписчика?

<details><summary>Ответ</summary>

`WeakEventManager`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что вызвать после `AddValueChanged`?

<details><summary>Ответ</summary>

`RemoveValueChanged`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Привязка к объекту без `INotifyPropertyChanged` (не `OneTime`). Что с памятью?

<details><summary>Ответ</summary>

Объект удерживается. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Окно замирает на 3 секунды. Где искать?

<details><summary>Ответ</summary>

Работа в UI-потоке. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Что даёт `Freeze`?

<details><summary>Ответ</summary>

Неизменяемость, доступ из любого потока, меньше накладных расходов. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что дешевле анимировать: `Width` или `RenderTransform`?

<details><summary>Ответ</summary>

`RenderTransform`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Как загрузить миниатюру экономно?

<details><summary>Ответ</summary>

`DecodePixelWidth`. → [Базовая](basics.ru.md)

</details>

## 9. 🟡 Что делает `Collapsed`?

<details><summary>Ответ</summary>

Убирает элемент из компоновки. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Когда `BitmapCache` вредит?

<details><summary>Ответ</summary>

Когда содержимое часто меняется. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как убедиться, что окно освобождается?

<details><summary>Ключевые пункты ответа</summary>

- `WeakReference` на окно;
- закрыть, дать очереди отработать, собрать мусор;
- проверить `IsAlive`; при удержании — дамп.

</details>
