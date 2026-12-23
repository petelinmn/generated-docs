---
title: "Масштабирование и балансировка: базовая теория"
lang: ru
track: system-design
kind: module
doc: basics
slug: 02-scalability-and-load-balancing
part: 1
tags: [scalability, load-balancing, stateless, yarp, round-robin, reverse-proxy]
versions: ".NET 11, C# 15, YARP 2.3.0 (код проверен запуском на .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Масштабирование и балансировка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Процесс проектирования](../01-design-process/basics.ru.md), HTTP, ASP.NET Core на уровне Minimal API · **Время:** ~2 ч

## О чём этот модуль

Расчёт из [модуля 01](../01-design-process/basics.ru.md) показал для мессенджера около 35 тысяч чтений и 7 тысяч записей в секунду в пике. Один сервер такую нагрузку не выдержит, а если он упадёт, не будет работать вообще ничего. Решение — несколько копий приложения и компонент, который раздаёт между ними запросы.

Модуль отвечает на вопросы:

1. **Как наращивать мощность**: купить сервер побольше или поставить несколько.
2. **Какие требования это предъявляет к приложению**: что значит stateless-сервис и что ломается без него.
3. **Как балансировщик выбирает экземпляр** и как собрать простой балансировщик на YARP.

После модуля можно объяснить, почему экземпляры приложения не должны хранить сессии в своей памяти, выбрать между балансировщиком L4 и L7, сравнить алгоритмы раздачи запросов и запустить шлюз, который раздаёт запросы по двум серверам. Следующий шаг — [кэширование](../03-caching/basics.ru.md): как снять часть нагрузки с хранилища, которое тоже не масштабируется само.

## Вертикальное и горизонтальное масштабирование

Аналогия: кафе, к которому выстроилась очередь. Можно купить плиту мощнее и нанять более быстрого повара (**вертикальное** масштабирование, scale up). Можно открыть вторую кухню и поставить на входе человека, который направляет гостей (**горизонтальное**, scale out). Первое проще, но у плиты есть потолок; второе даёт запас и переживает поломку одной кухни, но требует того, кто распределяет гостей.

```mermaid
flowchart LR
    C[Клиенты] --> LB[Балансировщик]
    LB --> A[Экземпляр 1]
    LB --> B[Экземпляр 2]
    LB --> D[Экземпляр 3]
    A & B & D --> S[(Общее хранилище: база, кэш)]
```

| | Вертикальное (scale up) | Горизонтальное (scale out) |
|---|---|---|
| Что делаем | больше процессора и памяти на одном узле | больше экземпляров |
| Изменения в коде | обычно не нужны | нужен stateless-сервис |
| Потолок | самая большая доступная машина | координация и общие ресурсы |
| Отказ машины | простой всего сервиса | остальные экземпляры работают |
| Стоимость | растёт быстрее мощности | растёт почти линейно |

На практике их сочетают: сначала обычно проще вырасти вертикально, а к горизонтальному переходят, когда упираются в потолок или нужна отказоустойчивость.

## Подготовка

Нужен .NET SDK (код трека нацелен на .NET 11, примеры проверены на .NET 10). Создайте консольный проект и подключите пакет YARP, а файлы из разделов ниже положите рядом с `Program.cs`:

```bash
dotnet new console -o scaling
cd scaling
dotnet add package Yarp.ReverseProxy --version 2.3.0
```

В `scaling.csproj` добавьте ссылку на ASP.NET Core, чтобы консольный проект мог поднимать веб-серверы:

```xml
<ItemGroup>
  <FrameworkReference Include="Microsoft.AspNetCore.App" />
</ItemGroup>
```

Все примеры лежат в пространстве имён `Scaling.Examples`; готовые файлы — [code/Examples/](code/Examples/), тесты — [code/Tests/](code/Tests/), `dotnet test` в папке `code/` запускает их. Файл `Program.cs` собирается по частям: каждый раздел ниже добавляет в него свой кусок.

## Stateless-сервис

**Состояние** (state) — это данные, которые экземпляр помнит между запросами: вошёл ли пользователь, что лежит в корзине, какие файлы он загрузил. Если состояние лежит в памяти одного экземпляра, то при нескольких экземплярах следующий запрос может попасть на другой, который ничего не знает. Сервис, который не хранит у себя ничего нужного следующим запросам, называется **stateless** («без состояния»): любой экземпляр способен обработать любой запрос.

