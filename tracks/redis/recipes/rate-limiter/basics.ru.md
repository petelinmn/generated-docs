---
title: "Ограничитель частоты на Redis: основы"
lang: ru
track: redis
kind: recipe
doc: basics
slug: rate-limiter
part: 2
tags: [rate-limiting, redis, fixed-window, lua]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Ограничитель частоты на Redis: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Строки и ключи](../../modules/02-strings-and-keys/overview.ru.md), [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md) · **Время:** ~1 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0 (адрес `127.0.0.1`).

## Зачем это нужно

Если лимит хранится в памяти приложения, каждый экземпляр считает по-своему: три экземпляра с лимитом 3 пропустят 9 запросов. Redis даёт общий счётчик для всех.

## Фиксированное окно

Счётчик на клиента: первый запрос создаёт ключ и задаёт ему время жизни, остальные увеличивают значение. Когда число превышает лимит — отказ. Когда ключ истекает, окно начинается заново.

```python
import redis
r = redis.Redis(host="127.0.0.1", decode_responses=True)

FW = r.register_script("""
local c = redis.call('INCR', KEYS[1])
if c == 1 then redis.call('PEXPIRE', KEYS[1], ARGV[1]) end
return c
""")

def allowed(key, limit, window_ms):
    return FW(keys=[key], args=[window_ms]) <= limit

print([allowed("fw:u1", 3, 1000) for _ in range(5)])
```

```text
[True, True, True, False, False]
```

Через 1,1 секунды окно закончилось, и следующий запрос снова разрешён (`True`).

## Почему скрипт

Два отдельных вызова `INCR` и `EXPIRE` ненадёжны: если клиент упадёт между ними, ключ останется без срока навсегда.

```text
> INCR na
(integer) 1
> TTL na
(integer) -1
```

Скрипт выполняется атомарно: оба шага происходят вместе.

## Ответ клиенту

Отказ принято сообщать кодом HTTP `429 Too Many Requests` с заголовком `Retry-After` (секунд до конца окна: `PTTL` ключа). Так клиент знает, когда повторить.

## Частые ошибки новичков

- ❌ `INCR` и `EXPIRE` отдельными вызовами → ✅ скрипт или `MULTI`.
- ❌ Один ключ на всех → ✅ ключ с идентификатором клиента (`fw:user:7`).
- ❌ Считать, что окно «скользит» → ✅ у фиксированного окна есть всплеск на стыке ([продвинутый уровень](advanced.ru.md)).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md). [Рецепт: распределённая блокировка](../distributed-lock/overview.ru.md).
- [07 · Транзакции и скрипты](../../modules/07-transactions-and-scripting/overview.ru.md).

## Источники

- [`INCR`](https://redis.io/docs/latest/commands/incr/), [`PEXPIRE`](https://redis.io/docs/latest/commands/pexpire/), [Scripting with Lua](https://redis.io/docs/latest/develop/programmability/eval-intro/)
- [Rate limiting (redis.io tutorial)](https://redis.io/learn/howtos/ratelimiting)
