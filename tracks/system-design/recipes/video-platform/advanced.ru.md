---
title: "Видеохостинг: продвинутая теория"
lang: ru
track: system-design
kind: recipe
doc: advanced
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-25
---

# Видеохостинг: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Схема

```mermaid
flowchart LR
  U["uploader"] -- "signed URL" --> S[("source storage")]
  S --> Q["job queue"]
  Q --> W["transcoding workers"]
  W --> O[("segments")]
  O --> C["CDN"]
  C --> V["viewer"]
  W --> M[("metadata")]
```

## Адаптивный битрейт

Плеер получает список качеств и выбирает по скорости сети и запасу буфера:

```csharp
public static class Player
{
    // Keep a safety margin; with a nearly empty buffer take the lowest quality.
    public static Rendition Choose(
        IReadOnlyList<Rendition> ladder, double measuredKbps, TimeSpan buffered, double margin = 0.8)
    {
        var byRate = ladder.OrderBy(r => r.Kbps).ToList();
        if (buffered < TimeSpan.FromSeconds(4)) return byRate[0];
        return byRate.LastOrDefault(r => r.Kbps <= measuredKbps * margin) ?? byRate[0];
    }
}
```

[Ex02_Adaptive.cs](code/Examples/Ex02_Adaptive.cs)

Это упрощённое правило; настоящие плееры сглаживают измерения, чтобы качество не прыгало.

## Счётчик просмотров

```csharp
public sealed class ViewCounter
{
    private ConcurrentDictionary<string, long> _current = new();
    private readonly ReaderWriterLockSlim _swap = new();

    public void View(string videoId)
    {
        _swap.EnterReadLock();                 // many writers at once
        try { _current.AddOrUpdate(videoId, 1, (_, n) => n + 1); }
        finally { _swap.ExitReadLock(); }
    }

    // One write per video per interval instead of one per view.
    // The price: counts still in memory are lost if the process dies.
    public IReadOnlyDictionary<string, long> Drain()
    {
        _swap.EnterWriteLock();
        try
        {
            var batch = _current;
            _current = new();
            return batch;
        }
        finally { _swap.ExitWriteLock(); }
    }
}
```

[Ex03_ViewCounter.cs](code/Examples/Ex03_ViewCounter.cs)

Точность меняют на нагрузку: теряется то, что не успели сбросить.

## Списки воспроизведения HLS

Плеер начинает не с видео, а со списка. Главный список (master playlist) перечисляет качества, у каждого качества свой список сегментов:

```csharp
public sealed record Variant(string Name, int PeakBitsPerSecond, int Width, int Height);

public static class HlsPlaylists
{
    // The entry point of the player: one line per quality.
    public static string Master(IEnumerable<Variant> variants)
    {
        var text = new StringBuilder("#EXTM3U
");
        foreach (var v in variants.OrderBy(v => v.PeakBitsPerSecond))
            text.Append(CultureInfo.InvariantCulture,
                    $"#EXT-X-STREAM-INF:BANDWIDTH={v.PeakBitsPerSecond},RESOLUTION={v.Width}x{v.Height}
")
                .Append($"{v.Name}/index.m3u8
");
        return text.ToString();
    }

    // The segments of one quality. ENDLIST says that no more will appear.
    public static string Media(IReadOnlyList<double> segmentSeconds)
    {
        var text = new StringBuilder("#EXTM3U
#EXT-X-VERSION:3
#EXT-X-PLAYLIST-TYPE:VOD
");
        text.Append(CultureInfo.InvariantCulture,
            $"#EXT-X-TARGETDURATION:{(int)Math.Ceiling(segmentSeconds.Max())}
");
        for (var i = 0; i < segmentSeconds.Count; i++)
            text.Append(CultureInfo.InvariantCulture, $"#EXTINF:{segmentSeconds[i]:0.000},
{i}.ts
");
        return text.Append("#EXT-X-ENDLIST
").ToString();
    }
}
```

[Ex04_Playlists.cs](code/Examples/Ex04_Playlists.cs)

`BANDWIDTH` — пиковый битрейт качества в битах в секунду: по нему плеер решает, потянет ли сеть. `CultureInfo.InvariantCulture` обязателен: на сервере с русской культурой длительность записалась бы как `2,500`, а запятая в `#EXTINF` отделяет название.

Плеер переключает качество на границе сегментов, поэтому все качества режут в одних и тех же местах, и каждый сегмент начинается с ключевого кадра.

## Что и как кэшировать

| Файл | Меняется | Заголовок |
|---|---|---|
| сегмент | никогда (новая обработка — новый путь) | `Cache-Control: public, max-age=31536000, immutable` |
| список готового видео | редко: добавилось качество | короткий срок, например `max-age=60` |
| список прямой трансляции | каждый сегмент | секунды |

Путь с версией (`/v42/720p/0.ts`) избавляет от сброса кэша: исправленное видео получает новые адреса.

## Загрузка и защита конвейера

- Клиент загружает частями по подписанным ссылкам и может продолжить с места обрыва, см. [файловое хранилище](../file-storage/overview.ru.md).
- Тип проверяют по содержимому, а не по расширению; ограничивают размер и длительность.
- Перекодировщик разбирает чужие файлы сложных форматов: он работает в изолированном контейнере без доступа к сети и секретам, с лимитами времени и памяти.
- Воркер берёт задание во временную аренду и продлевает её: если он умер, задание получит другой.

## Частые ошибки

- ❌ Обновлять строку в базе на каждый просмотр.
- ❌ Не ограничивать размер и тип загружаемого.
- ❌ Считать загруженный файл безопасным без проверки.

## Источники

- [RFC 8216: HTTP Live Streaming](https://www.rfc-editor.org/rfc/rfc8216)
- [Content Delivery Network](https://learn.microsoft.com/azure/architecture/best-practices/cdn)
- [HTTP Live Streaming: playlist tags (RFC 8216)](https://www.rfc-editor.org/rfc/rfc8216#section-4.3)
