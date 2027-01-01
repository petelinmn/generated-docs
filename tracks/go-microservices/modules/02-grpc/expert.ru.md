---
title: "02 · gRPC: экспертная теория"
lang: ru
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

# 02 · gRPC: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~50 мин

## Почему новая копия простаивает

gRPC держит одно долгое соединение. Обычный балансировщик распределяет **соединения**, а не вызовы, поэтому вся нагрузка идёт в ту копию, куда соединились.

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

`pick_first` — правило по умолчанию. `round_robin` соединяется со всеми адресами и чередует вызовы.

| Способ в Kubernetes | Как | Когда |
|---|---|---|
| клиентская балансировка | `dns:///stock:50051` и Service без ClusterIP (headless) | мало сервисов |
| [сетка сервисов](../../../microservices/modules/14-sidecar-and-service-mesh/overview.ru.md) | прокси делит вызовы | сетка уже есть |
| xDS | адреса от управляющего сервера | большая система |

DNS перечитывается при обрыве соединения, поэтому новые копии долго не видны. Помогает `keepalive.ServerParameters{MaxConnectionAge: …}` на сервере: клиенты регулярно переподключаются.

## Справочник настроек

| Настройка | Сторона | По умолчанию |
|---|---|---|
| `MaxRecvMsgSize` | обе | 4 МБ |
| `MaxConcurrentStreams` | сервер | без предела в grpc-go |
| `keepalive.ServerParameters.MaxConnectionAge` | сервер | бесконечно |
| `keepalive.ClientParameters.Time` | клиент | выключено |
| `keepalive.EnforcementPolicy.MinTime` | сервер | 5 минут: чаще — разрыв |
| `WaitForReady` | вызов | `false` |
| `retryPolicy` в service config | клиент | нет |

Клиент с `Time: 10s` и сервер с `MinTime` по умолчанию дадут ошибку `too_many_pings`: настраивайте обе стороны.

## Повторы в самом gRPC

```json
{"methodConfig": [{
  "name": [{"service": "shop.stock.v1.StockService"}],
  "timeout": "1s",
  "retryPolicy": {"maxAttempts": 3, "initialBackoff": "0.1s",
    "maxBackoff": "1s", "backoffMultiplier": 2,
    "retryableStatusCodes": ["UNAVAILABLE"]}}]}
```

Строку передают в `grpc.WithDefaultServiceConfig`. Повторять можно только [безопасное при повторе](../../../grpc-and-protobuf/modules/09-retries-and-resilience/overview.ru.md). Срок общий на все попытки.

## Альтернатива: Connect

Библиотека `connectrpc.com/connect` создаёт по тому же `.proto` обработчики обычного `net/http`. Они понимают gRPC, gRPC-Web и простой POST с JSON, поэтому их можно вызвать из браузера и `curl`. Цена — меньше готовых возможностей: балансировку и xDS даёт только grpc-go.

## Подвохи

- **`grpc.Dial` и `WithBlock`** устарели: `NewClient` соединяется лениво, а «подождать соединения» — это `WaitForReady` или проверка здоровья.
- **Отмена клиентом** приходит серверу как `context.Canceled`. Начатую запись это не отменяет.
- **Заголовки** (`metadata`) — только ASCII и в нижнем регистре; для байтов имя оканчивается на `-bin`.
- **Сообщения нельзя копировать** как обычные структуры и сравнивать `==`: используйте `proto.Clone`, `proto.Equal`.
- **`GracefulStop`** ждёт и бесконечные потоки: добавьте срок, после него `Stop`.

## Вопросы с собеседований

<details>
<summary>Чем срок gRPC отличается от таймаута?</summary>


Это момент времени, который передаётся дальше по цепочке вызовов.


</details>

<details>
<summary>Почему за обычным балансировщиком нагрузка неровная?</summary>


Он делит соединения, а gRPC держит одно и шлёт по нему всё.


</details>

<details>
<summary>Какой код вернуть, если товара не хватает?</summary>


`FailedPrecondition`: запрос верный, но состояние не позволяет.


</details>

<details>
<summary>Чем `Unavailable` отличается от `Internal`?</summary>


Первый временный, его можно повторить; второй — ошибка в программе.


</details>

<details>
<summary>Вызов вернул `DeadlineExceeded`. Выполнен ли он?</summary>


Неизвестно: сервер мог закончить работу.


</details>

<details>
<summary>Что будет при панике в обработчике?</summary>


Процесс упадёт, если нет перехватчика с `recover`.


</details>

<details>
<summary>Зачем встраивать `Unimplemented…Server`?</summary>


Чтобы новые методы контракта не ломали сборку; они вернут `Unimplemented`.


</details>

<details>
<summary>Как проверить сервер без порта?</summary>


`bufconn`: настоящий gRPC поверх памяти.


</details>

<details>
<summary>Сколько соединений открывать?</summary>


Одно; пул нужен только при очень высокой нагрузке на одно соединение.


</details>

<details>
<summary>Можно ли вызвать gRPC из браузера?</summary>


Напрямую нет; через gRPC-Web, шлюз или Connect.


</details>

## Чек-лист code review

- У каждого вызова есть срок, контекст передан дальше.
- Коды ошибок выбраны по смыслу.
- Изменяющий вызов несёт ключ идемпотентности.
- Перехватчики стоят и на потоках.
- Балансировка проверена на двух копиях.
- Типы `.pb.go` не выходят за пределы слоя API.

## Связанные материалы

- [Каркас сервиса](../01-service-skeleton/overview.ru.md)
- [Контракты и эволюция](../03-contracts/overview.ru.md)
- [gRPC и Protocol Buffers](../../../grpc-and-protobuf/overview.ru.md)
- [Общение микросервисов](../../../microservices/modules/03-communication/overview.ru.md)

## Источники

- [gRPC: Load balancing](https://grpc.io/docs/guides/custom-load-balancing/)
- [gRPC: Keepalive](https://grpc.io/docs/guides/keepalive/)
- [gRPC: Service config](https://grpc.io/docs/guides/service-config/)
- [Connect for Go](https://connectrpc.com/docs/go/getting-started/)
