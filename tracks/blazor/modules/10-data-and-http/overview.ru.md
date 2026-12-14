---
title: "Blazor: данные и HTTP"
lang: ru
track: blazor
kind: module
doc: overview
slug: 10-data-and-http
part: 2
levels: [1, 2, 3, 4, 5]
tags: [blazor, http-client, streaming-rendering, cancellation, data-loading]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: данные и HTTP

🌐 **Русский** · [English](overview.en.md)

## Коротко

Экран с данными имеет четыре состояния: загрузка, ошибка, пусто и данные. Сервер может читать источник напрямую, браузерный клиент — только по HTTP, а общий интерфейс позволяет компоненту не знать разницы.

## Ключевые идеи

- Типизированный `HttpClient` за интерфейсом.
- `404` — это ответ, а не исключение.
- Отмена запроса при уходе со страницы и новом вводе.
- `[StreamRendering]` показывает заглушку, пока данные грузятся на сервере.
- Ошибки валидации API приходят как `ValidationProblemDetails`.

## Минимальный пример

```razor
@inject IProductSource Source

@code {
    private Product[]? products;

    protected override async Task OnInitializedAsync() =>
        products = await Source.ListAsync("", CancellationToken.None);
}
```

## Когда применять, а когда нет

- ✅ Интерфейс источника данных, если компонент живёт и на сервере, и в браузере.
- ✅ Прямой доступ к данным на сервере без лишнего HTTP.
- ❌ Строка подключения в WebAssembly.
- ❌ `new HttpClient()` в компоненте.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | клиент, четыре состояния |
| [2. Продвинутая теория](advanced.ru.md) | поиск с отменой, потоковая отрисовка |
| [3. Экспертная теория](expert.ru.md) | сервер и браузер, EF Core, подвохи |
| [4. Квиз](quiz.ru.md) и [упражнения](exercises.ru.md) | 10 вопросов и 3 задачи |
| [5. Запускаемые примеры](code/Examples/) | компоненты, сервер и [решения](code/Solutions/) |
| 6. Тесты | `/learn blazor 10 level 6` |

## Связанные материалы

- Пререквизиты: [09 · DI и состояние](../09-dependency-injection-and-state/overview.ru.md)
- Дальше: [11 · JavaScript interop](../11-js-interop/overview.ru.md)
- [Устойчивость HTTP-клиента](../../../csharp/recipes/http-client-resilience/overview.ru.md), [EF Core](../../../csharp/modules/15-ef-core/overview.ru.md)
- [TanStack Query](../../../react/overview.ru.md)
