---
title: "11 · Delivery: basics"
lang: en
track: go-microservices
kind: module
doc: basics
slug: 11-delivery
part: 3
tags: [go, microservices, deployment, docker, kubernetes, canary-release]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 11 · Delivery: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Docker images](../../../docker/modules/03-dockerfile/overview.en.md), [the service skeleton](../01-service-skeleton/overview.en.md) · **Time:** ~45 min

## What this module is about

The order service works on a laptop. It has to work in three copies, be updated in the middle of the day, and no customer may see an error. By the end of the module the reader can:

- build an image of some fifteen megabytes;
- run it with limits;
- describe a deployment in Kubernetes.

## Model: a container on a ship

Goods were sealed in a box once at the factory. After that the box goes by ship, train and lorry, and nobody opens it. So it is with an image: it is built once, checked, and **the same** image goes to the test and the production environment. Rebuilding for production means releasing something unchecked.

```mermaid
flowchart LR
  A["code"] --> B["build and tests"] --> C["image 1.4.2"] --> D["test environment"] --> E["5% of customers"] --> F["everyone"]
```

## The service

A folder `orders`, in it `go.mod`:

`go.mod`:

```text
module shop

go 1.27
```

`main.go`:

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log/slog"
	"net/http"
	"os"
	"os/signal"
	"runtime"
	"runtime/debug"
	"syscall"
	"time"
)

var version = "dev"

func main() {
	ctx, stop := signal.NotifyContext(context.Background(), os.Interrupt, syscall.SIGTERM)
	defer stop()
	slog.Info("started", "version", version, "processors", runtime.GOMAXPROCS(0), "memory_limit_mib", debug.SetMemoryLimit(-1)>>20)

	mux := http.NewServeMux()
	mux.HandleFunc("GET /livez", func(w http.ResponseWriter, r *http.Request) { fmt.Fprintln(w, "ok") })
	mux.HandleFunc("GET /version", func(w http.ResponseWriter, r *http.Request) { fmt.Fprintln(w, version) })
	server := &http.Server{Addr: ":8080", Handler: mux, ReadHeaderTimeout: 5 * time.Second}
	go func() {
		<-ctx.Done()
		stopCtx, cancel := context.WithTimeout(context.Background(), 20*time.Second)
		defer cancel()
		server.Shutdown(stopCtx)
		slog.Info("stopped")
		close(finished)
	}()
	if err := server.ListenAndServe(); !errors.Is(err, http.ErrServerClosed) {
		slog.Error("server", "err", err)
		os.Exit(1)
	}
	<-finished
}

var finished = make(chan struct{})
```

- `version` is filled at the build.
- On `SIGTERM` the server stops accepting and finishes what it began, as in [module 01](../01-service-skeleton/overview.en.md).
- `<-finished` at the end of `main` is needed: `ListenAndServe` returns at once, and `Shutdown` still waits for requests.

## One file

```bash
go build -o full .
CGO_ENABLED=0 go build -trimpath -ldflags "-s -w -X main.version=1.4.2" -o orders .
du -m --apparent-size full orders
ldd orders || true
```

```text
10	full
7	orders
	not a dynamic executable
```

- `-s -w` removes information for a debugger: the file is smaller, panic stacks stay readable.
- `-trimpath` does not write paths from your machine.
- `CGO_ENABLED=0` means without system libraries: `ldd` says that there are no dependencies. Such a file works in an empty image too.

## The image

`Dockerfile`:

```dockerfile
FROM golang:1.27-alpine AS build
WORKDIR /src
COPY go.* ./
RUN go mod download
COPY . .
ARG VERSION=dev
RUN CGO_ENABLED=0 go build -trimpath -ldflags "-s -w -X main.version=$VERSION" -o /orders .

