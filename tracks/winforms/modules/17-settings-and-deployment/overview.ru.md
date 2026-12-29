---
title: "Настройки и развёртывание"
lang: ru
track: winforms
kind: module
doc: overview
slug: 17-settings-and-deployment
part: 3
levels: [1, 2, 3, 4]
tags: [winforms, configuration, localization, publish, deployment]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Настройки и развёртывание

🌐 **Русский** · [English](overview.en.md)

## Коротко

Настройки пользователя хранят в его профиле, а не рядом с программой. Тексты для разных языков лежат в `.resx`. Приложение публикуют командой `dotnet publish`: зависящим от установленного .NET или самодостаточным.

## Ключевые идеи

- `Application.LocalUserAppDataPath` — место для настроек.
- Повреждённый файл настроек не должен мешать запуску.
- `CurrentUICulture` выбирает строки, `CurrentCulture` — форматы.
- Один файл не значит маленький.
- Trimming для WinForms не поддерживается.

## Минимальный пример

```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

## Когда применять, а когда нет

- ✅ Самодостаточная сборка, когда на машинах нет .NET.
- ❌ Секреты в файле настроек.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | где хранить настройки, публикация |
| [2. Продвинутая теория](advanced.ru.md) | локализация через resx, варианты публикации и размеры |
| [3. Экспертная теория](expert.ru.md) | способы доставки, подвохи, вопросы |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не созданы — `/learn winforms 17-settings-and-deployment level 5` |
| 6. Тесты | ещё не созданы — `/learn winforms 17-settings-and-deployment level 6` |

## Связанные материалы

- Пререквизиты: [01 · Первое приложение](../01-first-app/overview.ru.md), [13 · DPI и темы](../13-dpi-and-theming/overview.ru.md)
- Дальше: [18 · Миграция и интероп](../18-migration-and-interop/overview.ru.md)
