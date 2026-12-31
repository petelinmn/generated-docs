---
title: "08 · Тестирование"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 08-testing
part: 2
levels: [1, 2, 3, 4]
tags: [go, postgresql, testing, integration-testing, testcontainers]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# 08 · Тестирование

🌐 **Русский** · [English](overview.en.md)

> Запрос SQL проверяет только настоящая база. Вопрос в том, как дать каждому тесту чистую базу и не ждать минутами.

## Коротко

Модуль проверяет запросы лавки на PostgreSQL: транзакция с откатом на каждый тест, копия базы из шаблона для тестов с несколькими соединениями, контейнер для CI.

## Ключевые идеи

- Подделка базы не найдёт ошибку в SQL.
- Откат транзакции — самая дешёвая очистка.
- Копия базы по шаблону — для параллельности и `COMMIT`.
- Схему строят те же миграции, что и в работе.
- Без базы тесты пропускаются явно, а в CI она обязательна.

## Минимальный пример

Помощники показаны в [базовой теории](basics.ru.md):

```go
package shopdb

import (
	"errors"
	"testing"
)

func TestNameIsUnique(t *testing.T) {
	tx := inTx(t)
	if _, err := Add(t.Context(), tx, "Sencha", 5); err != nil {
		t.Fatal(err)
	}
	if _, err := Add(t.Context(), tx, "Sencha", 1); !errors.Is(err, ErrNameTaken) {
		t.Errorf("err = %v, want ErrNameTaken", err)
	}
}

func TestTake(t *testing.T) {
	tests := map[string]struct {
		quantity int
		want     error
		left     int
	}{
		"part":     {2, nil, 3},
		"all":      {5, nil, 0},
		"too much": {6, ErrSoldOut, 5},
	}
	for name, test := range tests {
		t.Run(name, func(t *testing.T) {
			tx := inTx(t)
			id, err := Add(t.Context(), tx, "Sencha", 5) // the same name in every case: nothing is left behind
			if err != nil {
				t.Fatal(err)
			}
			if err := Take(t.Context(), tx, id, test.quantity); !errors.Is(err, test.want) {
				t.Errorf("err = %v, want %v", err, test.want)
			}
			var left int
			if err := tx.QueryRow(t.Context(), "SELECT stock FROM teas WHERE id = $1", id).Scan(&left); err != nil {
				t.Fatal(err)
			}
			if left != test.left {
				t.Errorf("left = %d, want %d", left, test.left)
			}
		})
	}
}
```

```bash
export TEST_DATABASE_URL="postgres://postgres:postgres@127.0.0.1:55432/postgres"
go test -v -run 'TestNameIsUnique|TestTake' .
```

```text
--- PASS: TestNameIsUnique (0.02s)
--- PASS: TestTake (0.02s)
    --- PASS: TestTake/part (0.02s)
    --- PASS: TestTake/all (0.02s)
    --- PASS: TestTake/too_much (0.02s)
PASS
ok  	demo/shopdb	(cached)
```

## Когда использовать и когда нет

| Что проверяется | Средство |
|---|---|
| SQL, ограничения, типы | настоящая база |
| правила программы | [подделка хранилища](../10-design/overview.ru.md) |
| реакция на обрыв связи | подделка, возвращающая ошибку |
| план запроса на больших данных | отдельный замер, не тест |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | настоящая база, откат транзакции, ошибки |
| [2. Продвинутая теория](advanced.ru.md) | гонки, контейнеры, скорость |
| [3. Экспертная теория](expert.ru.md) | границы подхода, подделка драйвера, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 08-testing level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 08-testing level 6` |

## Связанные материалы

- [Миграции](../07-migrations/overview.ru.md)
- [Тестирование веб-приложений](../../../go-web/modules/09-testing/overview.ru.md)
- [Тестирование баз в Rust](../../../rust-databases/modules/08-testing/overview.ru.md)
