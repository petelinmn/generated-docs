---
title: "03 · Пул и context"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 03-pool-and-context
part: 1
levels: [1, 2, 3, 4]
tags: [golang, connection-pool, context, pgx, timeouts]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# 03 · Пул и context

🌐 **Русский** · [English](overview.en.md)

> Пул держит ограниченное число соединений и выдаёт их на время работы. `context` задаёт, сколько ждать соединение и сколько может идти запрос.

## Коротко

Модуль разбирает `pgxpool`, отмену и таймауты, выбор размера пула, таймауты на стороне сервера и состояние, остающееся на соединении.

## Ключевые идеи

- Соединение PostgreSQL — отдельный процесс сервера, их число ограничено.
- Когда пул занят, запрос ждёт.
- Каждый запрос получает контекст с дедлайном.
- `SET` без `LOCAL` переживает возврат в пул.
- Размер пула считают на все экземпляры сервиса.

## Минимальный пример

```go
package main

import (
	"context"
	"fmt"
	"log"
	"sync"
	"time"

	"github.com/jackc/pgx/v5/pgxpool"
)

const dsn = "postgres://postgres:postgres@127.0.0.1:55432/postgres"

func main() {
	ctx := context.Background()
	config, err := pgxpool.ParseConfig(dsn)
	if err != nil {
		log.Fatal(err)
	}
	config.MaxConns = 3

	pool, err := pgxpool.NewWithConfig(ctx, config)
	if err != nil {
		log.Fatal(err)
	}
	defer pool.Close()

	var (
		wg    sync.WaitGroup
		mu    sync.Mutex
		pids  = map[uint32]int{}
		start = time.Now()
	)
	for range 9 {
		wg.Go(func() {
			var pid uint32
			err := pool.QueryRow(ctx, "SELECT pg_backend_pid() FROM pg_sleep(0.2)").Scan(&pid)
			if err != nil {
				log.Fatal(err)
			}
			mu.Lock()
			defer mu.Unlock()
			pids[pid]++
		})
	}
	wg.Wait()

	stat := pool.Stat()
	fmt.Println("connections used:", len(pids))
	fmt.Println("total:", stat.TotalConns(), "max:", stat.MaxConns())
	fmt.Println("acquires:", stat.AcquireCount(), "had to wait:", stat.EmptyAcquireCount() > 0)
	fmt.Println("about 3 rounds of 200ms:", time.Since(start) >= 600*time.Millisecond)
}
```

```text
connections used: 3
total: 3 max: 3
acquires: 9 had to wait: true
about 3 rounds of 200ms: true
```

## Когда использовать и когда нет

| Задача | Средство |
|---|---|
| Сервис с параллельными запросами | пул в приложении |
| Одноразовая утилита | одно `pgx.Conn` |
| Много экземпляров сервиса | пул плюс внешний пулер (PgBouncer) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | пул `pgxpool`, отмена и таймауты запросов |
| [2. Продвинутая теория](advanced.ru.md) | размер пула, статистика, таймауты сервера, состояние соединения |
| [3. Экспертная теория](expert.ru.md) | настройки и хуки пула, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 03-pool-and-context level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 03-pool-and-context level 6` |

## Связанные материалы

- [database/sql](../01-database-sql/overview.ru.md)
- [pgx](../02-pgx/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Middleware](../../../go-web/modules/03-middleware/overview.ru.md)
- [11 · Redis и кэширование (Go databases)](../11-redis-and-caching/overview.ru.md)
