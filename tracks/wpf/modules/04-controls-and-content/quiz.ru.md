---
title: "Квиз: Элементы и содержимое"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 04-controls-and-content
part: 1
tags: [wpf, controls, content-model]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Элементы и содержимое

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что лежит в `Content` кнопки `<Button Content="Pay" />`?

- A) `TextBlock`
- B) `String`
- C) `Run`
- D) `char[]`

<details><summary>Ответ</summary>

**B.** `TextBlock` создаётся в визуальном дереве, а в `Content` лежит строка. → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что покажет кнопка, если `Content` — объект `Order` без `ToString` и шаблона?

<details><summary>Ответ</summary>

`OrderDesk.Order`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Как связать радиокнопки в разных панелях?

- A) `Tag`
- B) `GroupName`
- C) `x:Name`
- D) `IsThreeState`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 4. 🟢 `Slider Maximum="10"`, код присваивает `Value = 25`. Результат?

- A) 25
- B) 10
- C) 1
- D) исключение

<details><summary>Ответ</summary>

**B.** Значение приводится к диапазону. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Найди ошибку

```csharp
if (GiftBox.IsChecked) { }
```

<details><summary>Ответ</summary>

Не компилируется: тип `bool?`. Нужно `GiftBox.IsChecked == true`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 `TextBox MaxLength="10"`, код присваивает строку из 17 знаков. Что в поле?

<details><summary>Ответ</summary>

Все 17 знаков: ограничение действует только на ввод пользователя. → [Базовая](basics.ru.md)

</details>

## 7. 🟡 Почему обработчик вкладок срабатывает при выборе в `ComboBox` внутри вкладки?

<details><summary>Ответ</summary>

`SelectionChanged` всплывает по дереву. Проверяют `e.OriginalSource`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что выведет `StatusBox.SelectedIndex` у списка без выбора?

<details><summary>Ответ</summary>

`-1`. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Какой столбец `DataGrid` создаст для `bool`?

- A) `DataGridTextColumn`
- B) `DataGridCheckBoxColumn`
- C) `DataGridTemplateColumn`

<details><summary>Ответ</summary>

**B.** → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Выберите всё, что не наследуется от `Control`

- [ ] A) `TextBlock`
- [ ] B) `Grid`
- [ ] C) `ListBox`
- [ ] D) `Rectangle`

<details><summary>Ответ</summary>

**A, B, D.** → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Почему `PasswordBox.Password` не привязывается?

<details><summary>Ключевые пункты ответа</summary>

- это не свойство зависимости;
- так пароль не копируется в объекты интерфейса без явного действия кода.

</details>
