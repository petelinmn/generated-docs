---
title: "04 · Брокеры сообщений: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 04 · Брокеры сообщений: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [gRPC](../02-grpc/overview.ru.md), [событийная архитектура](../../../microservices/modules/08-event-driven/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Заказ создан. Об этом должны узнать склад, письма, аналитика, бонусы. Если сервис заказов позовёт каждого сам, любой выключенный сосед остановит продажи. Вместо этого он сообщает новость один раз, а кому надо — прочтут. К концу модуля читатель умеет:

- опубликовать событие и убедиться, что оно сохранено;
- обработать его и подтвердить;
- повторить при временной беде и отложить безнадёжное.

## Модель: почтовое отделение

Отправитель сдаёт письмо и получает **квитанцию**: без неё он не знает, принято ли. Письма лежат в ящике (**поток**, stream). У каждого получателя своя закладка (**потребитель**, consumer): докуда он дочитал. Получатель расписывается за письмо. Не расписался — почтальон принесёт снова.

```mermaid
flowchart LR
  O["orders"] -->|публикация| S[("поток ORDERS")]
  S -->|квитанция| O
  S --> C1["потребитель stock"]
  S --> C2["потребитель mail"]
  C1 -->|ack| S
```

## Подготовка

Контейнер NATS запущен командой из [обзора](overview.ru.md); ключ `-js` включает JetStream — хранение сообщений. Пакет: `go get github.com/nats-io/nats.go`. После урока: `docker rm -f learn-nats`.

Обычный NATS без JetStream ничего не хранит: нет получателя — сообщение пропало. Дальше везде JetStream.

## Опубликовать и прочитать

Разберём [пример из обзора](overview.ru.md):

1. **Поток** `ORDERS` хранит всё, что приходит в темы `orders.*`.
2. `Publish` ждёт квитанцию `PubAck` с номером. Ошибка означает: сохранено ли — неизвестно.
3. **Потребитель** `stock` с именем (`Durable`): брокер помнит его место, даже если сервис перезапущен. Другой сервис заведёт своего и получит те же сообщения.
4. `Fetch` берёт порцию, `Ack` подтверждает каждое.

Несколько копий сервиса склада пользуются **одним** потребителем и делят сообщения между собой.

## Повторить и отложить

Банк занят — это временно. Вместо номера заказа пришёл мусор — навсегда. Обрабатывают их по-разному:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/nats-io/nats.go"
	"github.com/nats-io/nats.go/jetstream"
)

