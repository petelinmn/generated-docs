---
title: "Упражнения: производительность и память"
lang: ru
track: redis
kind: module
doc: exercises
slug: 13-performance-and-memory
part: 3
tags: [redis, performance, memory, pipelining, slowlog, encodings, eviction]
status: draft
updated: 2026-12-09
---

# Упражнения: производительность и память

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md) (контейнер `learn-redis`, клиент redis-py 8.x). Сначала попробуйте сами; подсказки и решения — под спойлерами. Команды `flushall` и `config set` — только в учебном контейнере. Точные числа зависят от машины, важны соотношения.

Общая заготовка:

```python
import redis, time
r = redis.Redis(decode_responses=True)
r.flushall()
```

## 1. Конвейер против цикла

Запишите 1000 ключей двумя способами: циклом из отдельных `SET` и конвейером. Выясните, быстрее ли конвейер более чем в 10 раз.

<details><summary>Подсказка</summary>

`time.perf_counter()`, `r.pipeline(transaction=False)`. См. [конвейеризацию](basics.ru.md#конвейеризация).

</details>

<details><summary>Решение</summary>

```python
t = time.perf_counter()
for i in range(1000): r.set(f"k{i}", i)
t1 = time.perf_counter() - t
t = time.perf_counter(); p = r.pipeline(transaction=False)
for i in range(1000): p.set(f"k{i}", i)
p.execute(); t2 = time.perf_counter() - t
print(t1 > 10 * t2, r.dbsize())
```

```text
True 1000
```

В нашем окружении (контейнер на той же машине) выигрыш превысил 10 раз; на другой сети он будет разным, но направление то же.

</details>

## 2. Сколько стоит мелкий ключ

Сравните расход памяти для 10 000 пар «ключ → строка из 10 символов»: отдельными ключами и хэшами-«корзинами» по 100 полей. Измерьте `used_memory` до и после.

<details><summary>Подсказка</summary>

`r.info("memory")["used_memory"]`, `flushall` между замерами, номер корзины `i // 100`. См. [хэши-корзины](advanced.ru.md#экономия-на-мелких-ключах-хэши-корзины).

</details>

<details><summary>Решение</summary>

```python
def used(): return r.info("memory")["used_memory"]
r.flushall(); base = used(); p = r.pipeline(transaction=False)
for i in range(10000): p.set(f"u:{i}", "v" * 10)
p.execute(); a = used() - base
r.flushall(); base = used(); p = r.pipeline(transaction=False)
for i in range(10000): p.hset(f"b:{i // 100}", i % 100, "v" * 10)
p.execute(); b = used() - base
print(a // 10000, b // 10000, round(a / b, 1), r.object("encoding", "b:0"))
```

```text
57 15 3.6 listpack
```

Байт на элемент: 57 для отдельных ключей и 15 для полей хэша; выигрыш около 3,6 раза (в другом замере выходило 4). Хэши остались в `listpack`, поэтому и сработала экономия.

</details>

## 3. Пороги кодировок

Проверьте, когда меняется кодировка: хэш со значением 64 и затем 65 байт (и после удаления большого поля); множество из 512 и 513 целых; сортированное множество из 128 и 129 элементов; число 10 до и после `APPEND`.

<details><summary>Подсказка</summary>

`r.object("encoding", key)`. См. [кодировки](advanced.ru.md#кодировки-как-redis-экономит-память).

</details>

<details><summary>Решение</summary>

```python
r.flushall()
r.hset("h", "a", "x" * 64); e1 = r.object("encoding", "h")
r.hset("h", "b", "x" * 65); e2 = r.object("encoding", "h")
r.hdel("h", "b"); e3 = r.object("encoding", "h")
print(e1, e2, e3)
r.sadd("s", *range(512)); s1 = r.object("encoding", "s"); r.sadd("s", 512)
print(s1, r.object("encoding", "s"))
r.zadd("z", {f"m{i}": i for i in range(128)}); z1 = r.object("encoding", "z")
r.zadd("z", {"m128": 128}); print(z1, r.object("encoding", "z"))
r.set("n", 10); n1 = r.object("encoding", "n"); r.append("n", 0)
print(n1, r.object("encoding", "n"))
```

```text
listpack hashtable hashtable
intset hashtable
listpack btree
int raw
```

Переходы односторонние: после удаления поля хэш остался `hashtable`. Число после `APPEND` стало `raw`.

</details>

## 4. Поймать медленную команду

Включите запись всех команд в `SLOWLOG`, выполните `SET` и `KEYS *`, прочитайте журнал и верните порог по умолчанию.

<details><summary>Подсказка</summary>

`config_set("slowlog-log-slower-than", 0)`, `slowlog_reset`, `slowlog_get`. См. [`SLOWLOG`](basics.ru.md#журнал-медленных-команд-slowlog).

</details>

<details><summary>Решение</summary>

```python
r.config_set("slowlog-log-slower-than", 0); r.slowlog_reset()
r.set("a", 1); r.keys("*")
for e in r.slowlog_get(3): print(e["command"], e["duration"] >= 0)
print(r.slowlog_len())
r.config_set("slowlog-log-slower-than", 10000)
```

```text
b'KEYS *' True
b'SET a 1' True
b'SLOWLOG RESET' True
4
```

Записи идут от новых к старым. В журнал попала и сама `SLOWLOG RESET`, а длина — 4: четвёртая запись — сама команда `SLOWLOG GET`, выполненная перед `SLOWLOG LEN`.

</details>

## 5. Вытеснение: LRU и LRM

Запустите отдельный контейнер с `maxmemory 20mb` и политикой `allkeys-lru`; запишите ключ `hot`, затем 40 000 ключей по 1 КБ, читая `hot` каждые 20 записей. Проверьте, остался ли `hot`. Повторите с `allkeys-lrm`.

<details><summary>Подсказка</summary>

`docker run -d --name learn-redis-mem -p 6390:6379 redis:8 redis-server --maxmemory 20mb --maxmemory-policy allkeys-lru --save "" --appendonly no`. См. [политики вытеснения](advanced.ru.md#политики-вытеснения-подробнее). Не забудьте удалить контейнер.

</details>

<details><summary>Решение</summary>

```python
import redis, subprocess, time

def run(policy):
    subprocess.run(["docker", "rm", "-f", "learn-redis-mem"], capture_output=True)
    subprocess.run(["docker", "run", "-d", "--name", "learn-redis-mem", "-p", "6390:6379",
                    "redis:8", "redis-server", "--maxmemory", "20mb",
                    "--maxmemory-policy", policy, "--save", "", "--appendonly", "no"],
                   capture_output=True)
    time.sleep(2)
    c = redis.Redis(port=6390)
    c.set("hot", "h" * 1000)
    for i in range(40000):
        c.set(f"k:{i}", "x" * 1000)
        if i % 20 == 0:
            c.get("hot")
    print(policy, "hot exists:", c.exists("hot"), "evicted:", c.info("stats")["evicted_keys"])

for p in ("allkeys-lru", "allkeys-lrm"):
    run(p)
subprocess.run(["docker", "rm", "-f", "learn-redis-mem"], capture_output=True)
```

```text
allkeys-lru hot exists: 1 evicted: 22050
allkeys-lrm hot exists: 0 evicted: 22052
```

Число вытесненных ключей в вашем запуске может немного отличаться. Вывод тот же: чтения защищают ключ при LRU и не защищают при LRM.

</details>
