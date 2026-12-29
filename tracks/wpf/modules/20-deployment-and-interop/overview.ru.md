---
title: "Развёртывание и интероп"
lang: ru
track: wpf
kind: module
doc: overview
slug: 20-deployment-and-interop
part: 3
levels: [1, 2, 3, 4]
tags: [wpf, deployment, publish, interop, win32, winforms]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Развёртывание и интероп

🌐 **Русский** · [English](overview.en.md)

## Коротко

Приложение публикуют зависимым от установленного .NET или самодостаточным, при желании одним файлом. С остальным Windows его связывают `HWND` и `WindowsFormsHost`.

## Ключевые идеи

- Framework-dependent или self-contained.
- Single file и нативные библиотеки.
- Trimming не поддерживается.
- `WindowInteropHelper` и хуки.
- `WindowsFormsHost` и airspace.
- MSIX, ClickOnce, установщики.

## Минимальный пример

```powershell
dotnet publish -c Release -r win-x64 --self-contained
```

## Когда применять, а когда нет

- ✅ Интероп, когда в WPF нет нужной возможности.
- ❌ Один файл на 140 МБ там, где .NET уже стоит.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | публикация, зависимость от среды выполнения, один файл |
| [2. Продвинутая теория](advanced.ru.md) | Win32 и Windows Forms внутри WPF |
| [3. Экспертная теория](expert.ru.md) | установка и обновление, миграция, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn wpf 20-deployment-and-interop level 5` |
| 6. Тесты | ещё не созданы — `/learn wpf 20-deployment-and-interop level 6` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md)
- Дальше: [обзор трека](../../overview.ru.md)
