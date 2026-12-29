---
title: "Квиз: Свойства зависимости"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 07-dependency-properties
part: 2
tags: [wpf, dependency-property, attached-property, value-precedence]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Свойства зависимости

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Где хранится значение свойства зависимости?

- A) в поле объекта, объявленном разработчиком
- B) в системе свойств, для заданных значений
- C) в ресурсах приложения

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 `Maximum = 5`, присвоено `Value = 9`, потом `Maximum = 10` с `CoerceValue`. Что в `Value`?

<details><summary>Ответ</summary>

9: запрошенное значение сохранялось. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где писать реакцию на изменение?

- A) в сеттере обёртки
- B) в `PropertyChangedCallback`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что делает проверка (`ValidateValueCallback`) при `false`?

<details><summary>Ответ</summary>

Присваивание бросает `ArgumentException`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Нужно ли свойство зависимости модели представления?

<details><summary>Ответ</summary>

Нет: достаточно `INotifyPropertyChanged`. → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Локальное `Width = 150` и активный триггер стиля `Width = 200`. Итог?

<details><summary>Ответ</summary>

150. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что вернёт значение из стиля после локального присваивания?

- A) `SetCurrentValue`
- B) `ClearValue`
- C) `UpdateLayout`

<details><summary>Ответ</summary>

**B.** → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что выведет код?

```csharp
var first = new TagList();
var second = new TagList();
first.Tags.Add("urgent");
Console.WriteLine(second.Tags.Count);
```

<details><summary>Ответ</summary>

`1`: список по умолчанию общий. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Что делает флаг `Inherits`?

<details><summary>Ответ</summary>

Значение распространяется на дочерние элементы. → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Расположите по силе: сеттер стиля, анимация, локальное значение

<details><summary>Ответ</summary>

Анимация, локальное значение, сеттер стиля. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Чем опасен `AddValueChanged`?

<details><summary>Ключевые пункты ответа</summary>

- держит объект сильной ссылкой;
- без `RemoveValueChanged` — утечка.

</details>
