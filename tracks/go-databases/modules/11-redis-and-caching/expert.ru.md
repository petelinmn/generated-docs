---
title: "11 · Redis и кэширование: экспертная теория"
lang: ru
track: go-databases
kind: module
doc: expert
slug: 11-redis-and-caching
part: 3
tags: [go, redis, caching, cache-aside, distributed-lock]
versions: "Go 1.27, go-redis 9.24, Redis 8"
status: draft
updated: 2026-12-31
---

# 11 · Redis и кэширование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~1 ч

## Замок

Ночной отчёт должна считать одна копия программы:

```go
package main

import (
	"context"
	"crypto/rand"
	"errors"
	"fmt"
	"log"
	"time"

	"github.com/redis/go-redis/v9"
)

var ErrBusy = errors.New("another copy is working")

var release = redis.NewScript(`
if redis.call("GET", KEYS[1]) == ARGV[1] then
	return redis.call("DEL", KEYS[1])
end
return 0`)

func withLock(ctx context.Context, client *redis.Client, name string, life time.Duration, work func()) error {
	token := rand.Text() // proves that the lock is still ours
	taken, err := client.SetNX(ctx, "lock:"+name, token, life).Result()
	if err != nil {
		return err
	}
	if !taken {
		return ErrBusy
	}
	work()
	deleted, err := release.Run(ctx, client, []string{"lock:" + name}, token).Int()
	if err != nil {
		return err
	}
	if deleted == 0 {
		return errors.New("the lock expired during the work")
	}
	return nil
}

func main() {
	ctx := context.Background()
	client := redis.NewClient(&redis.Options{Addr: "127.0.0.1:6379"})
	defer client.Close()
	if err := client.FlushDB(ctx).Err(); err != nil {
		log.Fatal(err)
	}
	fmt.Println(withLock(ctx, client, "report", time.Second, func() {
		fmt.Println("second copy:", withLock(ctx, client, "report", time.Second, func() {}))
	}))
	fmt.Println(withLock(ctx, client, "report", 50*time.Millisecond, func() { time.Sleep(200 * time.Millisecond) }))
}
```

```text
second copy: another copy is working
<nil>
the lock expired during the work
```

- `SetNX` ставит ключ, только если его нет, и сразу со сроком: упавшая копия не запрёт работу навсегда.
- Снимает замок скрипт Lua: сравнение и удаление — одно действие. Без проверки можно удалить чужой замок.
- Во втором случае работа длилась дольше срока: замок истёк, и другая копия могла начать.

Такой замок экономит работу, но не гарантирует единственность: пауза процесса или смена главного узла Redis дадут двух владельцев. Там, где двойное выполнение портит данные, нужны ограничения в базе или номер, растущий с каждым захватом (fencing token). В PostgreSQL есть `pg_advisory_lock`.

## Гонка чтения и изменения

1. Читатель промахнулся и прочёл старую цену из базы.
2. Другой запрос изменил базу и удалил ключ.
3. Читатель записал старую цену в кэш.

Окно мало, но существует; ошибку ограничивает срок жизни. Если важно, храните в значении версию строки и записывайте скриптом, только если она новее.

## Стратегии

| Стратегия | Как | Когда |
|---|---|---|
| cache-aside | программа сама читает и сбрасывает | по умолчанию |
| write-through | запись в базу и кэш сразу | читают сразу после записи |
| write-behind | сначала кэш, база позже | счётчики, потеря допустима |
| обновление заранее | пересчёт до истечения | дорогие популярные ключи |

## Настройка клиента

| Поле `redis.Options` | По умолчанию |
|---|---|
| `PoolSize` | 10 на каждый доступный процессор |
| `DialTimeout` | 5 с |
| `ReadTimeout`, `WriteTimeout` | 3 с |
| `MaxRetries` | 3 |

`redis.NewUniversalClient` выбирает обычный сервер, Sentinel или Cluster по настройкам. В кластере команды с несколькими ключами требуют общей метки: `cart:{anna}:items`.

## Подвохи

- «Такого чая нет» тоже кэшируют, на короткий срок: иначе запросы выдуманных номеров бьют по базе.
- Большое значение (мегабайты) задерживает всех: Redis выполняет команды по одной.
- Без `maxmemory` и правила вытеснения Redis займёт всю память; для кэша — `allkeys-lru` или `allkeys-lfu`.
- Кэш и очередь задач в одном Redis мешают друг другу: вытеснение удалит задачи.
- Личные данные в общем ключе увидит чужой: номер пользователя — в ключе.
- Доля попаданий — главная метрика: ниже половины кэш почти не нужен.

## Вопросы с собеседований

<details>
<summary>Что такое cache-aside?</summary>


Программа читает кэш, при промахе — базу, и сама записывает ответ.


</details>

<details>
<summary>Почему ключ удаляют, а не обновляют?</summary>


Параллельные записи могут прийти в обратном порядке.


</details>

<details>
<summary>Что раньше: база или кэш?</summary>


База. Иначе при ошибке базы кэш уже изменён или снова заполнен старым.


</details>

<details>
<summary>Как бороться с давкой?</summary>


`singleflight`, случайный срок, обновление заранее, замок.


</details>

<details>
<summary>Что если Redis упал?</summary>


Короткие сроки, размыкатель, чтение из базы с ограничением нагрузки.


</details>

<details>
<summary>Надёжен ли замок `SET NX`?</summary>


Для экономии работы — да, для правильности данных — нет.


</details>

<details>
<summary>Чем конвейер отличается от транзакции?</summary>


Экономит поездки, но не защищает от чужих команд между своими.


</details>

<details>
<summary>Зачем скрипт Lua?</summary>


Несколько действий выполняются неделимо.


</details>

<details>
<summary>Как выбрать срок жизни?</summary>


По тому, сколько устаревшее значение терпимо для пользователя.


</details>

<details>
<summary>Что нельзя кэшировать?</summary>


То, по чему принимают необратимые решения: остаток, баланс, права.


</details>

## Чек-лист code review

- У ключа есть срок и версия формата.
- Программа работает без Redis, сроки короткие.
- Изменение сбрасывает все связанные ключи.
- Личное не попадает в общий ключ.
- Известна доля попаданий.

## Связанные материалы

- [Кэширование в Redis](../../../redis/modules/05-caching/overview.ru.md)
- [Redis и кэширование в Rust](../../../rust-databases/modules/10-redis-and-caching/overview.ru.md)
- [Надёжность веб-приложений](../../../go-web/modules/11-reliability/overview.ru.md)

## Источники

- [Redis: distributed locks](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/)
- [go-redis: Options](https://pkg.go.dev/github.com/redis/go-redis/v9#Options)
- [How to do distributed locking](https://martin.kleppmann.com/2016/02/08/how-to-do-distributed-locking.html)
