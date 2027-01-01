---
title: "01 · Service skeleton: expert"
lang: en
track: go-microservices
kind: module
doc: expert
slug: 01-service-skeleton
part: 1
tags: [go, microservices, configuration, graceful-shutdown]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 01 · Service skeleton: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~40 min

## Long requests and stopping

`Shutdown` waits but does not cancel the context of a request: a five-minute report does not learn about the closing.

```go
package main

import (
	"context"
	"fmt"
	"net"
	"net/http"
	"time"
)

func main() {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /report", func(w http.ResponseWriter, r *http.Request) {
		select {
		case <-time.After(5 * time.Second):
			fmt.Println("handler: done")
		case <-r.Context().Done():
			fmt.Println("handler:", context.Cause(r.Context()))
		}
	})
	base, cancelBase := context.WithCancelCause(context.Background())
	server := &http.Server{Handler: mux, BaseContext: func(net.Listener) context.Context { return base }}
	listener, _ := net.Listen("tcp", "127.0.0.1:0")
	go server.Serve(listener)
	go http.Get("http://" + listener.Addr().String() + "/report")
	time.Sleep(100 * time.Millisecond)

	ctx, cancel := context.WithTimeout(context.Background(), 200*time.Millisecond)
	defer cancel()
	fmt.Println("shutdown:", server.Shutdown(ctx))
	cancelBase(fmt.Errorf("the service is stopping")) // long requests learn about it
	time.Sleep(50 * time.Millisecond)
	fmt.Println("close:", server.Close())
}
```

```text
shutdown: context deadline exceeded
handler: the service is stopping
close: <nil>
```

Your own cancellation through `BaseContext` solves this: first a soft wait, then a signal to long requests, then `Close`. `context.Cause` gives the handler the real reason.

What `Shutdown` does **not** wait for: WebSocket connections and others taken with `Hijack`. They are closed by hand with `RegisterOnShutdown`.

## The order of stopping

Things are closed in the reverse order: first where work comes from, then what it uses.

| Step | What | Why |
|---|---|---|
| 1 | `ready = false`, a pause | the load balancer stops sending |
| 2 | HTTP and gRPC: a graceful stop | there are no new requests |
| 3 | message consumers: finish and acknowledge | otherwise a repeat at a neighbour |
| 4 | background tasks | the outbox sends the rest |
| 5 | traces and metrics: `Shutdown` with sending | the last data matter most |
| 6 | the database, the broker | nobody needs them any more |

An ordinary `defer` gives the same order: opened last, closed first.

The pause in the first step is needed because the platform spreads the news of the stop at the same time as it sends the signal: requests still come for several seconds. The details are in the module about delivery.

## Reference of server timeouts

| Field | What it limits | By default |
|---|---|---|
| `ReadHeaderTimeout` | reading the headers | `ReadTimeout` is taken |
| `ReadTimeout` | the whole request with the body | none |
| `WriteTimeout` | until the end of the answer | none |
| `IdleTimeout` | a connection without requests | `ReadTimeout` is taken |
| `MaxHeaderBytes` | the size of the headers | 1 MB |
| `http.MaxBytesReader` | the size of the body | none |

"None" by default means that a slow client holds a connection for ever.

## Gotchas

- **The second Ctrl+C does not work:** `NotifyContext` keeps catching the signal. Call `stop()` right after the cancellation, and the second signal ends the process.
- **A shell instead of the program:** `CMD ./orders` in a Dockerfile starts `sh`, and it gets the signal. Write `["/orders"]`.
- **`ErrServerClosed`** is not an error but an ordinary ending.
- **`log.Fatal`** after `defer db.Close()` does not close the database.
- **The error of `Serve` after `Shutdown`** comes at once, without waiting for requests: it is too early to leave `main` on it.

## Interview questions

<details>
<summary>How does `/livez` differ from `/readyz`?</summary>


The first decides whether to restart the process; the second whether to send it requests.


</details>

<details>
<summary>Why must the database not be checked in `/livez`?</summary>


A failure of the database would restart all copies of the service at once and add to the accident.


</details>

<details>
<summary>What does `Server.Shutdown` do?</summary>


Closes the port and idle connections, waits for the requests in progress until the deadline of the context.


</details>

<details>
<summary>Why does `Shutdown` need a new context?</summary>


The original one is already cancelled by the signal: there would be no waiting.


</details>

<details>
<summary>How does `Shutdown` differ from `Close`?</summary>


The second breaks connections immediately.


</details>

<details>
<summary>Why is `run` separate from `main`?</summary>


It returns an error, runs `defer`, can be tested.


</details>

<details>
<summary>One of the components fell. What should the others do?</summary>


Stop: a service either works as a whole or is restarted.


</details>

<details>
<summary>Where to declare the interface of the warehouse client?</summary>


In the package that uses it.


</details>

<details>
<summary>What to show in the log at the start?</summary>


The version, the port, the settings without secrets.


</details>

<details>
<summary>Why not wait for neighbours at the start?</summary>


They may be waiting for you; one has to work without them and recover.


</details>

## Code review checklist

- Settings are read once and checked.
- Secrets are not printed.
- The server and the clients have timeouts.
- Every goroutine is waited for by someone.
- Resources are closed in the reverse order.
- Stopping is covered by a test.

## Related materials

- [gRPC](../02-grpc/overview.en.md)
- [HTTP services in Go](../../../golang/modules/12-http-services/overview.en.md)
- [Reliability of a Go web service](../../../go-web/modules/11-reliability/overview.en.md)
- [Deploying microservices](../../../microservices/modules/12-deployment/overview.en.md)

## Sources

- [net/http: Server](https://pkg.go.dev/net/http#Server)
- [Pod lifecycle: termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
- [context: Cause](https://pkg.go.dev/context#Cause)
