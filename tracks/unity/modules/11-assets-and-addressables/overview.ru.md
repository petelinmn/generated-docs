---
title: "Ассеты и Addressables"
lang: ru
track: unity
kind: module
doc: overview
slug: 11-assets-and-addressables
part: 2
levels: [1, 2, 3, 4]
tags: [unity, assets, addressables, asset-bundles, import]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Ассеты и Addressables

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Импорт** превращает файлы в ассеты с настройками под платформу. **Addressables** грузит их по адресу по требованию и позволяет обновлять контент отдельно от приложения.

## Ключевые идеи

- Импорт определяет размер
- Грузите по требованию
- Каждый Load требует Release
- Зависимости тянутся сами
- Группы — что живёт вместе

## Минимальный пример

```csharp
// A model of reference counting: an asset is unloaded only when every handle is released.
var cache = new AssetCache();
var menu = cache.Load("logo");
var hud = cache.Load("logo");              // the second load reuses the same asset
cache.Release(menu);
Console.WriteLine($"after one release:  loaded = {cache.IsLoaded("logo")}");
cache.Release(hud);
Console.WriteLine($"after both:         loaded = {cache.IsLoaded("logo")}");
Console.WriteLine($"disk reads in total: {cache.Reads}");

class AssetCache
{
    private readonly Dictionary<string, int> _references = new();
    public int Reads;

    public string Load(string key)
    {
        if (!_references.ContainsKey(key)) { Reads++; _references[key] = 0; }
        _references[key]++;
        return key;
    }
    public void Release(string key) { if (--_references[key] == 0) _references.Remove(key); }
    public bool IsLoaded(string key) => _references.ContainsKey(key);
}
```

```text
after one release:  loaded = True
after both:         loaded = False
disk reads in total: 1
```

## Когда это нужно

- **Нужно:** много контента, обновления, мобильные ограничения.
- **Хватит ссылок:** маленькая игра.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | импорт и способы загрузки |
| [2. Продвинутая](advanced.ru.md) | счётчик ссылок и группы |
| [3. Экспертная](expert.ru.md) | бандлы, память |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: тестирование](../12-testing/overview.ru.md)
- [Производительность: память](../13-performance/overview.ru.md)
- [Сборка и CI](../17-build-and-ci/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
