---
title: "09 · Безопасность: экспертная теория"
lang: ru
track: go-microservices
kind: module
doc: expert
slug: 09-security
part: 3
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Безопасность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Кто действует и от чьего имени

Склад знает, что вызвали заказы. Но для какого покупателя? Два доказательства идут вместе: сертификат — о сервисе, токен — о покупателе.

```go
package main

import (
	"context"
	"fmt"

	"google.golang.org/grpc/metadata"
)

type Actor struct{ Service, Customer string }

// OnBehalf: the service proves itself by its certificate and passes the customer's token further.
func OnBehalf(ctx context.Context, token string) context.Context {
	return metadata.AppendToOutgoingContext(ctx, "authorization", "Bearer "+token)
}

func actorOf(ctx context.Context, peer string, verify func(token string) (customer string, ok bool)) (Actor, error) {
	actor := Actor{Service: peer}
	md, _ := metadata.FromIncomingContext(ctx)
	values := md.Get("authorization")
	if len(values) == 0 {
		return actor, nil // the service acts for itself
	}
	const prefix = "Bearer "
	if len(values[0]) < len(prefix) || values[0][:len(prefix)] != prefix {
		return Actor{}, fmt.Errorf("unknown scheme")
	}
	customer, ok := verify(values[0][len(prefix):])
	if !ok {
		return Actor{}, fmt.Errorf("the token is not valid")
	}
	actor.Customer = customer
	return actor, nil
}

func main() {
	verify := func(token string) (string, bool) { return "customer-7", token == "good" }
	receive := func(out context.Context) context.Context { // the network between the services
		md, _ := metadata.FromOutgoingContext(out)
		return metadata.NewIncomingContext(context.Background(), md)
	}
	for _, token := range []string{"good", "forged"} {
		actor, err := actorOf(receive(OnBehalf(context.Background(), token)), "orders", verify)
		fmt.Printf("%+v %v\n", actor, err)
	}
	actor, err := actorOf(receive(context.Background()), "reports", verify)
	fmt.Printf("%+v %v\n", actor, err)
}
```

```text
{Service:orders Customer:customer-7} <nil>
{Service: Customer:} the token is not valid
{Service:reports Customer:} <nil>
```

Если подделан токен, запрос отклоняют целиком, а не понижают до «сервис сам от себя»: иначе плохой токен даст **больше** прав, чем хороший.

Просто передать номер покупателя в поле запроса — значит дать заказам право действовать от имени кого угодно. Взломают их — получат всех.

| Способ | Что видит склад | Опасность |
|---|---|---|
| номер в поле | слова заказов | доверие полное |
| исходный токен дальше | доказательство | токен годен и для других сервисов |
| обмен токена (RFC 8693) | токен именно для склада | лишний вызов |
| подписанный внутренний токен от шлюза | доказательство, короткий срок | ключ шлюза |

В очереди токен не годится: к моменту обработки он истечёт. В сообщение пишут номер покупателя, а право проверяют **до** записи; подделать сообщение не даёт доступ к брокеру по сертификатам.

## Чужой заказ

Самая частая дыра в API — не подпись, а забытый вопрос «твоё ли это?» (**BOLA**):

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

Проверка — в одном месте, рядом с чтением, а лучше прямо в запросе: `WHERE id = $1 AND customer = $2`.

## Что ещё закрыть

| Угроза | Ответ |
|---|---|
| запрос по адресу от пользователя (SSRF) | список разрешённых адресов; проверять IP при соединении (`net.Dialer.Control`) |
| огромное тело | `http.MaxBytesReader` |
| уязвимая библиотека | `govulncheck ./...` в CI |
| подмена образа | подпись (cosign), digest вместо тега |
| лишние права в базе | своя роль у каждого сервиса |
| выход наружу | сетевые политики: только нужные адреса |

## Журнал действий

Отдельно от обычного: кто (сервис и покупатель), что, с чем, когда, разрешено ли. Отказы пишут тоже: всплеск `PermissionDenied` от одного сервиса — признак взлома.

## Подвохи

- **Прокси завершает TLS:** сервис видит сертификат прокси. Имя передают в заголовке, которому верят только от прокси, и удаляют присланный извне.
- **`r.TLS.PeerCertificates` не проверен**, если `ClientAuth` слабее `RequireAndVerify…`; проверенное — в `VerifiedChains`.
- **Долгое соединение gRPC** переживёт срок сертификата: проверка была при открытии. Ограничьте `MaxConnectionAge`.
- **Часы:** расхождение в минуту ломает свежие токены. `jwt.WithLeeway(30*time.Second)`.
- **Отозвать JWT нельзя** до срока: короткая жизнь или список отозванных.

## Вопросы с собеседований

<details>
<summary>Чем mTLS отличается от TLS?</summary>


Сертификат показывает и клиент.


</details>

<details>
<summary>mTLS есть. Нужна ли авторизация?</summary>


Да: он отвечает «кто», а не «что можно».


</details>

<details>
<summary>Чем 401 отличается от 403?</summary>


Не знаем, кто это; знаем, но нельзя.


</details>

<details>
<summary>Зачем проверять `aud`?</summary>


Чтобы токен для одного сервиса не открывал другой.


</details>

<details>
<summary>Что за атака `alg: none`?</summary>


Токен без подписи, который принимает сервер, верящий полю `alg`.


</details>

<details>
<summary>Как отозвать JWT?</summary>


Короткий срок, список отозванных или смена ключа.


</details>

<details>
<summary>Как сменить сертификат без простоя?</summary>


`GetCertificate` и обновление заранее.


</details>

<details>
<summary>Что такое BOLA?</summary>


Доступ к чужому объекту по номеру из-за отсутствия проверки владельца.


</details>

<details>
<summary>Почему на чужой заказ отвечают 404?</summary>


Чтобы не сообщать, что он существует.


</details>

<details>
<summary>Можно ли верить заголовку `X-User-Id`?</summary>


Только если его ставит доверенный прокси и соединение с ним проверено.


</details>

## Чек-лист code review

- Клиентский сертификат проверяется, а не только требуется.
- `InsecureSkipVerify` нет.
- Новый метод внесён в список прав.
- Алгоритм, издатель, аудитория и срок токена проверены.
- У каждого объекта проверен владелец.
- Секреты и токены не попадают в журнал и репозиторий.

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Вход и права](../../../identity/overview.ru.md)
- [Безопасность микросервисов](../../../microservices/modules/10-security/overview.ru.md)

## Источники

- [OWASP API Security: BOLA](https://owasp.org/API-Security/editions/2023/en/0xa1-broken-object-level-authorization/)
- [RFC 8693: Token Exchange](https://www.rfc-editor.org/rfc/rfc8693)
- [govulncheck](https://go.dev/doc/security/vuln/)
