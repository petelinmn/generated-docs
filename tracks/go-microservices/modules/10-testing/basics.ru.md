---
title: "10 · Тестирование: базовая теория"
lang: ru
track: go-microservices
kind: module
doc: basics
slug: 10-testing
part: 3
tags: [go, microservices, testing, contract-testing, testcontainers, integration-testing]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# 10 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [тесты в Go](../../../golang/modules/07-testing/overview.ru.md), [контракты](../03-contracts/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Склад переименовал поле `count` в `quantity`. Все тесты склада прошли, все тесты заказов прошли: у них подставной склад, который по-старому ждёт `count`. В рабочей среде каждый заказ получил ошибку. К концу модуля читатель умеет:

- проверять логику без соседей;
- записать контракт и проверить его с двух сторон;
- поймать такую правку до выпуска.

## Модель: розетка и вилка

Чайник делают на одном заводе, розетки — на другом. Никто не возит чайник по всем домам. Есть **чертёж** вилки: чайник сверяют с чертежом, розетку — с ним же. Обе проверки прошли — подойдут. Чертёж и есть контракт.

```mermaid
flowchart LR
  A["тесты заказов"] --> C["контракт<br>orders-stock.json"]
  B["тесты склада"] --> C
```

## Подготовка: сервис заказов

`orders.go`:

```go
package orders

import (
	"bytes"
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"net/http"
	"time"
)

var ErrSoldOut = errors.New("sold out")

type Stock interface {
	Reserve(ctx context.Context, sku string, count int) error
}

type Service struct{ Stock Stock }

func (s *Service) Create(ctx context.Context, sku string, count int) (string, error) {
	if count <= 0 {
		return "", errors.New("count must be positive")
	}
	err := s.Stock.Reserve(ctx, sku, count)
	switch {
	case errors.Is(err, ErrSoldOut):
		return "refused", nil
	case err != nil:
		return "", fmt.Errorf("reserve: %w", err)
	}
	return "created", nil
}

// StockClient is the real neighbour over HTTP.
type StockClient struct {
	URL  string
	HTTP *http.Client
}

func (c *StockClient) Reserve(ctx context.Context, sku string, count int) error {
	ctx, cancel := context.WithTimeout(ctx, 2*time.Second)
	defer cancel()
	body, _ := json.Marshal(map[string]any{"sku": sku, "count": count})
	req, err := http.NewRequestWithContext(ctx, http.MethodPost, c.URL+"/reservations", bytes.NewReader(body))
	if err != nil {
		return err
	}
	req.Header.Set("Content-Type", "application/json")
	resp, err := c.HTTP.Do(req)
	if err != nil {
		return err
	}
	defer resp.Body.Close()
	switch resp.StatusCode {
	case http.StatusCreated:
		return nil
	case http.StatusConflict:
		return ErrSoldOut
	default:
		return fmt.Errorf("stock answered %d", resp.StatusCode)
	}
}
```

Соседа сервис знает через интерфейс `Stock`: в тесте туда ставят подделку.

## Логика с подставным соседом

`orders_test.go`:

```go
package orders

import (
	"context"
	"errors"
	"testing"
)

type stockFunc func(sku string, count int) error

func (f stockFunc) Reserve(_ context.Context, sku string, count int) error { return f(sku, count) }

func TestCreate(t *testing.T) {
	down := errors.New("no connection")
	for name, c := range map[string]struct {
		stock error
		want  string
		err   error
	}{
		"enough":   {nil, "created", nil},
		"sold out": {ErrSoldOut, "refused", nil},
		"down":     {down, "", down},
	} {
		t.Run(name, func(t *testing.T) {
			service := Service{Stock: stockFunc(func(string, int) error { return c.stock })}
			got, err := service.Create(t.Context(), "sencha", 2)
			if got != c.want || !errors.Is(err, c.err) {
				t.Fatalf("got %q, %v", got, err)
			}
		})
	}
}
```

Три случая: товара хватило, не хватило, сосед недоступен. Последний на настоящем складе не воспроизвести, а здесь — одна строка.

Но подделка делает то, что **мы думаем** о складе. Ошибёмся — тест останется зелёным.

## Контракт

Договорённость записана файлом, который видят обе команды:

`testdata/orders-stock.json`:

```json
[
  {"name": "reserved", "given": {"sencha": 5},
   "request": {"sku": "sencha", "count": 2}, "status": 201},
  {"name": "sold out", "given": {"sencha": 1},
   "request": {"sku": "sencha", "count": 2}, "status": 409}
]
```

Сторона заказов: наш клиент отправляет ровно такой запрос и понимает такие ответы.

`contract_test.go`:

```go
package orders

import (
	"encoding/json"
	"errors"
	"io"
	"net/http"
	"net/http/httptest"
	"os"
	"testing"
)

type interaction struct {
	Name    string          `json:"name"`
	Request json.RawMessage `json:"request"`
	Status  int             `json:"status"`
}

// The client is checked against the contract: it sends exactly this and understands exactly these answers.
func TestClientFollowsContract(t *testing.T) {
	data, err := os.ReadFile("testdata/orders-stock.json")
	if err != nil {
		t.Fatal(err)
	}
	var contract []interaction
	if err := json.Unmarshal(data, &contract); err != nil {
		t.Fatal(err)
	}
	wantErr := map[int]error{201: nil, 409: ErrSoldOut}
	for _, c := range contract {
		t.Run(c.Name, func(t *testing.T) {
			stub := httptest.NewServer(http.HandlerFunc(func(w http.ResponseWriter, r *http.Request) {
				body, _ := io.ReadAll(r.Body)
				if r.URL.Path != "/reservations" || !sameJSON(body, c.Request) {
					t.Errorf("the client sent %s %s", r.URL.Path, body)
				}
				w.WriteHeader(c.Status)
			}))
			defer stub.Close()
			client := StockClient{URL: stub.URL, HTTP: stub.Client()}
			if err := client.Reserve(t.Context(), "sencha", 2); !errors.Is(err, wantErr[c.Status]) {
				t.Fatal(err)
			}
		})
	}
}

func sameJSON(a, b []byte) bool {
	var x, y map[string]any
	if json.Unmarshal(a, &x) != nil || json.Unmarshal(b, &y) != nil || len(x) != len(y) {
		return false
	}
	for key := range x {
		if x[key] != y[key] {
			return false
		}
	}
	return true
}
```