Файл `Ex08_StatelessSessions.cs`:

```csharp
// Example: why instances behind a balancer must be stateless.
// Module: system-design/02-scalability-and-load-balancing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Sessions"
using System.Collections.Concurrent;

namespace Scaling.Examples;

// A store of sessions: user name by session id.
public interface ISessionStore
{
    void Save(string sessionId, string user);
    string? Find(string sessionId);
}

// Lives inside one instance: invisible to the others.
public sealed class LocalSessions : ISessionStore
{
    private readonly ConcurrentDictionary<string, string> _sessions = new();
    public void Save(string sessionId, string user) => _sessions[sessionId] = user;
    public string? Find(string sessionId) => _sessions.GetValueOrDefault(sessionId);
}

// One application instance. It does not know whether its store is local or shared.
public sealed class AppInstance(string name, ISessionStore sessions)
{
    public string Login(string sessionId, string user)
    {
        sessions.Save(sessionId, user);
        return $"{name}: logged in as {user}";
    }

    public string Profile(string sessionId) =>
        sessions.Find(sessionId) is { } user
            ? $"{name}: hello, {user}"
            : $"{name}: please log in";
}
```

`AppInstance` не знает, где лежат сессии: ему передают `ISessionStore`. `LocalSessions` хранит их в словаре внутри процесса. Файл `Ex01_Balancers.cs` (его разбор — в следующем разделе) содержит `RoundRobin`, поэтому уже сейчас положите его в проект. Начало `Program.cs`:

```csharp
using Scaling.Examples;

// 1. Stateful instances: the session lives in the memory of one instance.
var rr = new RoundRobin(["a", "b"]);
var local = new Dictionary<string, AppInstance>
{
    ["a"] = new("a", new LocalSessions()),
    ["b"] = new("b", new LocalSessions()),
};
Console.WriteLine(local[rr.Pick()].Login("s1", "anna"));
Console.WriteLine(local[rr.Pick()].Profile("s1"));

// 2. Stateless instances: the session is in a store shared by all.
var shared = new LocalSessions(); // stands in for a database or a distributed cache
var sa = new AppInstance("a", shared);
var sb = new AppInstance("b", shared);
Console.WriteLine(sa.Login("s2", "boris"));
Console.WriteLine(sb.Profile("s2"));
```

```text
a: logged in as anna
b: please log in
a: logged in as boris
b: hello, boris
```

Разбор:

- Первая пара строк — экземпляры с собственной памятью. Анна вошла через экземпляр `a`, а балансировщик отправил следующий запрос на `b`, у которого сессии нет: «please log in». Для пользователя это выглядит как случайный выход из системы.
- Вторая пара — оба экземпляра используют одно хранилище. Борис вошёл через `a`, профиль запросили у `b`, и сессия найдена.
- В примере общее хранилище — тот же класс `LocalSessions`, но один на двоих. В реальной системе это база данных или распределённый кэш ([модуль 03](../03-caching/basics.ru.md)): отдельный сервис, доступный всем экземплярам по сети.

Состояние выносят в общее хранилище: сессии — в кэш, файлы — в объектное хранилище, счётчики — в базу. Побочный выигрыш: экземпляр можно в любой момент убить и заменить новым, ничего не теряя, а значит, добавлять и убирать экземпляры по нагрузке автоматически.

## Балансировщик L4 и L7

**Балансировщик нагрузки** (load balancer) — компонент, который принимает запросы клиентов и распределяет их по экземплярам. «Уровни» — номера уровней сетевой модели: L4 — транспортный (TCP/UDP), L7 — прикладной (HTTP).

| | L4 | L7 |
|---|---|---|
| Что видит | IP-адреса и порты, поток TCP/UDP | HTTP: путь, заголовки, cookie |
| Решение принимается | на соединение | на каждый запрос |
| Возможности | быстро и просто | маршрутизация по пути, завершение TLS, повторы, преобразование запросов |
| Цена | минимальная нагрузка на процессор | больше работы на запрос |

