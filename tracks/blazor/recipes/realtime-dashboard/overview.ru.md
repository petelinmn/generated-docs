---
title: "Рецепт: панель реального времени"
lang: ru
track: blazor
kind: recipe
doc: overview
slug: realtime-dashboard
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Рецепт: панель реального времени

🌐 **Русский** · [English](overview.en.md)

## Коротко

Страница, которая сама обновляется, когда фоновый сервис получает новые данные. В Blazor Server для этого не нужен отдельный хаб: компонент подписывается на объект-источник, а изменения разметки уходят в браузер по уже открытому соединению.

## Ключевые идеи

- Источник — singleton, производитель — `BackgroundService`.
- Обновление из чужого потока идёт через `InvokeAsync`.
- Подписку снимают в `Dispose`.
- Частоту перерисовки ограничивают: экрану не нужны сотни кадров в секунду.

## Минимальный пример

```razor
@implements IDisposable
@inject Ex01_MetricsFeed Feed

<p>@value</p>

@code {
    private double value;

    protected override void OnInitialized() => Feed.Published += OnSample;

    private void OnSample(Sample sample) =>
        _ = InvokeAsync(() => { value = sample.Value; StateHasChanged(); });

    public void Dispose() => Feed.Published -= OnSample;
}
```

## Когда применять, а когда нет

- ✅ Мониторинг, статусы заданий, биржевые и операционные панели.
- ✅ Данные возникают на сервере и интересны открытым страницам.
- ❌ Данные меняются раз в час: достаточно кнопки или таймера.
- ❌ Клиент на WebAssembly: у него нет доступа к серверным объектам, нужен SignalR или другой канал.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | источник, производитель, подписка |
| [2. Продвинутая теория](advanced.ru.md) | поток с ограничением частоты и график |
| [3. Экспертная теория](expert.ru.md) | масштабирование и подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | приложение и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor realtime-dashboard level 6` |

## Связанные материалы

- [05 · Жизненный цикл](../../modules/05-lifecycle/overview.ru.md)
- [17 · Interactive Server изнутри](../../modules/17-interactive-server-in-depth/overview.ru.md)
- [15 · Производительность рендеринга](../../modules/15-rendering-performance/overview.ru.md)
