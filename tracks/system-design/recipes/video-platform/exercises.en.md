---
title: "Exercises: video platform"
lang: en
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

# Exercises: video platform

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Egress

**Task:** 5 million viewers at 3000 kbit/s.

<details><summary>Solution</summary>

```csharp
// Exercise 1: outgoing traffic in terabits per second.
public static double EgressTbps(long concurrentViewers, int averageKbps) =>
    concurrentViewers * averageKbps * 1_000.0 / 1e12;
```

[Exercises.cs](code/Solutions/Exercises.cs)

15 Tbit/s.

</details>

## 2. 🟡 A playlist

**Task:** a minimal HLS playlist for a finished video.

<details><summary>Solution</summary>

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

## 3. 🟢 Origin load

**Task:** 15 Tbit/s with a 95% cache hit ratio.

<details><summary>Solution</summary>

```csharp
// Exercise 3: how much traffic still reaches the origin behind a CDN.
public static double OriginTbps(double totalTbps, double cacheHitRatio) => totalTbps * (1 - cacheHitRatio);
```

[Exercises.cs](code/Solutions/Exercises.cs)

0.75 Tbit/s.

</details>
