---
title: "Подсказки в поиске: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Подсказки в поиске: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  U["browser"] --> C["CDN / edge cache"]
  C --> S["suggest service"]
  S --> I[("in-memory index")]
  L["search logs"] --> A["aggregation job"]
  A --> B["index builder"]
  B --> I
```

Запросы и построение индекса разделены: отставание агрегации не влияет на ответы.

## Обновление без остановки

```csharp
public sealed class SuggestionService(int size, IReadOnlySet<string> blocked)
{
    private SuggestionIndex _index = new([], size);

    // Readers never wait: they use whichever complete index is current.
    public IReadOnlyList<string> Suggest(string prefix) => Volatile.Read(ref _index).Suggest(prefix);

    public void Rebuild(IEnumerable<Phrase> counts)
    {
        var allowed = counts.Where(p => !blocked.Contains(SuggestionIndex.Normalize(p.Text)));
        var next = new SuggestionIndex(allowed, size);
        Volatile.Write(ref _index, next);
    }

    // Old popularity fades, so that last year's trend does not stay on top for ever.
    public static IEnumerable<Phrase> Merge(
        IEnumerable<Phrase> previous, IEnumerable<Phrase> today, double decay) =>
        previous.Select(p => p with { Weight = (long)(p.Weight * decay) })
            .Concat(today)
            .GroupBy(p => SuggestionIndex.Normalize(p.Text))
            .Select(g => new Phrase(g.Key, g.Sum(p => p.Weight)))
            .Where(p => p.Weight > 0);
}
```

[Ex02_Refresh.cs](code/Examples/Ex02_Refresh.cs)

Новый индекс строится целиком в стороне и подменяется одной ссылкой. Старая популярность затухает.

## Клиентская сторона

Пауза перед запросом, минимальная длина, отмена устаревших запросов (см. [загрузку данных](../../../react/recipes/data-fetching/overview.ru.md)).

## Ранжирование с затуханием

`Merge` из примера выше складывает старые веса, умноженные на коэффициент, с новыми. При ежедневной сборке и `decay = 0.9` вклад запросов недельной давности — 0,9⁷ ≈ 0,48, месячной — 0,9³⁰ ≈ 0,04. Период полураспада около 6,6 дня. Чем меньше коэффициент, тем быстрее всплывают новинки и тем сильнее список прыгает от случайных всплесков.

Веса считают по разным пользователям или сессиям, а не по числу нажатий: иначе один скрипт выводит фразу в топ.

## Кэширование по префиксу

Короткие префиксы повторяются чаще всего, а вариантов у них мало: из одной латинской буквы — 26, из двух — 676. Их ответы почти всегда берутся из кэша.

| Уровень | Что делает | Как устаревает |
|---|---|---|
| память страницы | повторный ввод и стирание букв не идут в сеть | до перезагрузки |
| кэш браузера и CDN | `Cache-Control: public, max-age=3600` | по сроку |
| сервис | индекс в памяти | при подмене индекса |

Следствие: запрещённая фраза исчезнет из подсказок только после срока кэша. Для срочного удаления нужен сброс кэша CDN и фильтр по списку запретов на выдаче.

`public` годится только для общих подсказок. Персональные (из истории пользователя) нельзя отдавать общему кэшу — им нужен `private`.

## Частые ошибки

- ❌ Изменять дерево, пока из него читают.
- ❌ Показывать всё, что вводят пользователи: личные данные и оскорбления.
- ❌ Игнорировать порядок ответов на клиенте.

## Источники

- [Materialized View pattern](https://learn.microsoft.com/azure/architecture/patterns/materialized-view)
- [Cache-Control (MDN)](https://developer.mozilla.org/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [String.Normalize](https://learn.microsoft.com/dotnet/api/system.string.normalize)
