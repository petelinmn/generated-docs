---
title: "11 · Поставка: продвинутая теория"
lang: ru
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

# 11 · Поставка: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~40 мин

## Жив или готов

| Проверка | Вопрос | Ответ «нет» |
|---|---|---|
| startup | запустился ли | ещё подождать |
| liveness | не завис ли | **перезапустить** |
| readiness | слать ли запросы | убрать из балансировки |

База в `liveness` — классическая авария: база моргнула, все копии перезапустились разом и вернулись с пустым кэшем. В `liveness` — только «процесс отвечает».

В `readiness` проверяют то, без чего нельзя ничего, и запоминают ответ:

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

101 вопрос — один поход в базу. Но и здесь осторожно: если база общая, неготовыми станут **все** копии, и покупатель вместо понятной ошибки получит отказ балансировщика. Часто разумнее остаться готовым и отвечать 503 самому.

Для gRPC есть стандартная служба:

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

Kubernetes умеет её спрашивать: `readinessProbe: {grpc: {port: 50051, service: stock}}`.

## Остановка в Kubernetes

Удаление пода запускает **два** процесса одновременно: поду идёт `SIGTERM`, а балансировщикам — весть, что пода нет. Весть доходит не сразу, и запросы ещё приходят.

```mermaid
sequenceDiagram
  participant K as Kubernetes
  participant P as под
  participant B as балансировщик
  par
    K->>P: preStop: сон 5 с
  and
    K->>B: убрать под
  end
  K->>P: SIGTERM
  P->>P: Shutdown до 25 с
  Note over P: через 35 с — SIGKILL
```

Числа должны сходиться: 5 + 25 < 35. Проверка этого — в [упражнениях](exercises.ru.md). Сон `sleep` встроен в Kubernetes: программы `sleep` в distroless нет.

## Изменения базы

Во время обновления старая и новая версии работают **вместе**. Переименовать столбец одним шагом нельзя: одна из них сломается.

| Выпуск | База | Код |
|---|---|---|
| 1 | добавить `customer_id` | пишет в оба, читает старый |
| 2 | заполнить пустые порциями | читает новый |
| 3 | — | пишет только новый |
| 4 | удалить старый | — |

Это **расширение и сжатие** (expand–contract). Каждый шаг можно откатить. Миграцию запускают отдельным заданием до выпуска, а не из каждой копии при старте.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| нет `preStop` | обрывы при каждом выпуске | пауза 5–10 с |
| предел памяти без `GOMEMLIMIT` | под убит (OOMKilled) | ~90% предела |
| миграция и код одним шагом | нельзя откатить | расширение и сжатие |
| настройки в образе | пересборка ради адреса | переменные |
| одна копия | любой перезапуск виден | две и больше, PodDisruptionBudget |

## Связанные материалы

- [Каркас сервиса](../01-service-skeleton/overview.ru.md)
- [Тестирование](../10-testing/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Kubernetes: probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)
- [Kubernetes: pod termination](https://kubernetes.io/docs/concepts/workloads/pods/pod-lifecycle/#pod-termination)
- [gRPC: health checking](https://grpc.io/docs/guides/health-checking/)