Различие важно для HTTP/2 и gRPC: по одному долгому соединению идёт множество запросов, и балансировщик L4, который выбирает экземпляр один раз на соединение, отправит все их на один и тот же узел. L7 разносит их поодиночке. Подробнее про сетевые уровни — в [треке о компьютерных сетях](../../../networks/overview.ru.md).

## Алгоритмы раздачи запросов

Файл `Ex01_Balancers.cs` содержит алгоритмы, которые встретятся и в других модулях:

```csharp
// Example: round robin, weighted round robin, least connections, power of two choices.
// Module: system-design/02-scalability-and-load-balancing (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Balancer"
namespace Scaling.Examples;

public sealed class RoundRobin(IReadOnlyList<string> nodes)
{
    private int _next = -1;

    public string Pick()
    {
        // The uint cast keeps the index non-negative after the counter overflows.
        uint i = unchecked((uint)Interlocked.Increment(ref _next));
        return nodes[(int)(i % (uint)nodes.Count)];
    }
}

// Smooth weighted round robin: heavy nodes are spread out instead of served in bursts.
public sealed class SmoothWeightedRoundRobin(params (string Node, int Weight)[] nodes)
{
    private readonly int[] _current = new int[nodes.Length];
    private readonly int _total = nodes.Sum(n => n.Weight);
    private readonly Lock _gate = new();

    public string Pick()
    {
        lock (_gate)
        {
            int best = 0;
            for (int i = 0; i < nodes.Length; i++)
            {
                _current[i] += nodes[i].Weight;
                if (_current[i] > _current[best]) best = i;
            }
            _current[best] -= _total;
            return nodes[best].Node;
        }
    }
}

public sealed class Backend(string name)
{
    private int _active;
    public string Name { get; } = name;
    public int Active => Volatile.Read(ref _active);
    public void Start() => Interlocked.Increment(ref _active);
    public void Finish() => Interlocked.Decrement(ref _active);
}

public static class LoadAware
{
    public static Backend LeastConnections(IReadOnlyList<Backend> nodes) => nodes.MinBy(n => n.Active)!;

    // Compare two distinct random nodes: much better than one random pick, at O(1) cost.
    public static Backend PowerOfTwoChoices(IReadOnlyList<Backend> nodes, Random random)
    {
        if (nodes.Count == 1) return nodes[0];
        int a = random.Next(nodes.Count);
        int b = random.Next(nodes.Count - 1);
        if (b >= a) b++;
        return nodes[a].Active <= nodes[b].Active ? nodes[a] : nodes[b];
    }
}
```

**Round robin** (по кругу) — самый простой: запросы идут к узлам по очереди. Счётчик общий для всех потоков, поэтому его увеличивают атомарно (`Interlocked.Increment`); приведение к `uint` не даёт индексу стать отрицательным после переполнения счётчика. Работает хорошо, когда запросы примерно одинаковы по стоимости, а узлы — по мощности.

**Least connections** выбирает узел с наименьшим числом активных запросов. Он лучше при неравных запросах: узел, застрявший на долгих запросах, перестаёт получать новые. **Power of two choices** сравнивает только двух случайных узлов и берёт менее загруженный: почти так же хорошо, но без просмотра всех узлов; **weighted round robin** учитывает разную мощность узлов (вес 3 против 1 — втрое больше запросов). Два последних разобраны в [продвинутой теории](advanced.ru.md).

Продолжение `Program.cs`:

```csharp
// 3. Round robin spreads 9 requests over 3 nodes.
var three = new RoundRobin(["n1", "n2", "n3"]);
Console.WriteLine(string.Join(" ", Enumerable.Range(0, 9).Select(_ => three.Pick())));

// 4. Least connections picks the node with the fewest active requests.
var backends = new[] { new Backend("n1"), new Backend("n2"), new Backend("n3") };
for (int i = 0; i < 3; i++) backends[0].Start();
backends[1].Start();
for (int i = 0; i < 2; i++) backends[2].Start();
Console.WriteLine("active: " + string.Join(", ", backends.Select(b => $"{b.Name}={b.Active}")));
Console.WriteLine("least connections picks: " + LoadAware.LeastConnections(backends).Name);
```

```text
n1 n2 n3 n1 n2 n3 n1 n2 n3
active: n1=3, n2=1, n3=2
least connections picks: n2
```

