---
title: "09 · Безопасность"
lang: ru
track: go-microservices
kind: module
doc: overview
slug: 09-security
part: 3
levels: [1, 2, 3, 4]
tags: [go, microservices, security, mtls, jwt, authorization, zero-trust]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 09 · Безопасность

🌐 **Русский** · [English](overview.en.md)

> Внутренняя сеть — не крепость. Каждый сервис доказывает, кто он, а каждый запрос покупателя несёт доказательство, чей он.

## Коротко

Модуль о двух вопросах склада: «какой сервис меня вызвал?» и «от имени какого покупателя?».

## Ключевые идеи

- Сервисы узнают друг друга по сертификатам с двух сторон (mTLS).
- Покупателя узнают по подписанному токену.
- Права проверяет каждый сервис, по умолчанию всё закрыто.
- Верный токен — ещё не право на чужой заказ.

## Минимальный пример

Кому какой метод разрешён:

```go
package main

import (
	"context"
	"fmt"

	"google.golang.org/grpc"
	"google.golang.org/grpc/codes"
	"google.golang.org/grpc/status"
)

type callerKey struct{}

// allowed lists who may call what. A method that is not here is closed.
var allowed = map[string][]string{
	"/shop.stock.v1.StockService/Reserve": {"orders"},
	"/shop.stock.v1.StockService/Left":    {"orders", "catalogue"},
}

func Authorize(ctx context.Context, req any, info *grpc.UnaryServerInfo, next grpc.UnaryHandler) (any, error) {
	caller, ok := ctx.Value(callerKey{}).(string) // put here by the check of the certificate
	if !ok {
		return nil, status.Error(codes.Unauthenticated, "who are you?")
	}
	for _, name := range allowed[info.FullMethod] {
		if name == caller {
			return next(ctx, req)
		}
	}
	return nil, status.Errorf(codes.PermissionDenied, "%s may not call %s", caller, info.FullMethod)
}

func main() {
	handler := func(context.Context, any) (any, error) { return "ok", nil }
	for _, c := range []struct{ caller, method string }{
		{"orders", "Reserve"}, {"catalogue", "Left"}, {"catalogue", "Reserve"}, {"orders", "DeleteAll"}, {"", "Left"},
	} {
		ctx := context.Background()
		if c.caller != "" {
			ctx = context.WithValue(ctx, callerKey{}, c.caller)
		}
		answer, err := Authorize(ctx, nil, &grpc.UnaryServerInfo{FullMethod: "/shop.stock.v1.StockService/" + c.method}, handler)
		fmt.Println(c.caller, c.method, "→", answer, status.Code(err))
	}
}
```

```text
orders Reserve → ok OK
catalogue Left → ok OK
catalogue Reserve → <nil> PermissionDenied
orders DeleteAll → <nil> PermissionDenied
 Left → <nil> Unauthenticated
```

## Когда применять и когда нет

| Случай | Средство |
|---|---|
| сервис вызывает сервис | mTLS |
| покупатель вызывает сервис | токен (JWT) |
| партнёр присылает уведомление | подпись тела, [вебхук](../../../rest/modules/13-events-and-webhooks/overview.ru.md) |
| одна программа | обычный вход и сессия |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | mTLS: сервисы доказывают, кто они |
| [2. Продвинутая теория](advanced.ru.md) | токены, права методов, смена сертификатов |
| [3. Экспертная теория](expert.ru.md) | передача личности покупателя, угрозы, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-microservices 09-security level 5` |
| 6. Тесты | пока не создан — `/learn go-microservices 09-security level 6` |

## Связанные материалы

- [gRPC](../02-grpc/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Вход и права](../../../identity/overview.ru.md)
- [Безопасность микросервисов](../../../microservices/modules/10-security/overview.ru.md)
