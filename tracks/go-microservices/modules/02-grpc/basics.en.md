---
title: "02 · gRPC: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 02-grpc
part: 1
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · gRPC: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the service skeleton](../01-service-skeleton/overview.en.md), [Protocol Buffers basics](../../../grpc-and-protobuf/modules/02-protobuf-basics/overview.en.md) · **Time:** ~60 min

## What this module is about

Before an order is accepted, the warehouse has to be asked whether there is tea, and the tea has to be set aside. This is a call of another service over the network: it may be late, refuse or not arrive. By the end of the module the reader can:

- describe a contract and get code from it;
- write a server and a client;
- tell a refusal from a failure and limit waiting.

## Model: a request form

Orders and the warehouse agreed on a form: which boxes it has and what is written in them. The form is printed by a printing house (a generator), so both sides fill in the same one. The letter with the form goes by courier, and the envelope says "answer before 12:00", the **deadline**. After it nobody needs the answer, and the warehouse may save its effort.

```mermaid
sequenceDiagram
  participant O as orders
  participant S as stock
  O->>S: Reserve(sencha, 2), deadline 1 s
  S-->>O: left = 3
  O->>S: Reserve(sencha, 9)
  S-->>O: FailedPrecondition: only 3 left
```

## Preparation

`buf` and two plugins are needed:

```text
go install github.com/bufbuild/buf/cmd/buf@latest
go install google.golang.org/protobuf/cmd/protoc-gen-go@latest
go install google.golang.org/grpc/cmd/protoc-gen-go-grpc@latest
go mod init shop
```

`buf.yaml`:

```yaml
version: v2
modules:
  - path: proto
```

`buf.gen.yaml`:

```yaml
version: v2
plugins:
  - local: protoc-gen-go
    out: .
    opt: module=shop
  - local: protoc-gen-go-grpc
    out: .
    opt: module=shop
```

Save the contract from the [overview](overview.en.md) to `proto/shop/stock/v1/stock.proto`.

```bash
buf lint && buf generate
ls gen/stock/v1
```

```text
stock.pb.go
stock_grpc.pb.go
```

`buf lint` checks the style, `buf generate` writes the code. The first file has the messages, the second the client and the interface of the server. They are not edited by hand. Then `go mod tidy` downloads the libraries.

## The server

`stock/service.go`:

```go
package stock

import (
	"context"
	"sync"
	"time"

	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/status"

	stockv1 "shop/gen/stock/v1"
)

type Service struct {
	stockv1.UnimplementedStockServiceServer
	mu   sync.Mutex
	left map[string]int32
}

func New(left map[string]int32) *Service { return &Service{left: left} }

func (s *Service) Reserve(ctx context.Context, req *stockv1.ReserveRequest) (*stockv1.ReserveResponse, error) {
	if req.GetCount() <= 0 {
		return nil, status.Errorf(codes.InvalidArgument, "count must be positive, got %d", req.GetCount())
	}
	s.mu.Lock()
	defer s.mu.Unlock()
	left, ok := s.left[req.GetSku()]
	if !ok {
		return nil, status.Errorf(codes.NotFound, "no goods %q", req.GetSku())
	}
	if left < req.GetCount() {
		return nil, status.Errorf(codes.FailedPrecondition, "only %d left", left)
	}
	s.left[req.GetSku()] = left - req.GetCount()
	return &stockv1.ReserveResponse{Left: s.left[req.GetSku()]}, nil
}

func (s *Service) Watch(req *stockv1.WatchRequest, stream stockv1.StockService_WatchServer) error {
	for {
		s.mu.Lock()
		left := s.left[req.GetSku()]
		s.mu.Unlock()
		if err := stream.Send(&stockv1.WatchResponse{Left: left}); err != nil {
			return err
		}
		select {
		case <-stream.Context().Done(): // the client left or its deadline passed
			return stream.Context().Err()
		case <-time.After(100 * time.Millisecond):
		}
	}
}
```

- The method `Reserve` takes a `context` and a message, returns a message or an error.
- `UnimplementedStockServiceServer` is needed for the service to build after methods are added to the contract.
- `GetCount()` is safer than the field: it works on `nil` too.
- An error is created by `status.Errorf` with a code. An ordinary `error` goes to the client as `Unknown`.

`cmd/stock/main.go`:

```go
package main

import (
	"context"
	"log"
	"net"
	"os"
	"os/signal"
	"syscall"

	"google.golang.org/grpc"

	stockv1 "shop/gen/stock/v1"
	"shop/stock"
)

func main() {
	ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
	defer stop()
	listener, err := net.Listen("tcp", "127.0.0.1:50051")
	if err != nil {
		log.Fatal(err)
	}
	server := grpc.NewServer()
	stockv1.RegisterStockServiceServer(server, stock.New(map[string]int32{"sencha": 5}))
	go func() {
		<-ctx.Done()
		server.GracefulStop() // waits for the calls in progress
	}()
	if err := server.Serve(listener); err != nil {
		log.Fatal(err)
	}
}
```

`GracefulStop` is the same [graceful shutdown](../01-service-skeleton/overview.en.md): it waits for the calls in progress.

## The client

`cmd/orders/main.go`:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"google.golang.org/grpc"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/credentials/insecure"
	"google.golang.org/grpc/status"

	stockv1 "shop/gen/stock/v1"
)

