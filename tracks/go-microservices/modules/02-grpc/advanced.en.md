---
title: "02 · gRPC: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 02-grpc
part: 1
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 02 · gRPC: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A stream of answers

The method `Watch` returns a `stream`: one connection, many messages. Let us check it without a port, in memory:

`stock/service_test.go`:

```go
package stock_test

import (
	"context"
	"net"
	"testing"
	"time"

	"google.golang.org/grpc"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/credentials/insecure"
	"google.golang.org/grpc/status"
	"google.golang.org/grpc/test/bufconn"

	stockv1 "shop/gen/stock/v1"
	"shop/stock"
)

func newClient(t *testing.T, opts ...grpc.ServerOption) stockv1.StockServiceClient {
	t.Helper()
	pipe := bufconn.Listen(1 << 20) // a network in memory
	server := grpc.NewServer(opts...)
	stockv1.RegisterStockServiceServer(server, stock.New(map[string]int32{"sencha": 5}))
	go server.Serve(pipe)
	t.Cleanup(server.Stop)

	conn, err := grpc.NewClient("passthrough:///memory",
		grpc.WithContextDialer(func(ctx context.Context, _ string) (net.Conn, error) { return pipe.DialContext(ctx) }),
		grpc.WithTransportCredentials(insecure.NewCredentials()))
	if err != nil {
		t.Fatal(err)
	}
	t.Cleanup(func() { conn.Close() })
	return stockv1.NewStockServiceClient(conn)
}

func TestWatchEndsWithDeadline(t *testing.T) {
	client := newClient(t)
	ctx, cancel := context.WithTimeout(t.Context(), 250*time.Millisecond)
	defer cancel()
	stream, err := client.Watch(ctx, &stockv1.WatchRequest{Sku: "sencha"})
	if err != nil {
		t.Fatal(err)
	}
	for count := 0; ; count++ {
		msg, err := stream.Recv()
		if err != nil {
			t.Logf("messages: %d, then %v", count, status.Code(err))
			if status.Code(err) != codes.DeadlineExceeded {
				t.Fatal(err)
			}
			return
		}
		if msg.GetLeft() != 5 {
			t.Fatalf("left %d", msg.GetLeft())
		}
	}
}
```

```bash
go test -v ./stock | grep -v "^ok\|=== \|PASS$"
```

```text
    service_test.go:48: messages: 3, then DeadlineExceeded
--- PASS: TestWatchEndsWithDeadline (0.25s)
```

- `Recv` returns messages one by one, then an error: `io.EOF` means the server finished by itself, otherwise there is a code.
- The deadline covers the **whole** stream. An endless subscription has none, its context is cancelled instead.
- The server has to watch `stream.Context()`: otherwise the goroutine outlives the client.
- A stream is tied to one copy of the server. After a release the client reconnects, and you write the code for it.

Streams are for subscriptions and big selections. For an ordinary list pages are simpler.

## Interceptors

An interceptor is the same as middleware in HTTP: code around every call.

`stock/interceptor_test.go`:

```go
package stock_test

import (
	"context"
	"fmt"
	"log/slog"
	"runtime/debug"
	"testing"
	"time"

	"google.golang.org/grpc"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/status"

	stockv1 "shop/gen/stock/v1"
)

func logCalls(ctx context.Context, req any, info *grpc.UnaryServerInfo, next grpc.UnaryHandler) (any, error) {
	start := time.Now()
	resp, err := next(ctx, req)
	fmt.Println("call", info.FullMethod, status.Code(err), time.Since(start) < time.Second)
	return resp, err
}

func recoverPanics(ctx context.Context, req any, info *grpc.UnaryServerInfo, next grpc.UnaryHandler) (resp any, err error) {
	defer func() {
		if p := recover(); p != nil {
			slog.Error("panic", "method", info.FullMethod, "value", p, "stack", len(debug.Stack()) > 0)
			err = status.Error(codes.Internal, "internal error") // no details for the client
		}
	}()
	return next(ctx, req)
}

func TestInterceptors(t *testing.T) {
	boom := func(ctx context.Context, req any, _ *grpc.UnaryServerInfo, next grpc.UnaryHandler) (any, error) {
		if req.(*stockv1.ReserveRequest).GetSku() == "bug" {
			panic("nil map")
		}
		return next(ctx, req)
	}
	client := newClient(t, grpc.ChainUnaryInterceptor(logCalls, recoverPanics, boom))
	client.Reserve(t.Context(), &stockv1.ReserveRequest{Sku: "sencha", Count: 1})
	_, err := client.Reserve(t.Context(), &stockv1.ReserveRequest{Sku: "bug", Count: 1})
	fmt.Println(err)
}
```

