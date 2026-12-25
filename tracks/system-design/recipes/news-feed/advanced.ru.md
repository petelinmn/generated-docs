---
title: "Лента новостей: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Лента новостей: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Проблема знаменитости

Автор с 10 млн подписчиков при push вызывает 10 млн записей на один пост. Гибрид: обычные авторы — push, популярные — pull при чтении.

```csharp
public sealed class HybridFeed(int celebrityThreshold)
{
    private readonly Dictionary<string, HashSet<string>> _followers = [];
    private readonly Dictionary<string, HashSet<string>> _following = [];
    private readonly Dictionary<string, List<Post>> _outboxes = [];
    private readonly Dictionary<string, List<Post>> _inboxes = [];
    private long _nextId;

    public long Writes { get; private set; }

    public bool IsCelebrity(string author) =>
        _followers.TryGetValue(author, out var set) && set.Count >= celebrityThreshold;

    public void Follow(string reader, string author)
    {
        Bucket(_followers, author).Add(reader);
        Bucket(_following, reader).Add(author);
    }

    public Post Publish(string author, string text)
    {
        var post = new Post(++_nextId, author, text);
        List(_outboxes, author).Add(post);                 // the source of truth
        if (IsCelebrity(author)) return post;              // readers will pull it
        foreach (var reader in _followers.GetValueOrDefault(author) ?? [])
        {
            List(_inboxes, reader).Add(post);
            Writes++;
        }
        return post;
    }

    public IReadOnlyList<Post> Read(string reader, int limit, long? before = null)
    {
        var pushed = _inboxes.GetValueOrDefault(reader) ?? [];
        var pulled = (_following.GetValueOrDefault(reader) ?? [])
            .Where(IsCelebrity)
            .SelectMany(a => _outboxes.GetValueOrDefault(a) ?? []);
        return pushed.Concat(pulled)
            .Where(p => before is null || p.Id < before)   // keyset cursor, not an offset
            .DistinctBy(p => p.Id)                         // an author may have crossed the threshold
            .OrderByDescending(p => p.Id)
            .Take(limit)
            .ToList();
    }

    private static HashSet<string> Bucket(Dictionary<string, HashSet<string>> map, string key) =>
        map.TryGetValue(key, out var set) ? set : map[key] = [];

    private static List<Post> List(Dictionary<string, List<Post>> map, string key) =>
        map.TryGetValue(key, out var list) ? list : map[key] = [];
}
```

[Ex03_Hybrid.cs](code/Examples/Ex03_Hybrid.cs)

Две детали: курсор `before` вместо смещения (новый пост не сдвигает страницы) и удаление дублей, потому что автор мог перейти порог, когда часть его постов уже разнесена.

## Схема

```mermaid
flowchart LR
  C["client"] --> G["API gateway"]
  G --> P["post service"]
  G --> F["feed service"]
  P --> DB[("posts")]
  P --> Q["queue: PostCreated"]
  Q --> W["fan-out workers"]
  W --> I[("inbox cache")]
  F --> I
  F --> DB
```

Публикация отвечает сразу после записи поста и события; разнос идёт асинхронно. Чтобы событие не потерялось, используйте [outbox](../../modules/10-distributed-transactions/overview.ru.md).

## Узкие места

| Узкое место | Решение |
|---|---|
| разнос отстаёт | больше воркеров, партиционирование по `reader_id`, мониторинг задержки очереди |
| память входящих | ограничить длину, не строить для давно неактивных |
| горячий пост | кэшировать тело поста отдельно |
| `posts` растёт | шардировать по `author_id` или по времени |

## Кэш ленты

Во входящих лежат только идентификаторы: тексты берут отдельным запросом пачкой и кэшируют. Правка или удаление поста меняет одну запись, а не миллионы копий.

| Решение | Что даёт | Что учесть |
|---|---|---|
| входящие — список в памяти (например, sorted set в Redis) | чтение первой страницы за один вызов | обрезать до нескольких сотен записей |
| страницы дальше предела | собираются pull-запросом | они нужны редко |
| неактивные читатели | ленту не строят | при возвращении собирают один раз и дальше ведут push |

Для 10 млн читателей по 500 идентификаторов по 16 байт это около 80 ГБ чистых данных; структуры хранения увеличивают число в разы.

## Подписка и отписка

После подписки входящие дозаполняют последними постами автора фоновой задачей. После отписки записи не вычищают срочно: при чтении фильтруют по текущим подпискам, блокировкам и удалениям. Из-за фильтра страница может оказаться короче лимита, поэтому берут с запасом.

## Частые ошибки

- ❌ Разносить синхронно в запросе публикации.
- ❌ Постраничный вывод через `OFFSET` — см. [рецепт пагинации](../../../postgresql/recipes/pagination/overview.ru.md).
- ❌ Считать входящие источником правды.

## Связанные материалы

- [Сообщения и события](../../modules/08-messaging-and-events/overview.ru.md)

## Источники

- [Asynchronous messaging options](https://learn.microsoft.com/azure/architecture/guide/technology-choices/messaging)
