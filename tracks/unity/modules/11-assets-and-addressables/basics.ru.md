---
title: "Ассеты и Addressables: базовая теория"
lang: ru
track: unity
kind: module
doc: basics
slug: 11-assets-and-addressables
part: 2
tags: [unity, assets, addressables, asset-bundles, import]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Ассеты и Addressables: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Редактор и проект](../01-editor-and-project/overview.ru.md), [Асинхронность](../08-async/overview.ru.md) · **Время:** ~3 ч

Модуль об импорте, загрузке по запросу и памяти. 

> ⚠️ Проверить: фрагменты с API Unity сверены с документацией, но в редакторе Unity не запускались. Модели на чистом C# (файлы `*.cs` с выводом) запущены на .NET SDK 11; они показывают принцип, а не код движка.

## Импорт

Настройки импорта (сжатие, размер текстуры, mipmap) сильно влияют на объём сборки и память.

## Способы загрузки

| Способ | Когда |
|---|---|
| прямая ссылка | грузится вместе со сценой или префабом |
| `Resources/` | быстро сделать, но всё попадает в сборку |
| Addressables | по требованию, локально или с сервера |

```csharp
using UnityEngine.AddressableAssets;

var handle = Addressables.InstantiateAsync("enemy/goblin");
var goblin = await handle.Task;
// later
Addressables.ReleaseInstance(goblin);
```

## Что запомнить

- Импорт определяет размер
- Грузите по требованию
- Каждый Load требует Release
- Зависимости тянутся сами
- Группы — что живёт вместе

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Unity: Addressables](https://docs.unity3d.com/Packages/com.unity.addressables@latest)
- [Unity: Importing assets](https://docs.unity.com/en-us/engine/current/manual)
