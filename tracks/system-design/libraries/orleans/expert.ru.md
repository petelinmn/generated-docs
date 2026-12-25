---
title: "Orleans: экспертная теория"
lang: ru
track: system-design
kind: library
doc: expert
slug: orleans
part: 3
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-25
---

# Orleans: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Отказ silo

Здесь кластер из двух silo поднимается `TestCluster` из пакета `Microsoft.Orleans.TestingHost`, и silo с grain'ом останавливается:

```csharp
using Orleans.TestingHost;

var cluster = new TestClusterBuilder(2).Build();
await cluster.DeployAsync();
Console.WriteLine($"silos: {cluster.Silos.Count}");

var grain = cluster.GrainFactory.GetGrain<IHome>(7);
Console.WriteLine(await grain.Add());
Console.WriteLine(await grain.Add());

var before = await grain.Silo();
await cluster.StopSiloAsync(cluster.Silos.Single(s => s.SiloAddress.ToString() == before));
await cluster.WaitForLivenessToStabilizeAsync();

Console.WriteLine($"moved to another silo: {await grain.Silo() != before}");
Console.WriteLine(await grain.Add()); // the field is gone with the old silo
await cluster.StopAllSilosAsync();

public interface IHome : IGrainWithIntegerKey { Task<int> Add(); Task<string> Silo(); }

public sealed class Home(ILocalSiloDetails silo) : Grain, IHome
{
    private int _value;
    public Task<int> Add() => Task.FromResult(++_value);
    public Task<string> Silo() => Task.FromResult(silo.SiloAddress.ToString());
}
```

```text
silos: 2
1
2
moved to another silo: True
1
```

Ссылка на grain осталась рабочей, а активация появилась на другом silo. Содержимое полей пропало — всё важное должно быть записано в хранилище. Здесь показана штатная остановка; при аварии вызовы могут завершаться ошибками, пока кластер не признает silo мёртвым.

## Значения по умолчанию

```csharp
using var host = await Demo.Start();
var messaging = host.Services.GetRequiredService<IOptions<SiloMessagingOptions>>().Value;
var collection = host.Services.GetRequiredService<IOptions<GrainCollectionOptions>>().Value;
Console.WriteLine($"ResponseTimeout: {messaging.ResponseTimeout}");
Console.WriteLine($"CollectionAge: {collection.CollectionAge}");
Console.WriteLine($"CollectionQuantum: {collection.CollectionQuantum}");
await host.StopAsync();
```

```text
ResponseTimeout: 00:00:30
CollectionAge: 00:15:00
CollectionQuantum: 00:01:00
```

| Настройка | Смысл |
|---|---|
| `ResponseTimeout` | сколько вызывающий ждёт ответа; таймаут не отменяет работу grain'а |
| `CollectionAge` | сколько простоя до деактивации; вызовы таймера активностью не считаются |
| `CollectionQuantum` | как часто ищутся простаивающие активации |

## Планировщик grain'а

```csharp
using var host = await Demo.Start();
Console.WriteLine(await host.Grains().GetGrain<IWhere>(0).Check());
await host.StopAsync();

public interface IWhere : IGrainWithIntegerKey { Task<string> Check(); }

public sealed class Where : Grain, IWhere
{
    public async Task<string> Check()
    {
        var grainScheduler = TaskScheduler.Current;
        await Task.Delay(10);
        var plain = TaskScheduler.Current == grainScheduler;
        await Task.Delay(10).ConfigureAwait(false);
        var configured = TaskScheduler.Current == grainScheduler;
        return $"on the grain scheduler: after await {plain}, after ConfigureAwait(false) {configured}";
    }
}
```

```text
Program.cs: warning ORLEANS0014: ConfigureAwait in grain code must not use 'false' and must include ConfigureAwaitOptions.ContinueOnCapturedContext (https://aka.ms/orleans/diagnostics#orleans0014)
on the grain scheduler: after await True, after ConfigureAwait(false) False
```

Однопоточность обеспечивает собственный `TaskScheduler` активации. `ConfigureAwait(false)` уводит продолжение в пул потоков, и гарантия пропадает — анализатор предупреждает об этом. Блокирующие `.Result` и `Wait()` занимают поток silo и тоже недопустимы.

## Размещение и каталог grain'ов

| Стратегия | Где активируется |
|---|---|
| resource-optimized (по умолчанию с Orleans 9.2) | с учётом загрузки silo |
| `[RandomPlacement]` | случайный silo |
| `[PreferLocalPlacement]` | рядом с вызывающим, если возможно |
| `[HashBasedPlacement]` | по хэшу идентичности |
| `[ActivationCountBasedPlacement]` | где меньше активаций |

Где находится активация, помнит grain directory. Каталог по умолчанию согласован в конечном счёте (eventually consistent) и при нестабильности кластера допускает дубликаты активаций. Поэтому «ровно один экземпляр» — не гарантия: конфликтующую запись состояния ловит ETag (`InconsistentStateException`). Строго согласованный каталог включается `AddDistributedGrainDirectory()` и документирован как preview.

