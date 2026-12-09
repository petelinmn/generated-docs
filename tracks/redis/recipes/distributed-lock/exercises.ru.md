---
title: "Упражнения: распределённая блокировка на Redis"
lang: ru
track: redis
kind: recipe
doc: exercises
slug: distributed-lock
part: 2
tags: [distributed-lock, redis, fencing-token]
status: draft
updated: 2026-12-09
---

# Упражнения: распределённая блокировка на Redis

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md) (команды `DELEX` и `IFEQ` — Redis 8.4+). Подсказки и решения — под спойлерами.

Заготовка:

```python
import redis, time, uuid, threading
r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
def ex(*c):
    try:
        return r.execute_command(*c)
    except redis.ResponseError as e:
        return f"ERR {e}"
```

## 1. Захват и снятие

Захватите блокировку `lock:a` на 3 секунды, попробуйте захватить её ещё раз, затем снимите чужим и своим токеном.

<details><summary>Подсказка</summary>

`r.set(..., nx=True, px=...)`, `DELEX … IFEQ`. См. [захват](basics.ru.md#захват-блокировки).

</details>

<details><summary>Решение</summary>

```python
tok = uuid.uuid4().hex
print(r.set("lock:a", tok, nx=True, px=3000), r.set("lock:a", "other", nx=True, px=3000))
print(ex("DELEX", "lock:a", "IFEQ", "wrong"), r.exists("lock:a"))
print(ex("DELEX", "lock:a", "IFEQ", tok), r.exists("lock:a"))
```

```text
True None
0 1
1 0
```

</details>

## 2. Продление

Захватите блокировку, продлите её своим токеном на 5 секунд и чужим.

<details><summary>Подсказка</summary>

`SET key token IFEQ token PX 5000`. См. [продление](advanced.ru.md#продление-аренды).

</details>

<details><summary>Решение</summary>

```python
tok = uuid.uuid4().hex
r.set("lock:a", tok, nx=True, px=3000)
print(ex("SET", "lock:a", tok, "IFEQ", tok, "PX", 5000), r.pttl("lock:a") > 3000)
print(ex("SET", "lock:a", tok, "IFEQ", "wrong", "PX", 5000))
```

```text
OK True
None
```

</details>

## 3. Взаимное исключение

Запустите 8 потоков по 20 итераций: каждый берёт блокировку `lock:m` (ожидая), читает общий счётчик, ждёт 0,5 мс, записывает +1 и снимает блокировку. Что получится?

<details><summary>Подсказка</summary>

Цикл `while not r.set(..., nx=True, px=2000): time.sleep(0.001)`. См. [взаимное исключение](advanced.ru.md#взаимное-исключение).

</details>

<details><summary>Решение</summary>

```python
shared = {"v": 0}; inside = [0]; viol = [0]
def worker():
    for _ in range(20):
        t = uuid.uuid4().hex
        while not r.set("lock:m", t, nx=True, px=2000):
            time.sleep(0.001)
        inside[0] += 1
        if inside[0] > 1: viol[0] += 1
        v = shared["v"]; time.sleep(0.0005); shared["v"] = v + 1
        inside[0] -= 1
        ex("DELEX", "lock:m", "IFEQ", t)
ts = [threading.Thread(target=worker) for _ in range(8)]
[t.start() for t in ts]; [t.join() for t in ts]
print(shared["v"], viol[0])
```

```text
160 0
```

</details>

## 4. Истечение аренды и токен ограждения

Захватите блокировку на 100 мс как A, дождитесь истечения, захватите как B. Попробуйте снять как A. Затем выдайте токены `INCR fence` для A и B и проверьте запись в «хранилище», которое отвергает токены меньше максимального.

<details><summary>Подсказка</summary>

`time.sleep(0.2)`; хранилище — словарь с полем `max`. См. [токены ограждения](advanced.ru.md#токены-ограждения).

</details>

<details><summary>Решение</summary>

```python
a, b = uuid.uuid4().hex, uuid.uuid4().hex
r.delete("lock:d")
r.set("lock:d", a, nx=True, px=100); time.sleep(0.2)
print(r.set("lock:d", b, nx=True, px=2000), ex("DELEX", "lock:d", "IFEQ", a), r.get("lock:d") == b)

r.delete("fence")
t1 = r.incr("fence"); t2 = r.incr("fence")
store = {"max": 0}
def write(token):
    if token < store["max"]:
        return "rejected"
    store["max"] = token
    return "ok"
print(t1, t2, write(t2), write(t1))
```

```text
True 0 True
1 2 ok rejected
```

Снятие как A вернуло `0`, блокировка B цела; запись A с устаревшим токеном отвергнута.

</details>
