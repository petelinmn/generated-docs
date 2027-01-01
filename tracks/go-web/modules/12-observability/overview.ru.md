---
title: "12 · Наблюдаемость"
lang: ru
track: go-web
kind: module
doc: overview
slug: 12-observability
part: 3
levels: [1, 2, 3, 4]
tags: [go, observability, logging, metrics, tracing, opentelemetry, profiling]
versions: "Go 1.27, client_golang 1.25, OpenTelemetry Go 1.48"
status: draft
updated: 2026-12-31
---

# 12 · Наблюдаемость

🌐 **Русский** · [English](overview.en.md)

> Журнал рассказывает, что случилось с одним запросом. Метрики — что происходит со всеми. Трасса — где запрос провёл время.

## Коротко

Модуль делает сервер лавки видимым: структурный журнал `slog`, метрики Prometheus, трассы OpenTelemetry и профили `pprof`.

## Ключевые идеи

- Запись журнала — поля, а не фраза; у каждого запроса есть номер.
- Метка метрики — шаблон маршрута, а не адрес.
- Трасса связывает сервисы через заголовок `traceparent`.
- `pprof` открыт только внутри сети.
- Сначала метрика говорит «плохо», потом трасса — «где», журнал — «почему».

## Минимальный пример

```go
package main

import (
	"context"
	"crypto/rand"
	"fmt"
	"log/slog"
	"net/http"
	"net/http/httptest"
	"os"
	"time"
)

type requestKey struct{}

// WithRequest adds the request number to every record made with a context.
type WithRequest struct{ slog.Handler }

func (h WithRequest) Handle(ctx context.Context, record slog.Record) error {
	if id, found := ctx.Value(requestKey{}).(string); found {
		record.AddAttrs(slog.String("request_id", id))
	}
	return h.Handler.Handle(ctx, record)
}

func (h WithRequest) WithAttrs(attrs []slog.Attr) slog.Handler {
	return WithRequest{h.Handler.WithAttrs(attrs)}
}

func (h WithRequest) WithGroup(name string) slog.Handler {
	return WithRequest{h.Handler.WithGroup(name)}
}

type statusWriter struct {
	http.ResponseWriter
	status int
}

func (w *statusWriter) WriteHeader(status int) {
	w.status = status
	w.ResponseWriter.WriteHeader(status)
}

func (w *statusWriter) Unwrap() http.ResponseWriter { return w.ResponseWriter }

func access(next http.Handler) http.Handler {
	return http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
		id := r.Header.Get("X-Request-ID")
		if id == "" {
			id = rand.Text()
		}
		r = r.WithContext(context.WithValue(r.Context(), requestKey{}, id))
		w.Header().Set("X-Request-ID", id)
		wrapped := &statusWriter{ResponseWriter: w, status: 200}
		started := time.Now()
		next.ServeHTTP(wrapped, r)
		slog.InfoContext(r.Context(), "request",
			"method", r.Method, "route", r.Pattern, "status", wrapped.status,
			"ms", time.Since(started).Milliseconds())
	})
}

func main() {
	slog.SetDefault(slog.New(WithRequest{slog.NewJSONHandler(os.Stdout, &slog.HandlerOptions{
		ReplaceAttr: func(_ []string, a slog.Attr) slog.Attr {
			if a.Key == slog.TimeKey { // only to keep the output of the example stable
				return slog.Attr{}
			}
			return a
		},
	})}))

	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{id}", func(w http.ResponseWriter, r *http.Request) {
		if r.PathValue("id") == "8" {
			slog.WarnContext(r.Context(), "tea not found", "tea_id", 8)
			http.NotFound(w, r)
			return
		}
		fmt.Fprint(w, "Sencha")
	})
	handler := access(mux)
	for number, path := range []string{"/teas/7", "/teas/8"} {
		r := httptest.NewRequest("GET", path, nil)
		r.Header.Set("X-Request-ID", fmt.Sprintf("req-%d", number+1))
		handler.ServeHTTP(httptest.NewRecorder(), r)
	}
}
```

```text
{"level":"INFO","msg":"request","method":"GET","route":"GET /teas/{id}","status":200,"ms":0,"request_id":"req-1"}
{"level":"WARN","msg":"tea not found","tea_id":8,"request_id":"req-2"}
{"level":"INFO","msg":"request","method":"GET","route":"GET /teas/{id}","status":404,"ms":0,"request_id":"req-2"}
```

## Когда использовать и когда нет

| Вопрос | Средство |
|---|---|
| сколько ошибок и какая задержка | метрики |
| почему упал заказ 7 | журнал |
| какой из пяти сервисов медленный | трассы |
| что грузит процессор, где память | `pprof` |
| кто и когда изменил цену | журнал аудита в базе |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | журнал `slog`, номер запроса, метрики |
| [2. Продвинутая теория](advanced.ru.md) | трассы, профили `pprof` |
| [3. Экспертная теория](expert.ru.md) | цена меток и журнала, виды метрик, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 12-observability level 5` |
| 6. Тесты | пока не создан — `/learn go-web 12-observability level 6` |

## Связанные материалы

- [Middleware](../03-middleware/overview.ru.md)
- [Инструментирование приложений](../../../observability/modules/09-instrumenting-applications/overview.ru.md)
- [Наблюдаемость в Rust](../../../rust-web/modules/11-observability/overview.ru.md)
- [08 · Наблюдаемость (Go microservices)](../../../go-microservices/modules/08-observability/overview.ru.md)