```bash
go test -run Interceptors ./stock -v
```

```text
call /shop.stock.v1.StockService/Reserve OK true
ERROR panic method=/shop.stock.v1.StockService/Reserve value="nil map" stack=true
call /shop.stock.v1.StockService/Reserve Internal true
rpc error: code = Internal desc = internal error
```

The order in `ChainUnaryInterceptor` is from outside inwards: the log sees `Internal`, into which `recoverPanics` turned the panic. Without it the panic would end the whole service: gRPC, unlike `net/http`, does not catch it.

Streams have a separate kind, `ChainStreamInterceptor`. It is often forgotten, and some of the methods stay without a check of rights.

## Error details

`cmd/details/main.go`:

```go
package main

import (
	"fmt"
	"time"

	"google.golang.org/genproto/googleapis/rpc/errdetails"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/status"
	"google.golang.org/protobuf/types/known/durationpb"
)

func overloaded() error {
	st := status.New(codes.ResourceExhausted, "the warehouse is busy")
	st, err := st.WithDetails(
		&errdetails.ErrorInfo{Reason: "QUEUE_FULL", Domain: "stock.shop"},
		&errdetails.RetryInfo{RetryDelay: durationpb.New(2 * time.Second)},
	)
	if err != nil {
		return err
	}
	return st.Err()
}

func main() {
	err := overloaded() // the client gets the same thing over the network
	for _, detail := range status.Convert(err).Details() {
		switch d := detail.(type) {
		case *errdetails.ErrorInfo:
			fmt.Println("reason:", d.GetReason())
		case *errdetails.RetryInfo:
			fmt.Println("retry in:", d.GetRetryDelay().AsDuration())
		}
	}
}
```

```bash
go run ./cmd/details
```

```text
reason: QUEUE_FULL
retry in: 2s
```

The code says **what** to do, `ErrorInfo.Reason` says why, in a form convenient for a program. `RetryInfo` suggests the pause.

## Deadlines along a chain

The context of an incoming call is passed to the outgoing one: `client.Reserve(ctx, …)`. The rest of the time travels with the next request, and the farthest service knows how long the customer waits. `context.Background()` in the middle of a chain loses this deadline.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| business rules in a gRPC method | cannot be checked without a network | the method turns a message into a call of a package |
| a type from `.pb.go` all over the code | the contract rules the program | your own types inside |
| a repeat on `DeadlineExceeded` without a key | a double reservation | the order number in the request |
| an answer of 50 MB | the receive limit is 4 MB | pages or a stream |
| `Internal` with an SQL text | a leak of information | a general text, details in the log |

## Related materials

- [Service skeleton](../01-service-skeleton/overview.en.md)
- [Contracts and evolution](../03-contracts/overview.en.md)
- [gRPC and Protocol Buffers](../../../grpc-and-protobuf/overview.en.md)
- [Microservice communication](../../../microservices/modules/03-communication/overview.en.md)

## Sources

- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Interceptors](https://grpc.io/docs/guides/interceptors/)
- [bufconn](https://pkg.go.dev/google.golang.org/grpc/test/bufconn)
