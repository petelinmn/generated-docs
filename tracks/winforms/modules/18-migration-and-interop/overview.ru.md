---
title: "Миграция и интероп"
lang: ru
track: winforms
kind: module
doc: overview
slug: 18-migration-and-interop
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Миграция и интероп

🌐 **Русский** · [English](overview.en.md)

## Коротко

WinForms стоит поверх Win32, поэтому из него можно звать функции Windows и обрабатывать сообщения окна. Старые приложения переносят с .NET Framework на современный .NET, а новые части интерфейса можно писать на WPF и вставлять в форму.

## Ключевые идеи

- P/Invoke вызывает функции системных DLL.
- `WndProc` видит все сообщения окна.
- `ElementHost` держит WPF внутри WinForms.
- Перенос начинают с формата проекта и зависимостей.
- `BinaryFormatter` удалён.

## Минимальный пример

```csharp
protected override void WndProc(ref Message m)
{
    base.WndProc(ref m);
}
```

## Когда применять, а когда нет

- ✅ Возможности Windows, которых нет в WinForms.
- ❌ P/Invoke там, где есть управляемое свойство.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | Win32 через P/Invoke и `WndProc` |
| [2. Продвинутая теория](advanced.ru.md) | WPF внутри WinForms, переход с .NET Framework, буфер обмена |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 18-migration-and-interop level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 18-migration-and-interop level 6` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md), [17 · Настройки и развёртывание](../17-settings-and-deployment/overview.ru.md)
- [WPF](../../../wpf/overview.ru.md)
