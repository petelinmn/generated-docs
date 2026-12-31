---
title: "11 · Redis и кэширование: базовая теория"
lang: ru
track: go-databases
kind: module
doc: basics
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# 11 · Redis и кэширование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 02](../02-pgx/basics.ru.md), [основы Redis](../../../redis/modules/01-redis-basics/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Карточку сенчи открывают тысячу раз в минуту, а меняют раз в месяц. База тысячу раз находит одну и ту же строку. К концу модуля читатель умеет:

- работать с Redis из Go;
- читать через кэш и сбрасывать его при изменении;
- выбрать срок жизни.

## Модель: ценник на витрине

Продавец не бежит на склад за ценой каждого покупателя: он пишет её на ценнике. Ценник — это **кэш**. У него есть срок: через день его переписывают на всякий случай. Когда цена меняется, сначала правят книгу на складе, потом снимают ценник. Если ценник потерялся, лавка не закрывается: продавец просто идёт на склад.

```mermaid
flowchart LR
  R[request] --> C{in the cache?}
  C -->|hit| A[answer]
  C -->|miss| D[(PostgreSQL)]
  D --> W[save with a lifetime]
  W --> A
```

Попадание — **hit**, промах — **miss**. Такой порядок называется **cache-aside**: программа сама ведёт кэш рядом с базой.

## Подготовка

```bash
docker run --name learn-redis -p 127.0.0.1:6379:6379 -d redis:8
go get github.com/redis/go-redis/v9
```

Примеры очищают базу Redis (`FLUSHDB`): не подключайте их к рабочей.

## Команды из Go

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

Разбор:

- `redis.Client` — пул соединений: один на программу, безопасен для горутин.
- Каждая команда возвращает объект с результатом: `Result()`, `Err()`, `Int()`, `Bytes()`.
- `redis.Nil` означает отсутствие ключа. Это обычный случай, его отделяют от сетевых ошибок.
- Третий аргумент `Set` — срок жизни (**TTL**). Ноль означает «навсегда»: для кэша это почти всегда ошибка.
- Имена ключей строят по схеме `вид:номер:поле`.

## Чтение через кэш

```go
package main

import (
	"context"
	"encoding/json"
	"errors"
	"fmt"
	"log"
	"log/slog"
	"math/rand/v2"
	"time"

	"github.com/redis/go-redis/v9"
)

type Tea struct {
	ID    int    `json:"id"`
	Name  string `json:"name"`
	Price int    `json:"price"`
}

// Database stands for PostgreSQL: it counts how often it is asked.
type Database struct {
	teas    map[int]Tea
	queries int
}

func (d *Database) Tea(_ context.Context, id int) (Tea, error) {
	d.queries++
	return d.teas[id], nil
}

type Catalogue struct {
	db    *Database
	cache *redis.Client
}

func key(id int) string { return fmt.Sprintf("tea:v1:%d", id) }

func (c *Catalogue) Tea(ctx context.Context, id int) (Tea, error) {
	var tea Tea
	data, err := c.cache.Get(ctx, key(id)).Bytes()
	switch {
	case err == nil:
		if json.Unmarshal(data, &tea) == nil {
			return tea, nil
		}
	case !errors.Is(err, redis.Nil):
		slog.Warn("cache is unavailable", "err", err) // slower, but it works
	}

	tea, err = c.db.Tea(ctx, id)
	if err != nil {
		return Tea{}, err
	}
	if data, err := json.Marshal(tea); err == nil {
		life := 5*time.Minute + rand.N(time.Minute) // keys do not expire all at once
		c.cache.Set(ctx, key(id), data, life)
	}
	return tea, nil
}

func (c *Catalogue) SetPrice(ctx context.Context, id, price int) error {
	tea := c.db.teas[id]
	tea.Price = price
	c.db.teas[id] = tea // first the database
	return c.cache.Del(ctx, key(id)).Err()
}

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil {
		log.Fatal(err)
	}
	catalogue := &Catalogue{db: &Database{teas: map[int]Tea{7: {7, "Sencha", 450}}}, cache: client}

	for range 100 {
		catalogue.Tea(ctx, 7)
	}
	fmt.Println("100 reads, queries:", catalogue.db.queries)
	if err := catalogue.SetPrice(ctx, 7, 480); err != nil {
		log.Fatal(err)
	}
	tea, _ := catalogue.Tea(ctx, 7)
	fmt.Println(tea, "queries:", catalogue.db.queries)
}
```

```text
100 reads, queries: 1
{7 Sencha 480} queries: 2
```

Разбор:

- Сто чтений — один запрос к базе.
- `SetPrice` меняет базу и **удаляет** ключ. Следующее чтение возьмёт новую цену.
- Случайная добавка к сроку не даёт тысяче ключей истечь в одну секунду.
- Ошибка Redis записана в журнал, а ответ взят из базы.
- `v1` в ключе — версия формата: изменилась структура — меняется версия, старые записи никто не прочтёт.

Почему удалить, а не записать новое значение? Два одновременных изменения могут записать в кэш в обратном порядке, и там останется старая цена. Удаление этого не допускает.

## Когда использовать

| Критерий | Redis | Память программы | Кэш HTTP и CDN |
|---|---|---|---|
| общий для копий | да | нет | да |
| задержка | доли миллисекунды | наносекунды | ближе к клиенту |
| сбросить ключ | легко | в каждой копии | сложнее |
| переживает перезапуск | обычно | нет | да |

## Попробуйте сами

<details>
<summary>Остановите Redis и запустите второй пример без `FlushDB`.</summary>


Все сто чтений пойдут в базу, в журнале — предупреждения, цены верны. Проверьте, выдержит ли база такую нагрузку.


</details>

<details>
<summary>Уберите `Del` из `SetPrice`.</summary>


Покупатели будут видеть 450 ещё до шести минут — пока не истечёт срок.


</details>

## Ошибки новичка

- ❌ Считать `redis.Nil` сбоем → ✅ промах.
- ❌ Ключ без срока → ✅ TTL даже при явном сбросе.
- ❌ Кэшировать остаток для покупки → ✅ решает база.
- ❌ `KEYS tea:*` в работе → ✅ `SCAN`: `KEYS` останавливает весь сервер.

## Итоги

- Кэш — ускоритель, истина в базе.
- Порядок изменения: база, затем удаление ключа.
- Срок жизни ограничивает цену любой ошибки.

**Дальше:** давка, замки и сроки — [продвинутая теория](advanced.ru.md). Этим модулем трек завершён; продолжение — [трек Redis](../../../redis/overview.ru.md) и [веб-приложения на Go](../../../go-web/overview.ru.md).

## Связанные материалы

- [Кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md)
- [Redis и кэширование в Rust](../../../rust-databases/modules/10-redis-and-caching/overview.ru.md)
- [Надёжность веб-приложений](../../../go-web/modules/11-reliability/overview.ru.md)

## Источники

- [go-redis](https://redis.io/docs/latest/develop/clients/go/)
- [Redis: SET](https://redis.io/docs/latest/commands/set/)
