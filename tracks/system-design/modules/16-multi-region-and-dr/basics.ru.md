---
title: "Мультирегиональность и аварийное восстановление: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 16-multi-region-and-dr
part: 3
tags: [system-design, disaster-recovery, rpo, rto, multi-region, failover, backup, point-in-time-recovery]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Мультирегиональность и аварийное восстановление: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [06 · Репликация и партиционирование](../06-replication-and-partitioning/basics.ru.md), [01 · Процесс проектирования](../01-design-process/basics.ru.md) (доступность) · **Время:** ~2 ч

## О чём этот модуль

Всё, что строилось до сих пор, переживало отказ узла или зоны доступности. Но целый **регион** (группа дата-центров одного облачного провайдера в одной географической области) тоже может отказать: из-за сбоя сети, ошибки конфигурации провайдера или стихийного бедствия. Ещё хуже беда, которая не зависит от инфраструктуры: кто-то по ошибке удалил таблицу, и репликация исправно удалила её везде ([модуль 06](../06-replication-and-partitioning/basics.ru.md)). **Аварийное восстановление** (disaster recovery, DR) — подготовленные заранее меры и процедуры, которые возвращают систему к работе после таких событий.

Резервные копии есть почти у всех, а проверенный план восстановления — не у всех: в аварии выясняется, что копия неполная, а восстановление занимает сутки. Модуль отвечает на вопросы:

1. **Сколько данных можно потерять и как долго можно не работать** (RPO и RTO).
2. **Какие бывают стратегии DR** и как выбрать между ними по цене и скорости.
3. **Как рассчитать потери и простой** на простой модели.
4. **Чем резервная копия отличается от реплики** и что такое восстановление на момент времени.

После модуля можно сформулировать требования к восстановлению, выбрать стратегию под них, оценить потери при отказе региона и объяснить, почему реплика не заменяет резервную копию. Следующий шаг — [разбор задач проектирования](../17-design-case-studies/basics.ru.md), где все модули применяются вместе.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o recovery
cd recovery
```

Файлы `Ex01_Recovery.cs` и `Ex02_Failover.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Дополнительные пакеты не нужны. Сквозной пример — заказы интернет-магазина: основной регион `eu`, резервный `us`.

## RPO и RTO

Аналогия: запасной выход в здании. Надо решить, сколько секунд на эвакуацию допустимо и сколько вещей можно оставить внутри. Для данных те же два числа:

- **RPO** (recovery point objective) — максимально допустимая потеря данных, измеренная во времени: «потерять можно не больше пяти минут записей».
- **RTO** (recovery time objective) — максимально допустимое время восстановления работы: «простой не дольше 15 минут».

```mermaid
flowchart LR
    A["Последняя копия<br/>данных в резерве"] -- "потеря = RPO" --> B["Отказ"]
    B -- "простой = RTO" --> C["Работа восстановлена"]
```

RPO определяется тем, как данные попадают в резервный регион. При синхронной репликации записи подтверждаются только после доставки в оба региона: потерь нет, но каждая запись ждёт межрегиональную задержку, а при недоступности второго региона запись невозможна ([CAP, модуль 07](../07-consistency-and-cap/basics.ru.md)). При асинхронной записи подтверждаются сразу, и при отказе основного региона не доехавшие записи теряются. Файл `Ex01_Recovery.cs` моделирует эту потерю и простой:

```csharp
// Example: data loss (RPO) and downtime (RTO) of a failover, and why replicas are not backups.
// Module: system-design/16-multi-region-and-dr (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Recovery"
namespace MultiRegion.Examples;

public sealed record Write(TimeSpan At, string Key, string? Value); // a null value is a delete

public static class Recovery
{
    // Writes younger than the replication lag have not reached the other region yet.
    public static IReadOnlyList<Write> LostOnFailover(IEnumerable<Write> writes, TimeSpan failureAt, TimeSpan lag) =>
        [.. writes.Where(w => w.At <= failureAt && w.At > failureAt - lag)];

    public static TimeSpan Downtime(TimeSpan detect, TimeSpan decide, TimeSpan promote, TimeSpan redirect) =>
        detect + decide + promote + redirect;

    // Replays a log up to a moment: a replica follows deletes, point-in-time recovery stops before them.
    public static Dictionary<string, string> StateAt(IEnumerable<Write> log, TimeSpan moment)
    {
        var state = new Dictionary<string, string>();
        foreach (Write w in log.Where(w => w.At <= moment).OrderBy(w => w.At))
            if (w.Value is null) state.Remove(w.Key);
            else state[w.Key] = w.Value;
        return state;
    }
}
```

