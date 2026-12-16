---
title: "Load balancing and proxies: advanced theory"
lang: en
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

# Load balancing and proxies: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## L4 and L7

| Balancer | What it spreads | For gRPC |
|---|---|---|
| L4 (TCP) | connections | all calls of a client go to one server |
| L7 (Envoy, YARP, Linkerd) | HTTP/2 requests | calls spread over servers |
| client-side (`round_robin`) | calls over subchannels | no intermediary, but the client must know the addresses |

In Kubernetes an ordinary `ClusterIP` is L4. For client-side balancing a headless service and a DNS resolver (`dns:///name:port`) are used, or a service mesh.

## A browser

- **gRPC-Web** is a variant of the protocol a browser understands; the server needs `UseGrpcWeb` or a proxy.
- **JSON transcoding** makes the same methods available as REST+JSON by `google.api.http` annotations in `.proto` (the `Microsoft.AspNetCore.Grpc.JsonTranscoding` package).

> ⚠️ Verify: Envoy, gRPC-Web and JSON transcoding were not run in this module.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [gRPC Load Balancing](https://grpc.io/blog/grpc-load-balancing/)
- [gRPC client-side load balancing (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/loadbalancing)
- [gRPC-Web in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/grpcweb)
- [gRPC JSON transcoding](https://learn.microsoft.com/en-us/aspnet/core/grpc/json-transcoding)
- [Envoy: gRPC](https://www.envoyproxy.io/docs/envoy/latest/intro/arch_overview/other_protocols/grpc)
