---
title: "Привязка данных: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 05-data-binding
part: 1
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Привязка данных: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Как устроена привязка

`{Binding}` создаёт объект `Binding` — описание. Для конкретного свойства элемента из него строится `BindingExpression`, который находит источник, разбирает путь и подписывается на изменения. Для объектов с `INotifyPropertyChanged` подписка идёт через **слабые события**, поэтому источник не удерживает окно в памяти. Для свойства без уведомлений, читаемого через `PropertyDescriptor`, при `OneWay` и `TwoWay` WPF может удерживать объект-источник сильной ссылкой — это известная причина утечек ([модуль 17](../17-performance/expert.ru.md)).

Цель привязки обязана быть [свойством зависимости](../07-dependency-properties/basics.ru.md), источник — любое открытое свойство.

## Справочник

| Свойство `Binding` | Смысл |
|---|---|
| `Path` | путь: `Customer.Address.City`, `Items[0]`, `/` — текущий элемент коллекции |
| `Mode` | `Default`, `OneTime`, `OneWay`, `TwoWay`, `OneWayToSource` |
| `UpdateSourceTrigger` | `Default`, `PropertyChanged`, `LostFocus`, `Explicit` |
| `Converter`, `ConverterParameter`, `ConverterCulture` | преобразование |
| `StringFormat` | формат, когда цель принимает строку |
| `FallbackValue`, `TargetNullValue` | запасные значения |
| `Delay` | задержка записи в источник, мс |
| `IsAsync` | чтение источника в фоновом потоке |
| `ValidatesOnDataErrors`, `ValidatesOnNotifyDataErrors`, `ValidationRules` | проверка ввода |

`ConverterParameter` не является свойством зависимости, поэтому привязать его нельзя: для двух значений используют `MultiBinding`.

## Подвохи

1. `TextBox.Text` пишет в источник только при потере фокуса: кнопка по умолчанию (Enter) может сработать со старым значением.
2. Присваивание свойству с односторонней привязкой удаляет привязку.
3. Замена всей коллекции требует `PropertyChanged`.
4. `ContextMenu` и `Popup` находятся в другом дереве: `ElementName` и `AncestorType` там не находят элементы окна.
5. `StringFormat` не применяется, когда цель — `Content` кнопки (тип `object`); для этого есть `ContentStringFormat`.
6. `PropertyChanged` с пустым или `null` именем значит «обновить всё».

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| конвертер | переиспользуется | логика спрятана в разметке |
| вычисляемое свойство модели | тестируется обычным тестом | модель растёт |
| `OneTime` | меньше подписок | не увидит изменений |

## Чек-лист code review

- Модель уведомляет обо всех изменяемых и вычисляемых свойствах.
- Коллекции, меняющиеся на экране, — `ObservableCollection<T>`.
- Нет присваиваний свойствам, у которых есть привязка.
- Для полей, нужных сразу, задан `UpdateSourceTrigger`.
- В выводе отладчика нет ошибок привязки.
- Культура дат и чисел задана осознанно.

## Вопросы с собеседований

**1. Что нужно от источника, чтобы изменения доходили до экрана?**

<details><summary>Ответ</summary>

`INotifyPropertyChanged` / `INotifyCollectionChanged` / dependency property.

</details>

**2. Чем `OneWay` отличается от `OneTime`?**

<details><summary>Ответ</summary>

`OneTime` читает один раз (и при смене `DataContext`), изменения свойства не отслеживает.

</details>

**3. Какой `UpdateSourceTrigger` у `TextBox.Text` по умолчанию?**

<details><summary>Ответ</summary>

`LostFocus`.

</details>

**4. Подвох: бросает ли исключение неверный путь привязки?**

<details><summary>Ответ</summary>

Нет, только сообщение трассировки.

</details>

**5. `FallbackValue` и `TargetNullValue`?**

<details><summary>Ответ</summary>

Первое — значение не получить, второе — значение равно `null`.

</details>

**6. Что такое `DataContext`?**

<details><summary>Ответ</summary>

Наследуемое вниз по дереву свойство, источник привязок по умолчанию.

</details>

**7. Как привязаться к свойству предка?**

<details><summary>Ответ</summary>

`RelativeSource={RelativeSource AncestorType=...}`.

</details>

**8. Может ли обычное CLR-свойство быть целью привязки?**

<details><summary>Ответ</summary>

Нет, цель должна быть свойством зависимости.

</details>

**9. Подвох: что будет после `textBlock.Text = "x"` при односторонней привязке?**

<details><summary>Ответ</summary>

Привязка удалится.

</details>

**10. Зачем `ObservableCollection`, если есть `INotifyPropertyChanged`?**

<details><summary>Ответ</summary>

Добавление элемента не меняет свойство, хранящее коллекцию.

</details>

## Шпаргалка

```text
{Binding Path, Mode=, UpdateSourceTrigger=, Converter=, StringFormat=, FallbackValue=, TargetNullValue=}
sources: DataContext (default), ElementName, RelativeSource, Source
```

## Связанные материалы

- [07 · Свойства зависимости](../07-dependency-properties/expert.ru.md)
- [17 · Производительность](../17-performance/expert.ru.md)

## Источники

- [Binding sources overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/data/binding-sources-overview)
- [Weak event patterns](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/events/weak-event-patterns)