`Write` — запись с моментом времени, ключом и значением (`null` означает удаление). `LostOnFailover` возвращает записи, моложе задержки репликации: до реплики они не успели дойти. `Downtime` суммирует этапы простоя. Начало `Program.cs`:

```csharp
using MultiRegion.Examples;

static TimeSpan S(int s) => TimeSpan.FromSeconds(s);
static TimeSpan M(int m) => TimeSpan.FromMinutes(m);

// 1. RPO: what an asynchronous replica has not received when the primary dies.
var writes = Enumerable.Range(1, 10).Select(i => new Write(S(i * 10), $"order-{i}", "paid")).ToList();
var lost = Recovery.LostOnFailover(writes, failureAt: S(100), lag: S(25));
Console.WriteLine($"lost writes: {string.Join(", ", lost.Select(w => w.Key))}");
Console.WriteLine($"lost with a zero lag: {Recovery.LostOnFailover(writes, S(100), TimeSpan.Zero).Count}");

// 2. RTO is a sum of steps.
TimeSpan rto = Recovery.Downtime(detect: M(1), decide: M(10), promote: M(3), redirect: M(1));
Console.WriteLine($"downtime: {rto.TotalMinutes} min");
Console.WriteLine($"downtime with an automatic decision (30 s): {Recovery.Downtime(M(1), S(30), M(3), M(1)).TotalMinutes} min");
```

```text
lost writes: order-8, order-9, order-10
lost with a zero lag: 0
downtime: 15 min
downtime with an automatic decision (30 s): 5.5 min
```

Разбор. Десять заказов поступали каждые 10 секунд; регион отказал на 100-й секунде, а реплика отставала на 25 секунд. До реплики не дошли записи за последние 25 секунд (на 80, 90 и 100-й секунде): это `order-8`, `order-9` и `order-10`, и такой RPO составляет 25 секунд. При нулевом отставании (синхронная репликация) потерь нет. Простой складывается из обнаружения (1 минута), решения людей (10), повышения реплики до основной (3) и перенаправления клиентов (1): 15 минут, и больше всего занимает решение. Если решение принимает автоматика за 30 секунд, простой падает до 5,5 минуты: RTO сокращают прежде всего за счёт автоматизации, а не более быстрых серверов.

## Стратегии

Чем быстрее нужно восстановиться и чем меньше терять, тем дороже держать резерв. Типовые стратегии, от дешёвой к дорогой:

| Стратегия | Что работает в резервном регионе | Цена и скорость |
|---|---|---|
| Backup and restore | только копии данных | дешевле всего, восстанавливаться дольше (часы) |
| Pilot light | данные реплицируются, приложения выключены | нужно включить и расширить |
| Warm standby | уменьшенная, но рабочая копия | нужно только расширить |
| Multi-site active/active | все регионы обслуживают трафик | дороже и сложнее всего, восстановление почти мгновенное |

