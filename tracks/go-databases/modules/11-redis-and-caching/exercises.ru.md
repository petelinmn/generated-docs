---
title: "Упражнения: 11 · Redis и кэширование"
lang: ru
track: go-databases
kind: module
doc: exercises
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · Redis и кэширование

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Общий ограничитель частоты

**Задача:** не больше трёх запросов на клиента за окно, счёт общий для всех копий программы.

<details>
<summary>Подсказка</summary>


`INCR` и `PEXPIRE` в одном скрипте: иначе упавшая между ними программа оставит вечный счётчик.


</details>

<details>
<summary>Решение</summary>


```go
package main

import (
	"context"
	"fmt"
	"log"
	"time"

	"github.com/redis/go-redis/v9"
)

var hit = redis.NewScript(`
local count = redis.call("INCR", KEYS[1])
if count == 1 then
	redis.call("PEXPIRE", KEYS[1], ARGV[1])
end
return count`)

func allow(ctx context.Context, client *redis.Client, who string, limit int, window time.Duration) (bool, error) {
	count, err := hit.Run(ctx, client, []string{"limit:" + who}, window.Milliseconds()).Int()
	if err != nil {
		return true, err // the limiter must not stop the shop
	}
	return count <= limit, nil
}

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil {
		log.Fatal(err)
	}
	for range 4 {
		ok, err := allow(ctx, client, "anna", 3, 200*time.Millisecond)
		fmt.Print(ok, " ", err, "; ")
	}
	time.Sleep(300 * time.Millisecond)
	fmt.Println(allow(ctx, client, "anna", 3, 200*time.Millisecond))
}
```

```text
true <nil>; true <nil>; true <nil>; false <nil>; true <nil>
```

На границе окон возможен двойной всплеск; точнее — скользящее окно на [упорядоченном множестве](../../../redis/modules/04-sorted-sets/overview.ru.md).


</details>

## 2. Запомнить отсутствие

**Задача:** измените `Catalogue.Tea`, чтобы запрос несуществующего чая не доходил до базы каждый раз.

<details>
<summary>Решение</summary>


При `ErrNoTea` записать особое значение, например пустую строку, со сроком 30 секунд. При чтении пустого значения сразу вернуть `ErrNoTea`. Создание чая удаляет этот ключ. Срок короткий: иначе перебор номеров заполнит память.


</details>

## 3. Сбросить связанные ключи

**Задача:** цена чая видна в карточке, в списке категории и на главной. Как сбросить всё сразу?

<details>
<summary>Решение</summary>


Хранить номер версии каталога: ключ `catalogue:version`, а все остальные ключи строить с ним: `list:v17:green`. Изменение делает `INCR`, и старые ключи больше никто не читает, они истекут сами. Цена — одно лишнее чтение и сброс всего каталога. Для редких изменений это проще, чем список зависимостей.


</details>
