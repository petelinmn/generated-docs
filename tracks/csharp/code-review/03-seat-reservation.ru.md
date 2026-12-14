---
title: "03 · Бронирование мест с оплатой"
lang: ru
track: csharp
kind: code-review
doc: task
slug: 03-seat-reservation
part: 3
tags: [code-review]
versions: ".NET 11"
status: verified
updated: 2026-12-14
---


# 03 · Бронирование мест с оплатой 🔴

🌐 **Русский** · [English](03-seat-reservation.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

PR добавляет продажу билетов в веб-приложении с живым счётчиком мест.

- `ReservationService` — **singleton**, один на всё приложение.
- `ReserveAsync` бронирует места и списывает деньги. Возвращает `false`, если мест не хватает.
- Продать больше мест, чем есть, нельзя. За непроданные места нельзя брать деньги.
- Платёжный шлюз внешний: отвечает секунды, иногда отклоняет карту (бросает исключение).
- Мероприятия независимы: продажа на одно не должна тормозить другие.
- `AvailabilityView` создаётся на каждое подключение клиента и освобождается (`Dispose`), когда клиент отключается.
- `eventId` проверяет вызывающий код; `count` приходит из запроса пользователя как есть.

## Код

`SeatReservations.cs`:

```csharp
namespace Shop.Tickets;

public interface IPaymentGateway
{
    Task ChargeAsync(string cardToken, decimal amount, CancellationToken ct);
}

public sealed record SeatsChanged(int EventId, int FreeSeats);

public sealed class ReservationService(
    IPaymentGateway payments, IReadOnlyDictionary<int, int> freeSeats, decimal seatPrice)
{
    private readonly Dictionary<int, int> _freeSeats = new(freeSeats);
    private readonly SemaphoreSlim _lock = new(1, 1);

    public event EventHandler<SeatsChanged>? Changed;

    public async Task<bool> ReserveAsync(
        int eventId, int count, string cardToken, CancellationToken ct = default)
    {
        if (_freeSeats[eventId] < count)
        {
            return false;
        }

        await _lock.WaitAsync(ct);

        await payments.ChargeAsync(cardToken, count * seatPrice, ct);
        _freeSeats[eventId] -= count;
        var left = _freeSeats[eventId];

        _lock.Release();

        Changed?.Invoke(this, new SeatsChanged(eventId, left));
        return true;
    }
}

public sealed class AvailabilityView : IDisposable
{
    private readonly int _eventId;
    private bool _disposed;

    public AvailabilityView(ReservationService service, int eventId)
    {
        _eventId = eventId;
        service.Changed += OnChanged;
    }

    public int? FreeSeats { get; private set; }

    public void Dispose() => _disposed = true;

    private void OnChanged(object? sender, SeatsChanged change)
    {
        if (!_disposed && change.EventId == _eventId)
        {
            FreeSeats = change.FreeSeats;
        }
    }
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор. То же самое можно сделать в чате командой `/review-me csharp 03`: Claude сверит твои замечания с разбором.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**5 проблем:** 3 блокера и 2 важные. Ещё есть два места, которые выглядят подозрительно, но верны.

</details>

<details><summary>Проблема 1</summary>

**Строка 21 · блокер · проверка мест вне блокировки**

Проверка `_freeSeats[eventId] < count` и вычитание в строке 29 разделены ожиданием семафора и платежом. Два запроса на последнее место оба проходят проверку, оба платят, остаток становится −1.

Исправление: проверять и уменьшать остаток одним атомарным шагом под блокировкой.

**Комментарий к PR:** «Блокер: check-then-act. Два покупателя пройдут проверку на одно место».

</details>

<details><summary>Проблема 2</summary>

**Строки 21 и 28 · блокер · отрицательное количество**

`count` приходит от пользователя и не проверяется. При `count = -5` проверка мест проходит, шлюзу уходит сумма −5 × цена (то есть возврат денег), а свободных мест становится на 5 больше.

Исправление: `ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count)` в начале метода.

**Комментарий к PR:** «Блокер: отрицательный `count` — это возврат денег по запросу пользователя».

</details>

<details><summary>Проблема 3</summary>

**Строки 26–32 · блокер · семафор не освобождается при исключении**

`Release` не в `finally`. Первая же отклонённая карта или отмена платежа оставляет семафор занятым навсегда: все следующие покупки любых мероприятий зависают до перезапуска приложения.

Исправление: `await WaitAsync(ct); try { … } finally { Release(); }`. `WaitAsync` остаётся **перед** `try`: если он отменён, освобождать нечего.

**Комментарий к PR:** «Блокер: одно исключение из шлюза навсегда останавливает продажи. `Release` должен быть в `finally`».

</details>

<details><summary>Проблема 4</summary>

**Строка 28 · важно · платёж под общей блокировкой**

Один семафор на все мероприятия удерживается, пока отвечает шлюз. Вся продажа становится последовательной: при ответе за 2 секунды — не больше 30 покупок в минуту на всё приложение.

Исправление: под короткой блокировкой забронировать места, платить без блокировки, при ошибке вернуть места. Ждать внутри такой блокировки нечего, поэтому подходит обычный `lock` (`System.Threading.Lock`). Это же решает проблему с проверкой мест. Оговорка для реальной системы: таймаут не означает, что деньги не списаны, нужен ключ идемпотентности и сверка.

**Комментарий к PR:** «Платёж внутри блокировки: продажи идут по одной на всё приложение. Давай резервировать места, а платить вне блокировки».

</details>

<details><summary>Проблема 5</summary>

**Строки 47 и 52 · важно · утечка через событие**

Представление подписывается на событие singleton-сервиса и не отписывается. `Dispose` только выставляет флаг. Сервис держит ссылку на обработчик, а обработчик — на представление, поэтому GC не соберёт его, пока жив сервис. Память растёт с каждым подключением, и каждое событие обходит всё больше мёртвых подписчиков.

Исправление: сохранить сервис и в `Dispose` сделать `service.Changed -= OnChanged`.

**Комментарий к PR:** «`Dispose` не отписывается от события singleton-а: каждое подключение остаётся в памяти».

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

- **Строка 34.** `Changed?.Invoke(…)` не нужно переписывать с копированием в локальную переменную: оператор `?.` вычисляет левую часть один раз, и отписка из другого потока не приведёт к `NullReferenceException`.
- **Строка 13.** `new(freeSeats)` копирует словарь. Это не лишняя работа: сервис меняет остатки и не должен менять коллекцию вызывающего кода.

</details>

<details><summary>Замечания вне счёта</summary>

Если нашёл это — засчитывай, проблема настоящая: в строке 34 исключение любого подписчика вылетает из `ReserveAsync` уже после списания денег. Клиент решит, что покупка не прошла, и повторит её. Уведомления не должны влиять на результат операции. Кроме того, при одновременных покупках события могут прийти в другом порядке, и счётчик покажет старое значение.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/Fixed/SeatReservations.cs](code/Fixed/SeatReservations.cs), [code/Tests/SeatTests.cs](code/Tests/SeatTests.cs).

```bash
cd tracks/csharp/code-review/code
dotnet test --filter "FullyQualifiedName~SeatTests"
```

</details>

<details><summary>Связанные материалы</summary>

- [18 · Многопоточность](../modules/18-concurrency/overview.ru.md)
- [18a · Примитивы синхронизации](../modules/18a-synchronization-primitives/overview.ru.md)
- [09 · Делегаты, события, лямбды](../modules/09-delegates-events-lambdas/overview.ru.md)
- [12 · Память и GC](../modules/12-memory-and-gc/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [Thread-safe delegate invocation](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/null-safety/null-operators)
- [SemaphoreSlim](https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim)
- [Lock](https://learn.microsoft.com/en-us/dotnet/api/system.threading.lock)

</details>
