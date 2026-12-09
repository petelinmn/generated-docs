---
title: "Распределённая блокировка на Redis: основы"
lang: ru
track: redis
kind: recipe
doc: basics
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, set-nx, lease]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# Распределённая блокировка на Redis: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Строки и ключи](../../modules/02-strings-and-keys/overview.ru.md) · **Время:** ~1 ч

Все выводы получены на Redis 8.12.2 и redis-py 8.2.0 (адрес `127.0.0.1`).

## Зачем это нужно

Несколько экземпляров приложения должны выполнить задачу один раз: например, один пересчитывает кеш, остальные ждут. Общим арбитром служит Redis: кто первым создал ключ, тот и владелец.

## Захват блокировки

```python
import redis, time, uuid
r = redis.Redis(host="127.0.0.1", decode_responses=True)

token = uuid.uuid4().hex
print("acquire", r.set("lock:a", token, nx=True, px=3000))
print("again", r.set("lock:a", "other", nx=True, px=3000))
```

```text
acquire True
again None
```

- `NX` — записать, только если ключа нет;
- `PX 3000` — ключ исчезнет через 3 секунды: срок аренды;
- значение — уникальный токен владельца.

Захват и срок задаются **одной** командой: пара «`SETNX` и затем `EXPIRE`» при сбое между ними оставила бы блокировку навсегда.

## Безопасное снятие

Снимать нужно только свою блокировку. В Redis 8.4+ есть условное удаление:

```python
print(r.execute_command("DELEX", "lock:a", "IFEQ", "wrong"))   # 0 — not yours
print(r.exists("lock:a"))                                       # 1 — still locked
print(r.execute_command("DELEX", "lock:a", "IFEQ", token))     # 1 — released
```

```text
0
1
1
```

До версии 8.4 то же делал скрипт Lua:

```python
REL = r.register_script(
    "if redis.call('GET',KEYS[1])==ARGV[1] then return redis.call('DEL',KEYS[1]) else return 0 end")
```

## Почему не простой `DEL`

Если срок вышел, а владелец об этом не знает, его `DEL` удалит блокировку уже нового владельца:

```python
r.set("lock:b", "A", nx=True, px=100); time.sleep(0.2)   # A's lease expired
r.set("lock:b", "B", nx=True, px=5000)                   # B acquired
r.delete("lock:b")                                       # A releases blindly
print(r.exists("lock:b"))
```

```text
0
```

Блокировка B пропала. Токен и условное снятие защищают от этого.

## Частые ошибки новичков

- ❌ Блокировка без срока → ✅ всегда `PX`.
- ❌ `SETNX`, потом `EXPIRE` → ✅ одна команда `SET … NX PX`.
- ❌ Снятие через `DEL` → ✅ `DELEX … IFEQ токен` или скрипт.
- ❌ Одинаковый токен у всех → ✅ случайный на каждый захват.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md). [Рецепт: ограничитель частоты](../rate-limiter/overview.ru.md).
- [05 · Кэширование](../../modules/05-caching/overview.ru.md): защита от «лавины» при промахе кеша.

## Источники

- [`SET`](https://redis.io/docs/latest/commands/set/), [`DELEX`](https://redis.io/docs/latest/commands/delex/)
- [Distributed locks with Redis](https://redis.io/docs/latest/develop/clients/patterns/distributed-locks/)
