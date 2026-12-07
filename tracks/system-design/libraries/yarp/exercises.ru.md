---
title: "Упражнения: YARP"
lang: ru
track: system-design
kind: library
doc: exercises
slug: yarp
part: 2
tags: [yarp, reverse-proxy, api-gateway, load-balancing, aspnet-core]
versions: "YARP 2.3.0, .NET 11"
status: draft
updated: 2026-12-07
---

# Упражнения: YARP

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Заголовок ответа

**Задача:** добавьте к ответам маршрута заголовок `X-Gateway: learn` и выведите его.

**Ожидаемый результат:** `learn`.

<details><summary>Подсказка</summary>

`WithTransformResponseHeader`.

</details>

<details><summary>Решение</summary>

```csharp
var back = await Demo.Backend("a");
var route = Demo.Route("r", "/{**p}", "c").WithTransformResponseHeader("X-Gateway", "learn");
var proxy = await Demo.Proxy([route], [Demo.Cluster("c", null, back.Url)]);
using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
var response = await http.GetAsync("/x");
Console.WriteLine(response.Headers.GetValues("X-Gateway").Single());
```

```text
learn
```

</details>

## 2. Основной и резервный

**Задача:** направляйте трафик на первый destination, пока он есть.

**Ожидаемый результат:** только `primary`.

<details><summary>Подсказка</summary>

`FirstAlphabetical`.

</details>

<details><summary>Решение</summary>

```csharp
var primary = await Demo.Backend("primary");
var standby = await Demo.Backend("standby");
var proxy = await Demo.Proxy([Demo.Route("r", "/{**p}", "c")], [Demo.Cluster("c", "FirstAlphabetical", primary.Url, standby.Url)]);
using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
for (var i = 0; i < 3; i++) Console.WriteLine((await http.GetStringAsync("/x")).Split(':')[0]);
```

```text
primary
primary
primary
```

</details>

## 3. Маршрут по заголовку

**Задача:** отправляйте запросы с `X-Beta: 1` в отдельный кластер.

**Ожидаемый результат:** `stable`, затем `beta`.

<details><summary>Подсказка</summary>

`RouteMatch.Headers`.

</details>

<details><summary>Решение</summary>

```csharp
var stable = await Demo.Backend("stable");
var beta = await Demo.Backend("beta");
var betaRoute = new RouteConfig
{
    RouteId = "beta",
    ClusterId = "beta",
    Match = new RouteMatch { Path = "/{**p}", Headers = [new RouteHeader { Name = "X-Beta", Values = ["1"] }] },
};
var proxy = await Demo.Proxy(
    [Demo.Route("stable", "/{**p}", "stable"), betaRoute],
    [Demo.Cluster("stable", null, stable.Url), Demo.Cluster("beta", null, beta.Url)]);
using var http = new HttpClient { BaseAddress = new Uri(proxy.Url) };
Console.WriteLine((await http.GetStringAsync("/x")).Split(':')[0]);
http.DefaultRequestHeaders.Add("X-Beta", "1");
Console.WriteLine((await http.GetStringAsync("/x")).Split(':')[0]);
```

```text
stable
beta
```

</details>
