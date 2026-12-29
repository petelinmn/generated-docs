---
title: "Квиз: Ресурсы, стили, триггеры"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 09-resources-styles-triggers
part: 2
tags: [wpf, style, trigger, resource-dictionary, theme]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Ресурсы, стили, триггеры

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как объявить стиль для всех кнопок области?

- A) с `TargetType` и без `x:Key`
- B) с `x:Key="Button"`

<details><summary>Ответ</summary>

**A.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что делает `BasedOn`?

<details><summary>Ответ</summary>

Наследует другой стиль. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 `Foreground="Gray"` на элементе и триггер стиля на `Foreground`. Что будет?

<details><summary>Ответ</summary>

Останется серым. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Какой триггер смотрит на данные модели?

- A) `Trigger`
- B) `DataTrigger`
- C) `EventTrigger`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Получит ли `CheckBox` неявный стиль `Button`?

<details><summary>Ответ</summary>

Нет: тип должен совпадать точно. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Тему сменили заменой словаря. Что не изменится?

- A) `DynamicResource`
- B) `StaticResource`

<details><summary>Ответ</summary>

**B.** → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Два объединённых словаря с одним ключом. Какой победит?

<details><summary>Ответ</summary>

Второй. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Неявный стиль `TextBlock` в ресурсах окна. Покраснеет ли текст на кнопке?

<details><summary>Ответ</summary>

Нет: граница шаблона. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что нужно для `Application.Current.ThemeMode` в коде?

<details><summary>Ответ</summary>

Отключить `WPF0001`: API экспериментальный. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Где WPF ищет ресурс после `Application.Resources`?

<details><summary>Ответ</summary>

В теме, затем в системных ресурсах. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как сделать триггер «сумма больше 1000»?

<details><summary>Ключевые пункты ответа</summary>

- свойство модели типа `bool` и `DataTrigger`;
- либо конвертер в привязке триггера.

</details>
