---
title: "Лента новостей: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Лента новостей: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процесс проектирования](../../modules/01-design-process/basics.ru.md), [кэширование](../../modules/03-caching/basics.ru.md) · **Время:** ~1,5 ч

## План проектирования

Любую задачу проходите в одном порядке: требования → оценки → API → данные → схема → узкие места → отказы. Не начинайте с названий технологий.

## 1. Требования

**Функциональные:** опубликовать пост; подписаться на автора; открыть ленту из постов авторов, на которых подписан, новые сверху; листать дальше.

**Нефункциональные:** лента открывается быстро (цель — p99 до 200 мс); пост может появиться с задержкой в несколько секунд; доступность важнее строгой согласованности.

**Не делаем:** рекомендации, комментарии, личные сообщения. Назвать это вслух — часть ответа.

## 2. Оценки

Допущения (их называют и уточняют, а не выдумывают молча): 10 млн активных пользователей в день, каждый открывает ленту 10 раз и публикует 0,1 поста; в среднем 200 подписчиков.

| Что | Расчёт | Итого |
|---|---|---|
| чтения ленты | 10 млн × 10 / 86 400 | ≈ 1 160 в секунду, в пике в 3 раза больше |
| публикации | 10 млн × 0,1 / 86 400 | ≈ 12 в секунду |
| записи во входящие | 12 × 200 | ≈ 2 300 в секунду |

Чтений на два порядка больше, чем публикаций: выгодно делать работу при записи.

## 3. API

| Запрос | Ответ |
|---|---|
| `POST /posts` `{ "text": "…" }` | `201`, идентификатор поста |
| `PUT /follows/{author}` | `204`, идемпотентно |
| `GET /feed?limit=20&before={id}` | посты и курсор следующей страницы |

## 4. Данные

`posts(id, author_id, text, created_at)` — источник правды; `follows(reader_id, author_id)` с индексом в обе стороны; `inbox(reader_id, post_id)` — подготовленная лента, её можно перестроить.

## 5. Два базовых способа

**Fan-out при чтении (pull):** лента собирается в момент запроса из постов всех авторов.

```csharp
public sealed class PullFeed
{
    private readonly Dictionary<string, List<Post>> _posts = [];
    private readonly Dictionary<string, HashSet<string>> _follows = [];
    private long _nextId;

    // How many authors a read has to visit: the cost grows with the number of followees.
    public int AuthorsVisited { get; private set; }

    public void Follow(string reader, string author) => Set(reader).Add(author);

    public Post Publish(string author, string text)
    {
        var post = new Post(++_nextId, author, text);
        if (!_posts.TryGetValue(author, out var list)) _posts[author] = list = [];
        list.Add(post);
        return post;
    }

    public IReadOnlyList<Post> Read(string reader, int limit)
    {
        var authors = Set(reader);
        AuthorsVisited = authors.Count;
        return authors
            .SelectMany(a => _posts.TryGetValue(a, out var list) ? list.TakeLast(limit) : [])
            .OrderByDescending(p => p.Id)
            .Take(limit)
            .ToList();
    }

    private HashSet<string> Set(string reader) =>
        _follows.TryGetValue(reader, out var set) ? set : _follows[reader] = [];
}
```

[Ex01_Pull.cs](code/Examples/Ex01_Pull.cs)

**Fan-out при записи (push):** пост копируется во входящие каждого подписчика.

```csharp
public sealed class PushFeed(int inboxSize)
{
    private readonly Dictionary<string, HashSet<string>> _followers = [];
    private readonly Dictionary<string, LinkedList<Post>> _inboxes = [];
    private long _nextId;

    // Total inbox writes: one post by an author with N followers costs N writes.
    public long Writes { get; private set; }

    public void Follow(string reader, string author)
    {
        if (!_followers.TryGetValue(author, out var set)) _followers[author] = set = [];
        set.Add(reader);
    }

    public Post Publish(string author, string text)
    {
        var post = new Post(++_nextId, author, text);
        foreach (var reader in _followers.GetValueOrDefault(author) ?? [])
        {
            if (!_inboxes.TryGetValue(reader, out var inbox)) _inboxes[reader] = inbox = [];
            inbox.AddFirst(post);
            if (inbox.Count > inboxSize) inbox.RemoveLast();   // the inbox is a cache, not the archive
            Writes++;
        }
        return post;
    }

    public IReadOnlyList<Post> Read(string reader, int limit) =>
        _inboxes.TryGetValue(reader, out var inbox) ? inbox.Take(limit).ToList() : [];
}
```

[Ex02_Push.cs](code/Examples/Ex02_Push.cs)

| | Pull | Push |
|---|---|---|
| запись | дёшево | по записи на подписчика |
| чтение | растёт с числом подписок | быстрое |
| новый подписчик | сразу видит старые посты | не видит без дозаполнения |
| хранение | только посты | ещё и копии ссылок |

## Ошибки новичка

- ❌ Сразу рисовать брокер и три базы → ✅ сначала требования и числа.
- ❌ Выбрать способ без соотношения чтений и записей.
- ❌ Хранить во входящих копию текста → ✅ идентификатор поста; пример хранит объект только для краткости.

## Связанные материалы

- [Разбор задач](../../modules/17-design-case-studies/overview.ru.md)

## Источники

- [Event-driven architecture](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/event-driven)
