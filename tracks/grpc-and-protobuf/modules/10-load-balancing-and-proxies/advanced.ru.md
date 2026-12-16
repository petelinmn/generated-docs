---
title: "Балансировка и прокси: продвинутая теория"
lang: ru
track: grpc-and-protobuf
kind: module
doc: advanced
slug: 10-load-balancing-and-proxies
part: 2
tags: [grpc, load-balancing, proxy, envoy, grpc-web, json-transcoding]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Балансировка и прокси: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## L4 и L7

| Балансировщик | Что распределяет | Для gRPC |
|---|---|---|
| L4 (TCP) | соединения | все вызовы клиента попадают на один сервер |
| L7 (Envoy, YARP, Linkerd) | HTTP/2-запросы | вызовы расходятся по серверам |
| клиентский (`round_robin`) | вызовы по субканалам | без посредника, но клиент должен знать адреса |

В Kubernetes обычный `ClusterIP` — это L4. Для клиентской балансировки берут headless-сервис и DNS-резолвер (`dns:///name:port`), либо service mesh.

## Браузер

- **gRPC-Web** — вариант протокола, который понимает браузер; серверу нужен `UseGrpcWeb` или прокси.
- **JSON transcoding** — те же методы доступны как REST+JSON по аннотациям `google.api.http` в `.proto` (пакет `Microsoft.AspNetCore.Grpc.JsonTranscoding`).

> ⚠️ Проверить: Envoy, gRPC-Web и JSON transcoding в этом модуле не запускались.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [gRPC Load Balancing](https://grpc.io/blog/grpc-load-balancing/)
- [gRPC client-side load balancing (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/loadbalancing)
- [gRPC-Web in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/grpcweb)
- [gRPC JSON transcoding](https://learn.microsoft.com/en-us/aspnet/core/grpc/json-transcoding)
- [Envoy: gRPC](https://www.envoyproxy.io/docs/envoy/latest/intro/arch_overview/other_protocols/grpc)
