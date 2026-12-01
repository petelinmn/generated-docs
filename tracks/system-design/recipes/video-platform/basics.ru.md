---
title: "Видеохостинг: базовая теория"
lang: ru
track: system-design
kind: recipe
doc: basics
slug: video-platform
part: 3
tags: [video,transcoding,adaptive-streaming,cdn,queue,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Видеохостинг: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [сообщения](../../modules/08-messaging-and-events/basics.ru.md), [файловое хранилище](../file-storage/basics.ru.md) · **Время:** ~2 ч

## 1. Требования

**Функциональные:** загрузить видео; подготовить его в нескольких качествах; смотреть с любого устройства; считать просмотры.

**Нефункциональные:** воспроизведение начинается быстро и не прерывается; обработка может занимать минуты; загруженное не теряется.

**Не делаем:** прямые трансляции и рекомендации.

## 2. Оценки

Допущения: 5 млн одновременных зрителей со средним битрейтом 3 Мбит/с → 5 млн × 3 Мбит/с = **15 Тбит/с** исходящего трафика. С одного центра это не отдать: раздачу берёт на себя CDN.

## 3. API

| Запрос | Назначение |
|---|---|
| `POST /videos` | получить ссылку для загрузки прямо в хранилище |
| `POST /videos/{id}/complete` | начать обработку |
| `GET /videos/{id}` | статус и адрес списка воспроизведения |

## 4. Данные

Метаданные в базе; исходники и готовые сегменты в объектном хранилище.

## 5. Конвейер обработки

Видео режут на сегменты и перекодируют их независимо и параллельно:

```csharp
public sealed class TranscodingPlan
{
    private readonly Lock _gate = new();
    private readonly HashSet<Job> _pending;
    private readonly HashSet<string> _qualities;
    private readonly int _segments;

    public TranscodingPlan(string videoId, int segments, params string[] qualities)
    {
        _segments = segments;
        _qualities = [.. qualities];
        _pending = (from s in Enumerable.Range(0, segments)
                    from q in qualities
                    select new Job(videoId, s, q)).ToHashSet();
    }

    public int Remaining
    {
        get { lock (_gate) return _pending.Count; }
    }

    // A queue may deliver a job twice: completing it again changes nothing.
    public bool Complete(Job job)
    {
        lock (_gate) return _pending.Remove(job);
    }

    // A quality can be published as soon as all of its segments are ready.
    public IReadOnlyList<string> Playable()
    {
        lock (_gate)
            return _qualities.Where(q => !_pending.Any(j => j.Quality == q)).Order().ToList();
    }

    public int Segments => _segments;
}
```

[Ex01_Pipeline.cs](code/Examples/Ex01_Pipeline.cs)

- Задание маленькое: сбой повторяет только его.
- Повторная доставка из очереди безвредна.
- Низкое качество можно открыть раньше высокого.

## Ошибки новичка

- ❌ Перекодировать в запросе загрузки.
- ❌ Одно задание на весь фильм.
- ❌ Раздавать файлы серверами приложения.

## Связанные материалы

- [Файловое хранилище](../file-storage/overview.ru.md)

## Источники

- [Pipes and Filters pattern](https://learn.microsoft.com/azure/architecture/patterns/pipes-and-filters)
