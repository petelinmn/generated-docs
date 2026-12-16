---
title: "Редактор и проект: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 01-editor-and-project
part: 1
tags: [unity, editor, project-structure, meta-files, git]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Редактор и проект: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [C#](../../../csharp/overview.ru.md) · **Время:** ~2 ч

Модуль о том, из чего состоит проект и как хранить его в Git. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Окна редактора

| Окно | Назначение |
|---|---|
| Hierarchy | объекты открытой сцены |
| Scene | расстановка объектов |
| Game | то, что видит камера |
| Inspector | свойства выбранного объекта или ассета |
| Project | файлы проекта |
| Console | сообщения и ошибки |

Изменения, сделанные в режиме Play, после остановки **пропадают** (кроме изменений ассетов, например `ScriptableObject`).

## Структура проекта

| Папка | Что | В Git |
|---|---|---|
| `Assets/` | ваши сцены, скрипты, ресурсы и `.meta` | да |
| `Packages/` | `manifest.json` и файл блокировки | да |
| `ProjectSettings/` | настройки проекта | да |
| `Library/` | кэш импорта | нет |
| `Temp/`, `Logs/`, `UserSettings/`, `Builds/` | временное и личное | нет |

## Что запомнить

- Проект — это Assets, Packages, ProjectSettings
- Ссылки держатся на GUID
- `.meta` неотделим от файла
- Кэш не коммитят
- Правки в Play временные

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Project folder structure](https://docs.unity.com/en-us/engine/6000.3/manual)
- [Unity: Version control](https://docs.unity.com/en-us/engine/current/manual)
- [Git LFS](https://git-lfs.com/)
