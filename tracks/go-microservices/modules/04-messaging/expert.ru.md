---
title: "04 · Брокеры сообщений: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Брокеры сообщений: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Быстрее, но по порядку

Одна горутина обрабатывает по одному. Горутина на сообщение теряет порядок: «оплачен» обгонит «создан». Решение — несколько очередей, ключ выбирает свою:

```go
package main

import (
	"fmt"
	"hash/fnv"
	"sync"
	"time"
)

type event struct{ order, text string }

// process handles different orders at the same time and the events of one order in turn.
func process(events []event, workers int, handle func(event)) {
	queues := make([]chan event, workers)
	var wg sync.WaitGroup
	for i := range queues {
		queues[i] = make(chan event, 16)
		wg.Go(func() {
			for e := range queues[i] {
				handle(e)
			}
		})
	}
	for _, e := range events {
		h := fnv.New32a()
		h.Write([]byte(e.order))
		queues[h.Sum32()%uint32(workers)] <- e
	}
	for _, queue := range queues {
		close(queue)
	}
	wg.Wait()
}

func main() {
	var events []event
	for _, text := range []string{"created", "paid", "sent"} {
		for order := range 8 {
			events = append(events, event{fmt.Sprint(1000 + order), text})
		}
	}
	var mu sync.Mutex
	history := map[string]string{}
	start := time.Now()
	process(events, 8, func(e event) {
		time.Sleep(20 * time.Millisecond)
		mu.Lock()
		defer mu.Unlock()
		history[e.order] += e.text + " "
	})
	fmt.Println(history["1000"], "|", history["1007"])
	fmt.Println("faster than one by one:", time.Since(start) < 24*20*time.Millisecond)
}
```

```text
created paid sent  | created paid sent
faster than one by one: true
```

Каналы ограничены: когда очередь полна, чтение из брокера само замедляется. Подтверждать при этом надо аккуратно: в Kafka отметку двигают только до первого **незаконченного** сообщения. У franz-go для этого есть `MarkCommitRecords` и обработчик на каждую часть.

## Дубликаты при публикации

Квитанция потерялась, и отправитель повторил. Брокер может узнать повтор:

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
	ctx := context.Background()
	conn, err := nats.Connect("127.0.0.1:4222")
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	js, _ := jetstream.New(conn)
	stream, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{
		Name: "REFUNDS", Subjects: []string{"refunds.*"}, Duplicates: 2 * time.Minute,
	})
	if err != nil {
		log.Fatal(err)
	}
	defer js.DeleteStream(ctx, "REFUNDS")
	for range 3 { // the publisher did not get an answer and repeats
		ack, err := js.Publish(ctx, "refunds.created", []byte("1001"), jetstream.WithMsgID("refund-1001"))
		fmt.Println(ack.Sequence, "duplicate:", ack.Duplicate, err)
	}
	info, _ := stream.Info(ctx)
	fmt.Println("messages in the stream:", info.State.Msgs)
}
```

```text
1 duplicate: false <nil>
1 duplicate: true <nil>
1 duplicate: true <nil>
messages in the stream: 1
```

`WithMsgID` работает в пределах окна `Duplicates` (по умолчанию 2 минуты). В Kafka похожую защиту даёт идемпотентный отправитель, включённый по умолчанию, но только внутри одного запуска программы. Ни то, ни другое не защищает от повторной **обработки**.

## Остановка потребителя

1. Перестать брать новое: `Drain` у NATS, `PauseFetchTopics` у Kafka.
2. Дождаться начатых обработчиков, но не дольше срока.
3. Подтвердить сделанное.
4. Закрыть клиент: Kafka сразу отдаст части другим копиям, а не через `session.timeout`.

Упавшая без этого копия задержит свои части на десятки секунд.

## Справочник

| NATS JetStream | Смысл | По умолчанию |
|---|---|---|
| `AckWait` | ждать подтверждения | 30 с |
| `MaxDeliver` | попыток всего | без предела |
| `BackOff` | паузы между повторами списком | нет |
| `MaxAckPending` | неподписанных одновременно | 1000 |
| `MaxAge`, `MaxBytes` потока | сколько хранить | без предела |
| `Retention` | `Limits`, `Interest`, `WorkQueue` | `Limits` |

| Kafka | Смысл |
|---|---|
| `acks=all` | подтверждают все синхронные копии |
| `max.poll.interval.ms` | сколько можно думать между чтениями |
| `auto.offset.reset` | откуда читать новой группе |
| число частей | наибольшее число работающих копий в группе |

## Подвохи

- **Очередь недоставленных попала в тот же поток.** Поток `payments.*` и тема `payments.dead`: потребитель прочтёт и её, снова отложит — бесконечный круг. В примере для этого отдельный поток `DEAD`.
- **`MaxDeliver` исчерпан** — NATS просто перестанет присылать сообщение; само оно в DLQ не попадёт. Есть служебное событие `$JS.EVENT.ADVISORY.CONSUMER.MAX_DELIVERIES`.
- **Новая группа Kafka** по умолчанию начинает с конца: прежние события она не увидит.
- **Часы у отправителей разные:** порядок определяет брокер, а не поле `time`.
- **Поток без предела** заполнит диск.

## Вопросы с собеседований

<details>
<summary>Почему «ровно один раз» почти не бывает?</summary>


Между работой и подтверждением всегда есть момент, когда можно упасть. Выход — узнавать повторы.


</details>

<details>
<summary>Когда подтверждать сообщение?</summary>


После того, как результат сохранён.


</details>

<details>
<summary>Как сохранить порядок и обрабатывать параллельно?</summary>


Делить по ключу: один ключ — одна очередь.


</details>

<details>
<summary>Чем `Nak` отличается от `Term`?</summary>


Первый просит повторить, второй — больше не присылать.


</details>

<details>
<summary>Что делать с сообщением, которое не разбирается?</summary>


Отложить с причиной, оповестить, продолжить.


</details>

<details>
<summary>Копий потребителя больше, чем частей Kafka. Что с лишними?</summary>


Простаивают.


</details>

<details>
<summary>Обработка длится дольше `AckWait`. Чем это грозит?</summary>


Вторая копия начнёт ту же работу. Нужен `InProgress`.


</details>

<details>
<summary>Почему неудача в Kafka опаснее, чем в NATS?</summary>


Отметка — позиция; одно сообщение держит всю часть.


</details>

<details>
<summary>Чем событие отличается от команды?</summary>


Событие — факт для всех, команда — просьба одному.


</details>

<details>
<summary>Что наблюдать у потребителя?</summary>


Отставание, возраст старейшего сообщения, долю повторов, размер DLQ.


</details>

## Чек-лист code review

- Ошибка публикации обработана.
- Подтверждение — после сохранения результата.
- Временные и постоянные ошибки разделены.
- Повторы ограничены, у DLQ есть оповещение.
- Ключ выбран так, чтобы порядок сохранялся там, где нужен.
- У потока есть предел хранения.
- Остановка дочитывает начатое.

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Данные и outbox](../05-data-and-outbox/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)
- [Событийная архитектура](../../../microservices/modules/08-event-driven/overview.ru.md)

## Источники

- [NATS: consumer configuration](https://docs.nats.io/nats-concepts/jetstream/consumers)
- [NATS: message deduplication](https://docs.nats.io/using-nats/developer/develop_jetstream/model_deep_dive)
- [Kafka: consumer configs](https://kafka.apache.org/documentation/#consumerconfigs)
