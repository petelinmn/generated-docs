---
title: "Упражнения: redis-py"
lang: ru
track: redis
kind: library
doc: exercises
slug: redis-py
part: 2
tags: [redis-py, redis, python, caching, transactions, asyncio]
status: draft
updated: 2026-12-10
---

# Упражнения: redis-py

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md) и redis-py 8.2. Подсказки и решения — под спойлерами.

Заготовка:

```python
import redis, json, asyncio
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## 1. Кэш с отложенной загрузкой

Напишите `get_user(uid)`: сначала искать пользователя в Redis (ключ `user:<uid>`, JSON), при промахе брать из «базы» `DB` и класть в Redis на 60 секунд. Убедитесь, что два вызова обращаются к базе один раз.

```python
DB = {1: {"name": "Alice", "plan": "pro"}}
db_hits = 0
```

<details><summary>Подсказка</summary>

`r.get` → `None` при промахе; `r.set(key, json.dumps(...), ex=60)`. Сам паттерн — в [05 · Кэширование](../../modules/05-caching/overview.ru.md).

</details>

<details><summary>Решение</summary>

```python
def get_user(uid):
    global db_hits
    key = f"user:{uid}"
    cached = r.get(key)
    if cached is not None:
        return json.loads(cached)
    db_hits += 1
    user = DB[uid]
    r.set(key, json.dumps(user), ex=60)
    return user

print(get_user(1), get_user(1), db_hits, r.ttl("user:1"))
```

```text
{'name': 'Alice', 'plan': 'pro'} {'name': 'Alice', 'plan': 'pro'} 1 60
```

</details>

## 2. Пакетная запись

Запишите 1000 ключей `item:0` … `item:999` за минимальное число сетевых обменов, без транзакции, порциями по 250 команд.

<details><summary>Подсказка</summary>

`r.pipeline(transaction=False)` и `execute()` после каждых 250 команд. См. [конвейер](advanced.ru.md#конвейер-pipeline).

</details>

<details><summary>Решение</summary>

```python
pipe = r.pipeline(transaction=False)
batches = 0
for i in range(1000):
    pipe.set(f"item:{i}", i)
    if (i + 1) % 250 == 0:
        pipe.execute()
        batches += 1
print(batches, r.get("item:999"), sum(1 for _ in r.scan_iter(match="item:*", count=1000)))
```

```text
4 999 1000
```

После `execute()` конвейер очищается и готов к следующей порции.

</details>

## 3. Перевод без ухода в минус

Напишите `transfer(src, dst, amount)`: атомарно перевести сумму между балансами, если на `src` хватает средств, и вернуть `True`; иначе ничего не менять и вернуть `False`.

<details><summary>Подсказка</summary>

`r.transaction(func, src, dst, value_from_callable=True)` возвращает то, что вернула функция. Читайте до `pipe.multi()`. См. [`WATCH`](advanced.ru.md#оптимистичные-транзакции-watch).

</details>

<details><summary>Решение</summary>

```python
r.set("acc:a", 100)
r.set("acc:b", 0)

def transfer(src, dst, amount):
    def tx(pipe):
        if int(pipe.get(src)) < amount:
            return False
        pipe.multi()
        pipe.decrby(src, amount)
        pipe.incrby(dst, amount)
        return True
    return r.transaction(tx, src, dst, value_from_callable=True)

print(transfer("acc:a", "acc:b", 70), transfer("acc:a", "acc:b", 70))
print(r.get("acc:a"), r.get("acc:b"))
```

```text
True False
30 70
```

Когда средств не хватает, функция выходит до `multi()`: в очереди нет команд, и данные не меняются. Тот же перевод можно написать скриптом Lua.

</details>

## 4. Таблица лидеров

Начислите очки: alice +10, bob +25, alice +20, carol +5. Выведите тройку лидеров по убыванию с очками как `int`.

<details><summary>Подсказка</summary>

`zincrby`, затем `zrange(..., desc=True, withscores=True)`; оценки приходят как `float`. Структура — в [04 · Отсортированные множества](../../modules/04-sorted-sets/overview.ru.md).

</details>

<details><summary>Решение</summary>

```python
for name, pts in [("alice", 10), ("bob", 25), ("alice", 20), ("carol", 5)]:
    r.zincrby("board", pts, name)
top = r.zrange("board", 0, 2, desc=True, withscores=True)
print([(name, int(score)) for name, score in top])
```

```text
[('alice', 30), ('bob', 25), ('carol', 5)]
```

Распаковка `name, score` работает и с кортежами, и со списками — код не зависит от `legacy_responses`.

</details>

## 5. Параллельные инкременты в asyncio

Запустите 100 корутин, каждая делает `INCR hits`, через `asyncio.gather` на одном асинхронном клиенте. Проверьте, что счётчик равен 100.

<details><summary>Подсказка</summary>

`redis.asyncio.Redis`, `await asyncio.gather(*(ar.incr("hits") for _ in range(100)))`, затем `await ar.aclose()`. См. [асинхронный клиент](expert.ru.md#асинхронный-клиент).

</details>

<details><summary>Решение</summary>

```python
import redis.asyncio as aioredis

async def main():
    ar = aioredis.Redis(host="127.0.0.1", decode_responses=True)
    await ar.delete("hits")
    results = await asyncio.gather(*(ar.incr("hits") for _ in range(100)))
    print(len(results), max(results), await ar.get("hits"))
    await ar.aclose()

asyncio.run(main())
```

```text
100 100 100
```

`INCR` атомарен на сервере, поэтому параллельные вызовы не теряют обновлений; пул открывает для них несколько подключений.

</details>
