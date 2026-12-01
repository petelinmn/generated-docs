---
title: "Подсказки в поиске: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Подсказки в поиске: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [кэширование](../../modules/03-caching/basics.ru.md), [процесс проектирования](../../modules/01-design-process/basics.ru.md) · **Время:** ~1,5 ч

## 1. Требования

**Функциональные:** по начатому тексту показать до 10 популярных запросов; популярность обновляется со временем; нежелательные подсказки исключаются.

**Нефункциональные:** ответ быстрее, чем человек набирает следующую букву (цель p99 — 100 мс); доступность важнее свежести.

**Не делаем:** персонализацию и исправление опечаток.

## 2. Оценки

Допущения: 5 млрд поисков в день и по 5 запросов подсказок на поиск → 25 млрд / 86 400 ≈ 290 000 в секунду. Пишется популярность пакетами, читается постоянно: идеальный случай для подготовленной структуры в памяти.

## 3. API

`GET /suggest?q=ca&limit=10` → список строк. Ответ можно кэшировать по префиксу в браузере и CDN.

## 4. Данные

Сырой журнал запросов → агрегированные счётчики `(phrase, weight)` → построенный индекс в памяти.

## 5. Префиксное дерево с готовым топом

```csharp
public sealed class SuggestionIndex
{
    private sealed class Node
    {
        public readonly Dictionary<char, Node> Next = [];
        public readonly List<Phrase> Top = [];
    }

    private readonly Node _root = new();
    private readonly int _size;

    // The index is built once from aggregated data and then only read.
    public SuggestionIndex(IEnumerable<Phrase> phrases, int size)
    {
        _size = size;
        foreach (var phrase in phrases.OrderByDescending(p => p.Weight).ThenBy(p => p.Text, StringComparer.Ordinal))
        {
            var node = _root;
            Offer(node, phrase);
            foreach (var letter in Normalize(phrase.Text))
            {
                if (!node.Next.TryGetValue(letter, out var next)) node.Next[letter] = next = new Node();
                node = next;
                Offer(node, phrase);
            }
        }
    }

    // Cost depends on the length of the prefix, not on the number of phrases.
    public IReadOnlyList<string> Suggest(string prefix)
    {
        var node = _root;
        foreach (var letter in Normalize(prefix))
            if (!node.Next.TryGetValue(letter, out node)) return [];
        return node.Top.Select(p => p.Text).ToList();
    }

    public static string Normalize(string text) => text.Trim().ToLowerInvariant();

    private void Offer(Node node, Phrase phrase)
    {
        if (node.Top.Count < _size) node.Top.Add(phrase);   // phrases arrive heaviest first
    }
}
```

[Ex01_Trie.cs](code/Examples/Ex01_Trie.cs)

Топ посчитан заранее в каждом узле, поэтому запрос стоит столько, сколько букв в префиксе. Цена — память.

## Ошибки новичка

- ❌ `LIKE 'ca%'` с сортировкой по популярности на каждую букву.
- ❌ Считать топ в момент запроса.
- ❌ Обновлять дерево на каждый поиск пользователя.

## Связанные материалы

- [OpenSearch: анализ текста](../../../opensearch/modules/02-mappings-and-analysis/overview.ru.md)

## Источники

- [Cache-Aside pattern](https://learn.microsoft.com/azure/architecture/patterns/cache-aside)
