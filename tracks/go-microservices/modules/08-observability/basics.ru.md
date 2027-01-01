---
title: "08 · Наблюдаемость: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 08-observability
part: 2
tags: [go, microservices, observability, opentelemetry, tracing, metrics, slog]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 08 · Наблюдаемость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [журналы и настройки в Go](../../../golang/modules/14-logging-and-configuration/overview.ru.md), [каркас сервиса](../01-service-skeleton/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Покупатель пишет: «заказ оформлялся 9 секунд». В журнале заказов — тысячи строк, у склада — свои, у банка — свои, и ничто их не связывает. К концу модуля читатель умеет:

- передать номер трассы между сервисами;
- добавить его в журнал;
- прочитать трассу и найти медленное место.

## Модель: посылка с накладной

На посылку наклеивают номер. Каждый склад по дороге отмечает: пришла в 10:00, ушла в 10:20. По номеру видна вся дорога и место, где она пролежала. **Трасса** (trace) — вся дорога, **спан** (span) — одна отметка: имя, начало, конец, кто вызвал.

```mermaid
flowchart LR
  A["orders: create"] --> B["call stock"] --> C["stock: reserve"] --> D["UPDATE stock"]
```

Номер едет в заголовке `traceparent` (стандарт W3C Trace Context):

```text
traceparent: 00-4bf92f3577b34da6a3ce929d0e0e4736-00f067aa0ba902b7-01
                └ номер трассы                   └ родитель       └ записывать
```

## Подготовка

```text
go mod init shop
go get go.opentelemetry.io/otel go.opentelemetry.io/otel/sdk
go get go.opentelemetry.io/contrib/instrumentation/net/http/otelhttp
```

**OpenTelemetry** — общий стандарт: код пишут один раз, а куда отправлять (Jaeger, Tempo, облако), решает настройка. Здесь трассы складываются в память, чтобы показать их без сервера.

## Одна трасса через два сервиса

```go
package main

import (
	"context"
	"fmt"
	"io"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"

	"go.opentelemetry.io/contrib/instrumentation/net/http/otelhttp"
	"go.opentelemetry.io/otel"
	"go.opentelemetry.io/otel/propagation"
	sdktrace "go.opentelemetry.io/otel/sdk/trace"
	"go.opentelemetry.io/otel/sdk/trace/tracetest"
	"go.opentelemetry.io/otel/trace"
)

// traceHandler adds the number of the current trace to every log line.
type traceHandler struct{ slog.Handler }

func (h traceHandler) Handle(ctx context.Context, r slog.Record) error {
	if span := trace.SpanContextFromContext(ctx); span.IsValid() {
		r.AddAttrs(slog.String("trace", span.TraceID().String()[:6])) // shortened for the lesson
	}
	return h.Handler.Handle(ctx, r)
}

func main() {
	spans := tracetest.NewInMemoryExporter() // in production: otlptracegrpc
	provider := sdktrace.NewTracerProvider(sdktrace.WithSyncer(spans))
	otel.SetTracerProvider(provider)
	otel.SetTextMapPropagator(propagation.TraceContext{})

	log := slog.New(traceHandler{slog.NewTextHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
			if a.Key == slog.TimeKey {
				return slog.Attr{}
			}
			return a
		}})})
	tracer := otel.Tracer("shop")
	byOperation := otelhttp.WithSpanNameFormatter(func(operation string, _ *http.Request) string { return operation })

	stock := httptest.NewServer(otelhttp.NewHandler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		_, span := tracer.Start(r.Context(), "UPDATE stock")
		span.End()
		log.InfoContext(r.Context(), "reserved", "service", "stock")
	}), "stock: reserve", byOperation))
	defer stock.Close()

	client := http.Client{Transport: otelhttp.NewTransport(http.DefaultTransport, // puts the trace into the headers
		otelhttp.WithSpanNameFormatter(func(_ string, r *http.Request) string { return "call stock" }))}
	orders := httptest.NewServer(otelhttp.NewHandler(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		log.InfoContext(r.Context(), "order accepted", "service", "orders")
		req, _ := http.NewRequestWithContext(r.Context(), http.MethodPost, stock.URL, nil)
		resp, err := client.Do(req)
		if err != nil {
			http.Error(w, err.Error(), http.StatusBadGateway)
			return
		}
		defer resp.Body.Close()
		io.Copy(io.Discard, resp.Body)
	}), "orders: create", byOperation))
	defer orders.Close()

	resp, err := http.Post(orders.URL, "", nil)
	if err != nil {
		fmt.Println(err)
		return
	}
	resp.Body.Close()
	provider.ForceFlush(context.Background())

	names := map[trace.SpanID]string{}
	traces := map[trace.TraceID]bool{}
	for _, s := range spans.GetSpans() {
		names[s.SpanContext.SpanID()] = s.Name
		traces[s.SpanContext.TraceID()] = true
	}
	for _, s := range spans.GetSpans() {
		fmt.Printf("%-16s ← %s\n", s.Name, names[s.Parent.SpanID()])
	}
	fmt.Println("traces:", len(traces))
}
```

```text
level=INFO msg="order accepted" service=orders trace=2eb7bd
level=INFO msg=reserved service=stock trace=2eb7bd
UPDATE stock     ← stock: reserve
stock: reserve   ← call stock
call stock       ← orders: create
orders: create   ←
traces: 1
```

Вывод снизу вверх — дорога заказа: `orders: create` → `call stock` → `stock: reserve` → `UPDATE stock`. Трасса одна, и тот же номер стоит в строках журнала обоих сервисов.

Кто что сделал:

- `otelhttp.NewHandler` на входе: прочитал заголовок, открыл спан, положил его в контекст запроса.
- `otelhttp.NewTransport` на выходе: открыл спан вызова и записал заголовок.
- `SetTextMapPropagator` включает передачу. **Без этой строки** каждый сервис начнёт свою трассу — самая частая причина «трассы не связаны».
- `traceHandler` добавляет номер к строкам, написанным через `InfoContext`: обычный `Info` контекста не видит.
- Свой спан `UPDATE stock` открывают вокруг того, что может тормозить, и обязательно закрывают.

Для gRPC то же делает `otelgrpc`: `grpc.StatsHandler(otelgrpc.NewServerHandler())`.

## Отправить на сервер

Вместо `tracetest` ставят `otlptracegrpc.New(ctx)` и `sdktrace.WithBatcher`: спаны уходят пачками. Адрес — в переменной `OTEL_EXPORTER_OTLP_ENDPOINT`, имя сервиса — в `OTEL_SERVICE_NAME`. При [остановке](../01-service-skeleton/overview.ru.md) вызовите `provider.Shutdown(ctx)`, иначе последняя пачка пропадёт.

Посмотреть на экране: `docker run -p 16686:16686 -p 4317:4317 jaegertracing/jaeger:latest`, затем `localhost:16686`.

## Когда использовать

| | Журнал | Метрики | Трассы |
|---|---|---|---|
| отвечает | что случилось | сколько, как быстро | где в цепочке |
| цена растёт | с нагрузкой | с числом рядов | с нагрузкой, помогает выборка |
| хранят | недели | месяцы | дни |

**Не подходит:** одна программа без соседей — хватит журнала и метрик.

## Попробуйте сами

<details>
<summary>Уберите `otel.SetTextMapPropagator`.</summary>


Трасс станет две, у склада в журнале будет свой номер.


</details>

<details>
<summary>Замените `r.Context()` на `context.Background()` в исходящем запросе.</summary>


То же: связь потеряна, потому что спан живёт в контексте.


</details>

## Ошибки новичка

- ❌ `log.Info` без контекста → ✅ `InfoContext`.
- ❌ Забыть `span.End()` → ✅ `defer` сразу после открытия.
- ❌ Спан на каждую функцию → ✅ на сеть, базу и долгую работу.
- ❌ Почта и карта в атрибутах → ✅ номера.

## Итоги

- Контекст несёт трассу внутри программы, заголовок — между ними.
- Номер трассы в журнале связывает всё.
- Начинают с готовых обёрток, свои спаны добавляют по нужде.

**Дальше:** как склад узнает, что его вызвали именно заказы, — [модуль 09](../09-security/overview.ru.md).

## Связанные материалы

- [Устойчивость](../07-resilience/overview.ru.md)
- [Наблюдаемость](../../../observability/overview.ru.md)
- [Наблюдаемость веб-сервиса на Go](../../../go-web/modules/12-observability/overview.ru.md)
- [Наблюдаемость микросервисов](../../../microservices/modules/09-observability/overview.ru.md)

## Источники

- [OpenTelemetry: Go](https://opentelemetry.io/docs/languages/go/getting-started/)
- [W3C Trace Context](https://www.w3.org/TR/trace-context/)
- [otelhttp](https://pkg.go.dev/go.opentelemetry.io/contrib/instrumentation/net/http/otelhttp)
