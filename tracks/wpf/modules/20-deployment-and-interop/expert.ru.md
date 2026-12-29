---
title: "Развёртывание и интероп: экспертная теория"
lang: ru
track: wpf
kind: module
doc: expert
slug: 20-deployment-and-interop
part: 3
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Развёртывание и интероп: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Установка и обновление

| Средство | Что это | Обновления |
|---|---|---|
| MSIX | package with identity, clean uninstall | Store or App Installer file |
| ClickOnce | publish to a share or web site | checked at startup |
| MSI (WiX и др.) | классический установщик | свои средства |
| xcopy / zip | a folder or one file | manual |

> ⚠️ Проверить: установщики и их способы обновления описаны по документации; ни один из них здесь не запускался.

Пакет или `exe` подписывают сертификатом, иначе Windows предупреждает о неизвестном издателе.

## Переход с .NET Framework

WPF из .NET Framework переносят на современный .NET: проект переводят в SDK-стиль, пакеты заменяют на совместимые, проверяют сторонние элементы. `BinaryFormatter` удалён из .NET 9, а в .NET 10 часть методов буфера обмена, опиравшихся на него, помечена устаревшей.

> ⚠️ Проверить: шаги переноса зависят от исходного проекта; перенос здесь не выполнялся.

## Подвохи

1. В однофайловом приложении `Assembly.Location` пуст.
2. Нативные библиотеки WPF по умолчанию лежат рядом с однофайловым `exe`.
3. Trimming и Native AOT для WPF не поддерживаются.
4. Self-contained не обновляется вместе с .NET.
5. `UseWindowsForms` вместе с `UseWPF` даёт неоднозначные имена.
6. `HwndHost` не участвует в прозрачности и трансформациях.

## Компромиссы

| Выбор | За | Против |
|---|---|---|
| framework-dependent | small, patched with .NET | requires the runtime |
| self-contained | predictable | 140+ MB, own patching |
| `ReadyToRun` | faster startup | larger binaries |
| MSIX | clean install and removal | packaging restrictions |

## Чек-лист code review

- Способ публикации записан в проекте или конвейере.
- Нет записи в папку приложения.
- Пути берутся из `AppContext.BaseDirectory`.
- Дескриптор используется после `SourceInitialized`, хуки снимаются.
- Сигнатуры P/Invoke проверены по документации Win32.
- Выпуск подписывается.

## Вопросы с собеседований

**1. Framework-dependent или self-contained?**

<details><summary>Ответ</summary>

Зависит от наличия среды выполнения и того, кто её обновляет.

</details>

**2. Что даёт `PublishSingleFile`?**

<details><summary>Ответ</summary>

Один исполняемый файл (нативные библиотеки — отдельным свойством).

</details>

**3. Подвох: можно ли уменьшить WPF trimming'ом?**

<details><summary>Ответ</summary>

Нет: ошибка сборки `NETSDK1168`.

</details>

**4. Где взять `HWND`?**

<details><summary>Ответ</summary>

`WindowInteropHelper`.

</details>

**5. Как получать сообщения Windows?**

<details><summary>Ответ</summary>

`HwndSource.AddHook`.

</details>

**6. Как разместить элемент WinForms?**

<details><summary>Ответ</summary>

`WindowsFormsHost`.

</details>

**7. Что такое airspace?**

<details><summary>Ответ</summary>

Область с `HWND` принадлежит только ему.

</details>

**8. MSIX или ClickOnce?**

<details><summary>Ответ</summary>

Пакет с идентичностью приложения против простой публикации с проверкой обновлений.

</details>

**9. Что проверить при переносе с .NET Framework?**

<details><summary>Ответ</summary>

Пакеты, сторонние элементы, удалённые API.

</details>

**10. Подвох: настройки не сохраняются у пользователя без прав администратора.**

<details><summary>Ответ</summary>

Приложение пишет в свою папку; нужен `%LocalAppData%`.

</details>

## Шпаргалка

```text
publish -r win-x64 --self-contained -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
WindowInteropHelper → HwndSource.AddHook
```

## Связанные материалы

- [17 · Производительность](../17-performance/advanced.ru.md)

## Источники

- [MSIX documentation](https://learn.microsoft.com/en-us/windows/msix/overview)
- [ClickOnce for .NET](https://learn.microsoft.com/en-us/visualstudio/deployment/clickonce-security-and-deployment)
- [BinaryFormatter migration guide](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-migration-guide/)
