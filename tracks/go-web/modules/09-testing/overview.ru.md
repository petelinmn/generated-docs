---
title: "09 · Тестирование"
lang: ru
track: go-web
kind: module
doc: overview
slug: 09-testing
part: 2
levels: [1, 2, 3, 4]
tags: [go, testing, httptest, fuzzing, test-doubles]
versions: "Go 1.27"
status: draft
updated: 2026-12-31
---

# 09 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Обработчик в Go — обычная функция: ей можно дать запрос и посмотреть ответ, не открывая порта.

## Коротко

Модуль проверяет API лавки: табличные тесты с `httptest`, настоящий сервер на случайном порту, фаззинг разбора цены и тест на полчаса, который идёт мгновенно.

## Ключевые идеи

- `httptest.NewRecorder` — быстро, без сети; `httptest.NewServer` — вся цепочка с заголовками.
- Таблица случаев и `t.Run` вместо копий теста.
- Зависимости — интерфейсы, в тесте их заменяет простая подделка.
- Фаззинг сам ищет вход, который ломает правило.
- `testing/synctest` подменяет время.

## Минимальный пример

Пакет `shop` описан в [базовой теории](basics.ru.md):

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
gofmt -w shop_test.go
go test -v -run TestTea . | grep -v "=== RUN" | sed 's/([0-9.]*s)/(0.00s)/; s/[0-9.]*s$/0.2s/'
go test -cover -run TestTea . | sed 's/[0-9.]*s\t/0.2s\t/'
```

```text
--- PASS: TestTea (0.00s)
    --- PASS: TestTea/found (0.00s)
    --- PASS: TestTea/unknown (0.00s)
    --- PASS: TestTea/not_a_number (0.00s)
    --- PASS: TestTea/broken_store (0.00s)
PASS
ok  	demo/shop	0.2s
ok  	demo/shop	0.2s	coverage: 61.9% of statements
```

## Когда использовать и когда нет

| Что проверить | Средство |
|---|---|
| логика обработчика | `NewRecorder` |
| клиент, cookie, потоки | `NewServer` |
| запросы к базе | [настоящая база](../../../go-databases/overview.ru.md) |
| разбор чужих данных | фаззинг |
| страница в браузере | Playwright |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `httptest`, таблица случаев, подделки |
| [2. Продвинутая теория](advanced.ru.md) | фаззинг, время, эталонные файлы |
| [3. Экспертная теория](expert.ru.md) | замеры, флаги, параллельность, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-web 09-testing level 5` |
| 6. Тесты | пока не создан — `/learn go-web 09-testing level 6` |

## Связанные материалы

- [HTTP-клиент](../08-http-client/overview.ru.md)
- [Тестирование в Rust](../../../rust-web/modules/09-testing/overview.ru.md)
