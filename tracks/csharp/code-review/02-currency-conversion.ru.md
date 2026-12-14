---
title: "02 · Конвертация платежей по курсу"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 02-currency-conversion
part: 2
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 02 · Конвертация платежей по курсу 🟡

🌐 **Русский** · [English](02-currency-conversion.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Отчётность должна пересчитывать платежи в одну валюту. PR добавляет сервис курсов.

- Курс берётся из внешнего HTTP API: `GET rates/{from}/{to}` отвечает `{"rate": 1.08}`.
- Курс кэшируется на 10 минут.
- Сервис зарегистрирован как **singleton**, им пользуются параллельные запросы.
- `ConvertAllAsync` возвращает суммы в том же порядке, что и платежи.
- Ошибка API должна дойти до вызывающего кода и не должна попадать в кэш.
- Отмена через `CancellationToken` прерывает ожидание.
- `HttpClient` живёт всё время работы приложения и настроен при старте (`PooledConnectionLifetime`, `BaseAddress`). Коды валют — три буквы ISO 4217, их проверяет вызывающий код.

## Код

`RateService.cs`:

```csharp
using System.Net.Http.Json;

namespace Shop.Billing;

public sealed record Payment(string Currency, decimal Amount);

public sealed record RateResponse(decimal Rate);

public sealed class RateService(HttpClient http, TimeProvider time)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(10);

    private readonly Dictionary<string, (decimal Rate, DateTimeOffset LoadedAt)> _cache = new();

    public async Task<decimal> GetRateAsync(string from, string to, CancellationToken ct = default)
    {
        var key = from + to;

        if (_cache.TryGetValue(key, out var cached) && time.GetUtcNow() - cached.LoadedAt < Lifetime)
        {
            return cached.Rate;
        }

        var response = await http.GetAsync($"rates/{from}/{to}");
        var body = await response.Content.ReadFromJsonAsync<RateResponse>(ct);

        _cache[key] = (body!.Rate, time.GetUtcNow());
        return body.Rate;
    }

    public async Task<IReadOnlyList<decimal>> ConvertAllAsync(
        IEnumerable<Payment> payments, string to, CancellationToken ct = default)
    {
        var results = new List<decimal>();

        payments.ToList().ForEach(async payment =>
        {
            var rate = await GetRateAsync(payment.Currency, to, ct);
            results.Add(payment.Amount * rate);
        });

        return results;
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор. То же самое можно сделать в чате командой `/review-me csharp 02`: Claude сверит твои замечания с разбором.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 3 блокера и 1 важная. Ещё есть три места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 13 · блокер · `Dictionary` в singleton-сервисе**

`Dictionary<TKey,TValue>` не поддерживает одновременную запись из нескольких потоков. Под нагрузкой .NET может обнаружить это и выбросить `InvalidOperationException: Operations that change non-concurrent collections must have exclusive access…` — такое исключение получается при 500 параллельных запросах разных курсов. А может и молча вернуть неверные данные.

Гонка не воспроизводится гарантированно, поэтому теста на этот пункт нет.

Исправление: `ConcurrentDictionary<TKey,TValue>`.

**Комментарий к PR:** «Сервис singleton, а кэш — обычный `Dictionary`. Нужен `ConcurrentDictionary`».

</details>

<details><summary>Проблема 2</summary>

**Строка 24 · важно · токен не передан в запрос**

`ct` передан в чтение тела, но не в `GetAsync`. Пока сервер не ответил, отмена не действует: вызывающий код ждёт до ответа или до `HttpClient.Timeout` (по умолчанию 100 секунд).

Исправление: передать `ct` в запрос.

**Комментарий к PR:** «`GetAsync` вызван без `ct`: отмена не прервёт ожидание ответа».

</details>

<details><summary>Проблема 3</summary>

**Строки 24–27 · блокер · ошибка API превращается в курс 0 и кэшируется**

Статус ответа не проверяется. Ответ 503 с телом `{"error":"unavailable"}` разбирается без ошибок: поля `rate` нет, параметр записи получает значение по умолчанию — 0. Этот ноль кэшируется на 10 минут, и все суммы по этой паре становятся нулевыми.

Исправление: `GetFromJsonAsync` (бросает `HttpRequestException` на неуспешный статус) или `response.EnsureSuccessStatusCode()`. Строже — ещё проверить, что курс положительный.

**Комментарий к PR:** «Блокер: при 503 мы получим `Rate = 0` и закэшируем его. Нужна проверка статуса».

</details>

<details><summary>Проблема 4</summary>

**Строки 36–40 · блокер · `async`-лямбда в `ForEach`**

`List<T>.ForEach` принимает `Action<T>`, поэтому лямбда становится `async void`. Её никто не ждёт: метод возвращает список раньше, чем придут курсы, — пустой или заполненный частично. Порядок не соблюдается, `results.Add` может вызываться из нескольких потоков, а исключение из `async void` вызывающий код не перехватит: без обработчика оно завершает процесс.

Исправление: `await Task.WhenAll(payments.Select(async p => …))` — результаты идут в порядке исходной последовательности. Для больших пачек число параллельных запросов стоит ограничить (`Parallel.ForEachAsync` или `SemaphoreSlim`).

**Комментарий к PR:** «Блокер: `ForEach` не ждёт асинхронную лямбду, метод вернёт неполный список. Нужен `Task.WhenAll`».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 9.** `HttpClient` получен извне и не освобождается в сервисе. Так и нужно: сервис им не владеет.
- **Строка 17.** Ключ `from + to` без разделителя. Коды всегда из трёх букв и проверены вызывающим кодом, поэтому две разные пары не дадут один ключ.
- **Нет `ConfigureAwait(false)`.** В коде приложения без контекста синхронизации (ASP.NET Core) он не нужен. В библиотеке общего назначения замечание было бы уместным.

</details>

<details><summary>Замечания вне счёта</summary>

Кэш не защищает от одновременных промахов: сто платежей в одной валюте при пустом кэше отправят сто одинаковых запросов. После перехода на `Task.WhenAll` это становится заметно. Требования этого не запрещают, но написать стоит; решение — кэшировать `Lazy<Task<decimal>>` или взять `HybridCache`. Ещё: `HttpResponseMessage` из строки 24 не освобождается.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/RateService.cs](code/Fixed/RateService.cs), [code/Tests/RateTests.cs](code/Tests/RateTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~RateTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [10 · Async/await](../modules/10-async-await/overview.ru.md)
- [Кэширование](../recipes/caching/overview.ru.md)
- [Устойчивый HttpClient](../recipes/http-client-resilience/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [`Dictionary<TKey,TValue>: Thread Safety`](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2)
- [HttpClient.Timeout](https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.timeout)
- [async](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/async)
- [System.Text.Json: required properties](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/required-properties)

</details>
