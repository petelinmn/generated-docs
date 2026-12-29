---
title: "Windows Forms"
lang: ru
track: winforms
kind: track
doc: overview
slug: winforms
tags: [winforms, dotnet, desktop, windows, gui]
versions: ".NET 10"
default_level: 4
status: draft
updated: 2026-12-29
---

# Windows Forms

🌐 **Русский** · [English](overview.en.md)

## Коротко

Windows Forms (WinForms) — библиотека .NET для настольных приложений Windows. Окно (форма) и элементы на нём — обычные объекты C#: свойства задают вид, события сообщают о действиях пользователя. Большинство элементов — обёртки над стандартными элементами Windows, поэтому приложение выглядит и ведёт себя по-системному. Окна обычно собирают мышью в визуальном дизайнере Visual Studio. WinForms работает только в Windows, исходный код открыт.

## Окружение

| Что | Инструмент |
|---|---|
| SDK | .NET 10 SDK (LTS) в Windows 10 или 11 |
| Создать проект | `dotnet new winforms -n OrderDesk` |
| Запустить | `dotnet run` в папке проекта |
| Редактор | Visual Studio (есть дизайнер форм) или Rider; в VS Code дизайнера нет |
| Тесты | xUnit v3; элементы создаются в потоке STA |
| Код модуля | уровни 1–4 без `code/`; примеры внутри документов |

## Как читать трек

Модули идут по порядку: каждый `basics` опирается на предыдущие. Сквозной пример — **OrderDesk**, настольное приложение оператора интернет-магазина: список заказов, карточка заказа, форма редактирования.

Перед началом нужны основы C#: [классы и свойства](../csharp/modules/04-oop-basics/overview.ru.md), [события и лямбды](../csharp/modules/09-delegates-events-lambdas/overview.ru.md), [async/await](../csharp/modules/10-async-await/overview.ru.md). Примеры собирают формы кодом, без дизайнера: так весь пример помещается в один файл, который можно скопировать и запустить.

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка, без `code/`), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Первое приложение](modules/01-first-app/overview.ru.md) — `Program.Main`, `Form`, цикл сообщений, жизненный цикл формы
- [02 · Элементы и события](modules/02-controls-and-events/overview.ru.md) — основные элементы, обработчики, дизайнер и `Designer.cs`
- [03 · Компоновка](modules/03-layout/overview.ru.md) — `Anchor`, `Dock`, панели-таблицы, масштабирование
- [04 · Списки и ввод](modules/04-lists-and-input/overview.ru.md) — `ListView`, `TreeView`, `ComboBox`, поля ввода, клавиатура и фокус
- [05 · Окна и диалоги](modules/05-forms-and-dialogs/overview.ru.md) — модальные формы, `DialogResult`, системные диалоги
- [06 · Привязка данных](modules/06-data-binding/overview.ru.md) — `BindingSource`, `BindingList<T>`, `INotifyPropertyChanged`

### Часть 2. Продвинутые темы

- [07 · DataGridView](modules/07-datagridview/overview.ru.md) — колонки, редактирование, форматирование, виртуальный режим
- [08 · Проверка ввода](modules/08-validation/overview.ru.md) — `Validating`, `ErrorProvider`
- [09 · Меню и панели инструментов](modules/09-menus-and-toolbars/overview.ru.md) — `MenuStrip`, `ToolStrip`, горячие клавиши, команды
- [10 · Потоки и асинхронность](modules/10-threading-and-async/overview.ru.md) — `Invoke`, `InvokeAsync`, отмена, прогресс
- [11 · Свои элементы управления](modules/11-custom-controls/overview.ru.md) — `UserControl`, наследование элементов, свойства и дизайнер
- [12 · Рисование GDI+](modules/12-drawing/overview.ru.md) — `Paint`, `Graphics`, двойная буферизация
- [13 · DPI и темы оформления](modules/13-dpi-and-theming/overview.ru.md) — режимы DPI, тёмная тема

### Часть 3. Темы для опытных

- [14 · Архитектура приложения](modules/14-application-architecture/overview.ru.md) — MVP и MVVM, DI, Generic Host
- [15 · Тестирование](modules/15-testing/overview.ru.md) — тесты презентеров и элементов в STA, UI Automation
- [16 · Производительность и ресурсы](modules/16-performance-and-resources/overview.ru.md) — `IDisposable`, утечки GDI, отзывчивость
- [17 · Настройки и развёртывание](modules/17-settings-and-deployment/overview.ru.md) — конфигурация, локализация, publish
- [18 · Миграция и интероп](modules/18-migration-and-interop/overview.ru.md) — переход с .NET Framework, Win32, WPF внутри WinForms

## Связанные треки

- [C# / .NET](../csharp/overview.ru.md) — язык и платформа
- [WPF](../wpf/overview.ru.md) — другая настольная библиотека .NET: XAML, привязка и шаблоны
- [Проектирование ПО](../software-design/overview.ru.md) — паттерны, в том числе MVP и Observer
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека

## Источники

- [Windows Forms documentation](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/overview/)
- [What's new in Windows Forms for .NET 10](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/whats-new/net100)
- [dotnet/winforms](https://github.com/dotnet/winforms)
