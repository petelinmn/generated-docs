---
title: "MVVM и команды: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 06-mvvm-and-commands
part: 1
tags: [wpf, mvvm, icommand, view-model, command]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# MVVM и команды: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Что входит в модель представления

| Вопрос | Где решать |
|---|---|
| какие данные показать и что доступно | модель представления |
| правила предметной области | модель и сервисы |
| фокус, прокрутка, анимация | представление (code-behind, поведения) |
| диалоги, навигация, время | сервисы за интерфейсами |

Code-behind не запрещён: запрещена в нём логика приложения. Перенести обработчик мыши в модель представления ради «чистоты» — значит протащить в неё типы интерфейса.

## Связь представления и модели

| Способ | Как |
|---|---|
| view-first | окно получает модель в конструкторе или создаёт в разметке |
| view model-first | показывается модель, а вид подбирает `DataTemplate` по `DataType` ([модуль 10](../10-templates/advanced.ru.md)) |
| локатор | статический поиск модели; скрывает зависимости |

## Справочник по командам

| Тип | Назначение |
|---|---|
| `ICommand` | `Execute`, `CanExecute`, `CanExecuteChanged` |
| `RoutedCommand`, `RoutedUICommand` | команды, идущие по дереву; у второй есть `Text` |
| `CommandBinding` | обработчик маршрутизируемой команды |
| `KeyBinding`, `MouseBinding` | `InputBindings` |
| `ApplicationCommands`, `NavigationCommands`, `MediaCommands`, `ComponentCommands`, `EditingCommands` | built-in |
| `CommandTarget` | элемент, с которого начинается маршрут |

## Подвохи

1. Кнопка на панели инструментов или в меню живёт в отдельной области фокуса, поэтому команда уходит в элемент, имевший фокус; обычной кнопке иногда нужен `CommandTarget`.
2. Без `CanExecuteChanged` доступность не обновляется.
3. Подписка на `RequerySuggested` слабая: делегат, который никто не держит, может быть собран. Стандартные элементы хранят свой делегат сами.
4. `CanExecute` получает `null`, пока `CommandParameter` ещё не привязан.
5. `async void Execute` без `try` передаёт исключение в `DispatcherUnhandledException`.
6. `InputBindings` действуют, только когда фокус внутри элемента, которому они принадлежат.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| свой `RelayCommand` | понятно и без зависимостей | асинхронность и отмена вручную |
| CommunityToolkit.Mvvm | source generators | dependency |
| `RequerySuggested` | меньше кода | лишние проверки |

## Чек-лист code review

- В модели представления нет типов элементов и окон.
- Диалоги, время и файлы — за интерфейсами.
- Условия `CanExecute` объявляют об изменении.
- Команды создаются один раз.
- Асинхронные команды защищены от повторного запуска и обрабатывают ошибки.
- Правила предметной области не живут в модели представления.

## Вопросы с собеседований

**1. Расшифруйте MVVM.**

<details><summary>Ответ</summary>

Model, View, ViewModel.

</details>

**2. Из чего состоит `ICommand`?**

<details><summary>Ответ</summary>

`Execute`, `CanExecute`, `CanExecuteChanged`.

</details>

**3. Чем команда лучше обработчика `Click`?**

<details><summary>Ответ</summary>

Объединяет действие с доступностью, привязывается и тестируется без окна.

</details>

**4. Подвох: есть ли `RelayCommand` в WPF?**

<details><summary>Ответ</summary>

Нет: есть интерфейс и маршрутизируемые команды.

</details>

**5. Чем `RoutedCommand` отличается от своей реализации `ICommand`?**

<details><summary>Ответ</summary>

Логика не в команде, а в `CommandBinding` на пути по дереву.

</details>

**6. Как обновить доступность команды?**

<details><summary>Ответ</summary>

Поднять `CanExecuteChanged` или вызвать `CommandManager.InvalidateRequerySuggested`.

</details>

**7. Допустим ли code-behind в MVVM?**

<details><summary>Ответ</summary>

Да, для поведения интерфейса.

</details>

**8. Как показать диалог из модели представления?**

<details><summary>Ответ</summary>

Через интерфейс сервиса.

</details>

**9. Как передать выбранный элемент в команду?**

<details><summary>Ответ</summary>

`CommandParameter` или свойство, привязанное к `SelectedItem`.

</details>

**10. Подвох: может ли `Execute` быть `Task`?**

<details><summary>Ответ</summary>

Нет, сигнатура интерфейса — `void`.

</details>

## Шпаргалка

```text
View -> ViewModel: {Binding}, Command, CommandParameter
ViewModel -> View: PropertyChanged, CollectionChanged, CanExecuteChanged
ViewModel never references controls
```

## Связанные материалы

- [18 · Тестирование](../18-testing/expert.ru.md)
- [19 · Архитектура приложения](../19-application-architecture/expert.ru.md)

## Источники

- [Commanding overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/commanding-overview)
- [Focus overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/advanced/focus-overview)