Разбор: round robin разложил девять запросов поровну, по три на узел, не глядя на загрузку. Least connections увидел, что у `n1` три активных запроса, у `n3` два, а у `n2` один, и выбрал `n2`.

## Балансировщик на YARP

YARP (Yet Another Reverse Proxy) — библиотека reverse proxy для ASP.NET Core. **Reverse proxy** принимает запросы от имени серверов и пересылает их им: клиент общается только с ним. Конфигурация YARP состоит из **маршрутов** (какие запросы куда) и **кластеров** (набор адресов назначения и политика выбора).

Файл `Ex04_YarpGateway.cs`:

```csharp
// Example: a YARP reverse proxy balancing two in-process backends over loopback.
// Module: system-design/02-scalability-and-load-balancing (basics)
// Tests: dotnet test --filter "FullyQualifiedName~Yarp"
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.LoadBalancing;

namespace Scaling.Examples;

public static class YarpGateway
{
    private static WebApplicationBuilder LoopbackBuilder()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Logging.ClearProviders();
        builder.WebHost.UseUrls("http://127.0.0.1:0"); // port 0: the OS picks a free port
        return builder;
    }

    public static string AddressOf(WebApplication app) =>
        app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!.Addresses.First();

    public static async Task<WebApplication> StartBackendAsync(string name)
    {
        var app = LoopbackBuilder().Build();
        app.MapGet("/", () => name);
        await app.StartAsync();
        return app;
    }

    public static async Task<WebApplication> StartGatewayAsync(params string[] backendAddresses)
    {
        var builder = LoopbackBuilder();

        var route = new RouteConfig
        {
            RouteId = "all",
            ClusterId = "api",
            Match = new RouteMatch { Path = "{**catch-all}" },
        };
        var cluster = new ClusterConfig
        {
            ClusterId = "api",
            LoadBalancingPolicy = LoadBalancingPolicies.RoundRobin,
            Destinations = backendAddresses
                .Index()
                .ToDictionary(d => $"d{d.Index}", d => new DestinationConfig { Address = d.Item }),
        };
        builder.Services.AddReverseProxy().LoadFromMemory([route], [cluster]);

        var app = builder.Build();
        app.MapReverseProxy();
        await app.StartAsync();
        return app;
    }
}
```

`StartBackendAsync` поднимает маленький сервер, который на любой запрос отвечает своим именем. `StartGatewayAsync` поднимает шлюз: один маршрут `{**catch-all}` (любой путь) ведёт в кластер `api` с политикой `RoundRobin` и переданными адресами. Порт `0` в `UseUrls` означает «выбрать свободный порт», поэтому примеры не конфликтуют с другими программами. Конец `Program.cs`:

```csharp
// 5. A YARP gateway in front of two backends.
await using var one = await YarpGateway.StartBackendAsync("one");
await using var two = await YarpGateway.StartBackendAsync("two");
await using var gateway = await YarpGateway.StartGatewayAsync(
    YarpGateway.AddressOf(one), YarpGateway.AddressOf(two));
using var client = new HttpClient { BaseAddress = new Uri(YarpGateway.AddressOf(gateway)) };
for (int i = 0; i < 4; i++)
    Console.WriteLine("gateway answer: " + await client.GetStringAsync("/"));
```

```text
gateway answer: one
gateway answer: two
gateway answer: one
gateway answer: two
```

Клиент обращается только к шлюзу и видит, что ответы чередуются: запросы идут к двум серверам по очереди. Запуск всей программы — `dotnet run`. В рабочей системе ту же конфигурацию обычно задают в `appsettings.json` и подключают через `LoadFromConfig`, а адреса экземпляров получают из платформы (например, из Kubernetes) — как это делается там, показывает [модуль про Services](../../../kubernetes/modules/06-services/overview.ru.md).

## Когда использовать

| Ситуация | Что выбрать |
|---|---|
| Нагрузка растёт, а приложение stateless | горизонтальное масштабирование за балансировщиком |
| Нужна отказоустойчивость | минимум два экземпляра в разных зонах доступности и избыточный балансировщик |
| Нагрузка в разы меньше потолка одного сервера | вертикальное: проще и дешевле, пока не упёрлись |
| Приложение хранит сессии в памяти | сначала вынести состояние (общее хранилище), потом масштабировать |
| Упёрлись в базу данных | не добавлять экземпляры приложения: узкое место в хранилище ([модули 04](../04-data-storage/basics.ru.md), [06](../06-replication-and-partitioning/basics.ru.md)) |

