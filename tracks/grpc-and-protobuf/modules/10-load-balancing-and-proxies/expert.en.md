---
title: "Load balancing and proxies: expert theory"
lang: en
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

# Load balancing and proxies: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Resolver and balancer

A channel first gets a list of addresses (a **resolver**: `static`, `dns` or your own), then a **balancer** keeps subchannels and picks one for each call. A streaming call stays wholly on the chosen server.

## Updating addresses

A DNS resolver does not learn about new pods until it refreshes the list: on a schedule or after losing a connection. Limit the connection lifetime on the server so that clients redistribute.

## One client, one connection

By default HTTP/2 limits the number of concurrent streams per connection; beyond it calls wait. See [performance](../12-performance/basics.en.md).

## Reference

| .NET setting | Purpose |
|---|---|
| `ServiceConfig.LoadBalancingConfigs` | `PickFirstConfig`, `RoundRobinConfig` |
| `static:///`, `dns:///` | the address scheme and resolver |
| `StaticResolverFactory` | a list of addresses in code |
| `Credentials` | required with such an address scheme |
| `UseGrpcWeb`, `EnableGrpcWeb` | gRPC-Web |

## Gotchas

### Gotcha 1. Replicas added, load did not spread

Old connections stayed on old servers.

### Gotcha 2. An L4 balancer in front of gRPC

One client = one server, however big the load.

### Gotcha 3. `round_robin` through an ordinary ClusterIP

The client sees one virtual address: nothing to alternate.

## Code review checklist

- [ ] It is clear where a server is chosen
- [ ] L7 or client-side balancing
- [ ] The client learns about address changes
- [ ] Connections are renewed from time to time
- [ ] The balancer takes health into account
- [ ] Browser access is solved

## Interview questions

**1. Why does L4 suit gRPC badly?**

<details><summary>Answer</summary>

A long-lived connection with many calls.

</details>

**2. What is L7 balancing?**

<details><summary>Answer</summary>

Spreading separate requests.

</details>

**3. The default policy?**

<details><summary>Answer</summary>

`pick_first`.

</details>

**4. What does a resolver do?**

<details><summary>Answer</summary>

Gives a list of addresses.

</details>

**5. Why a headless service?**

<details><summary>Answer</summary>

DNS returns the addresses of all pods.

</details>

**6. How is a stream balanced?**

<details><summary>Answer</summary>

One server for the whole stream.

</details>

**7. Trick: is scaling the server enough?**

<details><summary>Answer</summary>

No, not without redistributing connections.

</details>

**8. What is gRPC-Web?**

<details><summary>Answer</summary>

A protocol for browsers.

</details>

**9. What is transcoding?**

<details><summary>Answer</summary>

REST+JSON over the same methods.

</details>

**10. What does a service mesh do?**

<details><summary>Answer</summary>

A proxy next to a service balances by requests.

</details>

## Cheat sheet

```text
long-lived HTTP/2 connection -> L4 does not spread calls
client-side: resolver + round_robin; or L7 proxy / mesh
browser: gRPC-Web or JSON transcoding
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [gRPC Load Balancing](https://grpc.io/blog/grpc-load-balancing/)
- [gRPC client-side load balancing (.NET)](https://learn.microsoft.com/en-us/aspnet/core/grpc/loadbalancing)
- [gRPC-Web in ASP.NET Core](https://learn.microsoft.com/en-us/aspnet/core/grpc/grpcweb)
- [gRPC JSON transcoding](https://learn.microsoft.com/en-us/aspnet/core/grpc/json-transcoding)
- [Envoy: gRPC](https://www.envoyproxy.io/docs/envoy/latest/intro/arch_overview/other_protocols/grpc)
