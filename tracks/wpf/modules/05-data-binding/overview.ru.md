---
title: "Привязка данных"
lang: ru
track: wpf
kind: module
doc: overview
slug: 05-data-binding
part: 1
levels: [1, 2, 3, 4]
tags: [wpf, data-binding, inotifypropertychanged, value-converter]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Привязка данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Привязка данных соединяет свойства объектов со свойствами элементов и поддерживает их в согласии. Интерфейс описывается разметкой, а состояние живёт в обычных объектах C#.

## Ключевые идеи

- `DataContext` наследуется вниз по дереву.
- `INotifyPropertyChanged` и `ObservableCollection<T>` доносят изменения.
- `Mode` задаёт направление, `UpdateSourceTrigger` — момент записи.
- Ошибка в пути не бросает исключения.
- Конвертеры и `StringFormat` готовят значение к показу.
- Присваивание свойству может удалить привязку.

## Минимальный пример

```xml
<TextBox Text="{Binding Customer, UpdateSourceTrigger=PropertyChanged}" />
<TextBlock Text="{Binding Summary}" />
```

## Когда применять, а когда нет

- ✅ Всё, что отражает состояние данных.
- ❌ Поведение самого интерфейса: фокус, прокрутка, анимация.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Binding, DataContext, режимы, INotifyPropertyChanged, ObservableCollection |
| [2. Продвинутая теория](advanced.ru.md) | конвертеры, FallbackValue, ошибки привязки, культура, источники, MultiBinding |
| [3. Экспертная теория](expert.ru.md) | устройство, справочник свойств, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 05-data-binding level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 05-data-binding level 6` |

## Связанные материалы

- Пререквизиты: [04 · Элементы и содержимое](../04-controls-and-content/overview.ru.md)
- Дальше: [06 · MVVM и команды](../06-mvvm-and-commands/overview.ru.md)