Конкретные RPO и RTO зависят от системы и конфигурации: их измеряют на учениях, а не берут из таблицы. Выбор определяется требованиями: сервису, который может простоять сутки, достаточно backup and restore, а платёжному шлюзу нужен active-active. Требования задают отдельно по критичности функций: поиск по каталогу и приём платежей не нуждаются в одном и том же RTO. Подробнее о failover и failback, о том, кто принимает решение о переключении, и об active-active — в [продвинутой теории](advanced.ru.md#failover-и-failback).

## Автоматическое переключение

Чтобы сократить RTO, обнаружение сбоя и переключение автоматизируют. Но автоматика не должна переключаться из-за одного неудачного опроса, иначе будет «болтаться» (flapping): трафик перебрасывает туда-сюда при кратковременных сбоях, а каждое переключение стоит дорого. Поэтому вводят пороги: переключаться только после нескольких неудач подряд, а возвращаться после более длинной серии успехов. Файл `Ex02_Failover.cs`:

```csharp
// Example: failover with thresholds, so one bad probe does not move the traffic.
// Module: system-design/16-multi-region-and-dr (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Failover"
namespace MultiRegion.Examples;

// Not thread-safe: one health checker feeds it.
public sealed class FailoverController(string primary, string secondary, int failAfter, int recoverAfter)
{
    private int _failures, _successes;

    private readonly string _primary = primary;

    public string Active { get; private set; } = primary;

    public void Probe(bool primaryHealthy)
    {
        (_successes, _failures) = primaryHealthy ? (_successes + 1, 0) : (0, _failures + 1);

        if (Active == _primary && _failures >= failAfter) Active = secondary;
        // Returning needs a longer streak: flapping is worse than staying on the secondary.
        else if (Active == secondary && _successes >= recoverAfter) Active = _primary;
    }
}
```

Метод `Probe` получает результат очередной проверки здоровья основного региона. Счётчики считают подряд идущие неудачи и успехи, а возврат требует более длинной серии (`recoverAfter`). Продолжение `Program.cs`:

```csharp
// 3. Failover with thresholds: one bad probe does not move the traffic.
var controller = new FailoverController("eu", "us", failAfter: 3, recoverAfter: 5);
foreach (bool healthy in new[] { true, false, true, false, false, false })
{
    controller.Probe(healthy);
    Console.WriteLine($"probe {(healthy ? "ok  " : "fail")} -> active {controller.Active}");
}
for (int i = 0; i < 4; i++) controller.Probe(true);
Console.WriteLine($"after 4 good probes: {controller.Active}");
controller.Probe(true);
Console.WriteLine($"after 5 good probes: {controller.Active}");
```

```text
probe ok   -> active eu
probe fail -> active eu
probe ok   -> active eu
probe fail -> active eu
probe fail -> active eu
probe fail -> active us
after 4 good probes: us
after 5 good probes: eu
```

Разбор. Первая неудача одиночная: следом идёт успех, счётчик сбрасывается, и трафик остаётся в `eu`. Три неудачи подряд (строки 4–6) переключают трафик в `us`. Возврат требует пяти успехов подряд: после четырёх активным остаётся `us`, после пятого — `eu`. Асимметрия порогов защищает от «болтанки»: основной регион, который только что падал, вернётся не сразу. Эти числа настраивают под систему.

## Реплика не заменяет копию

Реплика повторяет все изменения основной базы, в том числе ошибочные: случайное `DELETE`, вредоносное шифрование данных или баг, который портит записи, реплицируются так же исправно, как всё остальное. От таких бед защищает **резервная копия** (backup) с **восстановлением на момент времени** (point-in-time recovery, PITR): база хранит журнал изменений, и состояние можно собрать на любой момент до ошибки. Продолжение `Program.cs` показывает это на журнале из трёх записей:

```csharp
// 4. A replica copies a delete; point-in-time recovery stops before it.
var log = new List<Write>
{
    new(S(10), "orders", "1000 rows"),
    new(S(20), "customers", "500 rows"),
    new(S(30), "orders", null), // somebody ran DELETE by mistake
};
Console.WriteLine($"replica state: {string.Join(", ", Recovery.StateAt(log, S(60)).Keys)}");
Console.WriteLine($"restored to second 25: {string.Join(", ", Recovery.StateAt(log, S(25)).Keys)}");
```

```text
replica state: customers
restored to second 25: orders, customers
```

Разбор. На 30-й секунде таблица `orders` удалена по ошибке. Состояние реплики на 60-й секунде повторило удаление: осталась только `customers`. Восстановление на 25-ю секунду, до ошибки, возвращает обе таблицы. Метод `StateAt` проигрывает журнал до выбранного момента и поэтому годится и для реплики (момент «сейчас»), и для PITR (момент до ошибки). Реплика защищает от отказа оборудования и региона, копия с PITR — от ошибок людей и программ; нужны обе, причём копии хранят отдельно: в другом регионе и в другой учётной записи, с защитой от удаления, и регулярно проверяют, что из них можно развернуть систему.

## Когда использовать

| Ситуация | Что выбрать |
|---|---|
| Сервис может простоять сутки, потеря дня данных допустима | backup and restore в другом регионе |
| Нужно вернуться за час, потеря минут допустима | pilot light или warm standby с асинхронной репликацией |
| Простой в минуты недопустим, потери недопустимы | active-active с синхронной или конфликтоустойчивой репликацией |
| Защита от ошибок людей, вредоносных изменений | резервные копии с PITR, отдельные от реплики |
| Малый продукт, одна команда, один регион | автоматические копии у провайдера и регулярная проверка восстановления |
| Требования к хранению данных в стране | выбрать регионы с учётом законов, а не только задержки |

| Критерий | Backup and restore | Pilot light | Warm standby | Active-active |
|---|---|---|---|---|
| Цена резерва | низкая | низкая–средняя | средняя | высокая |
| RTO | часы | десятки минут | минуты | близко к нулю |
| RPO | время с последней копии | отставание репликации | отставание репликации | близко к нулю или конфликты |
| Сложность | низкая | средняя | средняя | высокая |
| Что в резерве работает | копии | данные | уменьшенное приложение | всё |

Аналоги: репликация в [PostgreSQL](../../../postgresql/overview.ru.md) и георепликация в [облаке](../../../cloud/overview.ru.md) реализуют те же идеи; для собственных кластеров — [Kubernetes](../../../kubernetes/overview.ru.md) и [Kafka](../../../kafka/overview.ru.md) с межкластерной репликацией.

## Попробуйте сами

<details>
<summary>1. Как изменится список потерянных записей, если отставание репликации вырастет с 25 до 45 секунд?</summary>

К `order-8`, `order-9` и `order-10` добавятся записи на 60-й и 70-й секундах (`order-6` и `order-7`): теряется всё, что моложе 45 секунд до отказа. Чем больше отставание, тем хуже RPO; его нужно измерять и отслеживать как метрику ([модуль 14](../14-observability-and-slo/basics.ru.md)).

</details>

<details>
<summary>2. Что произойдёт при <code>failAfter: 1</code> и одном случайном сбое опроса?</summary>

Трафик сразу переключится в резервный регион, а возвращаться придётся только после серии успехов: из-за одного сетевого сбоя сервис уйдёт на резерв (где данные могут быть старее), и клиенты почувствуют переключение. Порог в несколько проверок убирает такие ложные срабатывания, но добавляет секунды к RTO.

</details>

<details>
<summary>3. Почему восстановление «на 25-ю секунду» нужно настраивать заранее, а не после аварии?</summary>

Журнал изменений и копии нужно хранить до того, как случится ошибка. Если PITR не включён, восстанавливаться можно только на момент последней обычной копии, и всё, что записано после неё, теряется.

</details>

## Типичные ошибки новичков

- ❌ «У нас есть реплика, копии не нужны» → ✅ реплика копирует и ошибки; нужны обе.
- ❌ Копии в том же регионе и учётной записи → ✅ отдельно, с защитой от удаления.
- ❌ Не проверять восстановление → ✅ регулярно разворачивать систему из копии.
- ❌ Один RTO для всех функций → ✅ по критичности функций.
- ❌ Решение о переключении ждёт человека в три часа ночи → ✅ автоматика с порогами или явная процедура.
- ❌ Переключение после одного сбойного опроса → ✅ несколько проверок подряд, возврат по более длинной серии.

## Итоги

- RPO — допустимая потеря данных, RTO — допустимое время простоя; требования задают по критичности функций.
- При асинхронной репликации теряется то, что не успело доехать: RPO равен отставанию. Простой — сумма этапов, главный резерв сокращения — автоматизация решения.
- Стратегии DR (backup and restore, pilot light, warm standby, active-active) отличаются ценой и скоростью восстановления; конкретные числа измеряют на учениях.
- Автоматическое переключение использует пороги, чтобы избежать «болтанки».
- Реплика не заменяет резервную копию: восстановление на момент времени защищает от ошибок, которые реплика повторяет.

**Дальше:** все модули учили отдельным приёмам. [Разбор задач проектирования](../17-design-case-studies/basics.ru.md) собирает их вместе на нескольких известных системах.

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — failover и failback, active-active, учения
- До этого: [15 · Безопасность архитектуры](../15-security-architecture/basics.ru.md)
- Следующий модуль: [17 · Разбор задач проектирования](../17-design-case-studies/basics.ru.md)
- Аналог: [Репликация и партиционирование](../06-replication-and-partitioning/overview.ru.md)
- Аналог: [Облако](../../../cloud/overview.ru.md)

## Источники

- [AWS: стратегии disaster recovery](https://docs.aws.amazon.com/whitepapers/latest/disaster-recovery-workloads-on-aws/disaster-recovery-options-in-the-cloud.html)
- [Azure Well-Architected: disaster recovery](https://learn.microsoft.com/azure/well-architected/reliability/disaster-recovery)
