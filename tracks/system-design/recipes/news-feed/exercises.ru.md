---
title: "Упражнения: лента новостей"
lang: ru
track: system-design
kind: recipe
doc: exercises
slug: news-feed
part: 2
tags: [news-feed,fan-out,pagination,caching,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-11-30
---

# Упражнения: лента новостей

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Оцените нагрузку

**Задача:** сколько записей во входящие в секунду при 100 млн постов в день и 200 подписчиках в среднем?

<details><summary>Решение</summary>

```csharp
// Exercise 1: how many inbox writes per second does pure fan-out on write cause?
public static long FanoutWritesPerSecond(long postsPerDay, long averageFollowers) =>
    postsPerDay * averageFollowers / 86_400;
```

[Exercises.cs](code/Solutions/Exercises.cs)

Около 231 000 в секунду — повод для гибрида и партиционирования.

</details>

## 2. 🟡 Слияние отсортированных лент

**Задача:** выберите `limit` новейших из нескольких уже отсортированных списков без общей сортировки.

<details><summary>Подсказка</summary>

Очередь с приоритетом по головам списков.

</details>

<details><summary>Решение</summary>

```csharp
// Exercise 2: merge already sorted (newest first) lists without sorting everything again.
public static IReadOnlyList<Post> MergeNewest(IReadOnlyList<IReadOnlyList<Post>> sources, int limit)
{
    var queue = new PriorityQueue<(int Source, int Index), long>();
    for (var s = 0; s < sources.Count; s++)
        if (sources[s].Count > 0) queue.Enqueue((s, 0), -sources[s][0].Id);

    var result = new List<Post>(limit);
    while (result.Count < limit && queue.TryDequeue(out var head, out _))
    {
        result.Add(sources[head.Source][head.Index]);
        var next = head.Index + 1;
        if (next < sources[head.Source].Count)
            queue.Enqueue((head.Source, next), -sources[head.Source][next].Id);
    }
    return result;
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 3. 🟡 Удаления и блокировки

**Задача:** не переписывая входящие, скройте удалённые посты и заблокированных авторов.

<details><summary>Решение</summary>

```csharp
// Exercise 3: deletions and blocks are applied when reading, so inboxes need no rewrite.
public static IReadOnlyList<Post> Visible(
    IEnumerable<Post> inbox, IReadOnlySet<long> deleted, IReadOnlySet<string> blocked) =>
    inbox.Where(p => !deleted.Contains(p.Id) && !blocked.Contains(p.Author)).ToList();
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>
