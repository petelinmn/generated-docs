---
title: "Ограничитель частоты на Redis: продвинутый уровень"
lang: ru
track: redis
kind: recipe
doc: advanced
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, sliding-window, token-bucket, lua, time]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Ограничитель частоты на Redis: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовый](basics.ru.md) · **2. Продвинутый** · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~3 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0.

## Скользящее окно

Каждый разрешённый запрос записывается в отсортированное множество с меткой времени как оценкой. Перед проверкой удаляются записи старше окна; если осталось меньше лимита — запрос разрешён.

```python
import time, uuid

SW = r.register_script("""
local now = tonumber(ARGV[1]); local win = tonumber(ARGV[2]); local limit = tonumber(ARGV[3])
redis.call('ZREMRANGEBYSCORE', KEYS[1], 0, now - win)
if redis.call('ZCARD', KEYS[1]) < limit then
  redis.call('ZADD', KEYS[1], now, ARGV[4]); redis.call('PEXPIRE', KEYS[1], win); return 1
end
return 0
""")

def sliding(key, limit, win_ms):
    now = int(time.time() * 1000)
    return SW(keys=[key], args=[now, win_ms, limit, uuid.uuid4().hex]) == 1

print([sliding("sw:u1", 3, 1000) for _ in range(5)], r.zcard("sw:u1"))
time.sleep(1.05)
print(sliding("sw:u1", 3, 1000))
```

```text
[True, True, True, False, False] 3
True
```

Точно, но память растёт вместе с лимитом (одна запись на запрос). Здесь время берёт клиент; для строгой согласованности между экземплярами берите `TIME` сервера, как в следующем разделе.

## Token bucket

Ведро ёмкостью `cap` пополняется со скоростью `rate` токенов в секунду; запрос забирает один токен. Состояние — хеш из числа токенов и метки последнего обновления.

```python
TB = r.register_script("""
local cap = tonumber(ARGV[1]); local rate = tonumber(ARGV[2])
local t = redis.call('TIME'); local now = t[1]*1000 + math.floor(t[2]/1000)
local d = redis.call('HMGET', KEYS[1], 'tokens', 'ts')
local tokens = tonumber(d[1]); local ts = tonumber(d[2])
if tokens == nil then tokens = cap; ts = now end
tokens = math.min(cap, tokens + (now - ts) * rate / 1000)
local ok = 0
if tokens >= 1 then tokens = tokens - 1; ok = 1 end
redis.call('HSET', KEYS[1], 'tokens', tokens, 'ts', now)
redis.call('PEXPIRE', KEYS[1], math.ceil(cap / rate * 1000) + 1000)
return ok
""")

print([TB(keys=["tb:u1"], args=[5, 2]) for _ in range(8)])
time.sleep(1.0)
print([TB(keys=["tb:u1"], args=[5, 2]) for _ in range(3)])
```

```text
[1, 1, 1, 1, 1, 0, 0, 0]
[1, 1, 0]
```

Ёмкость 5 позволила всплеск из 5 запросов; через секунду при скорости 2 в секунду появились ещё два токена. `PEXPIRE` убирает неактивных клиентов: ведро пополнится полностью к моменту истечения (`PTTL` показал 3499 мс при ёмкости 5 и скорости 2).

## Атомарность

Проверка «прочитать, решить, записать» из клиента допускает гонку: два запроса одновременно прочитают одно значение. Скрипт Lua выполняется целиком, поэтому лишних запросов не пропустит: в опыте 20 потоков при лимите 10 получили ровно 10 разрешений.

```text
concurrent allowed 10
```

## Время

Метка времени клиента зависит от часов его машины и может расходиться между экземплярами. `redis.call('TIME')` внутри скрипта даёт единые часы сервера (в скрипте token bucket выше).

## Какой алгоритм выбрать

| Алгоритм | Память на клиента | Точность | Всплеск |
|---|---|---|---|
| Фиксированное окно | один счётчик | грубая | до двойного лимита на стыке |
| Скользящее окно | запись на запрос | точная | нет |
| Token bucket | хеш из двух полей | средняя скорость | до ёмкости ведра |

## Лучшие практики

- ✅ Ключ — `rate:<клиент>[:<ресурс>]`, всегда с TTL.
- ✅ Верните `Retry-After`.
- ✅ Лимиты — в настройках, не в коде.
- ✅ Решите, что делать при недоступности Redis: пропускать (fail open) или отказывать (fail closed).

## Частые ошибки

- ❌ Время клиента в скользящем окне между экземплярами → ✅ `TIME` сервера.
- ❌ Ключи без TTL → ✅ `PEXPIRE` в скрипте.
- ❌ Проверка и запись раздельно → ✅ один скрипт.

## Связанные материалы

- Назад: [базовая теория](basics.ru.md). Дальше: [экспертная теория](expert.ru.md).
- [04 · Отсортированные множества](../../modules/04-sorted-sets/overview.ru.md); [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md).

## Источники

- [`TIME`](https://redis.io/docs/latest/commands/time/), [`ZREMRANGEBYSCORE`](https://redis.io/docs/latest/commands/zremrangebyscore/), [Redis Lua API](https://redis.io/docs/latest/develop/programmability/lua-api/)
