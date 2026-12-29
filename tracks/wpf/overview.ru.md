---
title: "WPF"
lang: ru
track: wpf
kind: track
doc: overview
slug: wpf
tags: [wpf, xaml, desktop, dotnet, csharp]
versions: ".NET 10"
default_level: 4
status: draft
updated: 2026-12-29
---

# WPF

🌐 **Русский** · [English](overview.en.md)

## Коротко

WPF (Windows Presentation Foundation) — библиотека .NET для настольных приложений Windows. Интерфейс описывается декларативно на языке разметки XAML, логика пишется на C#. Элементы измеряются в аппаратно-независимых единицах (1/96 дюйма) и отрисовываются через DirectX, поэтому окно одинаково выглядит при разном масштабе экрана. Привязка данных, стили и шаблоны позволяют отделить внешний вид от логики. WPF работает только в Windows, исходный код открыт.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | .NET 10 SDK (LTS) в Windows 10 или 11 |
| Создать проект | `dotnet new wpf -n OrderDesk` |
| Запустить | `dotnet run` в папке проекта |
| Редактор | Visual Studio (есть дизайнер XAML), Rider или VS Code |
| Тесты | xUnit v3; элементы WPF создаются в потоке STA |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Как читать трек

Модули идут по порядку: каждый `basics` опирается на предыдущие. Сквозной пример — **OrderDesk**, настольное приложение оператора интернет-магазина: список заказов, карточка заказа, форма редактирования.

Перед началом нужны основы C#: [классы и свойства](../csharp/modules/04-oop-basics/overview.ru.md), [события и лямбды](../csharp/modules/09-delegates-events-lambdas/overview.ru.md), [async/await](../csharp/modules/10-async-await/overview.ru.md). Достаточно один раз создать проект командой из таблицы выше: примеры заменяют в нём отдельные файлы.

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Первое приложение](modules/01-first-app/overview.ru.md) — `Application`, `Window`, жизненный цикл, поток интерфейса
- [02 · XAML](modules/02-xaml/overview.ru.md) — объекты и свойства в разметке, пространства имён, расширения разметки
- [03 · Компоновка](modules/03-layout/overview.ru.md) — панели, выравнивание, проходы Measure и Arrange
- [04 · Элементы и содержимое](modules/04-controls-and-content/overview.ru.md) — модель содержимого, основные элементы управления
- [05 · Привязка данных](modules/05-data-binding/overview.ru.md) — `Binding`, `INotifyPropertyChanged`, конвертеры
- [06 · MVVM и команды](modules/06-mvvm-and-commands/overview.ru.md) — модель представления, `ICommand`

### Часть 2. Продвинутые темы

- [07 · Свойства зависимости](modules/07-dependency-properties/overview.ru.md) — приоритеты значений, наследование, присоединённые свойства
- [08 · События и ввод](modules/08-routed-events-and-input/overview.ru.md) — маршрутизируемые события, клавиатура, мышь, фокус
- [09 · Ресурсы, стили, триггеры](modules/09-resources-styles-triggers/overview.ru.md) — словари ресурсов, темы, Fluent
- [10 · Шаблоны](modules/10-templates/overview.ru.md) — `ControlTemplate`, `DataTemplate`
- [11 · Списки и коллекции](modules/11-items-and-collections/overview.ru.md) — `ItemsControl`, `CollectionView`, виртуализация
- [12 · Проверка ввода](modules/12-validation/overview.ru.md) — правила проверки, `INotifyDataErrorInfo`
- [13 · Потоки и асинхронность](modules/13-threading-and-async/overview.ru.md) — `Dispatcher`, отмена, прогресс
- [14 · Окна, навигация, диалоги](modules/14-windows-navigation-dialogs/overview.ru.md) — модальные окна, `Page` и `Frame`

### Часть 3. Темы для опытных

- [15 · Свои элементы управления](modules/15-custom-controls/overview.ru.md) — `UserControl` и custom control, темы
- [16 · Графика и анимация](modules/16-graphics-and-animation/overview.ru.md) — фигуры, преобразования, раскадровки
- [17 · Производительность](modules/17-performance/overview.ru.md) — профилирование, утечки памяти, отрисовка
- [18 · Тестирование](modules/18-testing/overview.ru.md) — модели представления, STA-тесты, UI Automation
- [19 · Архитектура приложения](modules/19-application-architecture/overview.ru.md) — Generic Host, DI, CommunityToolkit.Mvvm
- [20 · Развёртывание и совместимость](modules/20-deployment-and-interop/overview.ru.md) — publish, MSIX, WinForms и Win32

## Связанные треки

- [C# / .NET](../csharp/overview.ru.md) — язык и платформа
- [Blazor](../blazor/overview.ru.md) — интерфейс на C# в браузере
- [Windows Forms](../winforms/overview.ru.md) — другая настольная библиотека .NET: формы и события
- [Проектирование ПО](../software-design/overview.ru.md) — паттерны, в том числе MVVM и Command
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека

## Источники

- [WPF documentation](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/overview/)
- [What's new in WPF for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/whats-new/net100)
- [dotnet/wpf](https://github.com/dotnet/wpf)
