---
title: "06 · Проблемы с памятью"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 06-memory-problems
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, clr, memory-leaks, diagnostics, finalizers, garbage-collection]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 06 · Проблемы с памятью

🌐 **Русский** · [English](overview.en.md)

> Утечка в .NET — это не забытый объект, а забытая ссылка. Сборщик честно хранит всё, до чего можно дойти, даже если это никому не нужно.

## Коротко

Модуль о том, почему память растёт при работающем сборщике, как найти, кто держит объекты, и чем опасны финализаторы.

## Ключевые идеи

- Три частые причины: подписка на событие, кэш без предела, незакрытая регистрация.
- Вопрос всегда один: **какая цепочка ссылок** ведёт от корня к объекту.
- Ответ дают снимок кучи (`dotnet-gcdump`) и дамп (`dotnet-dump`, `gcroot`).
- Финализатор продлевает жизнь объекта и может встать в очередь за другими.
- Память процесса больше кучи: есть родная память.

## Минимальный пример

`app.cs`:

```csharp
var prices = new PriceList();
Console.WriteLine($"start: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) new Page(prices).Show();
Console.WriteLine($"1000 closed pages: {Megabytes()} MB");
for (var i = 0; i < 1000; i++) { using var page = new GoodPage(prices); page.Show(); }
Console.WriteLine($"1000 more with Dispose: {Megabytes()} MB");
Console.WriteLine($"the event remembers {prices.Listeners} pages");

static long Megabytes() => GC.GetTotalMemory(forceFullCollection: true) / 1024 / 1024;

class PriceList
{
    public event Action? Changed;
    public int Listeners => Changed?.GetInvocationList().Length ?? 0;
}
class Page
{
    private readonly byte[] _picture = new byte[50_000];
    public Page(PriceList prices) => prices.Changed += Refresh;
    public void Show() { }
    private void Refresh() => _picture[0]++;
}
sealed class GoodPage : IDisposable
{
    private readonly byte[] _picture = new byte[50_000];
    private readonly PriceList _prices;
    public GoodPage(PriceList prices) { _prices = prices; prices.Changed += Refresh; }
    public void Show() { }
    private void Refresh() => _picture[0]++;
    public void Dispose() => _prices.Changed -= Refresh;
}
```

```text
start: 0 MB
1000 closed pages: 47 MB
1000 more with Dispose: 47 MB
the event remembers 1000 pages
```

Страницы закрыты, но событие помнит каждую. Вторая тысяча отписалась и исчезла.

## Когда применять и когда нет

| Признак | Что делать |
|---|---|
| куча после полной сборки растёт часами | искать утечку |
| куча растёт и падает пилой | норма |
| процесс растёт, куча нет | родная память |
| разовый скачок | большой запрос, а не утечка |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | утечка в управляемом коде, события, кэши, поиск виновника |
| [2. Продвинутая теория](advanced.ru.md) | финализаторы, пул массивов, дырявая куча больших объектов |
| [3. Экспертная теория](expert.ru.md) | память вне кучи, слабые таблицы, порядок разбора, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 06-memory-problems level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 06-memory-problems level 6` |

## Связанные материалы

- [Сборщик мусора](../05-gc/overview.ru.md)
- [Потоки и пул потоков](../07-threads-and-thread-pool/overview.ru.md)
- [Делегаты и события](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
