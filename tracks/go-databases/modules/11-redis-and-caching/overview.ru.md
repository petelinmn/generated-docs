---
title: "11 · Redis и кэширование"
lang: ru
track: go-databases
kind: module
doc: overview
slug: 11-redis-and-caching
part: 3
levels: [1, 2, 3, 4]
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# 11 · Redis и кэширование

🌐 **Русский** · [English](overview.en.md)

> Кэш — копия ответа под рукой. Он ускоряет чтение и взамен иногда показывает вчерашнее.

## Коротко

Модуль подключает Redis к каталогу лавки: клиент go-redis, чтение через кэш, давка при истечении ключа и работа при недоступном Redis.

## Ключевые идеи

- `redis.Nil` — «ключа нет», а не сбой.
- Сначала кэш, потом база, потом запись в кэш со сроком.
- При изменении: сначала база, затем удалить ключ.
- `singleflight` не даёт сотне запросов считать одно и то же.
- Программа обязана работать и без кэша.

## Минимальный пример

```go
package main

import (
	"context"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/redis/go-redis/v9"
)

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil { // the example starts from an empty base
		log.Fatal(err)
	}

	if err := client.Set(ctx, "tea:7:name", "Sencha", 10*time.Minute).Err(); err != nil {
		log.Fatal(err)
	}
	name, err := client.Get(ctx, "tea:7:name").Result()
	fmt.Println(name, err)

	_, err = client.Get(ctx, "tea:8:name").Result()
	fmt.Println("no key:", errors.Is(err, redis.Nil))

	left, _ := client.TTL(ctx, "tea:7:name").Result()
	fmt.Println("expires within 10 minutes:", left > 9*time.Minute)

	visits, _ := client.Incr(ctx, "visits:2026-03-01").Result()
	fmt.Println("visits:", visits)

	client.HSet(ctx, "cart:anna", "Sencha", 2, "Assam", 1)
	cart, _ := client.HGetAll(ctx, "cart:anna").Result()
	fmt.Println("cart:", cart)
}
```

```text
Sencha <nil>
no key: true
expires within 10 minutes: true
visits: 1
cart: map[Assam:1 Sencha:2]
```

## Когда использовать и когда нет

| Данные | Кэш |
|---|---|
| каталог, отчёты, чужие медленные API | да |
| остаток при покупке, баланс | нет, только база |
| у каждого пользователя свои, читаются редко | почти бесполезен |
| маленький постоянный справочник | память программы |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | go-redis, чтение через кэш, сброс |
| [2. Продвинутая теория](advanced.ru.md) | давка, недоступный Redis, конвейер |
| [3. Экспертная теория](expert.ru.md) | замки, гонки, стратегии, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn go-databases 11-redis-and-caching level 5` |
| 6. Тесты | пока не создан — `/learn go-databases 11-redis-and-caching level 6` |

## Связанные материалы

- [Кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md)
- [Redis и кэширование в Rust](../../../rust-databases/modules/10-redis-and-caching/overview.ru.md)
- [Надёжность веб-приложений](../../../go-web/modules/11-reliability/overview.ru.md)
