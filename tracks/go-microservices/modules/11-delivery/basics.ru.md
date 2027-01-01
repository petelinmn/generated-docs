---
title: "11 · Поставка: базовая теория"
lang: ru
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

# 11 · Поставка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [образы Docker](../../../docker/modules/03-dockerfile/overview.ru.md), [каркас сервиса](../01-service-skeleton/overview.ru.md) · **Время:** ~45 мин

## О чём этот модуль

Сервис заказов работает на ноутбуке. Нужно, чтобы он работал в трёх копиях, обновлялся среди дня и никто из покупателей не увидел ошибку. К концу модуля читатель умеет:

- собрать образ в полтора десятка мегабайт;
- запустить его с ограничениями;
- описать развёртывание в Kubernetes.

## Модель: контейнер на судне

Товар один раз запечатали в ящик на заводе. Дальше ящик едет на судне, поезде и грузовике, и никто его не открывает. Так и образ: собран один раз, проверен, и **тот же** образ идёт в тестовую и рабочую среду. Пересобрать для рабочей — значит выпустить непроверенное.

```mermaid
flowchart LR
  A["код"] --> B["сборка и тесты"] --> C["образ 1.4.2"] --> D["тестовая среда"] --> E["5% покупателей"] --> F["все"]
```

## Сервис

Папка `orders`, в ней `go.mod`:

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

- `version` заполняется при сборке.
- По `SIGTERM` сервер перестаёт принимать и заканчивает начатое — как в [модуле 01](../01-service-skeleton/overview.ru.md).
- `<-finished` в конце `main` нужен: `ListenAndServe` возвращается сразу, а `Shutdown` ещё ждёт запросы.

## Один файл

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

- `-s -w` убирает сведения для отладчика: файл меньше, стеки паник остаются читаемыми.
- `-trimpath` не пишет пути с вашей машины.
- `CGO_ENABLED=0` — без системных библиотек: `ldd` говорит, что зависимостей нет. Такой файл работает и в пустом образе.

## Образ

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

Сборка идёт в большом образе с компилятором, в итоговый попадает только файл. В `distroless/static` есть корневые сертификаты, часовые пояса и пользователь `nonroot`, но нет оболочки: взломщику нечем воспользоваться.

`go.mod` копируют раньше кода: пока зависимости не меняются, их слой берётся из кэша.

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

По порядку:

1. Образ — около 16 МБ.
2. Версия дошла до программы.
3. Go увидел 2 процессора из `--cpus 2` и предел памяти из `GOMEMLIMIT`.
4. `docker stop` прислал `SIGTERM`, сервис закончил сам: код 0.
5. Работает не от root; `--read-only` и `--cap-drop ALL` отняли лишнее.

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

Три копии, при обновлении сначала добавляется новая (`maxSurge: 1`), старую убирают, только когда новая готова (`maxUnavailable: 0`). Готовность спрашивают по `/readyz` — его добавляет [продвинутая теория](advanced.ru.md). Проверка файла сказала «Valid», то есть поля написаны верно; запуск в кластере — в треке [Kubernetes](../../../kubernetes/overview.ru.md).

## Когда использовать

| Основа образа | Размер | Оболочка | Когда |
|---|---|---|---|
| `scratch` | 0 | нет | сертификаты кладёте сами |
| `distroless/static` | ~2 МБ | нет | обычный выбор |
| `alpine` | ~8 МБ | есть | нужны утилиты |
| `debian` | десятки МБ | есть | cgo с библиотеками |

Собрать образ без Dockerfile и Docker умеет `ko`.

**Не подходит:** Kubernetes ради одного сервиса: забот больше, чем пользы.

## Попробуйте сами

<details>
<summary>Соберите без `CGO_ENABLED=0` программу, где нужен cgo, и запустите в `distroless/static`.</summary>


«no such file or directory»: не найден системный загрузчик библиотек, хотя файл на месте.


</details>

<details>
<summary>Уберите `<-finished`.</summary>


Программа завершится, не дождавшись начатых запросов.


</details>

## Ошибки новичка

- ❌ Тег `latest` → ✅ версия или commit, лучше digest.
- ❌ Пересборка для каждой среды → ✅ один образ, разные настройки.
- ❌ `ENTRYPOINT orders` строкой → ✅ список `["/orders"]`: иначе нужна оболочка, и сигнал получает она.
- ❌ Секреты через `ARG` → ✅ при запуске.

## Итоги

- Один файл, маленький образ без оболочки.
- Один образ на все среды.
- Обновление идёт по одной копии, готовой к работе.

**Дальше:** это последний модуль дорожной карты. Продолжение — [операторы Kubernetes](../../../kubernetes-operators/overview.ru.md) и [CI/CD](../../../cicd/overview.ru.md).

## Связанные материалы

- [Каркас сервиса](../01-service-skeleton/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [distroless](https://github.com/GoogleContainerTools/distroless)
- [Docker: Multi-stage builds](https://docs.docker.com/build/building/multi-stage/)
- [Kubernetes: Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)
