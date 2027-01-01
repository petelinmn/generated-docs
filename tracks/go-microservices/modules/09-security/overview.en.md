---
title: "09 · Security"
lang: en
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

# 09 · Security

🌐 [Русский](overview.ru.md) · **English**

> An internal network is not a fortress. Every service proves who it is, and every request of a customer carries a proof of whose it is.

## In brief

The module is about two questions of the warehouse: "which service called me?" and "on behalf of which customer?".

## Key ideas

- Services recognise each other by certificates on both sides (mTLS).
- A customer is recognised by a signed token.
- Every service checks rights, everything is closed by default.
- A valid token is not yet a right to someone else's order.

## Minimal example

Who is allowed which method:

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

## When to use it and when not

| Case | Means |
|---|---|
| a service calls a service | mTLS |
| a customer calls a service | a token (JWT) |
| a partner sends a notification | a signature of the body, a [webhook](../../../rest/modules/13-events-and-webhooks/overview.en.md) |
| one program | an ordinary login and a session |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | mTLS: services prove who they are |
| [2. Advanced](advanced.en.md) | tokens, rights of methods, rotating certificates |
| [3. Expert](expert.en.md) | passing a customer's identity, threats, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn go-microservices 09-security level 5` |
| 6. Tests | not created yet — `/learn go-microservices 09-security level 6` |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Identity and access](../../../identity/overview.en.md)
- [Security of microservices](../../../microservices/modules/10-security/overview.en.md)