```bash
go test -v . | grep -- "--- \|^ok"
```

```text
    --- PASS: TestClientFollowsContract/reserved
    --- PASS: TestClientFollowsContract/sold_out
    --- PASS: TestCreate/down
    --- PASS: TestCreate/enough
    --- PASS: TestCreate/sold_out
--- PASS: TestClientFollowsContract
--- PASS: TestCreate
ok  	shop
```

Сторона склада: тот же файл подаёт запросы настоящему обработчику.

`stock_test.go`:

```go
package stock

import (
	"bytes"
	"encoding/json"
	"net/http"
	"net/http/httptest"
	"os"
	"testing"
)

func NewHandler(left map[string]int) http.Handler { // the code of the warehouse
	mux := http.NewServeMux()
	mux.HandleFunc("POST /reservations", func(w http.ResponseWriter, r *http.Request) {
		var req struct {
			SKU   string `json:"sku"`
			Count int    `json:"quantity"` // somebody renamed the field
		}
		if err := json.NewDecoder(r.Body).Decode(&req); err != nil || req.Count <= 0 {
			http.Error(w, "bad request", http.StatusBadRequest)
			return
		}
		if left[req.SKU] < req.Count {
			http.Error(w, "sold out", http.StatusConflict)
			return
		}
		left[req.SKU] -= req.Count
		w.WriteHeader(http.StatusCreated)
	})
	return mux
}

// The same file is checked on the side of the warehouse.
func TestProviderFollowsContract(t *testing.T) {
	data, err := os.ReadFile("testdata/orders-stock.json")
	if err != nil {
		t.Fatal(err)
	}
	var contract []struct {
		Name    string          `json:"name"`
		Given   map[string]int  `json:"given"`
		Request json.RawMessage `json:"request"`
		Status  int             `json:"status"`
	}
	if err := json.Unmarshal(data, &contract); err != nil {
		t.Fatal(err)
	}
	for _, c := range contract {
		t.Run(c.Name, func(t *testing.T) {
			rec := httptest.NewRecorder()
			NewHandler(c.Given).ServeHTTP(rec, httptest.NewRequest("POST", "/reservations", bytes.NewReader(c.Request)))
			if rec.Code != c.Status {
				t.Errorf("status %d, the contract says %d", rec.Code, c.Status)
			}
		})
	}
}
```

```bash
go test .
```

```text
--- FAIL: TestProviderFollowsContract
    --- FAIL: TestProviderFollowsContract/reserved
        stock_test.go:53: status 400, the contract says 201
    --- FAIL: TestProviderFollowsContract/sold_out
        stock_test.go:53: status 400, the contract says 409
FAIL
FAIL	shop
FAIL
```

Вот она, переименованная правка: на месте 201 пришло 400. Склад узнал об этом в своей проверке, до выпуска. Поле `given` говорит, сколько товара должно быть перед запросом.

Где хранить файл: в общем репозитории или в брокере контрактов (Pact Broker). Пишет его **потребитель**: он знает, что ему нужно.

## Когда использовать

| Вид | Время | Что ловит | Чего не видит |
|---|---|---|---|
| с подделкой | мс | логику | расхождение с соседом |
| контрактный | мс | форму запросов | смысл |
| с базой | секунды | SQL | соседей |
| сквозной | минуты | всё вместе | где именно сломано |

Для [gRPC](../02-grpc/overview.ru.md) форму уже держит `.proto`, а совместимость — `buf breaking`. Контрактный тест там проверяет коды ошибок.

**Не подходит:** контрактные тесты с чужим API, хозяин которого не будет их запускать. Там — проверка по расписанию на его тестовой среде.

## Попробуйте сами

<details>
<summary>Верните в обработчик склада `json:"count"`.</summary>


Тест пройдёт.


</details>

<details>
<summary>Пусть склад добавит в ответ новое поле.</summary>


Контракт цел: потребитель лишнего не проверяет.


</details>

## Ошибки новичка

- ❌ Проверять, что подделка вернула то, что ей велели → ✅ проверять решение сервиса.
- ❌ Контракт только у одной стороны → ✅ у обеих.
- ❌ Всё проверять сквозными тестами → ✅ ими — только главный путь.
- ❌ `time.Sleep` в тесте → ✅ ждать события или подделать время.

## Итоги

- Подделка проверяет наш код, контракт — подделку.
- Один файл, две проверки.
- Чем дороже тест, тем их меньше.

**Дальше:** проверенный сервис нужно упаковать и выпустить — [модуль 11](../11-delivery/overview.ru.md).

## Связанные материалы

- [Контракты](../03-contracts/overview.ru.md)
- [Поставка](../11-delivery/overview.ru.md)
- [Тесты с базой на Go](../../../go-databases/modules/08-testing/overview.ru.md)
- [Тестирование микросервисов](../../../microservices/modules/11-testing/overview.ru.md)

## Источники

- [testing](https://pkg.go.dev/testing)
- [Pact: how it works](https://docs.pact.io/getting_started/how_pact_works)
- [Martin Fowler: Contract test](https://martinfowler.com/bliki/ContractTest.html)
