---
title: "Упражнения: 04 · Брокеры сообщений"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 04-messaging
part: 1
tags: [go, microservices, messaging, nats, kafka, consumer-group]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 04 · Брокеры сообщений

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Правило повтора

**Задача:** функция решает, подтвердить, повторить или отложить. Пауза удваивается, но не больше минуты; после восьми попыток — отложить.

<details>
<summary>Подсказка</summary>


`time.Second << (attempt-1)` и `min`.


</details>

<details>
<summary>Решение</summary>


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

Постоянная ошибка откладывается с первой попытки. К паузе стоит добавить случайную часть, чтобы тысяча сообщений не вернулась в одну секунду.


</details>

## 2. Выбрать ключ

**Задача:** какой ключ взять для событий: (а) состояния заказа; (б) остаток товара; (в) клики покупателя для аналитики; (г) курс валют?

<details>
<summary>Подсказка</summary>


Что должно идти по порядку? Не станет ли одна часть горячей?


</details>

<details>
<summary>Решение</summary>

- (а) номер заказа.
- (б) артикул. Если один товар даёт половину потока, его часть перегрузится: поможет разделение `артикул + склад`.
- (в) номер покупателя — если важна последовательность; иначе без ключа, равномерно.
- (г) код валюты.

</details>

## 3. Разобрать аварию

**Задача:** отставание склада растёт, процессор свободен, в журнале каждые 5 секунд одна и та же ошибка «unknown sku». Kafka, одна часть. Что случилось и что сделать?

<details>
<summary>Подсказка</summary>


Чем отличается временная ошибка от постоянной?


</details>

<details>
<summary>Решение</summary>

Одно сообщение с неизвестным артикулом повторяется на месте и держит всю часть.

Сейчас: отложить его в `orders.dead` и продвинуть отметку. Навсегда: «неизвестный артикул» — постоянная ошибка, ей не место в цикле повторов. Плюс предел попыток и оповещение по возрасту старейшего сообщения: оно заметило бы беду за минуту.

</details>
