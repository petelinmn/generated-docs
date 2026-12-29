---
title: "Окна, навигация и диалоги: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 14-windows-navigation-dialogs
part: 2
tags: [wpf, window, dialog, navigation]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Окна, навигация и диалоги: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Жизненный цикл окна

```mermaid
flowchart LR
    A["constructor"] --> B["SourceInitialized<br>(HWND exists)"] --> C["Loaded"] --> D["ContentRendered"] --> E["Closing"] --> F["Closed"]
```

`Activated` и `Deactivated` приходят при смене активного окна. `SourceInitialized` — первое место, где есть `HWND` ([интероп](../20-deployment-and-interop/basics.ru.md)). `ContentRendered` не приходит у окна без содержимого.

## Справочник

| Свойство | Значения и смысл |
|---|---|
| `WindowStartupLocation` | `Manual`, `CenterScreen`, `CenterOwner` |
| `WindowStyle` | `SingleBorderWindow`, `ThreeDBorderWindow`, `ToolWindow`, `None` |
| `ResizeMode` | `NoResize`, `CanMinimize`, `CanResize`, `CanResizeWithGrip` |
| `SizeToContent` | `Manual`, `Width`, `Height`, `WidthAndHeight` |
| `ShutdownMode` | `OnLastWindowClose` (default), `OnMainWindowClose`, `OnExplicitShutdown` |
| `OwnedWindows`, `Application.Windows` | window collections |

Окна с владельцем минимизируются и закрываются вместе с ним.

## Подвохи

1. `DialogResult` у окна, открытого `Show`, — исключение.
2. Закрытое окно повторно не открыть.
3. Первое созданное окно становится `Application.MainWindow`, даже если это заставка: задайте свойство явно.
4. `MessageBox` без владельца может оказаться за окном.
5. `ShowDialog` не блокирует диспетчер: таймеры и привязки продолжают работать.
6. Журнал `Frame` удерживает страницы с `KeepAlive`.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| несколько окон | привычно для десктопа | управление фокусом и владельцами |
| одно окно и смена view model | тестируемо | свои диалоги поверх |
| `Frame`/`Page` | журнал из коробки | слабо сочетается с MVVM |

## Чек-лист code review

- У диалогов задан `Owner`.
- Есть `IsDefault` и `IsCancel`.
- Данные берутся только при `true`.
- View model не знает об окнах.
- `Closing` не содержит `await` до отмены.
- Подписки окна на долгоживущие объекты снимаются в `Closed`.

## Вопросы с собеседований

**1. `Show` и `ShowDialog`?**

<details><summary>Ответ</summary>

Второй модальный и возвращает результат после закрытия.

</details>

**2. Как вернуть результат из диалога?**

<details><summary>Ответ</summary>

`DialogResult` и свойства окна.

</details>

**3. Зачем `Owner`?**

<details><summary>Ответ</summary>

Порядок окон, центрирование, общее сворачивание.

</details>

**4. Как запретить закрытие?**

<details><summary>Ответ</summary>

`Closing`, `e.Cancel = true`.

</details>

**5. Подвох: `ShowDialog` блокирует поток?**

<details><summary>Ответ</summary>

Метод не возвращается, но внутри крутится вложенный цикл диспетчера, и UI живёт.

</details>

**6. Когда завершается приложение?**

<details><summary>Ответ</summary>

По `ShutdownMode`.

</details>

**7. Диалоги в MVVM?**

<details><summary>Ответ</summary>

Через сервис-интерфейс.

</details>

**8. Что такое `Frame`?**

<details><summary>Ответ</summary>

Элемент навигации по `Page` с журналом.

</details>

**9. Где получить `HWND`?**

<details><summary>Ответ</summary>

С `SourceInitialized` через `WindowInteropHelper`.

</details>

**10. Подвох: почему приложение не закрылось после главного окна?**

<details><summary>Ответ</summary>

Осталось другое окно (возможно, скрытое) при `OnLastWindowClose`.

</details>

## Шпаргалка

```text
new Dialog { Owner = this }.ShowDialog() == true
IsDefault / IsCancel; Closing → e.Cancel
```

## Связанные материалы

- [01 · Первое приложение: экспертная](../01-first-app/expert.ru.md)

## Источники

- [Window class](https://learn.microsoft.com/en-us/dotnet/api/system.windows.window)
- [Dialog boxes overview](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/windows/dialog-boxes-overview)
