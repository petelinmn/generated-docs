---
title: "02 · gRPC: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 02-grpc
part: 1
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · gRPC: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~50 min

## Why a new copy is idle

gRPC keeps one long connection. An ordinary load balancer distributes **connections** and not calls, so all the load goes to the copy the client connected to.

`cmd/balance/main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"net"

	"google.golang.org/grpc"
	"google.golang.org/grpc/credentials/insecure"
	"google.golang.org/grpc/resolver"
	"google.golang.org/grpc/resolver/manual"

	stockv1 "shop/gen/stock/v1"
	"shop/stock"
)

func main() {
	hits := map[string]int{}
	var addresses []resolver.Address
	for _, name := range []string{"A", "B"} { // two copies of the warehouse
		listener, err := net.Listen("tcp", "127.0.0.1:0")
		if err != nil {
			log.Fatal(err)
		}
		count := func(ctx context.Context, req any, _ *grpc.UnaryServerInfo, next grpc.UnaryHandler) (any, error) {
			hits[name]++ // calls go one by one here
			return next(ctx, req)
		}
		server := grpc.NewServer(grpc.UnaryInterceptor(count))
		stockv1.RegisterStockServiceServer(server, stock.New(map[string]int32{"sencha": 1000}))
		go server.Serve(listener)
		defer server.Stop()
		addresses = append(addresses, resolver.Address{Addr: listener.Addr().String()})
	}

	for _, policy := range []string{"pick_first", "round_robin"} {
		clear(hits)
		names := manual.NewBuilderWithScheme("shop") // in Kubernetes: dns:///stock-headless:50051
		names.InitialState(resolver.State{Addresses: addresses})
		conn, err := grpc.NewClient("shop:///stock", grpc.WithResolvers(names),
			grpc.WithTransportCredentials(insecure.NewCredentials()),
			grpc.WithDefaultServiceConfig(fmt.Sprintf(`{"loadBalancingConfig":[{"%s":{}}]}`, policy)))
		if err != nil {
			log.Fatal(err)
		}
		client := stockv1.NewStockServiceClient(conn)
		for range 100 {
			if _, err := client.Reserve(context.Background(), &stockv1.ReserveRequest{Sku: "sencha", Count: 1}); err != nil {
				log.Fatal(err)
			}
		}
		conn.Close()
		fmt.Println(policy, hits)
	}
}
```

```bash
go run ./cmd/balance
```

```text
pick_first map[A:100]
round_robin map[A:50 B:50]
```

`pick_first` is the default rule. `round_robin` connects to all addresses and alternates calls.

| The way in Kubernetes | How | When |
|---|---|---|
| client-side balancing | `dns:///stock:50051` and a Service without ClusterIP (headless) | few services |
| a [service mesh](../../../microservices/modules/14-sidecar-and-service-mesh/overview.en.md) | a proxy divides calls | the mesh already exists |
| xDS | addresses from a control server | a big system |

DNS is read again when a connection breaks, so new copies stay unseen for long. `keepalive.ServerParameters{MaxConnectionAge: …}` on the server helps: clients reconnect regularly.

## Reference of settings

| Setting | Side | By default |
|---|---|---|
| `MaxRecvMsgSize` | both | 4 MB |
| `MaxConcurrentStreams` | server | no limit in grpc-go |
| `keepalive.ServerParameters.MaxConnectionAge` | server | infinite |
| `keepalive.ClientParameters.Time` | client | off |
| `keepalive.EnforcementPolicy.MinTime` | server | 5 minutes: more often means a break |
| `WaitForReady` | a call | `false` |
| `retryPolicy` in the service config | client | none |

A client with `Time: 10s` and a server with the default `MinTime` give the error `too_many_pings`: configure both sides.

## Retries in gRPC itself

```json
{"methodConfig": [{
  "name": [{"service": "shop.stock.v1.StockService"}],
  "timeout": "1s",
  "retryPolicy": {"maxAttempts": 3, "initialBackoff": "0.1s",
    "maxBackoff": "1s", "backoffMultiplier": 2,
    "retryableStatusCodes": ["UNAVAILABLE"]}}]}
```

The string is passed to `grpc.WithDefaultServiceConfig`. Only what is [safe to repeat](../../../grpc-and-protobuf/modules/09-retries-and-resilience/overview.en.md) may be repeated. The deadline is common for all attempts.

## An alternative: Connect

The library `connectrpc.com/connect` creates handlers of ordinary `net/http` from the same `.proto`. They understand gRPC, gRPC-Web and a simple POST with JSON, so they can be called from a browser and `curl`. The price is fewer ready features: balancing and xDS come only with grpc-go.

## Gotchas

- **`grpc.Dial` and `WithBlock`** are deprecated: `NewClient` connects lazily, and "wait for a connection" is `WaitForReady` or a health check.
- **A cancellation by the client** comes to the server as `context.Canceled`. It does not undo a write that has begun.
- **Headers** (`metadata`) are only ASCII and lower case; for bytes the name ends with `-bin`.
- **Messages must not be copied** like ordinary structs and compared with `==`: use `proto.Clone`, `proto.Equal`.
- **`GracefulStop`** waits for endless streams too: add a deadline and call `Stop` after it.

## Interview questions

<details>
<summary>How does a gRPC deadline differ from a timeout?</summary>


It is a moment in time that is passed along the chain of calls.


</details>

<details>
<summary>Why is the load uneven behind an ordinary load balancer?</summary>


It divides connections, and gRPC keeps one and sends everything over it.


</details>

<details>
<summary>Which code to return if there are not enough goods?</summary>


`FailedPrecondition`: the request is right, but the state does not allow it.


</details>

<details>
<summary>How does `Unavailable` differ from `Internal`?</summary>


The first is temporary and may be repeated; the second is an error in the program.


</details>

<details>
<summary>A call returned `DeadlineExceeded`. Was it done?</summary>


Unknown: the server may have finished the work.


</details>

<details>
<summary>What happens on a panic in a handler?</summary>


The process falls if there is no interceptor with `recover`.


</details>

<details>
<summary>Why embed `Unimplemented…Server`?</summary>


So that new methods of the contract do not break the build; they return `Unimplemented`.


</details>

<details>
<summary>How to check a server without a port?</summary>


`bufconn`: real gRPC over memory.


</details>

<details>
<summary>How many connections to open?</summary>


One; a pool is needed only under a very high load on one connection.


</details>

<details>
<summary>Can gRPC be called from a browser?</summary>


Not directly; through gRPC-Web, a gateway or Connect.


</details>

## Code review checklist

- Every call has a deadline, the context is passed on.
- Error codes are chosen by meaning.
- A changing call carries an idempotency key.
- Interceptors stand on streams too.
- Balancing is checked with two copies.
- `.pb.go` types do not leave the API layer.

## Related materials

- [Service skeleton](../01-service-skeleton/overview.en.md)
- [Contracts and evolution](../03-contracts/overview.en.md)
- [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)
- [Microservice communication](../../../microservices/modules/03-communication/overview.en.md)

## Sources

- [gRPC: Load balancing](https://grpc.io/docs/guides/custom-load-balancing/)
- [gRPC: Keepalive](https://grpc.io/docs/guides/keepalive/)
- [gRPC: Service config](https://grpc.io/docs/guides/service-config/)
- [Connect for Go](https://connectrpc.com/docs/go/getting-started/)
