---
title: "Квиз: События и ввод"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 08-routed-events-and-input
part: 2
tags: [wpf, routed-event, input, keyboard, focus]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: События и ввод

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что наступает раньше?

- A) `MouseDown`
- B) `PreviewMouseDown`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Куда движется всплывающее событие?

<details><summary>Ответ</summary>

От источника к корню. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 В обработчике `Button.Click` на панели что такое `sender`?

- A) `Button`
- B) `StackPanel`
- C) `Window`

<details><summary>Ответ</summary>

**B.** Кнопка — в `e.Source`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает `e.Handled = true`?

<details><summary>Ответ</summary>

Обычные обработчики дальше не вызываются. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Найди ошибку: обработчик не вызывается

```csharp
PayButton.MouseLeftButtonDown += OnPay;
```

<details><summary>Ответ</summary>

Кнопка поглощает событие. Нужен `Click`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Порядок: классовый, обработчик экземпляра, обработчик родителя

<details><summary>Ответ</summary>

Классовый, экземпляра, родителя. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Вставка из буфера проходит через `PreviewTextInput`?

<details><summary>Ответ</summary>

Нет. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что выведет ввод «4», «x», «2» в поле с фильтром цифр?

<details><summary>Ответ</summary>

`42`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Какое событие относится к прямым?

- A) `MouseEnter`
- B) `Click`
- C) `KeyDown`

<details><summary>Ответ</summary>

**A.** → [Базовая](basics.ru.md)

</details>

## 10. 🔴 Панель не получает щелчки по пустому месту. Почему?

<details><summary>Ответ</summary>

Нет фона; `Transparent` решает. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Как распознать Alt+S в `KeyDown`?

<details><summary>Ответ</summary>

`e.Key == Key.System && e.SystemKey == Key.S`. → [Экспертная](expert.ru.md)

</details>
