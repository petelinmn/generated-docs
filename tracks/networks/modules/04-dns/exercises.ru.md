---
title: "Упражнения: DNS"
lang: ru
track: networks
kind: module
doc: exercises
slug: 04-dns
part: 1
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: DNS

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Имя для обратного запроса

**Задача:** напиши `reverse_name(ip)`, которая возвращает имя для PTR-запроса по IPv4-адресу. Проверь на `198.51.100.25`.

**Ожидаемый результат:**

```text
25.100.51.198.in-addr.arpa
```

<details><summary>Подсказка</summary>

Разбей адрес по точкам, переверни список и добавь суффикс `.in-addr.arpa`.

</details>

<details><summary>Решение</summary>

```python
def reverse_name(ip):
    return ".".join(reversed(ip.split("."))) + ".in-addr.arpa"


print(reverse_name("198.51.100.25"))
```

```text
25.100.51.198.in-addr.arpa
```

Адрес читается от общего к частному справа налево, как и имя, поэтому его переворачивают.

</details>

## 2. 🟡 Сколько раз резолвер обратится к серверу

**Задача:** TTL записи `api.example.test` равен 60 секундам. Клиенты запрашивают её в моменты 0, 30, 59, 60, 61 и 150 секунд. Сколько обращений к авторитетному серверу сделает кеширующий резолвер? Реализуй кеш с «поддельными» часами.

**Ожидаемый результат:**

```text
3
```

<details><summary>Подсказка</summary>

Храни в кеше время истечения: момент записи плюс TTL. Запись действительна, пока это время больше текущего.

</details>

<details><summary>Решение</summary>

```python
class Resolver:
    """Caching resolver with a fake clock: answers are reused until their TTL expires."""

    def __init__(self, upstream):
        self.upstream, self.cache, self.now, self.upstream_calls = upstream, {}, 0, 0

    def resolve(self, name):
        hit = self.cache.get(name)
        if hit and hit[1] > self.now:
            return hit[0]
        ip, ttl = self.upstream[name]
        self.upstream_calls += 1
        self.cache[name] = (ip, self.now + ttl)
        return ip


r = Resolver({"api.example.test": ("203.0.113.8", 60)})
for t in (0, 30, 59, 60, 61, 150):
    r.now = t
    r.resolve("api.example.test")
print(r.upstream_calls)
```

```text
3
```

Обращения происходят в моменты 0, 60 и 150: именно тогда запись отсутствует или истекла.

</details>

## 3. 🔴 Разобрать ответ со сжатием имён

**Задача:** разбери готовый ответ DNS (в шестнадцатеричном виде) и выведи цепочку: псевдоним и итоговый адрес с TTL. Придётся обрабатывать указатели сжатия и запись CNAME.

Ответ:

```text
12348580000100020000000003777777076578616d706c6504746573740000010001c00c000500010000003c0002c010c010000100010000012c0004cb007107
```

**Ожидаемый результат:**

```text
['www.example.test -> example.test', 'example.test = 203.0.113.7 (ttl 300)']
```

<details><summary>Подсказка</summary>

Читай имя в цикле: если байт длины начинается с двух единичных битов, это указатель на смещение (14 бит), иначе метка. Позицию после имени запоминай до первого прыжка. В CNAME данные записи — тоже сжатое имя.

</details>

<details><summary>Решение</summary>

```python
import struct


def read_name(msg, pos):
    labels, end = [], None
    while True:
        n = msg[pos]
        if n == 0:
            return ".".join(labels), (end if end is not None else pos + 1)
        if n & 0xC0 == 0xC0:
            if end is None:
                end = pos + 2
            pos = ((n & 0x3F) << 8) | msg[pos + 1]
        else:
            labels.append(msg[pos + 1:pos + 1 + n].decode())
            pos += 1 + n


def final_address(msg):
    qd, an = struct.unpack("!HH", msg[4:8])
    pos = 12
    for _ in range(qd):
        pos = read_name(msg, pos)[1] + 4
    chain = []
    for _ in range(an):
        name, pos = read_name(msg, pos)
        rtype, _, ttl, rdlen = struct.unpack("!HHIH", msg[pos:pos + 10])
        pos += 10
        if rtype == 5:
            chain.append(f"{name} -> {read_name(msg, pos)[0]}")
        elif rtype == 1:
            chain.append(f"{name} = {'.'.join(map(str, msg[pos:pos + rdlen]))} (ttl {ttl})")
        pos += rdlen
    return chain


msg = bytes.fromhex("12348580000100020000000003777777076578616d706c6504746573740000010001c00c000500010000003c0002c010c010000100010000012c0004cb007107")
print(final_address(msg))
```

```text
['www.example.test -> example.test', 'example.test = 203.0.113.7 (ttl 300)']
```

Сжатие экономит байты: указатель `c010` ссылается на `example.test` внутри уже записанного вопроса.

</details>
