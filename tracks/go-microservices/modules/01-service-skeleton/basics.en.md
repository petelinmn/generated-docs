---
title: "01 · Service skeleton: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Service skeleton: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md), [context](../../../golang/modules/10-synchronization-and-context/overview.en.md), [what microservices are](../../../microservices/modules/01-what-are-microservices/overview.en.md) · **Time:** ~50 min

## What this module is about

An online tea shop is divided into three services: orders, the warehouse, payment. Each lives in a container, and the platform may stop it at any minute: a new release, a move to another server. If the service simply breaks off, a customer sees an error in the middle of an order. By the end of the module the reader can:

- read settings and refuse to work with wrong ones;
- answer the platform whether the service is alive and ready;
- stop without abandoning requests.

## Model: a stall in a shopping centre

In the morning the seller checks a list: the key, the till, the address of the warehouse. If something is missing, the stall does not open, and it is better to learn this before the first customer. The manager of the centre looks in with two questions: "are you alive?" and "are you taking customers?". In the evening closing is announced: the door is locked, but those already inside are served.

```mermaid
flowchart LR
  A["settings"] -->|wrong| X["exit with an error"]
  A --> B["listen on a port"] --> C["ready"]
  C -->|SIGTERM| D["not ready"] --> E["finish the requests"] --> F["exit"]
```

## Preparation

```text
mkdir orders && cd orders
go mod init shop
```

Only the standard library is needed. The file `config.go` is shown in the [overview](overview.en.md). The outputs with signals were obtained on Linux; on Windows run the example in WSL or a container.

## Settings

The function `LoadConfig` takes `getenv` as a parameter: in the program it is `os.Getenv`, in a test an ordinary map. It does not stop at the first error but gathers all of them with `errors.Join`.

```bash
go build -o orders .
PORT=tea ./orders || echo "exit code $?"
```

```text
configuration:
PORT: "tea" is not a port
STOCK_URL: is required
exit code 1
```

Both troubles are visible at once. Without the check the service would start and fall at the first order.

## Handlers

`handlers.go`:

```go
package main

import (
	"encoding/json"
	"log/slog"
	"net/http"
	"sync/atomic"
	"time"
)

type Server struct {
	log   *slog.Logger
	ready atomic.Bool
}

func (s *Server) Routes() http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /livez", func(w http.ResponseWriter, r *http.Request) { w.Write([]byte("ok\n")) })
	mux.HandleFunc("GET /readyz", s.readyz)
	mux.HandleFunc("POST /orders", s.createOrder)
	return mux
}

func (s *Server) readyz(w http.ResponseWriter, r *http.Request) {
	if !s.ready.Load() {
		http.Error(w, "stopping", http.StatusServiceUnavailable)
		return
	}
	w.Write([]byte("ready\n"))
}

func (s *Server) createOrder(w http.ResponseWriter, r *http.Request) {
	select {
	case <-time.After(time.Second): // stands for the work with the warehouse
	case <-r.Context().Done():
		return
	}
	s.log.Info("order created", "number", 1001)
	w.WriteHeader(http.StatusCreated)
	json.NewEncoder(w).Encode(map[string]int{"number": 1001})
}
```

- `/livez` means "the process is alive". If there is no answer, the platform restarts the container. The database is **not** checked here: restarting the service does not cure it.
- `/readyz` means "requests may be sent". If it is not ready, the platform removes the service from the list but does not touch it.

## Starting and stopping

`main.go`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"io"
	"log/slog"
	"net"
	"net/http"
	"os"
	"os/signal"
	"strconv"
	"syscall"
	"time"
)

func main() {
	ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
	defer stop()
	if err := run(ctx, os.Getenv, os.Stdout); err != nil {
		fmt.Fprintln(os.Stderr, err)
		os.Exit(1)
	}
}

func run(ctx context.Context, getenv func(string) string, out io.Writer) error {
	cfg, err := LoadConfig(getenv)
	if err != nil {
		return fmt.Errorf("configuration:\n%w", err)
	}
	log := slog.New(slog.NewTextHandler(out, &slog.HandlerOptions{ReplaceAttr: withoutTime}))

	app := &Server{log: log}
	server := &http.Server{Handler: app.Routes(), ReadHeaderTimeout: 5 * time.Second}
	listener, err := net.Listen("tcp", ":"+strconv.Itoa(cfg.Port))
	if err != nil {
		return err
	}

	failed := make(chan error, 1)
	go func() { failed <- server.Serve(listener) }()
	app.ready.Store(true)
	log.Info("started", "port", cfg.Port)

	select {
	case err := <-failed: // the server fell by itself
		return err
	case <-ctx.Done(): // the system asks to stop
	}

	log.Info("stopping")
	app.ready.Store(false)
	stopCtx, cancel := context.WithTimeout(context.Background(), cfg.StopTimeout)
	defer cancel()
	if err := server.Shutdown(stopCtx); err != nil {
		return fmt.Errorf("shutdown: %w", err)
	}
	if err := <-failed; !errors.Is(err, http.ErrServerClosed) {
		return err
	}
	log.Info("stopped")
	return nil
}

