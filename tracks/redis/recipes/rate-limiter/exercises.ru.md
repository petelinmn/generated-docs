---
title: "Упражнения: ограничитель частоты на Redis"
lang: ru
track: redis
kind: recipe
doc: exercises
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, fixed-window, token-bucket]
status: draft
updated: 2026-12-09
---

# Упражнения: ограничитель частоты на Redis

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md). Подсказки и решения — под спойлерами.

Заготовка:

```python
import redis, time, uuid, threading
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## 1. Фиксированное окно

Реализуйте `allowed(key, limit, window_ms)` на скрипте. Проверьте пять вызовов при лимите 3, затем подождите окончания окна.

<details><summary>Подсказка</summary>

`INCR`, а при результате 1 — `PEXPIRE`. См. [фиксированное окно](basics.ru.md#фиксированное-окно).

</details>

<details><summary>Решение</summary>

```python
FW = r.register_script("""
local c = redis.call('INCR', KEYS[1])
if c == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
return c
""")
def allowed(key, limit, window_ms):
    return FW(keys=[key], args=[window_ms]) <= limit

print([allowed("fw:u1", 3, 1000) for _ in range(5)])
time.sleep(1.1)
print(allowed("fw:u1", 3, 1000))
```

```text
[True, True, True, False, False]
True
```

</details>

## 2. Скользящее окно

Реализуйте `sliding(key, limit, win_ms)` на ZSET. Проверьте, что после пяти вызовов в журнале три записи.

<details><summary>Подсказка</summary>

`ZREMRANGEBYSCORE`, `ZCARD`, `ZADD` с `uuid` как элементом. См. [скользящее окно](advanced.ru.md#скользящее-окно).

</details>

<details><summary>Решение</summary>

```python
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
```

```text
[True, True, True, False, False] 3
```

</details>

## 3. Token bucket

Реализуйте ведро ёмкостью 5 со скоростью 2 токена в секунду. Сделайте 8 запросов подряд, подождите секунду и сделайте ещё 3.

<details><summary>Подсказка</summary>

Хеш `tokens`/`ts`, время — `TIME`. См. [token bucket](advanced.ru.md#token-bucket).

</details>

<details><summary>Решение</summary>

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

</details>

## 4. Параллельная проверка

Запустите 20 потоков, каждый вызывает `allowed("fw:c", 10, 5000)`. Сколько разрешено? А если вместо скрипта сделать `INCR` и `EXPIRE` отдельными вызовами и оборвать после `INCR`?

<details><summary>Подсказка</summary>

Соберите результаты в список из потоков. См. [атомарность](advanced.ru.md#атомарность).

</details>

<details><summary>Решение</summary>

```python
out = []
def w(): out.append(allowed("fw:c", 10, 5000))
ts = [threading.Thread(target=w) for _ in range(20)]
[t.start() for t in ts]; [t.join() for t in ts]
print(sum(out))

r.delete("na"); r.incr("na")   # a crash right after INCR
print(r.ttl("na"))
```

```text
10
-1
```

Скрипт пропустил ровно 10; ключ после «сбоя» остался без срока (`-1`).

</details>
