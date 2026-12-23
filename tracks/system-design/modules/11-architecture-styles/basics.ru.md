---
title: "Архитектурные стили: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 11-architecture-styles
part: 2
tags: [architecture-styles, monolith, modular-monolith, microservices, serverless, fitness-function]
versions: ".NET 11, C# 15 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Архитектурные стили: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [10 · Распределённые транзакции](../10-distributed-transactions/basics.ru.md), опыт разработки веб-приложения · **Время:** ~2 ч

## О чём этот модуль

Предыдущие модули показали цену границ между сервисами: сеть отказывает, транзакции распадаются на саги, события дублируются ([модуль 10](../10-distributed-transactions/basics.ru.md)). Значит, прежде чем разрезать систему, нужно понять: нужно ли вообще. **Архитектурный стиль** — общая схема разбиения системы на части и способа их общения. Границы, проведённые неудачно, дорого менять, а стиль определяет, сколько будет стоить каждое следующее изменение и что сломается независимо от остального.

Модуль отвечает на вопросы:

1. **Какие бывают стили** и для чего подходит каждый.
2. **Чем монолит отличается от микросервисов** и почему между ними есть «золотая середина» — модульный монолит.
3. **Сколько стоит превратить вызов метода в сетевой вызов** и как не дать границам модулей размыться.

После модуля можно выбрать стиль под размер команды и требования, организовать код в модули с чёткими контрактами и проверить границы тестом. Следующий шаг — [консенсус и координация](../12-consensus-and-coordination/basics.ru.md): как узлы кластера договариваются, если части системы всё же распределены.

## Стили

Аналогия: устройство магазина. Один универсам со всеми отделами под одной крышей (монолит) проще управлять, пока он невелик. Торговый центр из независимых магазинов (микросервисы) даёт каждому свою жизнь, но требует общей инфраструктуры, охраны и правил. Универсам с чёткими отделами и прилавками между ними (модульный монолит) — компромисс.

| Стиль | Суть | Когда подходит |
|---|---|---|
| N-tier | слои (интерфейс, логика, данные), каждый обращается только к нижним | типовое бизнес-приложение |
| Web-Queue-Worker | веб-часть, очередь и фоновый обработчик | приложение с долгими задачами |
| Монолит | одно приложение, одно развёртывание | небольшая команда, неясные границы |
| Модульный монолит | один процесс, но строгие модули с контрактами | растущий продукт, одна-несколько команд |
| Микросервисы | небольшие автономные сервисы со своими данными | много команд, разная нагрузка и скорость изменений |
| Событийная | издатели и потребители через брокер ([модуль 08](../08-messaging-and-events/basics.ru.md)) | слабая связанность, много подписчиков |
| Serverless | функции, которыми управляет платформа | нерегулярная нагрузка, короткие задачи |

Центр архитектуры Azure отдельно описывает также стили big data и big compute. Стили сочетают: микросервисы часто общаются событийно, а внутри каждого лежит свой N-tier.

```mermaid
flowchart TD
    Q{Сколько команд и как часто меняется?}
    Q -->|одна небольшая| M[Монолит или модульный монолит]
    Q -->|несколько, границы ясны| MM[Модульный монолит]
    Q -->|много, независимые релизы| MS[Микросервисы]
    MM -.->|когда границы подтвердились| MS
```

## Монолит и микросервисы

**Монолит** — приложение, развёртываемое как одно целое. **Микросервисы** — набор небольших сервисов, каждый со своей базой и своим развёртыванием.

| | Монолит | Микросервисы |
|---|---|---|
| Развёртывание | одно | по сервисам |
| Вызовы между частями | в памяти (наносекунды) | по сети (миллисекунды, отказы) |
| Транзакции | локальные | saga, outbox ([модуль 10](../10-distributed-transactions/basics.ru.md)) |
| Эксплуатация | проще | нужны автоматизация, наблюдаемость ([модуль 14](../14-observability-and-slo/basics.ru.md)) |
| Независимость команд | низкая | высокая |
| Масштабирование | целиком | отдельных частей |
| Сложность отладки | ниже | выше: след запроса проходит через много сервисов |

