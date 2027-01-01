---
title: "02 · gRPC: продвинутая теория"
lang: ru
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

# 02 · gRPC: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Поток ответов

Метод `Watch` возвращает `stream`: одно соединение, много сообщений. Проверим его без порта, в памяти:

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

- `Recv` возвращает сообщения по одному, затем ошибку: `io.EOF` — сервер закончил сам, иначе — код.
- Срок действует на **весь** поток. Для вечной подписки его не ставят, а отменяют контекст.
- Сервер обязан следить за `stream.Context()`: иначе горутина переживёт клиента.
- Поток привязан к одной копии сервера. После выпуска клиент переподключается — код для этого пишете вы.

Потоки нужны для подписки и больших выборок. Для обычного списка проще страницы.

## Перехватчики

Перехватчик (interceptor) — то же, что middleware в HTTP: код вокруг каждого вызова.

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

Порядок в `ChainUnaryInterceptor` — снаружи внутрь: журнал видит `Internal`, в который `recoverPanics` превратил панику. Без него паника завершила бы весь сервис: gRPC, в отличие от `net/http`, её не ловит.

Для потоков есть отдельный вид — `ChainStreamInterceptor`. Про него часто забывают, и часть методов остаётся без проверки прав.

## Подробности ошибки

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

Код говорит, **что** делать, `ErrorInfo.Reason` — почему, в виде, удобном для программы. `RetryInfo` подсказывает паузу.

## Сроки по цепочке

Контекст входящего вызова передают в исходящий: `client.Reserve(ctx, …)`. Остаток времени уедет со следующим запросом, и самый дальний сервис знает, сколько ждёт покупатель. `context.Background()` посреди цепочки этот срок теряет.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| бизнес-правила в методе gRPC | не проверить без сети | метод переводит сообщение в вызов пакета |
| тип из `.pb.go` по всему коду | контракт правит программой | свои типы внутри |
| повтор при `DeadlineExceeded` без ключа | двойной резерв | номер заказа в запросе |
| ответ на 50 МБ | предел 4 МБ на приём | страницы или поток |
| `Internal` с текстом SQL | утечка сведений | общий текст, подробности в журнал |

## Связанные материалы

- [Каркас сервиса](../01-service-skeleton/overview.ru.md)
- [Контракты и эволюция](../03-contracts/overview.ru.md)
- [gRPC и Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md)
- [Общение микросервисов](../../../microservices/modules/03-communication/overview.ru.md)

## Источники

- [gRPC: Error handling](https://grpc.io/docs/guides/error/)
- [gRPC: Interceptors](https://grpc.io/docs/guides/interceptors/)
- [bufconn](https://pkg.go.dev/google.golang.org/grpc/test/bufconn)