func main() {
	conn, err := grpc.NewClient("127.0.0.1:50051", grpc.WithTransportCredentials(insecure.NewCredentials()))
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	client := stockv1.NewStockServiceClient(conn)

	for _, req := range []*stockv1.ReserveRequest{
		{OrderId: "1001", Sku: "sencha", Count: 2},
		{OrderId: "1002", Sku: "sencha", Count: 9},
		{OrderId: "1003", Sku: "coffee", Count: 1},
		{OrderId: "1004", Sku: "sencha"},
	} {
		ctx, cancel := context.WithTimeout(context.Background(), time.Second)
		resp, err := client.Reserve(ctx, req, grpc.WaitForReady(true))
		cancel()
		switch status.Code(err) {
		case codes.OK:
			fmt.Println(req.GetOrderId(), "reserved, left", resp.GetLeft())
		case codes.FailedPrecondition:
			fmt.Println(req.GetOrderId(), "refuse the customer:", status.Convert(err).Message())
		default:
			fmt.Println(req.GetOrderId(), "error:", err)
		}
	}
}
```

```bash
go build -o stock.exe ./cmd/stock && go build -o orders.exe ./cmd/orders
./stock.exe & 
./orders.exe
kill $!
```

```text
1001 reserved, left 3
1002 refuse the customer: only 3 left
1003 error: rpc error: code = NotFound desc = no goods "coffee"
1004 error: rpc error: code = InvalidArgument desc = count must be positive, got 0
```

- `NewClient` does not connect at once: the connection opens at the first call and recovers after a break by itself. One `conn` is enough for the whole program.
- `insecure` is only for the lesson. Encryption is in the module about security.
- "3 left" is not a failure but an answer: the customer is refused politely. "No such goods" is a mistake in the data.

## The deadline of a call

Let us stop the warehouse and repeat:

```bash
time -p ./orders.exe
```

```text
1001 error: rpc error: code = DeadlineExceeded desc = latest balancer error: connection error: desc = "transport: Error while dialing: dial tcp 127.0.0.1:50051: connectex: No connection could be made because the target machine actively refused it."
1002 error: rpc error: code = DeadlineExceeded desc = latest balancer error: connection error: desc = "transport: Error while dialing: dial tcp 127.0.0.1:50051: connectex: No connection could be made because the target machine actively refused it."
1003 error: rpc error: code = DeadlineExceeded desc = latest balancer error: connection error: desc = "transport: Error while dialing: dial tcp 127.0.0.1:50051: connectex: No connection could be made because the target machine actively refused it."
1004 error: rpc error: code = DeadlineExceeded desc = latest balancer error: connection error: desc = "transport: Error while dialing: dial tcp 127.0.0.1:50051: connectex: No connection could be made because the target machine actively refused it."
real 4.07
user 0.03
sys 0.03
```

Every call waited for its second and no longer. `WaitForReady` asks to wait for a connection until the deadline; without it the call would fail at once with the code `Unavailable`. If the deadline is removed, the program waits for ever.

| Code | What it means | What to do |
|---|---|---|
| `InvalidArgument` | a wrong request | fix it, do not repeat |
| `NotFound` | there is no such thing | report |
| `FailedPrecondition` | not possible now | refuse |
| `Unavailable` | the service is unavailable | may be repeated |
| `DeadlineExceeded` | the time is over | it is unknown whether it was done |
| `Internal` | an error on that side | to the log |

`DeadlineExceeded` is treacherous: the warehouse may have set the tea aside and not had time to answer. That is why the request has an `order_id`: a repeat can be recognised by it.

## When to use

| Criterion | gRPC | HTTP + JSON | Messages |
|---|---|---|---|
| a contract | obligatory, checked | OpenAPI, if you wish | an event schema |
| a browser | through a gateway | yes | no |
| size and speed | smaller, faster | readable by eye | depends on the broker |
| the neighbour is off | an error | an error | the message waits |

**Does not fit:** a public API for foreign developers, one simple call in a small system.

## Try it yourself

<details>
<summary>Remove `WaitForReady(true)` and run the client without the server.</summary>


`Unavailable` errors come almost at once, without a second of waiting.


</details>

<details>
<summary>Return an ordinary `errors.New("sold out")` from `Reserve`.</summary>


The client sees the code `Unknown` and cannot tell a refusal from a failure.


</details>

## Beginner mistakes

- ❌ A call without a deadline → ✅ always `context.WithTimeout`.
- ❌ A new `NewClient` for every request → ✅ one per program.
- ❌ Parsing the error text → ✅ `status.Code(err)`.
- ❌ Editing a generated file → ✅ change the `.proto` and generate again.

## Summary

- `.proto` → a generator → a server and a client.
- The error code decides what to do next.
- Every call has a deadline.

**Next:** the contract will have to change without breaking the neighbours, see [module 03](../03-contracts/overview.en.md).

## Related materials

- [Service skeleton](../01-service-skeleton/overview.en.md)
- [Contracts and evolution](../03-contracts/overview.en.md)
- [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)
- [Microservice communication](../../../microservices/modules/03-communication/overview.en.md)

## Sources

- [gRPC: Go basics](https://grpc.io/docs/languages/go/basics/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
