---
title: "04 · Брокеры сообщений"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 04-messaging
part: 1
levels: [1, 2, 3, 4]
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Брокеры сообщений

🌐 **Русский** · [English](overview.en.md)

> Брокер — почтовое отделение между сервисами: отправитель оставил сообщение и ушёл, получатель заберёт, когда сможет.

## Коротко

Модуль учит публиковать события и надёжно их обрабатывать: NATS JetStream и Kafka из Go, подтверждения, повторы и сообщения, которые обработать не удаётся.

## Ключевые идеи

- Публикация закончена, когда брокер её подтвердил.
- Сообщение подтверждают **после** работы, поэтому оно может прийти дважды.
- Временная ошибка — повтор с паузой; постоянная — отложить и разобраться.
- Порядок есть только внутри одного ключа.

## Минимальный пример

Понадобится NATS: `docker run --name learn-nats -p 127.0.0.1:4222:4222 -d nats:2 -js`.

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/nats-io/nats.go"
	"github.com/nats-io/nats.go/jetstream"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 10*time.Second)
	defer cancel()
	conn, err := nats.Connect("127.0.0.1:4222")
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	js, err := jetstream.New(conn)
	if err != nil {
		log.Fatal(err)
	}

	if _, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{Name: "ORDERS", Subjects: []string{"orders.*"}}); err != nil {
		log.Fatal(err)
	}
	for number := 1001; number <= 1003; number++ {
		ack, err := js.Publish(ctx, "orders.created", fmt.Appendf(nil, "order %d", number))
		if err != nil {
			log.Fatal(err) // the broker did not confirm: the message may be lost
		}
		fmt.Println("stored under number", ack.Sequence)
	}

	stock, err := js.CreateOrUpdateConsumer(ctx, "ORDERS", jetstream.ConsumerConfig{
		Durable: "stock", AckPolicy: jetstream.AckExplicitPolicy,
	})
	if err != nil {
		log.Fatal(err)
	}
	batch, err := stock.Fetch(3, jetstream.FetchMaxWait(2*time.Second))
	if err != nil {
		log.Fatal(err)
	}
	for msg := range batch.Messages() {
		fmt.Println("stock got:", string(msg.Data()))
		if err := msg.Ack(); err != nil {
			log.Fatal(err)
		}
	}
	js.DeleteStream(ctx, "ORDERS") // only for the lesson
}
```

```text
stored under number 4
stored under number 5
stored under number 6
stock got: order 1001
stock got: order 1002
stock got: order 1003
```

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| «заказ создан», узнать должны многие | событие через брокер |
| ответ нужен, чтобы продолжить | [gRPC](../02-grpc/overview.ru.md) |
| фоновая работа внутри одного сервиса | очередь в базе |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | NATS JetStream: публикация, подтверждение, повтор |
| [2. Продвинутая теория](advanced.ru.md) | Kafka из Go, повторы с паузой, сообщения-неудачники |
| [3. Экспертная теория](expert.ru.md) | порядок, дубликаты, остановка потребителя, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 04-messaging level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 04-messaging level 6` |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Данные и outbox](../05-data-and-outbox/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)
- [Событийная архитектура](../../../microservices/modules/08-event-driven/overview.ru.md)
