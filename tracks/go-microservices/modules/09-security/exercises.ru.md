---
title: "Упражнения: 09 · Безопасность"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 09 · Безопасность

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Чужой заказ

**Задача:** верните заказ только владельцу. Ответ на чужой и на несуществующий заказ — одинаковый.

<details>
<summary>Подсказка</summary>


Одна ошибка на оба случая.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"errors"
	"fmt"
)

type Order struct {
	Number   int
	Customer string
}

var ErrNotFound = errors.New("order not found")

// FindOrder checks the owner: a valid token is not yet a right to any order.
func FindOrder(orders map[int]Order, number int, customer string) (Order, error) {
	order, ok := orders[number]
	if !ok || order.Customer != customer {
		return Order{}, ErrNotFound // the same answer: do not reveal that the order exists
	}
	return order, nil
}

func main() {
	orders := map[int]Order{1001: {1001, "customer-7"}, 1002: {1002, "customer-8"}}
	fmt.Println(FindOrder(orders, 1001, "customer-7"))
	fmt.Println(FindOrder(orders, 1002, "customer-7"))
	fmt.Println(FindOrder(orders, 1003, "customer-7"))
}
```

```text
{1001 customer-7} <nil>
{0 } order not found
{0 } order not found
```

В базе условие пишут прямо в запрос, тогда забыть проверку труднее. Попытки на чужие номера записывайте в журнал действий.


</details>

## 2. Таблица прав

**Задача:** в магазине есть заказы, склад, банк, каталог, отчёты. Составьте список «кто что может», по умолчанию — нельзя.

<details>
<summary>Подсказка</summary>


Идите от методов, а не от сервисов.


</details>

<details>
<summary>Решение</summary>

| Метод | Кому | Нужен покупатель |
|---|---|---|
| `stock.Reserve`, `stock.Release` | заказы | да |
| `stock.Left` | заказы, каталог | нет |
| `bank.Charge`, `bank.Refund` | заказы | да |
| `orders.Get` | шлюз | да, владелец |
| `orders.Export` | отчёты | нет |

Каталог не может резервировать, отчёты не видят банк. Взлом отчётов даёт чтение заказов, но не деньги — поэтому в `Export` убирают личные данные.

</details>

## 3. Украденный ключ

**Задача:** закрытый ключ сервиса заказов попал в открытый репозиторий. Сертификат действует 90 дней. Что делать сейчас и что изменить?

<details>
<summary>Подсказка</summary>


Удаление файла из истории не помогает.


</details>

<details>
<summary>Решение</summary>

Сейчас:
1. Выпустить новый ключ и сертификат, раскатать.
2. Закрыть старый: внести серийный номер в список отозванных и проверять его в `VerifyPeerCertificate` или `VerifyConnection` — Go сам отзыв не проверяет.
3. Посмотреть журнал действий: кто звонил с этим номером.

Изменить: срок жизни в часы (тогда кража почти бесполезна), ключ создаётся на месте и не покидает машину, поиск секретов в CI.

</details>
