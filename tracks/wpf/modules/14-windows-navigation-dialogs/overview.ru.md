---
title: "Окна, навигация и диалоги"
lang: ru
track: wpf
kind: module
doc: overview
slug: 14-windows-navigation-dialogs
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Окна, навигация и диалоги

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение состоит из окон: модальные диалоги возвращают результат, системные диалоги выбирают файлы, а переходы внутри окна делают сменой содержимого или `Frame`.

## Ключевые идеи

- `ShowDialog` и `DialogResult`.
- `Owner`.
- `IsDefault`, `IsCancel`.
- `Closing` можно отменить.
- Системные диалоги.
- View model не создаёт окна.

## Минимальный пример

```csharp
var dialog = new OrderDialog { Owner = this };
if (dialog.ShowDialog() == true) Add(dialog.CustomerName);
```

## Когда применять, а когда нет

- ✅ Короткие формы, которые надо закончить.
- ❌ Цепочки из многих диалогов — лучше экраны в одном окне.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модальные окна, DialogResult, Owner |
| [2. Продвинутая теория](advanced.ru.md) | закрытие, системные диалоги, Frame и Page, сервис диалогов |
| [3. Экспертная теория](expert.ru.md) | жизненный цикл окна, справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 14-windows-navigation-dialogs level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 14-windows-navigation-dialogs level 6` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md)
- Дальше: [15 · Свои элементы](../15-custom-controls/overview.ru.md)
