---
title: "Упражнения: видеохостинг"
lang: ru
track: system-design
kind: recipe
doc: exercises
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Упражнения: видеохостинг

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Исходящий трафик

**Задача:** 5 млн зрителей по 3000 кбит/с.

<details><summary>Решение</summary>

```csharp
// Exercise 1: outgoing traffic in terabits per second.
public static double EgressTbps(long concurrentViewers, int averageKbps) =>
    concurrentViewers * averageKbps * 1_000.0 / 1e12;
```

[Exercises.cs](code/Solutions/Exercises.cs)

15 Тбит/с.

</details>

## 2. 🟡 Список воспроизведения

**Задача:** минимальный HLS-плейлист для готового видео.

<details><summary>Решение</summary>

```csharp
// Exercise 2: a minimal HLS media playlist for a finished video.
public static string Playlist(int segments, int seconds)
{
    var lines = new List<string>
    {
        "#EXTM3U", "#EXT-X-VERSION:3", $"#EXT-X-TARGETDURATION:{seconds}", "#EXT-X-MEDIA-SEQUENCE:0",
    };
    for (var i = 0; i < segments; i++)
    {
        lines.Add($"#EXTINF:{seconds}.0,");
        lines.Add($"segment{i}.ts");
    }
    lines.Add("#EXT-X-ENDLIST");
    return string.Join('\n', lines);
}
```

[Exercises.cs](code/Solutions/Exercises.cs)

</details>

## 3. 🟢 Нагрузка на источник

**Задача:** 15 Тбит/с и 95 % попаданий в кэш.

<details><summary>Решение</summary>

```csharp
// Exercise 3: how much traffic still reaches the origin behind a CDN.
public static double OriginTbps(double totalTbps, double cacheHitRatio) => totalTbps * (1 - cacheHitRatio);
```

[Exercises.cs](code/Solutions/Exercises.cs)

0,75 Тбит/с.

</details>