| Решение | Плюсы | Минусы |
|---|---|---|
| Облачный балансировщик (управляемый) | не нужно обслуживать, встроенная отказоустойчивость | зависимость от провайдера, цена |
| YARP / свой шлюз на .NET | гибкая логика на C#, полный контроль | вы отвечаете за надёжность |
| nginx, HAProxy, Envoy | зрелые, быстрые, много возможностей | другой стек и конфигурация |
| Kubernetes Service / Ingress | встроен в платформу | возможностей меньше, чем у специализированного шлюза |
| DNS round robin | ничего не нужно ставить | не знает о здоровье узлов, кэшируется клиентами |

## Попробуйте сами

<details>
<summary>1. В первом опыте поменяйте порядок: дважды запросите <code>Profile</code> после <code>Login</code>. Что получится?</summary>

Первый `Profile` попадёт на второй экземпляр (`b: please log in`), а второй — снова на первый, где сессия есть (`a: hello, anna`). Пользователь то «выходит», то «входит»: типичный симптом stateful-сервиса за round robin.

</details>

<details>
<summary>2. Что выберет <code>LeastConnections</code>, если у двух узлов одинаковое минимальное число активных запросов?</summary>

`MinBy` вернёт первый из них в порядке списка. В реальных системах при равенстве часто выбирают случайно, чтобы не перегружать «первый» узел.

</details>

<details>
<summary>3. Что произойдёт, если в кластер YARP передать один адрес вместо двух?</summary>

Шлюз будет отправлять все запросы на этот единственный сервер: round robin из одного узла — это просто прокси. Отказоустойчивости нет, пока не добавлен второй экземпляр.

</details>

## Типичные ошибки новичков

- ❌ Хранить сессию в памяти при нескольких экземплярах → ✅ общее хранилище.
- ❌ Один балансировщик без резерва → ✅ сам балансировщик тоже должен быть избыточным, иначе это новая единая точка отказа.
- ❌ Масштабировать приложение, когда не справляется база → ✅ сначала найти узкое место.
- ❌ Полагаться на порядок запросов между экземплярами → ✅ порядок не гарантирован, когда запросы одного клиента расходятся по узлам.
- ❌ Балансировать gRPC и HTTP/2 на уровне L4 → ✅ использовать L7, который видит отдельные запросы.
- ❌ Считать, что достаточно «добавить серверов» → ✅ проверить, что экземпляры не делят общий ресурс, который сам станет потолком.

## Итоги

- Вертикальное масштабирование проще, но ограничено; горизонтальное даёт запас и отказоустойчивость, но требует stateless-сервиса.
- Состояние выносят из экземпляров в общее хранилище, иначе следующий запрос на другом экземпляре его не найдёт.
- L4 раздаёт соединения, L7 — запросы; для HTTP/2 и gRPC нужен L7.
- Round robin прост, least connections лучше при разной стоимости запросов; YARP собирает L7-шлюз на .NET из маршрутов и кластеров.
- Сам балансировщик должен быть избыточным, а узкое место — искаться до масштабирования.

**Дальше:** экземпляры приложения теперь можно добавлять, но все они ходят в одну базу, и она становится потолком. Как снять с неё часть чтений — в [модуле 03 · Кэширование](../03-caching/basics.ru.md).

## Связанные материалы

- Следующий уровень: [продвинутая теория](advanced.ru.md) — consistent hashing, взвешенные алгоритмы, закон Амдала
- До этого: [01 · Процесс проектирования](../01-design-process/basics.ru.md)
- Следующий модуль: [03 · Кэширование](../03-caching/basics.ru.md)
- Аналог: [Kubernetes: Services](../../../kubernetes/modules/06-services/overview.ru.md)
- Библиотека: [YARP](../../libraries/yarp/overview.ru.md)

## Источники

- [YARP: load balancing](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/load-balancing)
- [YARP: обзор](https://learn.microsoft.com/aspnet/core/fundamentals/servers/yarp/yarp-overview)