Микросервисы решают организационную проблему: когда десятки команд мешают друг другу в одном коде и релизе. Если команда одна и небольшая, большинство их преимуществ недоступно, а издержки остаются. Самая частая ошибка — **распределённый монолит**: сервисы разнесены по сети, но выпускаются только вместе и делят общую базу; получаются издержки обоих стилей.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект:

```bash
dotnet new console -o architecture
cd architecture
```

Файлы `Ex01_ModularMonolith.cs`, `Ex02_BoundaryRules.cs` и `Ex03_NetworkCost.cs` из разделов ниже положите рядом с `Program.cs`; готовые версии — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/) (`dotnet test` в папке `code/`). Файл `Program.cs` собирается по частям. Подробнее об устройстве кода внутри одного приложения — [Архитектура приложений на C#](../../../csharp/modules/21-architecture/overview.ru.md).

## Модульный монолит

**Модульный монолит** — один процесс, внутри которого код разделён на модули: каждый владеет своими данными, а общаются они **контрактами** (интерфейсами и событиями), не заглядывая в классы друг друга. Если границы выдержаны, модуль можно позже вынести в отдельный сервис, не переписывая остальных.

Файл `Ex01_ModularMonolith.cs` содержит три модуля в отдельных пространствах имён: `Contracts` (события и шина), `Orders` и `Billing`:

```csharp
// Example: a modular monolith: modules talk through contracts, not through each other's internals.
// Module: system-design/11-architecture-styles (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Modular"
namespace Architecture.Examples.Contracts
{
    public sealed record OrderPlaced(int OrderId, decimal Total);

    public sealed class EventBus
    {
        private readonly Dictionary<Type, List<Action<object>>> _handlers = [];

        public void Subscribe<T>(Action<T> handler)
        {
            if (!_handlers.TryGetValue(typeof(T), out var list)) _handlers[typeof(T)] = list = [];
            list.Add(e => handler((T)e));
        }

        // Synchronous and in process: a failing handler fails the publisher.
        public void Publish<T>(T e) where T : notnull
        {
            foreach (var handler in _handlers.GetValueOrDefault(typeof(T), [])) handler(e);
        }
    }
}

namespace Architecture.Examples.Orders
{
    using Architecture.Examples.Contracts;

    public sealed class OrderService(EventBus bus)
    {
        private int _lastId;

        public int Place(decimal total)
        {
            int id = ++_lastId;
            bus.Publish(new OrderPlaced(id, total));
            return id;
        }
    }
}

namespace Architecture.Examples.Billing
{
    using Architecture.Examples.Contracts;

    public sealed class InvoiceService
    {
        public Dictionary<int, decimal> Invoices { get; } = [];

        public InvoiceService(EventBus bus) =>
            bus.Subscribe<OrderPlaced>(e => Invoices[e.OrderId] = e.Total);
    }
}
```

`OrderService` ничего не знает о биллинге: он публикует событие `OrderPlaced`. `InvoiceService` подписывается на это событие и создаёт счёт. Оба зависят только от `Contracts`. Шина в примере синхронная и работает в одном процессе: сбой обработчика роняет публикующего, а в распределённой системе её заменил бы брокер сообщений. Начало `Program.cs`:

```csharp
using Architecture.Examples;
using Architecture.Examples.Billing;
using Architecture.Examples.Contracts;
using Architecture.Examples.Orders;

// 1. A modular monolith: orders and billing talk only through the event contract.
var bus = new EventBus();
var invoices = new InvoiceService(bus);
var orders = new OrderService(bus);
int id = orders.Place(120m);
Console.WriteLine($"order {id} placed, invoices: {string.Join(", ", invoices.Invoices.Select(i => $"{i.Key}={i.Value}"))}");
```

```text
order 1 placed, invoices: 1=120
```

Заказ создан, а счёт выписан в другом модуле, о котором заказы не знают: добавить, например, модуль уведомлений можно, подписав его на `OrderPlaced`, не меняя `OrderService`.

## Проверка границ тестом

Границы модулей со временем размываются: кто-то удобства ради вызовет класс соседнего модуля напрямую. Чтобы это не копилось, правило превращают в автоматическую проверку — **fitness function** («функцию пригодности» архитектуры). Файл `Ex02_BoundaryRules.cs` смотрит на сигнатуры типов (поля, параметры конструкторов и методов, возвращаемые значения) и находит нарушения: тип одного модуля использует тип запрещённого.

```csharp
// Example: a fitness function: module boundaries checked by a test.
// Module: system-design/11-architecture-styles (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Boundary"
using System.Reflection;

namespace Architecture.Examples;

public static class BoundaryRules
{
    private const BindingFlags All =
        BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // Looks at signatures only (fields, constructor and method parameters, return types).
    // A type used only inside a method body is not found: use an IL-based tool for that.
    public static IEnumerable<string> Violations(Assembly assembly, string module, string forbidden) =>
        from type in assembly.GetTypes()
        where type.Namespace == module
        from used in SignatureTypes(type)
        where used.Namespace == forbidden
        select $"{type.Name} -> {used.Name}";

    private static IEnumerable<Type> SignatureTypes(Type type) =>
        type.GetFields(All).Select(f => f.FieldType)
            .Concat(type.GetConstructors(All).SelectMany(c => c.GetParameters()).Select(p => p.ParameterType))
            .Concat(type.GetMethods(All).SelectMany(m => m.GetParameters().Select(p => p.ParameterType).Append(m.ReturnType)))
            .Distinct();
}
```

Продолжение `Program.cs`:

```csharp
// 2. A fitness function: do the modules reference each other's types?
var assembly = typeof(OrderService).Assembly;
Console.WriteLine("Orders -> Billing violations: " + BoundaryRules.Violations(assembly, "Architecture.Examples.Orders", "Architecture.Examples.Billing").Count());
Console.WriteLine("Billing -> Orders violations: " + BoundaryRules.Violations(assembly, "Architecture.Examples.Billing", "Architecture.Examples.Orders").Count());
Console.WriteLine("Orders -> Contracts (allowed): " + string.Join(", ", BoundaryRules.Violations(assembly, "Architecture.Examples.Orders", "Architecture.Examples.Contracts")));
```

```text
Orders -> Billing violations: 0
Billing -> Orders violations: 0
Orders -> Contracts (allowed): OrderService -> EventBus
```

Разбор: модули `Orders` и `Billing` друг на друга не ссылаются (0 нарушений в обе стороны), а зависимость от `Contracts` разрешена и правило её находит (`OrderService -> EventBus`) — значит, проверка действительно работает, а не молчит. Проверка смотрит только на сигнатуры; тип, использованный лишь внутри тела метода, она не увидит — для этого есть инструменты анализа IL. В репозитории такие проверки запускаются тестом, и нарушение ломает сборку.

## Цена сетевого вызова

Превращая вызов метода в сетевой вызов, система платит задержкой и доступностью. Файл `Ex03_NetworkCost.cs`:

```csharp
// Example: what turning method calls into network calls costs.
// Module: system-design/11-architecture-styles (expert)
// Tests: dotnet test --filter "FullyQualifiedName~NetworkCost"
namespace Architecture.Examples;

public static class NetworkCost
{
    // Sequential calls: latencies add up and availabilities multiply.
    public static (TimeSpan Latency, double Availability) Chain(int hops, TimeSpan perHop, double hopAvailability) =>
        (perHop * hops, Math.Pow(hopAvailability, hops));
}
```

Конец `Program.cs`:

```csharp
// 3. What a network hop costs: latency adds up, availability multiplies.
foreach (int hops in new[] { 1, 5, 10 })
{
    var (latency, availability) = NetworkCost.Chain(hops, TimeSpan.FromMilliseconds(20), 0.999);
    Console.WriteLine($"{hops,2} hops: {latency.TotalMilliseconds} ms, availability {availability:P2}");
}
```

```text
 1 hops: 20 ms, availability 99.90%
 5 hops: 100 ms, availability 99.50%
10 hops: 200 ms, availability 99.00%
```

Разбор: цепочка из десяти последовательных вызовов по 20 мс и 99,9% каждый даёт 200 мс и 99,00% ([модуль 01](../01-design-process/basics.ru.md)): каждое звено добавляет задержку и «съедает» доступность. В монолите те же десять вызовов — вызовы методов за микросекунды, не отказывающие по сети. Поэтому границу сервиса проводят, когда польза (независимые релизы, масштабирование) перевешивает эту цену.

## Когда использовать

| Ситуация | Что выбрать |
|---|---|
| Новый продукт, одна небольшая команда, границы неясны | монолит или модульный монолит |
| Продукт растёт, команд несколько, границы определились | модульный монолит, затем вынос модулей по необходимости |
| Много команд, независимые релизы, разная нагрузка частей | микросервисы |
| Рабочая нагрузка нерегулярная, задачи короткие | serverless |
| Нужна слабая связанность и много подписчиков | событийная архитектура |
| Команда только учится и нет автоматизации | не микросервисы |

| Критерий | Монолит | Модульный монолит | Микросервисы |
|---|---|---|---|
| Простота на старте | высокая | высокая | низкая |
| Границы и контракты | размыты | явные | явные, по сети |
| Независимое развёртывание | нет | нет | да |
| Транзакции | локальные | локальные | распределённые |
| Путь к микросервисам | сложно | естественный | — |

Для архитектуры внутри одного приложения — [Архитектура приложений на C#](../../../csharp/modules/21-architecture/overview.ru.md); [Kubernetes](../../../kubernetes/overview.ru.md) часто выбирают как платформу для микросервисов.

## Попробуйте сами

<details>
<summary>1. Добавьте модуль <code>Notifications</code>, который подписывается на <code>OrderPlaced</code>. Придётся ли менять <code>OrderService</code>?</summary>

Нет. Новый модуль зависит только от `Contracts` и подписывается на событие; `OrderService` о нём не знает. Это и есть слабая связанность через контракт.

</details>

<details>
<summary>2. Что покажет проверка границ, если <code>OrderService</code> получит в конструкторе параметр типа <code>InvoiceService</code>?</summary>

`Orders -> Billing violations` станет 1 (`OrderService -> InvoiceService`): параметр конструктора входит в сигнатуру. Нарушение сломает тест, и зависимость не пройдёт незамеченной.

</details>

<details>
<summary>3. Почему «разнесём монолит на сервисы» не решает проблему запутанного кода?</summary>

Запутанные зависимости не исчезают, а превращаются в сетевые вызовы: к плохим границам добавляются задержки и частичные отказы. Сначала границы наводят порядок внутри монолита (модули, контракты), и только потом выносят.

</details>

## Типичные ошибки новичков

- ❌ Распределённый монолит: сервисы выпускаются только вместе → ✅ независимые контракты и данные.
- ❌ Общая база у всех сервисов → ✅ у каждого сервиса свои данные, доступ через контракт.
- ❌ Модули, знающие внутренности друг друга → ✅ взаимодействие только через контракты, проверяемое тестом.
- ❌ Выбирать стиль по моде → ✅ по размеру команд и требованиям.
- ❌ Резать на микросервисы до того, как ясны границы → ✅ начать с модульного монолита.
- ❌ Не считать цену сетевых вызовов → ✅ складывать задержки и перемножать доступности.

## Итоги

- Архитектурный стиль задаёт границы частей и способ их общения; плохие границы дорого менять.
- Монолит прост в эксплуатации; микросервисы решают организационную задачу (много команд) и платят за это сетью, saga и сложной эксплуатацией.
- Модульный монолит — один процесс со строгими модулями, общающимися контрактами; хороший старт и путь к микросервисам.
- Границы модулей поддерживают автоматической проверкой (fitness function), а не договорённостью.
- Каждый сетевой вызов добавляет задержку и снижает доступность; границу сервиса проводят, когда выигрыш больше этой цены.

**Дальше:** при распределённой архитектуре узлам нужно договариваться: кто лидер, кто держит блокировку, в каком порядке происходили события. Как это делают — в [модуле 12 · Консенсус и координация](../12-consensus-and-coordination/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — границы, fitness functions, миграция, ADR
- До этого: [10 · Распределённые транзакции](../10-distributed-transactions/basics.ru.md)
- Следующий модуль: [12 · Консенсус и координация](../12-consensus-and-coordination/basics.ru.md)
- Аналог: [Архитектура приложений на C#](../../../csharp/modules/21-architecture/overview.ru.md)

## Источники

- [Azure: архитектурные стили](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/)
