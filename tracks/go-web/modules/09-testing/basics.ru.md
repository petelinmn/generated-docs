---
title: "09 · Тестирование: базовая теория"
lang: ru
track: go-web
kind: module
doc: basics
slug: 09-testing
part: 2
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 05](../05-validation-and-errors/basics.ru.md), [модуль 08](../08-http-client/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

После каждой правки кто-то открывает Postman и нажимает на десять запросов. Одиннадцатый — «чая нет» — забывают, и он ломается на глазах покупателя. К концу модуля читатель умеет:

- проверять обработчик без сети;
- собирать случаи в таблицу;
- отличать, когда нужен настоящий сервер.

## Модель: примерка на манекене

Портной не зовёт заказчика ради каждого шва: он надевает пиджак на манекен. `httptest.NewRecorder` — такой манекен: вместо сети ответ принимает объект, который запоминает статус, заголовки и тело. Перед сдачей нужна одна примерка на человеке — `httptest.NewServer`, настоящий сервер на случайном порту. **Подделка** (fake) — простая замена соседней части: вместо базы — `map`.

```mermaid
flowchart LR
  T[test] -->|NewRequest| H[handler]
  H -->|status, headers, body| R[ResponseRecorder]
  H --> F[fake store]
  T -->|checks| R
```

## Что проверяем

Файл `shop.go`:

```go
package shop

import (
	"context"
	"encoding/json"
	"errors"
	"net/http"
	"strconv"
	"strings"
)

type Tea struct {
	ID    int    `json:"id"`
	Name  string `json:"name"`
	Price int    `json:"price"`
}

var ErrNotFound = errors.New("tea not found")

type Store interface {
	Tea(ctx context.Context, id int) (Tea, error)
}

func Handler(store Store) http.Handler {
	mux := http.NewServeMux()
	mux.HandleFunc("GET /teas/{id}", func(w http.ResponseWriter, r *http.Request) {
		id, err := strconv.Atoi(r.PathValue("id"))
		if err != nil {
			http.Error(w, "id must be a number", http.StatusBadRequest)
			return
		}
		tea, err := store.Tea(r.Context(), id)
		switch {
		case errors.Is(err, ErrNotFound):
			http.Error(w, "no such tea", http.StatusNotFound)
		case err != nil:
			http.Error(w, "internal error", http.StatusInternalServerError)
		default:
			w.Header().Set("Content-Type", "application/json")
			json.NewEncoder(w).Encode(tea)
		}
	})
	return mux
}

// ParsePrice turns "4.50" into 450 cents.
func ParsePrice(text string) (int, error) {
	whole, part, _ := strings.Cut(text, ".")
	euros, err := strconv.Atoi(whole)
	if err != nil {
		return 0, err
	}
	cents, err := strconv.Atoi((part + "00")[:2])
	if err != nil {
		return 0, err
	}
	return euros*100 + cents, nil
}
```

Обработчик зависит от интерфейса `Store` из одного метода. Поэтому базу в тесте заменит словарь.

## Таблица случаев

Файл `shop_test.go`:

```go
package shop

import (
	"context"
	"errors"
	"net/http/httptest"
	"strings"
	"testing"
)

type fakeStore map[int]Tea

func (s fakeStore) Tea(_ context.Context, id int) (Tea, error) {
	if id == 13 {
		return Tea{}, errors.New("db password=secret rejected")
	}
	tea, found := s[id]
	if !found {
		return Tea{}, ErrNotFound
	}
	return tea, nil
}

func TestTea(t *testing.T) {
	handler := Handler(fakeStore{7: {ID: 7, Name: "Sencha", Price: 450}})

	tests := map[string]struct {
		path   string
		status int
		body   string
	}{
		"found":         {"/teas/7", 200, `{"id":7,"name":"Sencha","price":450}`},
		"unknown":       {"/teas/8", 404, "no such tea"},
		"not a number":  {"/teas/green", 400, "id must be a number"},
		"broken store":  {"/teas/13", 500, "internal error"},
	}
	for name, test := range tests {
		t.Run(name, func(t *testing.T) {
			w := httptest.NewRecorder()
			handler.ServeHTTP(w, httptest.NewRequest("GET", test.path, nil))
			if w.Code != test.status {
				t.Errorf("status = %d, want %d", w.Code, test.status)
			}
			if body := strings.TrimSpace(w.Body.String()); body != test.body {
				t.Errorf("body = %s, want %s", body, test.body)
			}
		})
	}
}
```

```bash
go test -v -run TestTea .
go test -cover -run TestTea .
```

```text
--- PASS: TestTea (0.00s)
    --- PASS: TestTea/found (0.00s)
    --- PASS: TestTea/unknown (0.00s)
    --- PASS: TestTea/not_a_number (0.00s)
    --- PASS: TestTea/broken_store (0.00s)
PASS
ok  	demo/shop	(cached)
ok  	demo/shop	(cached)	coverage: 61.9% of statements
```

Разбор:

- Каждая строка таблицы — случай с именем. Новый случай — одна строка.
- `t.Run` делает из него отдельный тест: видно, какой упал, и его можно запустить одного: `-run 'TestTea/unknown'`.
- `t.Errorf` продолжает тест, `t.Fatal` останавливает: первый — для проверок, второй — когда дальше идти бессмысленно.
- Случай `broken store` проверяет важное: пароль из текста ошибки не попал в ответ.
- **Покрытие** 61,9 % показывает, какая доля кода выполнилась. Это не доля проверенного: `ParsePrice` не вызвана ни разу.

## Настоящий сервер

```go
package shop

import (
	"io"
	"net/http"
	"net/http/httptest"
	"testing"
)

func TestOverTheNetwork(t *testing.T) {
	server := httptest.NewServer(Handler(fakeStore{7: {ID: 7, Name: "Sencha", Price: 450}}))
	t.Cleanup(server.Close)

	request, err := http.NewRequestWithContext(t.Context(), "GET", server.URL+"/teas/7", nil)
	if err != nil {
		t.Fatal(err)
	}
	response, err := server.Client().Do(request)
	if err != nil {
		t.Fatal(err)
	}
	defer response.Body.Close()
	body, err := io.ReadAll(response.Body)
	if err != nil {
		t.Fatal(err)
	}
	if got := response.Header.Get("Content-Type"); got != "application/json" {
		t.Errorf("Content-Type = %q", got)
	}
	t.Logf("%s %s", response.Status, body)
}
```

```text
    server_test.go:30: 200 OK {"id":7,"name":"Sencha","price":450}
--- PASS: TestOverTheNetwork (0.00s)
PASS
ok  	demo/shop	(cached)
```

`NewServer` слушает случайный порт, `t.Cleanup` закроет его и при падении теста. `t.Context()` отменяется в конце теста. Такой тест нужен для клиента, cookie, перенаправлений, потоков и middleware, которая меняет соединение. Остальное дешевле проверять рекордером.

## Когда использовать

| Критерий | `NewRecorder` | `NewServer` | testcontainers | Проверка по контракту |
|---|---|---|---|---|
| скорость | микросекунды | миллисекунды | секунды | миллисекунды |
| сеть и заголовки | частично | да | да | нет |
| SQL | нет | нет | да | нет |
| что ловит | логику | сборку частей | запросы | расхождение с описанием |

## Попробуйте сами

<details>
<summary>Замените `errors.Is(err, ErrNotFound)` на `err == ErrNotFound` и оберните ошибку в подделке: `fmt.Errorf("tea: %w", ErrNotFound)`.</summary>


Случай `unknown` упадёт со статусом 500: сравнение `==` не видит обёрнутую ошибку.


</details>

<details>
<summary>Добавьте случай `/teas/` с пустым номером.</summary>


Придёт 404 от маршрутизатора с текстом «404 page not found»: до обработчика запрос не дойдёт.


</details>

## Ошибки новичка

- ❌ Проверять только успех → ✅ каждую ветку `switch`.
- ❌ Вызвать метод обработчика мимо `mux` → ✅ через маршрутизатор: иначе `PathValue` пуст.
- ❌ Постоянный порт `:8080` → ✅ `NewServer`.
- ❌ Ждать `time.Sleep` «чтобы успело» → ✅ канал, `synctest`.

## Итоги

- Обработчик проверяется как функция.
- Таблица случаев делает забытую ветку заметной.
- Настоящий сервер нужен немногим тестам.

**Дальше:** ответ, который не заканчивается: события и WebSocket — [модуль 10](../10-realtime/overview.ru.md).

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Тестирование в Rust](../../../rust-web/modules/09-testing/overview.ru.md)

## Источники

- [net/http/httptest](https://pkg.go.dev/net/http/httptest)
- [testing](https://pkg.go.dev/testing)
