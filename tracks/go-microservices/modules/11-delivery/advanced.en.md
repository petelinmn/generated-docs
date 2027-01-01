---
title: "11 · Delivery: advanced"
lang: en
track: go-microservices
kind: module
doc: advanced
slug: 11-delivery
part: 3
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Delivery: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~40 min

## Alive or ready

| Probe | Question | The answer "no" |
|---|---|---|
| startup | has it started | wait more |
| liveness | has it hung | **restart** |
| readiness | should requests be sent | take out of balancing |

The database in `liveness` is a classic accident: the database blinked, all copies restarted at once and returned with an empty cache. In `liveness` there is only "the process answers".

`readiness` checks what nothing works without and remembers the answer:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"sync"
	"time"
)

// Checker remembers the last answer, so that frequent probes do not load the database.
type Checker struct {
	mu    sync.Mutex
	ping  func(context.Context) error
	every time.Duration
	at    time.Time
	err   error
}

func (c *Checker) Check(ctx context.Context) error {
	c.mu.Lock()
	defer c.mu.Unlock()
	if time.Since(c.at) < c.every {
		return c.err
	}
	ctx, cancel := context.WithTimeout(ctx, 500*time.Millisecond)
	defer cancel()
	c.err, c.at = c.ping(ctx), time.Now()
	return c.err
}

func main() {
	pings := 0
	db := &Checker{every: 50 * time.Millisecond, ping: func(context.Context) error {
		pings++
		if pings == 1 {
			return errors.New("the database is starting")
		}
		return nil
	}}
	for range 100 {
		db.Check(context.Background())
	}
	fmt.Println(db.Check(context.Background()), "pings:", pings)
	time.Sleep(60 * time.Millisecond)
	fmt.Println(db.Check(context.Background()), "pings:", pings)
}
```

```text
the database is starting pings: 1
<nil> pings: 2
```

101 questions, one trip to the database. But be careful here too: if the database is common, **all** copies become not ready, and the customer gets a refusal of the load balancer instead of a clear error. It is often wiser to stay ready and answer 503 yourself.

For gRPC there is a standard service:

```go
package main

import (
	"context"
	"fmt"
	"log"
	"net"

	"google.golang.org/grpc"
	"google.golang.org/grpc/credentials/insecure"
	"google.golang.org/grpc/health"
	healthpb "google.golang.org/grpc/health/grpc_health_v1"
)

func main() {
	listener, err := net.Listen("tcp", "127.0.0.1:0")
	if err != nil {
		log.Fatal(err)
	}
	server, state := grpc.NewServer(), health.NewServer()
	healthpb.RegisterHealthServer(server, state)
	go server.Serve(listener)
	defer server.Stop()

	conn, err := grpc.NewClient(listener.Addr().String(), grpc.WithTransportCredentials(insecure.NewCredentials()))
	if err != nil {
		log.Fatal(err)
	}
	defer conn.Close()
	ask := func(when string) {
		resp, err := healthpb.NewHealthClient(conn).Check(context.Background(), &healthpb.HealthCheckRequest{Service: "stock"})
		fmt.Println(when, resp.GetStatus(), err)
	}
	state.SetServingStatus("stock", healthpb.HealthCheckResponse_NOT_SERVING)
	ask("warming up:")
	state.SetServingStatus("stock", healthpb.HealthCheckResponse_SERVING)
	ask("working:")
	state.Shutdown() // everything becomes NOT_SERVING
	ask("stopping:")
}
```

```text
warming up: NOT_SERVING <nil>
working: SERVING <nil>
stopping: NOT_SERVING <nil>
```

Kubernetes can ask it: `readinessProbe: {grpc: {port: 50051, service: stock}}`.

## A stop in Kubernetes

Deleting a pod starts **two** processes at once: `SIGTERM` goes to the pod, and the news that the pod is gone goes to the load balancers. The news does not arrive at once, and requests still come.

```mermaid
sequenceDiagram
  participant K as Kubernetes
  participant P as pod
  participant B as load balancer
  par
    K->>P: preStop: sleep 5 s
  and
    K->>B: remove the pod
  end
  K->>P: SIGTERM
  P->>P: Shutdown up to 25 s
  Note over P: SIGKILL after 35 s
```

The numbers have to add up: 5 + 25 < 35. A check of this is in the [exercises](exercises.en.md). The `sleep` action is built into Kubernetes: there is no `sleep` program in distroless.

## Database changes

During an update the old and the new version work **together**. A column cannot be renamed in one step: one of them breaks.

| Release | Database | Code |
|---|---|---|
| 1 | add `customer_id` | writes to both, reads the old one |
| 2 | fill empty ones in portions | reads the new one |
| 3 | — | writes only the new one |
| 4 | remove the old one | — |

This is **expand and contract**. Every step can be rolled back. A migration is run as a separate job before the release and not from every copy at the start.

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| no `preStop` | breaks at every release | a pause of 5–10 s |
| a memory limit without `GOMEMLIMIT` | the pod is killed (OOMKilled) | ~90% of the limit |
| a migration and code in one step | cannot be rolled back | expand and contract |
| settings in the image | a rebuild for an address | variables |
| one copy | any restart is seen | two or more, a PodDisruptionBudget |

## Related materials

- [The service skeleton](../01-service-skeleton/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [Kubernetes: probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
- [Kubernetes: pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
- [gRPC: health checking](https://grpc.io/docs/guides/health-checking/)
