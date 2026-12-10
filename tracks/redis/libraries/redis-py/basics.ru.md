---
title: "redis-py: базовый уровень"
lang: ru
track: redis
kind: library
doc: basics
slug: redis-py
part: 2
tags: [redis-py, redis, python, client]
versions: "Redis 8.12.2; redis-py 8.2.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# redis-py: базовый уровень

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовый** · [2. Продвинутый](advanced.ru.md) · [3. Экспертный](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [01 · Основы Redis](../../modules/01-redis-basics/overview.ru.md); [03 · Хеши, списки и множества](../../modules/03-hashes-lists-and-sets/overview.ru.md) · **Время:** ~45 мин

Все выводы получены на Redis 8.12.2 (контейнер `learn-redis` из [обзора трека](../../overview.ru.md)) и redis-py 8.2.0 на Python 3.14.

## Зачем это нужно

`redis-py` — официальный клиент Redis для Python. Он открывает подключения, переводит вызовы методов в команды протокола RESP и превращает ответы в объекты Python: `int`, `str`/`bytes`, `list`, `dict`, `set`. Каждой команде Redis соответствует метод с тем же именем в нижнем регистре: `SET` → `r.set()`, `HGETALL` → `r.hgetall()`.

## Установка и подключение

```text
pip install redis            # or: uv add redis
pip install "redis[hiredis]" # with the fast C reply parser
```

```python
import redis

r = redis.Redis(host="127.0.0.1", port=6379, db=0, decode_responses=True)
print(r.ping())
r.flushall()
```

```text
True
```

Объект `Redis` не открывает подключение сразу: оно берётся из пула при первой команде. Тот же клиент можно создать из URL — `redis.Redis.from_url("redis://127.0.0.1:6379/0")`. Примеры трека подключаются по адресу `127.0.0.1`.

## Байты или строки: `decode_responses`

По умолчанию клиент возвращает `bytes` — Redis хранит байты и ничего не знает о кодировках. С `decode_responses=True` ответы декодируются в `str` (UTF-8):

```python
raw = redis.Redis(host="127.0.0.1")
raw.set("greeting", "hello")
print(raw.get("greeting"))
print(r.get("greeting"))
print(r.get("missing"))
```

```text
b'hello'
hello
None
```

Несуществующий ключ даёт `None`. Аргументы можно передавать как `str`, `bytes`, `int` или `float`: числа клиент сам превращает в строки.

## Команды и типы результатов

```python
print(r.set("visits", 0), r.incr("visits"), r.incrby("visits", 10))
print(r.set("lock", "me", nx=True, ex=30), r.set("lock", "you", nx=True))
print(r.ttl("lock"))

r.hset("user:1", mapping={"name": "Alice", "age": 30})
print(r.hgetall("user:1"), r.hget("user:1", "age"))

r.rpush("queue", "a", "b", "c")
print(r.lrange("queue", 0, -1), r.lpop("queue"))

r.sadd("tags", "redis", "python")
print(sorted(r.smembers("tags")), type(r.smembers("tags")).__name__)

r.zadd("scores", {"alice": 120, "bob": 95.5})
print(r.zrange("scores", 0, -1, withscores=True))
```

```text
True 1 11
True None
30
{'name': 'Alice', 'age': '30'} 30
['a', 'b', 'c'] a
['python', 'redis'] set
[('bob', 95.5), ('alice', 120.0)]
```

| Ответ Redis | Тип в Python | Пример |
|---|---|---|
| `OK` | `bool` (`True`) | `set`, `flushall` |
| целое число | `int` | `incr`, `rpush`, `exists`, `ttl` |
| строка | `str` (или `bytes` без `decode_responses`) | `get`, `hget` — числа тоже приходят строкой: `'30'` |
| `nil` | `None` | `get` несуществующего ключа, `set(..., nx=True)` при неудаче |
| массив | `list` | `lrange`, `mget` |
| пары поле–значение | `dict` | `hgetall` |
| множество | `set` | `smembers` |
| элементы с оценками | `list` кортежей `(элемент, float)` | `zrange(..., withscores=True)` |

Параметры команд стали именованными аргументами: `SET k v NX EX 30` → `r.set("k", "v", nx=True, ex=30)`.

## Ошибки

Все исключения клиента наследуются от `redis.RedisError`. Чаще всего встречаются три:

```python
try:
    r.incr("user:1")
except redis.ResponseError as e:
    print("ResponseError:", e)

try:
    r.set("flag", True)
except redis.DataError as e:
    print("DataError:", e)

try:
    redis.Redis(host="127.0.0.1", port=6390).ping()
except redis.ConnectionError as e:
    print("ConnectionError")
```

```text
ResponseError: WRONGTYPE Operation against a key holding the wrong kind of value
DataError: Invalid input of type: 'bool'. Convert to a bytes, string, int or float first.
ConnectionError
```

- `ResponseError` — ошибку вернул сервер (`WRONGTYPE`, `ERR syntax error`).
- `DataError` — клиент не знает, как отправить значение: `None`, `bool`, `list`, `dict` нужно сначала превратить в строку (например, `json.dumps`).
- `ConnectionError` и `TimeoutError` — сервер недоступен или не ответил вовремя.

## Закрытие клиента

Пул держит открытые подключения. В долгоживущем приложении клиент создают один раз на процесс и используют везде; в скрипте его закрывают — явно или через `with`:

```python
with redis.Redis(host="127.0.0.1", decode_responses=True) as client:
    print(client.get("visits"))
```

```text
11
```

## Частые ошибки новичков

- ❌ Сравнивать `r.get("k") == "v"` без `decode_responses=True` → ✅ без него приходит `b"v"`, и сравнение ложно.
- ❌ Ждать `int` от `r.get("visits")` → ✅ строки приходят строками: `int(r.get("visits"))`.
- ❌ `r.set("flag", True)` или `r.set("k", None)` → ✅ `DataError`; храните `"1"`/`"0"` или JSON.
- ❌ Создавать `redis.Redis(...)` на каждый запрос → ✅ один клиент на процесс: у него внутри пул подключений.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — конвейеры, транзакции, скрипты, pub/sub, `scan_iter`, повторные попытки.
- [02 · Строки и ключи](../../modules/02-strings-and-keys/overview.ru.md); [03 · Хеши, списки и множества](../../modules/03-hashes-lists-and-sets/overview.ru.md).
- Инструмент командной строки: [redis-cli](../../tools/redis-cli/overview.ru.md).
