---
title: "04 · Брокеры сообщений: продвинутая теория"
lang: ru
track: go-microservices
kind: module
doc: advanced
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Брокеры сообщений: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~50 мин

## Kafka из Go

Контейнер для проверки: `docker run --name learn-kafka -p 127.0.0.1:9092:9092 -d apache/kafka:4.3.1`. Клиент: `go get github.com/twmb/franz-go`.

```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/twmb/franz-go/pkg/kgo"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
	defer cancel()
	producer, err := kgo.NewClient(kgo.SeedBrokers("127.0.0.1:9092"), kgo.AllowAutoTopicCreation())
	if err != nil {
		log.Fatal(err)
	}
	defer producer.Close()
	for _, event := range []struct{ order, text string }{
		{"1001", "created"}, {"1002", "created"}, {"1001", "paid"}, {"1001", "sent"}, {"1002", "cancelled"},
	} {
		record := &kgo.Record{Topic: "orders", Key: []byte(event.order), Value: []byte(event.text)}
		if err := producer.ProduceSync(ctx, record).FirstErr(); err != nil {
			log.Fatal(err)
		}
	}

	consumer, err := kgo.NewClient(
		kgo.SeedBrokers("127.0.0.1:9092"),
		kgo.ConsumerGroup("stock"), kgo.ConsumeTopics("orders"),
		kgo.ConsumeResetOffset(kgo.NewOffset().AtStart()),
		kgo.DisableAutoCommit(),
	)
	if err != nil {
		log.Fatal(err)
	}
	defer consumer.Close()
	history := map[string][]string{}
	for got := 0; got < 5; {
		fetches := consumer.PollFetches(ctx)
		if err := fetches.Err(); err != nil {
			log.Fatal(err)
		}
		fetches.EachRecord(func(r *kgo.Record) {
			history[string(r.Key)] = append(history[string(r.Key)], string(r.Value))
			got++
		})
		if err := consumer.CommitUncommittedOffsets(ctx); err != nil { // only after the work
			log.Fatal(err)
		}
	}
	fmt.Println("1001:", history["1001"])
	fmt.Println("1002:", history["1002"])
}
```

```text
1001: [created paid sent]
1002: [created cancelled]
```

- **Ключ** — номер заказа: события одного заказа попадают в одну часть (partition) и приходят по порядку. Между разными заказами порядка нет.
- `ProduceSync` ждёт подтверждения. В настоящем сервисе чаще `Produce` с обработчиком: клиент сам собирает пачки.
- `DisableAutoCommit` и `CommitUncommittedOffsets` после работы — то же «подпись после дела». Автоматическая отметка по таймеру может подтвердить ещё не сделанное.
- Отметка ставится на **место в части**, а не на сообщение. Пропустить одно и вернуться к нему позже нельзя.

Последнее — главное отличие от NATS: неудачное сообщение в Kafka держит за собой всю часть.

| Что делать с неудачей в Kafka | Плюс | Минус |
|---|---|---|
| повторять на месте | порядок сохранён | часть стоит |
| отправить в тему повторов `orders.retry` | остальные идут | порядок нарушен |
| отправить в `orders.dead` | не мешает | нужен человек |

Обычная схема: две-три быстрых попытки на месте, затем тема повторов, затем `dead`.

Клиенты для Go: `twmb/franz-go` (чистый Go, полный протокол), `confluent-kafka-go` (обёртка над библиотекой C), `segmentio/kafka-go` (простой, развивается медленнее).

## Решение о повторе — отдельная функция

```go
package main

import (
	"errors"
	"fmt"
	"time"
)

var ErrPermanent = errors.New("permanent")

type Decision struct {
	Action string // ack, retry, dead
	Delay  time.Duration
}

func Decide(err error, attempt, maxAttempts int) Decision {
	switch {
	case err == nil:
		return Decision{Action: "ack"}
	case errors.Is(err, ErrPermanent), attempt >= maxAttempts:
		return Decision{Action: "dead"}
	default:
		return Decision{"retry", min(time.Second<<(attempt-1), time.Minute)}
	}
}

func main() {
	busy := errors.New("the bank is busy")
	fmt.Println(Decide(nil, 1, 8))
	for _, attempt := range []int{1, 2, 7, 8} {
		fmt.Println(attempt, Decide(busy, attempt, 8))
	}
	fmt.Println(Decide(fmt.Errorf("parse: %w", ErrPermanent), 1, 8))
}
```

```text
{ack 0s}
1 {retry 1s}
2 {retry 2s}
7 {retry 1m0s}
8 {dead 0s}
{dead 0s}
```

Брокера в ней нет, поэтому её легко проверить. Пауза растёт: 1, 2, 4… до минуты. `ErrPermanent` оборачивают там, где ошибка понятна: при разборе сообщения.

## Что класть в событие

```json
{
  "id": "01JGS3…", "type": "orders.created.v1",
  "time": "2027-01-01T12:00:00Z", "order": 1001,
  "data": {"sku": "sencha", "count": 2}
}
```

- `id` нужен получателю, чтобы узнать повтор.
- Факт в прошедшем времени: «создан», а не «создай».
- Данных достаточно, чтобы получатель не звонил обратно; но не вся таблица.
- Общий формат обёртки — CloudEvents.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| все ошибки повторяются | мусор занимает очередь | разделить временные и постоянные |
| DLQ никто не читает | потеря с отсрочкой | оповещение по размеру |
| работа дольше `AckWait` | обработка дважды одновременно | `InProgress` или больший срок |
| сервис на одной копии «чтобы был порядок» | не растёт | порядок по ключу |
| `Publish` внутри транзакции базы | событие есть, заказа нет | [outbox](../05-data-and-outbox/overview.ru.md) |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Данные и outbox](../05-data-and-outbox/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)
- [Событийная архитектура](../../../microservices/modules/08-event-driven/overview.ru.md)

## Источники

- [franz-go](https://pkg.go.dev/github.com/twmb/franz-go/pkg/kgo)
- [Kafka: message delivery semantics](https://kafka.apache.org/documentation/#semantics)
- [CloudEvents](https://cloudevents.io/)
