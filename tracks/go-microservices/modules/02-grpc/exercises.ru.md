---
title: "Упражнения: 02 · gRPC"
lang: ru
track: go-microservices
kind: module
doc: exercises
slug: 02-grpc
part: 1
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Упражнения: 02 · gRPC

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Требовать срок

**Задача:** перехватчик отклоняет вызовы без срока и те, у которых осталось меньше 10 мс.

<details>
<summary>Подсказка</summary>


`ctx.Deadline()` возвращает второе значение.


</details>

<details>
<summary>Решение</summary>


`stock/deadline_test.go`:

```go
package stock_test

import (
	"context"
	"fmt"
	"testing"
	"time"

	"google.golang.org/grpc"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/status"

	stockv1 "shop/gen/stock/v1"
)

// requireDeadline refuses calls that could last forever.
func requireDeadline(ctx context.Context, req any, _ *grpc.UnaryServerInfo, next grpc.UnaryHandler) (any, error) {
	deadline, ok := ctx.Deadline()
	if !ok {
		return nil, status.Error(codes.InvalidArgument, "set a deadline")
	}
	if time.Until(deadline) < 10*time.Millisecond {
		return nil, status.Error(codes.DeadlineExceeded, "too little time left")
	}
	return next(ctx, req)
}

func TestDeadlineIsRequired(t *testing.T) {
	client := newClient(t, grpc.UnaryInterceptor(requireDeadline))
	req := &stockv1.ReserveRequest{Sku: "sencha", Count: 1}
	_, err := client.Reserve(context.Background(), req)
	fmt.Println(err)
	ctx, cancel := context.WithTimeout(t.Context(), time.Second)
	defer cancel()
	resp, err := client.Reserve(ctx, req)
	fmt.Println(resp.GetLeft(), err)
}
```

```bash
go test -run DeadlineIsRequired ./stock -v
```

```text
rpc error: code = InvalidArgument desc = set a deadline
4 <nil>
```

Помощник `newClient` — из файла `service_test.go` [продвинутой теории](advanced.ru.md). Так сервис защищён от клиентов, которые забыли про срок.


</details>

## 2. Спроектировать метод

**Задача:** напишите контракт отмены резерва. Повтор не должен ничего портить, а отмена неизвестного заказа — не ошибка.

<details>
<summary>Подсказка</summary>


Что в запросе? Что вернуть при повторе?


</details>

<details>
<summary>Решение</summary>

```text
rpc Release(ReleaseRequest) returns (ReleaseResponse);

message ReleaseRequest { string order_id = 1; }
message ReleaseResponse { bool already_released = 1; }
```

Ключ — номер заказа. Повтор и неизвестный заказ отвечают `OK`: цель «резерва нет» достигнута. Сервер запоминает отмену: резерв может прийти позже неё.

</details>

## 3. Выбрать код

**Задача:** какой код вернуть? (а) нет прав; (б) не представился; (в) версия записи устарела; (г) очередь полна; (д) метод ещё не написан.

<details>
<summary>Подсказка</summary>


Вспомните таблицу кодов и представьте действия клиента.


</details>

<details>
<summary>Решение</summary>

- (а) `PermissionDenied` — повтор не поможет.
- (б) `Unauthenticated` — получить токен и повторить.
- (в) `Aborted` — перечитать и повторить всю операцию.
- (г) `ResourceExhausted` с `RetryInfo`.
- (д) `Unimplemented`.

</details>
