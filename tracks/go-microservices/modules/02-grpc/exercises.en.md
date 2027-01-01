---
title: "Exercises: 02 · gRPC"
lang: en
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

# Exercises: 02 · gRPC

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers.

## 1. Require a deadline

**Task:** an interceptor refuses calls without a deadline and those with less than 10 ms left.

<details>
<summary>Hint</summary>


`ctx.Deadline()` returns a second value.


</details>

<details>
<summary>Solution</summary>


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

The helper `newClient` is from the file `service_test.go` of the [advanced theory](advanced.en.md). This way a service is protected from clients that forgot about a deadline.


</details>

## 2. Design a method

**Task:** write a contract for cancelling a reservation. A repeat must not spoil anything, and cancelling an unknown order is not an error.

<details>
<summary>Hint</summary>


What is in the request? What to return on a repeat?


</details>

<details>
<summary>Solution</summary>

```text
rpc Release(ReleaseRequest) returns (ReleaseResponse);

message ReleaseRequest { string order_id = 1; }
message ReleaseResponse { bool already_released = 1; }
```

The key is the order number. A repeat and an unknown order answer `OK`: the goal "there is no reservation" is reached. The server remembers the cancellation: the reservation may come later than it.

</details>

## 3. Choose a code

**Task:** which code to return? (a) no rights; (b) did not introduce itself; (c) the version of the record is outdated; (d) the queue is full; (e) the method is not written yet.

<details>
<summary>Hint</summary>


Recall the table of codes and imagine the actions of the client.


</details>

<details>
<summary>Solution</summary>

- (a) `PermissionDenied`: a repeat does not help.
- (b) `Unauthenticated`: get a token and repeat.
- (c) `Aborted`: read again and repeat the whole operation.
- (d) `ResourceExhausted` with `RetryInfo`.
- (e) `Unimplemented`.

</details>
