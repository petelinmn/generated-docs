---
title: "Квиз: Привязка данных"
lang: ru
track: wpf
kind: module
doc: quiz
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Квиз: Привязка данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что является источником `{Binding Customer}` по умолчанию?

- A) `Window`
- B) `DataContext`
- C) `Application`
- D) сам элемент

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 2. 🟢 Какой интерфейс нужен, чтобы изменение свойства объекта дошло до экрана?

<details><summary>Ответ</summary>

`INotifyPropertyChanged`. → [Базовая](basics.ru.md)

</details>

## 3. 🟢 Найди ошибку: новые заказы не появляются в списке

```csharp
public List<string> Orders { get; } = [];
```

<details><summary>Ответ</summary>

`List<T>` не сообщает об изменениях. Нужна `ObservableCollection<T>`. → [Базовая](basics.ru.md)

</details>

## 4. 🟢 Пользователь набрал сумму, фокус в поле. Что в модели?

```xml
<TextBox Text="{Binding Total}" />
```

<details><summary>Ответ</summary>

Старое значение: у `TextBox.Text` по умолчанию `LostFocus`. → [Базовая](basics.ru.md)

</details>

## 5. 🟢 Какой режим по умолчанию у `TextBlock.Text`?

- A) `OneTime`
- B) `OneWay`
- C) `TwoWay`

<details><summary>Ответ</summary>

**B.** → [Базовая](basics.ru.md)

</details>

## 6. 🟡 Свойства `Custmer` нет. Что покажет элемент с `FallbackValue=(unknown)`?

<details><summary>Ответ</summary>

`(unknown)`. → [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Что выведет `StringFormat=d` для 29 декабря 2026 на Windows с немецкой культурой без настроек?

<details><summary>Ответ</summary>

`12/29/2026`: привязка использует `en-US`. → [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что станет с привязкой после `CustomerText.Text = "Vera"`?

<details><summary>Ответ</summary>

Односторонняя привязка удалится. → [Продвинутая](advanced.ru.md)

</details>

## 9. 🟡 Выберите все верные утверждения

- [ ] A) `ElementName` привязывает к элементу по имени
- [ ] B) `TargetNullValue` действует при несуществующем свойстве
- [ ] C) `MultiBinding` объединяет несколько источников

<details><summary>Ответ</summary>

**A, C.** → [Продвинутая](advanced.ru.md)

</details>

## 10. 🔴 Можно ли привязать `ConverterParameter`?

<details><summary>Ответ</summary>

Нет: это не свойство зависимости. Используют `MultiBinding`. → [Экспертная](expert.ru.md)

</details>

## 11. 🔴 Почему не находится элемент окна по `ElementName` из контекстного меню?

<details><summary>Ключевые пункты ответа</summary>

- меню живёт в отдельном дереве;
- имя ищется в другой области имён;
- обход — привязка через `PlacementTarget`.

</details>
