---
title: "02 · gRPC: базовая теория"
lang: ru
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

# 02 · gRPC: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [каркас сервиса](../01-service-skeleton/overview.ru.md), [основы Protocol Buffers](../../../grpc-and-protobuf/modules/02-protobuf-basics/overview.ru.md) · **Время:** ~60 мин

## О чём этот модуль

Прежде чем принять заказ, надо узнать у склада, есть ли чай, и отложить его. Это вызов чужого сервиса по сети: он может опоздать, отказать или не дойти. К концу модуля читатель умеет:

- описать контракт и получить по нему код;
- написать сервер и клиент;
- отличать отказ от сбоя и ограничивать ожидание.

## Модель: бланк заявки

Заказы и склад договорились о бланке: какие графы, что в них пишут. Бланк печатает типография (генератор), поэтому обе стороны заполняют одинаковый. Письмо с бланком уходит курьером, и на конверте написано «ответить до 12:00» — **срок** (deadline). После срока ответ уже никому не нужен, и склад вправе не трудиться.

```mermaid
sequenceDiagram
  participant O as orders
  participant S as stock
  O->>S: Reserve(sencha, 2), срок 1 с
  S-->>O: left = 3
  O->>S: Reserve(sencha, 9)
  S-->>O: FailedPrecondition: only 3 left
```

## Подготовка

Нужны `buf` и два плагина:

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

Контракт из [обзора](overview.ru.md) сохраните в `proto/shop/stock/v1/stock.proto`.

```bash
buf lint && buf generate
ls gen/stock/v1
```

```text
stock.pb.go
stock_grpc.pb.go
```

`buf lint` проверяет стиль, `buf generate` пишет код. В первом файле — сообщения, во втором — клиент и интерфейс сервера. Их не правят руками. Затем `go mod tidy` скачает библиотеки.

## Сервер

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

- Метод `Reserve` получает `context` и сообщение, возвращает сообщение или ошибку.
- `UnimplementedStockServiceServer` нужен, чтобы сервис собирался после добавления методов в контракт.
- `GetCount()` безопаснее поля: работает и на `nil`.
- Ошибку создаёт `status.Errorf` с кодом. Обычная `error` уйдёт клиенту как `Unknown`.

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

`GracefulStop` — та же [мягкая остановка](../01-service-skeleton/overview.ru.md): ждёт начатые вызовы.

## Клиент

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

- `NewClient` не соединяется сразу: соединение откроется при первом вызове и само восстановится после обрыва. Одного `conn` хватает на всю программу.
- `insecure` — только для урока. Шифрование — в модуле о безопасности.
- «Осталось 3» — не сбой, а ответ: покупателю отказывают вежливо. «Нет такого товара» — ошибка в данных.

## Срок вызова

Остановим склад и повторим:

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

Каждый вызов ждал свою секунду и не дольше. `WaitForReady` просит подождать соединения до срока; без него вызов упал бы сразу с кодом `Unavailable`. Если убрать срок, программа будет ждать вечно.

| Код | Что значит | Что делать |
|---|---|---|
| `InvalidArgument` | неверный запрос | исправить, не повторять |
| `NotFound` | нет такого | сообщить |
| `FailedPrecondition` | сейчас нельзя | отказать |
| `Unavailable` | сервис недоступен | можно повторить |
| `DeadlineExceeded` | срок вышел | неизвестно, выполнено ли |
| `Internal` | ошибка на той стороне | в журнал |

`DeadlineExceeded` коварен: склад мог отложить чай и не успеть ответить. Поэтому в запросе есть `order_id`: повтор по нему можно распознать.

## Когда использовать

| Критерий | gRPC | HTTP + JSON | Сообщения |
|---|---|---|---|
| контракт | обязателен, проверяется | OpenAPI, по желанию | схема событий |
| браузер | через шлюз | да | нет |
| размер и скорость | меньше, быстрее | читается глазами | зависит от брокера |
| сосед выключен | ошибка | ошибка | сообщение подождёт |

**Не подходит:** открытый API для чужих разработчиков, один простой вызов в маленькой системе.

## Попробуйте сами

<details>
<summary>Уберите `WaitForReady(true)` и запустите клиент без сервера.</summary>


Ошибки `Unavailable` придут почти сразу, без секунды ожидания.


</details>

<details>
<summary>Верните из `Reserve` обычную `errors.New("sold out")`.</summary>


Клиент увидит код `Unknown` и не сможет отличить отказ от сбоя.


</details>

## Ошибки новичка

- ❌ Вызов без срока → ✅ `context.WithTimeout` всегда.
- ❌ Новый `NewClient` на каждый запрос → ✅ один на программу.
- ❌ Разбирать текст ошибки → ✅ `status.Code(err)`.
- ❌ Править сгенерированный файл → ✅ изменить `.proto` и создать заново.

## Итоги

- `.proto` → генератор → сервер и клиент.
- Код ошибки решает, что делать дальше.
- Срок есть у каждого вызова.

**Дальше:** контракт придётся менять, не ломая соседей, — [модуль 03](../03-contracts/overview.ru.md).

## Связанные материалы

- [Каркас сервиса](../01-service-skeleton/overview.ru.md)
- [Контракты и эволюция](../03-contracts/overview.ru.md)
- [gRPC и Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md)
- [Общение микросервисов](../../../microservices/modules/03-communication/overview.ru.md)

## Источники

- [gRPC: Go basics](https://grpc.io/docs/languages/go/basics/)
- [gRPC: Deadlines](https://grpc.io/docs/guides/deadlines/)
- [gRPC: Status codes](https://grpc.io/docs/guides/status-codes/)
