---
title: "Упражнения: внутреннее устройство Redis"
lang: ru
track: redis
kind: module
doc: exercises
slug: 15-internals
part: 3
tags: [redis, internals, resp, expiry, embstr]
status: draft
updated: 2026-12-09
---

# Упражнения: внутреннее устройство Redis

🌐 **Русский** · [English](exercises.en.md)

> Упражнения выполняются на `redis:8` из [обзора трека](../../overview.ru.md). Сначала попробуйте сами; подсказки и решения — под спойлерами.

Общая заготовка:

```python
import socket, time, redis

def raw(payload, wait=0.3):
    with socket.create_connection(("127.0.0.1", 6379)) as s:
        s.settimeout(wait); s.sendall(payload); out = b""
        try:
            while chunk := s.recv(65536):
                out += chunk
        except socket.timeout:
            pass
    return out

r = redis.Redis(host="127.0.0.1", decode_responses=True)
r.flushall()
```

## 1. Ручной RESP

Отправьте через сырой сокет `SET k hi` и `GET k` одним запросом, затем `GET nokey` и неизвестную команду `FOO`. Объясните префиксы ответов.

<details><summary>Подсказка</summary>

Запрос — массив блоков: `*3\r\n$3\r\nSET\r\n…`. См. [RESP](basics.ru.md#протокол-resp).

</details>

<details><summary>Решение</summary>

```python
print(raw(b"*3\r\n$3\r\nSET\r\n$1\r\nk\r\n$2\r\nhi\r\n*2\r\n$3\r\nGET\r\n$1\r\nk\r\n"))
print(raw(b"GET nokey\r\n"))
print(raw(b"FOO\r\n"))
```

```text
b'+OK\r\n$2\r\nhi\r\n'
b'$-1\r\n'
b"-ERR unknown command 'FOO'\r\n"
```

`+OK` — простая строка, `$2\r\nhi` — блок из 2 байт, `$-1` — null, `-ERR …` — ошибка.

</details>

## 2. RESP2 против RESP3

Отправьте одну и ту же последовательность `HSET h f 1`, `HGETALL h`, `GET nokey`, `ZADD z 1.5 a`, `ZSCORE z a` после `HELLO 2` и после `HELLO 3`. Сравните ответы.

<details><summary>Подсказка</summary>

Ответ на `HELLO` отрежьте по концу списка модулей: `out.split(b"args\r\n*0\r\n")[-1]`. См. [RESP2 и RESP3](advanced.ru.md#resp2-и-resp3).

</details>

<details><summary>Решение</summary>

```python
cmds = b"HSET h f 1\r\nHGETALL h\r\nGET nokey\r\nZADD z 1.5 a\r\nZSCORE z a\r\n"
for v in (b"2", b"3"):
    out = raw(b"HELLO " + v + b"\r\n" + cmds, 0.5)
    print(v, out.split(b"args\r\n*0\r\n")[-1])
```

```text
b'2' b':1\r\n*2\r\n$1\r\nf\r\n$1\r\n1\r\n$-1\r\n:1\r\n$3\r\n1.5\r\n'
b'3' b':0\r\n%1\r\n$1\r\nf\r\n$1\r\n1\r\n_\r\n:0\r\n,1.5\r\n'
```

RESP3: словарь `%1`, null `_`, дробное `,1.5`. (`:0` во втором прогоне: поле и элемент уже созданы.)

</details>

## 3. Активное истечение

Создайте 20 000 ключей с `PX 1000` и каждые 0,5 с печатайте `DBSIZE`, не обращаясь к ключам.

<details><summary>Подсказка</summary>

Конвейер без транзакции, затем цикл `time.sleep(0.5)`. См. [истечение](basics.ru.md#истечение-ключей).

</details>

<details><summary>Решение</summary>

```python
p = r.pipeline(transaction=False)
for i in range(20000): p.set(f"x:{i}", "v", px=1000)
p.execute()
seen = []
for _ in range(6):
    seen.append(r.dbsize()); time.sleep(0.5)
print(seen)
```

```text
[20002, 20002, 367, 2, 2, 2]
```

Ключи удалил фоновый цикл; остаток (`2`) — ключи `h` и `z` из упражнения 2. Значения зависят от машины.

</details>

## 4. Граница `embstr`

Для ключей длиной 1, 10 и 30 найдите наибольшую длину значения, при которой строка остаётся `embstr`, и сложите её с длиной ключа.

<details><summary>Подсказка</summary>

`r.object("encoding", key)` в цикле по длине значения. См. [порог embstr](advanced.ru.md#порог-embstr).

</details>

<details><summary>Решение</summary>

```python
for L in (1, 10, 30):
    key = "k" * L; last = 0
    for n in range(1, 80):
        r.set(key, "a" * n)
        if r.object("encoding", key) != "embstr":
            last = n - 1; break
    print(L, last, L + last)
```

```text
1 40 41
10 31 41
30 11 41
```

Сумма постоянна: 41 байт.

</details>

## 5. Какие аргументы — ключи

Через `COMMAND GETKEYS` определите ключи команд `MSET a 1 b 2` и `ZUNIONSTORE d 2 a b`.

<details><summary>Подсказка</summary>

Отправьте `COMMAND GETKEYS …` как RESP-массив. См. [`COMMAND`](advanced.ru.md#справочник-команд-command).

</details>

<details><summary>Решение</summary>

```python
def cmd(*a):
    p = f"*{len(a)}\r\n" + "".join(f"${len(x)}\r\n{x}\r\n" for x in a)
    return raw(p.encode())

print(cmd("COMMAND", "GETKEYS", "MSET", "a", "1", "b", "2"))
print(cmd("COMMAND", "GETKEYS", "ZUNIONSTORE", "d", "2", "a", "b"))
```

```text
b'*2\r\n$1\r\na\r\n$1\r\nb\r\n'
b'*3\r\n$1\r\nd\r\n$1\r\na\r\n$1\r\nb\r\n'
```

Значения `1`, `2` и число ключей `2` ключами не считаются.

</details>