func withoutTime(groups []string, a slog.Attr) slog.Attr { // short lines for the lesson
	if a.Key == slog.TimeKey {
		return slog.Attr{}
	}
	return a
}
```

```bash
STOCK_URL=http://stock ./orders > orders.log & 
pid=$!; sleep 0.5
curl -s localhost:8080/readyz
curl -s -X POST localhost:8080/orders &        # a request that lasts a second
sleep 0.3; kill -TERM $pid                     # as Kubernetes does
wait
cat orders.log
```

```text
ready
{"number":1001}
level=INFO msg=started port=8080
level=INFO msg=stopping
level=INFO msg="order created" number=1001
level=INFO msg=stopped
```

The request began before the signal and ended after it: the customer got the order number. The lines of `run`:

1. `signal.NotifyContext` turns SIGTERM into a cancellation of the context.
2. `net.Listen` is separated from `Serve`: a busy port is a start error and not a line somewhere in a goroutine.
3. `select` waits for one of two: the server fell by itself or a stop was requested.
4. `Shutdown` closes the port and waits for the requests in progress, but not longer than `StopTimeout`. It needs a **new** context: the former one is already cancelled.

## Checking with a test

`main_test.go`:

```go
package main

import (
	"bytes"
	"context"
	"strings"
	"testing"
	"time"
)

func TestStopsWithoutErrors(t *testing.T) {
	env := map[string]string{"PORT": "8081", "STOCK_URL": "http://stock"}
	ctx, cancel := context.WithTimeout(t.Context(), 200*time.Millisecond) // instead of a signal
	defer cancel()

	var out bytes.Buffer
	if err := run(ctx, func(key string) string { return env[key] }, &out); err != nil {
		t.Fatal(err)
	}
	if !strings.Contains(out.String(), "msg=stopped") {
		t.Fatalf("log: %s", out.String())
	}
}
```

```bash
go test -v . | grep -- ---
```

```text
--- PASS: TestStopsWithoutErrors (0.20s)
```

The signal is replaced with a cancellation of the context, so the test works on any system.

## When to use

**Fits:** any service started by a platform.

**Does not fit:** a library (settings are function parameters), a one-time utility.

| Where settings come from | Plus | Minus |
|---|---|---|
| environment variables | any platform understands them | only strings |
| a file | a complex structure | has to be delivered |
| flags | visible in the command | inconvenient in a container |
| a settings server | change on the fly | one more dependency |

The libraries `caarlos0/env` and `koanf` write the parsing for you; the skeleton does not change because of that.

## Try it yourself

<details>
<summary>Set `STOP_TIMEOUT=100ms` and repeat the stop.</summary>


`Shutdown` returns `context deadline exceeded`, the program exits with code 1, the request is broken off.


</details>

<details>
<summary>Remove `app.ready.Store(false)`.</summary>


A single server stops the same way. But a load balancer learns about the stop later and has time to send requests to a closed port.


</details>

## Beginner mistakes

- ❌ `log.Fatal` deep in the program → ✅ return an error to `run`: otherwise `defer` does not run.
- ❌ Checking the database in `/livez` → ✅ only in `/readyz`, and carefully.
- ❌ `http.ListenAndServe` without timeouts → ✅ `ReadHeaderTimeout` and `Shutdown`.
- ❌ A global variable `Config` → ✅ pass what is needed to a constructor.

## Summary

- A wrong setting means a refusal at the start.
- "Alive" and "ready" answer different questions.
- Stopping is a part of ordinary work and is tested.

**Next:** the order service has to ask the warehouse, see [module 02](../02-grpc/overview.en.md).

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Reliability of a Go web service](../../../go-web/modules/11-reliability/overview.en.md)
- [Deploying microservices](../../../microservices/modules/12-deployment/overview.en.md)

## Sources

- [os/signal: NotifyContext](https://pkg.go.dev/os/signal#NotifyContext)
- [net/http: Server.Shutdown](https://pkg.go.dev/net/http#Server.Shutdown)
- [The Twelve-Factor App: Config](https://12factor.net/config)
