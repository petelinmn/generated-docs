---
title: "Балансировка и прокси: экспертная теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: expert
slug: 10-load-balancing-and-proxies
part: 2
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Балансировка и прокси: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Резолвер и балансировщик

Канал сначала получает список адресов (**resolver**: `static`, `dns` или свой), затем **балансировщик** держит субканалы и выбирает один на каждый вызов. Потоковый вызов целиком остаётся на выбранном сервере.

## Обновление адресов

DNS-резолвер не узнает о новых подах, пока не обновит список: по расписанию или после потери соединения. Ограничьте время жизни соединения на сервере, чтобы клиенты перераспределялись.

## Один клиент — одно соединение

По умолчанию HTTP/2 ограничивает число одновременных потоков на соединение; при превышении вызовы ждут. См. [производительность](../12-performance/basics.ru.md).

## Справочник

| Настройка .NET | Назначение |
|---|---|
| `ServiceConfig.LoadBalancingConfigs` | `PickFirstConfig`, `RoundRobinConfig` |
| `static:///`, `dns:///` | схема адреса и резолвер |
| `StaticResolverFactory` | список адресов в коде |
| `Credentials` | обязательны при такой схеме адреса |
| `UseGrpcWeb`, `EnableGrpcWeb` | gRPC-Web |

## Подвохи

### Подвох 1. Добавили реплики, а нагрузка не разошлась

Старые соединения остались на старых серверах.

### Подвох 2. L4-балансировщик перед gRPC

Один клиент = один сервер, какой бы большой ни была нагрузка.

### Подвох 3. `round_robin` через обычный ClusterIP

Клиент видит один виртуальный адрес: чередовать нечего.

## Чек-лист code review

- [ ] Понятно, где выбирается сервер
- [ ] L7 или клиентская балансировка
- [ ] Клиент узнаёт об изменении адресов
- [ ] Соединения периодически обновляются
- [ ] Health учитывается балансировщиком
- [ ] Браузерный доступ решён

## Вопросы с собеседований

**1. Почему L4 плохо подходит gRPC?**

<details><summary>Ответ</summary>

Долгоживущее соединение с множеством вызовов.

</details>

**2. Что такое L7-балансировка?**

<details><summary>Ответ</summary>

Распределение отдельных запросов.

</details>

**3. Политика по умолчанию?**

<details><summary>Ответ</summary>

`pick_first`.

</details>

**4. Что делает resolver?**

<details><summary>Ответ</summary>

Даёт список адресов.

</details>

**5. Зачем headless-сервис?**

<details><summary>Ответ</summary>

DNS возвращает адреса всех подов.

</details>

**6. Как балансируется поток?**

<details><summary>Ответ</summary>

Один сервер на весь поток.

</details>

**7. Подвох: достаточно ли масштабировать сервер?**

<details><summary>Ответ</summary>

Нет, без перераспределения соединений.

</details>

**8. Что такое gRPC-Web?**

<details><summary>Ответ</summary>

Протокол для браузера.

</details>

**9. Что такое transcoding?**

<details><summary>Ответ</summary>

REST+JSON поверх тех же методов.

</details>

**10. Что делает service mesh?**

<details><summary>Ответ</summary>

Прокси рядом с сервисом балансирует по запросам.

</details>

## Шпаргалка

```text
long-lived HTTP/2 connection -> L4 does not spread calls
client-side: resolver + round_robin; or L7 proxy / mesh
browser: gRPC-Web or JSON transcoding
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [gRPC Load Balancing](https://grpc.io/blog/grpc-load-balancing/)
- [gRPC client-side load balancing (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/loadbalancing)
- [gRPC-Web in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/grpcweb)
- [gRPC JSON transcoding](https://learn.microsoft.com/en-us/aspnet/core/grpc/json-transcoding)
- [Envoy: gRPC](https://www.envoyproxy.io/docs/envoy/latest/intro/arch_overview/other_protocols/grpc)
