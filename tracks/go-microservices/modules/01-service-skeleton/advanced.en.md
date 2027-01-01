---
title: "01 · Service skeleton: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Service skeleton: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Several components

A service rarely consists of one HTTP server: next to it are a message consumer, an outbox sender, a metrics server. The rule is simple: **one fell, all stop**, and the platform restarts the whole service.

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"time"

	"golang.org/x/sync/errgroup"
)

type component struct {
	name string
	run  func(ctx context.Context) error
}

func runAll(ctx context.Context, parts ...component) error {
	group, ctx := errgroup.WithContext(ctx)
	for _, part := range parts {
		group.Go(func() error {
			err := part.run(ctx)
			fmt.Println(part.name, "finished:", err)
			if err != nil {
				return fmt.Errorf("%s: %w", part.name, err)
			}
			return nil
		})
	}
	return group.Wait()
}

func main() {
	untilStop := func(ctx context.Context) error { <-ctx.Done(); return nil }
	err := runAll(context.Background(),
		component{"http", untilStop},
		component{"consumer", func(ctx context.Context) error {
			time.Sleep(50 * time.Millisecond)
			return errors.New("the broker closed the connection")
		}},
	)
	fmt.Println("service:", err)
}
```

```text
consumer finished: the broker closed the connection
http finished: <nil>
service: consumer: the broker closed the connection
```

`errgroup.WithContext` cancels the common context at the first error. The HTTP server saw the cancellation and finished by itself. A half-alive service, where HTTP answers but messages are not read, is worse than a fallen one: nobody restarts it.

The package: `go get golang.org/x/sync`.

## The version in the program

`main.go`:

```go
package main

import (
	"fmt"
	"runtime/debug"
)

var version = "dev" // replaced by the linker

func main() {
	fmt.Println("version:", version)
	if info, ok := debug.ReadBuildInfo(); ok {
		fmt.Println("module:", info.Main.Path)
	}
}
```

```text
version: dev
module: shop
```

```bash
go build -ldflags "-X main.version=1.4.2" -o orders.exe . && ./orders.exe
```

```text
version: 1.4.2
module: shop
```

The answer to "what is running now" is needed in the first minute of an accident. The version is written to the start log and to metrics. Without `-X` a part of the information comes from `debug.ReadBuildInfo`: a build inside a repository has the commit number there (`vcs.revision`).

## Folder structure

```text
orders/
├── cmd/orders/main.go      start: settings, connections, run
├── internal/
│   ├── orders/             order rules; knows nothing about HTTP and SQL
│   ├── httpapi/            handlers
│   ├── postgres/           storage
│   └── stockclient/        calling the warehouse
├── proto/                  contracts
└── Dockerfile
```

- `internal/` does not let another service import your code: the compiler forbids it.
- Folders are named by their business and not by their kind: no `models`, `utils`, `helpers`.
- An interface is declared by the one who uses it: `orders` describes the `Stock` it needs.
- Three files in one folder are enough for a small service. Divide when it gets tight.

## A common library for services

It is tempting to move the skeleton to a common package. It is convenient while it is small: a log, metrics, stopping. When order rules get there, all services have to be released together, and this is a [distributed monolith](../../../microservices/modules/17-antipatterns/overview.en.md). A copy of twenty lines is cheaper than such a tie.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| `os.Getenv` all over the code | it is unknown which settings are needed | read once at the start |
| a password in the start log | a leak | a type that prints `***` |
| a goroutine nobody waits for | work is lost at a stop | `errgroup`, `WaitGroup.Go` |
| endless reconnecting at the start | the service "starts" for hours | a time limit and an exit with an error |
| an order of starting services | waiting for each other | everyone survives the absence of a neighbour |

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Reliability of a Go web service](../../../go-web/modules/11-reliability/overview.en.md)
- [Deploying microservices](../../../microservices/modules/12-deployment/overview.en.md)

## Sources

- [errgroup](https://pkg.go.dev/golang.org/x/sync/errgroup)
- [Organizing a Go module](https://go.dev/doc/modules/layout)
- [runtime/debug: ReadBuildInfo](https://pkg.go.dev/runtime/debug#ReadBuildInfo)
