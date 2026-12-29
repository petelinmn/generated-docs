---
title: "Первое приложение"
lang: ru
track: winforms
kind: module
doc: overview
slug: 01-first-app
part: 1
levels: [1, 2, 3, 4]
tags: [winforms, form, message-loop, form-lifecycle, sta]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Первое приложение

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение WinForms — это форма и цикл сообщений: `Application.Run` показывает окно и передаёт ему действия пользователя, пока окно не закроют.

## Ключевые идеи

- Форма и элементы — объекты, наследующие `Control`.
- Элементы добавляются в `Controls`.
- Один UI-поток обрабатывает сообщения по одному.
- Жизненный цикл: `Load`, `Shown`, `FormClosing`, `FormClosed`.
- Долгий обработчик замораживает окно.
- Дескриптор окна создаётся лениво.

## Минимальный пример

```csharp
var form = new Form { Text = "Order desk" };
form.Controls.Add(new Label { Text = "No orders yet", AutoSize = true });
Application.Run(form);
```

## Когда применять, а когда нет

- ✅ Внутренние инструменты и формы ввода под Windows.
- ❌ Кроссплатформенные и веб-приложения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проект, `Program.Main`, форма, цикл сообщений, жизненный цикл |
| [2. Продвинутая теория](advanced.ru.md) | отмена закрытия, несколько окон, исключения, настройки запуска |
| [3. Экспертная теория](expert.ru.md) | сообщения Windows, дескрипторы, потоки, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 01-first-app level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 01-first-app level 6` |

## Связанные материалы

- Дальше: [02 · Элементы и события](../02-controls-and-events/overview.ru.md)
- [WPF: первое приложение](../../../wpf/modules/01-first-app/overview.ru.md)