func main() {
	ctx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
	defer cancel()
	conn, err := nats.Connect("127.0.0.1:4222")
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	js, _ := jetstream.New(conn)
	if _, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{Name: "PAYMENTS", Subjects: []string{"payments.*"}}); err != nil {
		log.Fatal(err)
	}
	defer js.DeleteStream(ctx, "PAYMENTS")
	if _, err := js.CreateOrUpdateStream(ctx, jetstream.StreamConfig{Name: "DEAD", Subjects: []string{"dead.*"}}); err != nil {
		log.Fatal(err)
	}
	defer js.DeleteStream(ctx, "DEAD")
	js.Publish(ctx, "payments.created", []byte("1001"))
	js.Publish(ctx, "payments.created", []byte("broken"))

	bank, err := js.CreateOrUpdateConsumer(ctx, "PAYMENTS", jetstream.ConsumerConfig{
		Durable: "bank", AckWait: 5 * time.Second, MaxDeliver: 4,
	})
	if err != nil {
		log.Fatal(err)
	}

	attempts := map[string]int{}
	pay := func(order string) error {
		attempts[order]++
		if order == "broken" {
			return errors.New("not a number")
		}
		if attempts[order] < 3 {
			return errors.New("the bank is busy")
		}
		return nil
	}
	done := make(chan struct{}, 2)
	consuming, err := bank.Consume(func(msg jetstream.Msg) {
		order := string(msg.Data())
		info, _ := msg.Metadata()
		err := pay(order)
		switch {
		case err == nil:
			fmt.Printf("%s, attempt %d: paid\n", order, info.NumDelivered)
			msg.Ack()
			done <- struct{}{}
		case order == "broken": // a repeat will not help
			fmt.Printf("%s, attempt %d: %v, set aside\n", order, info.NumDelivered, err)
			js.Publish(ctx, "dead.payments", msg.Data())
			msg.TermWithReason(err.Error())
			done <- struct{}{}
		default:
			fmt.Printf("%s, attempt %d: %v\n", order, info.NumDelivered, err)
			msg.NakWithDelay(200 * time.Millisecond)
		}
	})
	if err != nil {
		log.Fatal(err)
	}
	<-done
	<-done
	consuming.Drain()
	<-consuming.Closed()
}
```

```text
1001, attempt 1: the bank is busy
broken, attempt 1: not a number, set aside
1001, attempt 2: the bank is busy
1001, attempt 3: paid
```

- Заказ 1001: две неудачи, `NakWithDelay` просит принести позже, третья попытка удалась.
- «broken»: повтор не поможет. Сообщение скопировано в поток `DEAD` и закрыто `Term`. Это **очередь недоставленных** (dead letter queue, DLQ): её читает человек.
- `MaxDeliver: 4` — предохранитель: даже при ошибке в коде сообщение не будет ходить вечно.
- `AckWait` — сколько ждать подписи. Сервис упал, не ответив, — через 5 секунд сообщение уйдёт другой копии.

| Ответ | Когда |
|---|---|
| `Ack` | сделано |
| `Nak`, `NakWithDelay` | не вышло, повторить |
| `InProgress` | ещё работаю, не отдавайте другим |
| `Term` | не присылать больше |

## Дважды — это нормально

Склад отложил чай, и тут процесс упал, не успев подписать. Сообщение придёт снова. Гарантия называется «**хотя бы один раз**» (at least once). Подтверждать **до** работы хуже: упавший сервис потеряет сообщение совсем. Поэтому обработчик должен узнавать повторы — этому посвящён следующий модуль.

## Когда использовать

| Критерий | NATS JetStream | [Kafka](../../../kafka/overview.ru.md) | [RabbitMQ](../../../rabbitmq/overview.ru.md) |
|---|---|---|---|
| запуск | один маленький файл | кластер | один сервер |
| хранение и перечитывание | да | главное назначение | есть streams |
| гибкие маршруты | темы с `*` и `>` | только по темам | сильная сторона |
| потоки в миллионы в секунду | меньше | да | меньше |

**Не подходит:** когда покупатель ждёт ответа прямо сейчас; когда соседей двое и хватит вызова.

## Попробуйте сами

<details>
<summary>Уберите `msg.Ack()` и запустите чтение дважды подряд с паузой больше 30 секунд.</summary>


Сообщения придут снова: `AckWait` по умолчанию 30 секунд.


</details>

<details>
<summary>Создайте второго потребителя `mail` и прочитайте им.</summary>


Он получит все три сообщения с начала: у каждого своя закладка.


</details>

## Ошибки новичка

- ❌ Не проверить ошибку `Publish` → ✅ без квитанции сообщение может не существовать.
- ❌ `Ack` первой строкой → ✅ последней.
- ❌ Бесконечный повтор мусора → ✅ отложить.
- ❌ Огромное сообщение с картинкой → ✅ ссылка на хранилище.

## Итоги

- Квитанция, работа, подпись — в этом порядке.
- Ошибки делятся на временные и постоянные.
- Повторы неизбежны.

**Дальше:** как сохранить заказ и отправить событие, чтобы не потерять ни то ни другое, — [модуль 05](../05-data-and-outbox/overview.ru.md).

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Данные и outbox](../05-data-and-outbox/overview.ru.md)
- [Kafka](../../../kafka/overview.ru.md)
- [RabbitMQ](../../../rabbitmq/overview.ru.md)
- [Событийная архитектура](../../../microservices/modules/08-event-driven/overview.ru.md)

## Источники

- [NATS: JetStream](https://docs.nats.io/nats-concepts/jetstream)
- [NATS: Consumers](https://docs.nats.io/nats-concepts/jetstream/consumers)
- [nats.go: jetstream](https://pkg.go.dev/github.com/nats-io/nats.go/jetstream)
