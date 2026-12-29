---
title: "Миграция и интероп: экспертная теория"
lang: ru
track: winforms
kind: module
doc: expert
slug: 18-migration-and-interop
part: 3
tags: [winforms, migration, pinvoke, wndproc, elementhost]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Миграция и интероп: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Дескриптор и его пересоздание

Дескриптор окна создаётся лениво и может пересоздаваться при смене некоторых свойств. Поэтому регистрации, привязанные к `HWND` (горячие клавиши, уведомления), делают в `OnHandleCreated` и снимают в `OnHandleDestroyed`.

```mermaid
flowchart LR
    C["OnHandleCreated: register"] --> U["use"] --> D["OnHandleDestroyed: unregister"] -->|recreate| C
```

## Справочник

| Средство | Для чего |
|---|---|
| `WndProc` | сообщения одного окна |
| `IMessageFilter` + `Application.AddMessageFilter` | сообщения из очереди всего потока |
| `CreateParams` | стили окна |
| `NativeWindow` | перехватить или создать окно без элемента |
| `ElementHost` | WPF внутри WinForms |
| `AxHost` | ActiveX |

| Что изменилось относительно .NET Framework | Замена |
|---|---|
| `DataGrid` | `DataGridView` |
| `MainMenu`, `ContextMenu` | `MenuStrip`, `ContextMenuStrip` |
| `ToolBar`, `StatusBar` | `ToolStrip`, `StatusStrip` |
| `BinaryFormatter` | `System.Text.Json` |

## Подвохи

1. Забытый `base.WndProc` ломает окно.
2. `IMessageFilter` не видит сообщения, отправленные через `SendMessage`.
3. Дескриптор может смениться.
4. `PostMessage` не переносит указатели между процессами.
5. Сообщения от программы с меньшими правами система блокирует (UIPI).
6. 32-битные ActiveX требуют сборки `x86`.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| `LibraryImport` | проверяется при компиляции, подходит для AOT | нужен `AllowUnsafeBlocks` |
| `DllImport` | просто | преобразование параметров создаётся во время выполнения |
| гибрид с WPF | постепенный переход | два стека в одном приложении |

## Чек-лист code review

- `base.WndProc` вызывается для чужих сообщений.
- Типы параметров P/Invoke соответствуют Win32.
- Регистрации по `HWND` переживают пересоздание.
- Внешние данные проверяются.
- Нет остатков `BinaryFormatter`.

## Вопросы с собеседований

**1. Что такое P/Invoke?**

<details><summary>Ответ</summary>

Механизм вызова функций нативных библиотек из .NET.

</details>

**2. `SendMessage` против `PostMessage`?**

<details><summary>Ответ</summary>

Первый ждёт обработки, второй только ставит в очередь.

</details>

**3. Зачем `WndProc`?**

<details><summary>Ответ</summary>

Обрабатывать сообщения, для которых нет событий.

</details>

**4. Как вставить WPF в WinForms?**

<details><summary>Ответ</summary>

`ElementHost`.

</details>

**5. Почему удалили `BinaryFormatter`?**

<details><summary>Ответ</summary>

Он небезопасен при чтении недоверенных данных.

</details>

**6. Подвох: горячая клавиша перестала работать после смены свойства формы. Почему?**

<details><summary>Ответ</summary>

Дескриптор пересоздан, регистрация осталась на старом.

</details>

**7. `LibraryImport` против `DllImport`?**

<details><summary>Ответ</summary>

Первый генерирует преобразование при компиляции.

</details>

**8. С чего начать перенос?**

<details><summary>Ответ</summary>

Формат проекта, пакеты, анализ несовместимостей.

</details>

**9. Подвох: сообщение от обычной программы не доходит до запущенной от администратора. Почему?**

<details><summary>Ответ</summary>

Его блокирует изоляция привилегий интерфейса (UIPI).

</details>

**10. Что такое `IMessageFilter`?**

<details><summary>Ответ</summary>

Перехватчик сообщений очереди всего потока.

</details>

## Шпаргалка

```text
[LibraryImport("user32.dll", ...)] static partial ...
protected override void WndProc(ref Message m) { ...; base.WndProc(ref m); }
new ElementHost { Child = wpfElement }
```

## Связанные материалы

- [10 · Потоки и асинхронность](../10-threading-and-async/expert.ru.md)

## Источники

- [IMessageFilter](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.imessagefilter)
- [NativeWindow](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.nativewindow)