FROM gcr.io/distroless/static-debian12:nonroot
COPY --from=build /orders /orders
USER nonroot
ENTRYPOINT ["/orders"]
```

`.dockerignore`:

```text
.git
*.md
Dockerfile
```

The build goes in a big image with a compiler, only the file gets into the final one. `distroless/static` has root certificates, time zones and a user `nonroot` but no shell: a burglar has nothing to use.

`go.mod` is copied before the code: while dependencies do not change, their layer is taken from the cache.

```bash
docker build -q --build-arg VERSION=1.4.2 -t learn/orders:1.4.2 . > /dev/null
docker images learn/orders --format "{{.Tag}}: {{.Size}}"
docker run -d --name learn-orders --cpus 2 --memory 128m -e GOMEMLIMIT=115MiB --read-only --cap-drop ALL -p 127.0.0.1:8080:8080 learn/orders:1.4.2 > /dev/null
sleep 1; curl -s localhost:8080/version
docker stop learn-orders > /dev/null
docker logs learn-orders
docker inspect learn-orders --format "exit code {{.State.ExitCode}}, user {{.Config.User}}"
docker rm learn-orders > /dev/null
```

```text
1.4.2: 15.8MB
1.4.2
INFO started version=1.4.2 processors=2 memory_limit_mib=115
INFO stopped
exit code 0, user nonroot
```

In order:

1. The image is about 16 MB.
2. The version reached the program.
3. Go saw 2 processors from `--cpus 2` and the memory limit from `GOMEMLIMIT`.
4. `docker stop` sent `SIGTERM`, the service finished itself: code 0.
5. It does not run as root; `--read-only` and `--cap-drop ALL` took the extra away.

## Kubernetes

`orders.yaml`:

```yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: orders
spec:
  replicas: 3
  selector:
    matchLabels: {app: orders}
  strategy:
    rollingUpdate: {maxUnavailable: 0, maxSurge: 1}
  template:
    metadata:
      labels: {app: orders}
    spec:
      terminationGracePeriodSeconds: 35
      securityContext:
        runAsNonRoot: true
      containers:
        - name: orders
          image: registry.example.com/orders:1.4.2
          ports: [{containerPort: 8080}]
          env:
            - {name: GOMEMLIMIT, value: 115MiB}
          resources:
            requests: {cpu: 250m, memory: 64Mi}
            limits: {memory: 128Mi}
          startupProbe:
            httpGet: {path: /livez, port: 8080}
            failureThreshold: 30
            periodSeconds: 1
          livenessProbe:
            httpGet: {path: /livez, port: 8080}
          readinessProbe:
            httpGet: {path: /readyz, port: 8080}
            periodSeconds: 5
          lifecycle:
            preStop:
              sleep: {seconds: 5}
          securityContext:
            readOnlyRootFilesystem: true
            allowPrivilegeEscalation: false
            capabilities: {drop: [ALL]}
```

```bash
kubeconform -strict -summary orders.yaml
```

```text
Summary: 1 resource found in 1 file - Valid: 1, Invalid: 0, Errors: 0, Skipped: 0
```

Three copies; at an update a new one is added first (`maxSurge: 1`), an old one is removed only when the new one is ready (`maxUnavailable: 0`). Readiness is asked at `/readyz`, which is added in the [advanced theory](advanced.en.md). The check of the file said "Valid", that is, the fields are written correctly; running in a cluster is in the [Kubernetes](../../../kubernetes/overview.en.md) track.

## When to use

| Base of the image | Size | Shell | When |
|---|---|---|---|
| `scratch` | 0 | no | you put certificates in yourself |
| `distroless/static` | ~2 MB | no | the usual choice |
| `alpine` | ~8 MB | yes | utilities are needed |
| `debian` | tens of MB | yes | cgo with libraries |

`ko` can build an image without a Dockerfile and Docker.

**Does not fit:** Kubernetes for one service: there is more care than use.

## Try it yourself

<details>
<summary>Build a program that needs cgo without `CGO_ENABLED=0` and run it in `distroless/static`.</summary>


"no such file or directory": the system library loader is not found, though the file is in place.


</details>

<details>
<summary>Remove `<-finished`.</summary>


The program ends without waiting for the requests it began.


</details>

## Beginner mistakes

- ❌ The tag `latest` → ✅ a version or a commit, better a digest.
- ❌ Rebuilding for every environment → ✅ one image, different settings.
- ❌ `ENTRYPOINT orders` as a string → ✅ a list `["/orders"]`: otherwise a shell is needed, and it gets the signal.
- ❌ Secrets through `ARG` → ✅ at the start.

## Summary

- One file, a small image without a shell.
- One image for all environments.
- An update goes one ready copy at a time.

**Next:** this is the last module of the roadmap. The continuation is [Kubernetes operators](../../../kubernetes-operators/overview.en.md) and [CI/CD](../../../cicd/overview.en.md).

## Related materials

- [The service skeleton](../01-service-skeleton/overview.en.md)
- [Testing](../10-testing/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Kubernetes](../../../kubernetes/overview.en.md)
- [CI/CD](../../../cicd/overview.en.md)

## Sources

- [distroless](https://github.com/GoogleContainerTools/distroless)
- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)
- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