## Подвохи проектирования

- Один «глобальный» grain на всю систему становится узким местом: все запросы идут через него по очереди.
- Слишком мелкие grain'ы дают много сетевых вызовов на одну операцию.
- Таймаут не говорит, выполнилась ли операция: делайте команды идемпотентными.
- Запрос по многим grain'ам (поиск, отчёт) — задача для базы или проекции, а не для обхода акторов.
- Многошаговое изменение нескольких grain'ов не атомарно без транзакций Orleans или саги.
- `UseLocalhostClustering` — только для разработки; кластеру нужен общий провайдер членства.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Когда активируется grain?</summary>

При первом вызове, а не при `GetGrain`.

→ [основы](basics.ru.md#первый-grain)

</details>

<details><summary>2. Зачем `[Id(n)]`?</summary>

Устойчивый номер члена для сериализации и эволюции типа.

→ [основы](basics.ru.md#сериализация-и-копирование)

</details>

<details><summary>3. Что переживает деактивацию?</summary>

Только записанное в хранилище.

→ [основы](basics.ru.md#состояние-и-жизненный-цикл)

</details>

<details><summary>4. Нужен ли `lock` в обычном grain?</summary>

Нет: запросы идут по одному.

→ [продвинутая](advanced.ru.md#один-запрос-за-раз)

</details>

<details><summary>5. Почему `a → b → a` зависает?</summary>

`a` занят ожиданием `b`.

→ [продвинутая](advanced.ru.md#взаимная-блокировка-вызовов)

</details>

<details><summary>6. Чем напоминание отличается от таймера?</summary>

Оно долговечно и активирует grain.

→ [продвинутая](advanced.ru.md#таймеры-и-напоминания)

</details>

<details><summary>7. Гарантирована ли единственная активация?</summary>

Нет, при нестабильности возможны дубликаты.

→ [эксперт](expert.ru.md#размещение-и-каталог-grainов)

</details>

<details><summary>8. Почему один общий grain плох?</summary>

Он обрабатывает всё последовательно.

→ [эксперт](expert.ru.md#подвохи-проектирования)

</details>

<details><summary>9. Что происходит с активацией при исключении в методе?</summary>

Она остаётся, вместе с изменённым состоянием.

→ [основы](basics.ru.md#первый-grain)

</details>

<details><summary>10. Что делает `[StatelessWorker]`?</summary>

Разрешает несколько активаций на ключ.

→ [продвинутая](advanced.ru.md#stateless-workerы-и-фильтры)

</details>

<details><summary>11. Отменяет ли таймаут вызова работу grain'а?</summary>

Нет.

→ [эксперт](expert.ru.md#значения-по-умолчанию)

</details>

<details><summary>12. Почему нельзя `.Result` в grain?</summary>

Блокируется поток silo.

→ [эксперт](expert.ru.md#планировщик-grainа)

</details>


## Чек-лист code review

- [ ] Внутри grain нет блокирующих вызовов (`.Result`, `.Wait()`, `Thread.Sleep`).
- [ ] Нет циклов вызовов между grain'ами, ведущих к взаимной блокировке.
- [ ] Состояние записывается явно, а ошибка записи обрабатывается.
- [ ] Для действий, которые должны пережить деактивацию, используется напоминание, а не таймер.
- [ ] Повтор вызова после таймаута безопасен.
- [ ] Нет одного grain'а, через который проходит вся нагрузка.

## Связанные материалы

- [Квиз](quiz.ru.md)
- [06 · Репликация и партиционирование](../../modules/06-replication-and-partitioning/overview.ru.md)
- [08 · Сообщения и события](../../modules/08-messaging-and-events/overview.ru.md)
- [12 · Консенсус и координация](../../modules/12-consensus-and-coordination/overview.ru.md)
- [13 · Event sourcing и CQRS](../../modules/13-event-sourcing-and-cqrs/overview.ru.md)
- [async/await в C#](../../../csharp/modules/10-async-await/overview.ru.md)
- [Конкурентность в C#](../../../csharp/modules/18-concurrency/overview.ru.md)
- [YARP](../../libraries/yarp/overview.ru.md)

## Источники

- [Orleans overview](https://learn.microsoft.com/en-us/dotnet/orleans/overview)
- [Request scheduling](https://learn.microsoft.com/en-us/dotnet/orleans/grains/request-scheduling)
- [Grain persistence](https://learn.microsoft.com/en-us/dotnet/orleans/grains/grain-persistence)
- [Timers and reminders](https://learn.microsoft.com/en-us/dotnet/orleans/grains/timers-and-reminders)
- [Grain placement](https://learn.microsoft.com/en-us/dotnet/orleans/grains/grain-placement)
- [Grain directory](https://learn.microsoft.com/en-us/dotnet/orleans/host/grain-directory)
- [Activation collection](https://learn.microsoft.com/en-us/dotnet/orleans/host/configuration-guide/activation-collection)
