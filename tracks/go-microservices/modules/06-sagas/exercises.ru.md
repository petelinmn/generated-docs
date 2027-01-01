---
title: "Упражнения: 06 · Саги"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 06-sagas
part: 2
tags: [go, microservices, saga, distributed-transactions, compensation]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 06 · Саги

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Склад, который помнит отмены

**Задача:** `Reserve` и `Release` приходят с повторами и в любом порядке. Остаток должен быть верным.

<details>
<summary>Подсказка</summary>


Запоминайте отмену, даже если резерва нет.


</details>

<details>
<summary>Решение</summary>


```go
package main

import "fmt"

type Stock struct {
	left     int
	reserved map[int]int  // order → count
	released map[int]bool // orders whose reservation was cancelled
}

func (s *Stock) Reserve(order, count int) string {
	if s.released[order] {
		return "ignored: the order is already cancelled"
	}
	if _, ok := s.reserved[order]; ok {
		return "already reserved"
	}
	s.left -= count
	s.reserved[order] = count
	return "reserved"
}

func (s *Stock) Release(order int) string {
	if s.released[order] {
		return "already released"
	}
	s.released[order] = true // remember even if there was no reservation yet
	s.left += s.reserved[order]
	delete(s.reserved, order)
	return "released"
}

func main() {
	stock := &Stock{left: 10, reserved: map[int]int{}, released: map[int]bool{}}
	fmt.Println(stock.Reserve(1001, 2), "/", stock.Reserve(1001, 2), "/", stock.Release(1001), "/", stock.Release(1001))
	fmt.Println(stock.Release(1002), "/", stock.Reserve(1002, 3)) // the cancellation came first
	fmt.Println("left:", stock.left)
}
```

```text
reserved / already reserved / released / already released
released / ignored: the order is already cancelled
left: 10
```

В базе это одна таблица `reservations(order_id, state)` с состояниями `reserved` и `released`; `released` — окончательное.


</details>

## 2. Расставить шаги

**Задача:** расположите и назовите отмены: выдать электронный чек; списать деньги; отложить товар; передать курьеру; начислить бонусы; проверить адрес.

<details>
<summary>Подсказка</summary>


Где поворотный шаг?


</details>

<details>
<summary>Решение</summary>

1. Проверить адрес — отмены не нужно.
2. Отложить товар ↔ вернуть.
3. Списать деньги ↔ вернуть. Лучше холд.
4. Передать курьеру — **поворотный**: обратно только возвратом.
5. Чек — повторять до успеха.
6. Бонусы — повторять до успеха.

Если между 3 и 4 стоит холд, списание происходит после передачи, и возвратов почти не будет.

</details>

## 3. Добавить шаг

**Задача:** в таблицу переходов [продвинутой теории](advanced.ru.md) добавьте доставку: `Book` и `Unbook`. Отказ доставки должен вернуть деньги и чай. Что сделать с сагами, которые уже идут?

<details>
<summary>Подсказка</summary>


Нужны состояния `book`, `refund`. Какие у них переходы?


</details>

<details>
<summary>Решение</summary>

```go
"reserve": {call: Services.Reserve, next: "charge", onRefuse: "cancelled"},
"charge":  {call: Services.Charge, next: "book", onRefuse: "release"},
"book":    {call: Services.Book, next: "completed", onRefuse: "refund"},
"refund":  {call: Services.Refund, next: "release"},
"release": {call: Services.Release, next: "cancelled"},
```

`Unbook` не понадобился: после доставки шагов, способных отказать, нет. Идущие саги совместимы: прежние состояния остались, сага в `charge` после выпуска пройдёт и через `book`. При откате выпуска саги в `book` и `refund` старая версия не узнает и примет за законченные: `Advance` вернёт `nil`. Поэтому незнакомое состояние лучше считать ошибкой.

</details>
