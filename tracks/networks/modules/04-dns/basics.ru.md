---
title: "DNS: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 04-dns
part: 1
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# DNS: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Люди помнят имена, сети работают с адресами. DNS связывает их и позволяет менять адрес сервера, не меняя имя. Когда сайт «не открывается» из-за неверного адреса, виноват часто DNS.

## Иерархия имён

Имя состоит из меток через точку и читается справа налево: `www.example.test.` Точка в конце — корень. Дальше идёт домен верхнего уровня (`test`), домен второго уровня (`example`) и узел (`www`). За каждый уровень отвечают свои серверы:

- **корневые серверы** знают, кто отвечает за домены верхнего уровня;
- **серверы TLD** знают, кто отвечает за конкретный домен;
- **авторитетные серверы** владельца домена хранят сами записи.

Клиент почти никогда не обходит иерархию сам. Он спрашивает **рекурсивный резолвер** (у провайдера, в организации или публичный), а тот ходит по серверам и возвращает итог.

## Как проходит разрешение имени

Упрощённая модель иерархии: каждый сервер либо отвечает, либо отсылает резолвер на нижестоящий:

```python
# Toy DNS hierarchy: each server either answers or refers the resolver to a lower level.
SERVERS = {
    "root":        {"test.": ("referral", "tld-test")},
    "tld-test":    {"example.test.": ("referral", "ns-example")},
    "ns-example":  {"www.example.test.": ("answer", "203.0.113.7"),
                    "mail.example.test.": ("answer", "203.0.113.9")},
}

def iterative_resolve(name, start="root"):
    name = name if name.endswith(".") else name + "."
    server, trace = start, []
    while True:
        table = SERVERS[server]
        if name in table:
            kind, value = table[name]
        else:
            match = [z for z in table if name.endswith("." + z) or name == z]
            if not match:
                trace.append(f"{server}: NXDOMAIN")
                return None, trace
            kind, value = table[max(match, key=len)]
        if kind == "answer":
            trace.append(f"{server}: {value}")
            return value, trace
        trace.append(f"{server}: refer to {value}")
        server = value

ip, trace = iterative_resolve("www.example.test")
print(ip)
for step in trace:
    print(step)
print(iterative_resolve("ghost.example.test")[1][-1])
```

```text
203.0.113.7
root: refer to tld-test
tld-test: refer to ns-example
ns-example: 203.0.113.7
ns-example: NXDOMAIN
```

Адрес `203.0.113.7` взят из диапазона для документации. Имя, которого нет в зоне, даёт ответ **NXDOMAIN** («такого имени не существует»).

## Типы записей

| Тип | Что хранит |
|---|---|
| `A` | IPv4-адрес |
| `AAAA` | IPv6-адрес |
| `CNAME` | псевдоним: имя указывает на другое имя |
| `MX` | почтовый сервер домена |
| `NS` | серверы, отвечающие за зону |
| `TXT` | произвольный текст (проверки владения, SPF) |
| `PTR` | обратный поиск: имя по адресу |

## Системный резолвер

Программы обычно не формируют DNS-запросы сами, а вызывают `getaddrinfo`, который учитывает файл `hosts`, настройки резолвера и кеш системы:

```python
import socket

print(socket.getaddrinfo("localhost", 80, socket.AF_INET, socket.SOCK_STREAM)[0][4])
print(socket.gethostbyname("localhost"))
try:
    socket.getaddrinfo("name.invalid", 80)
except socket.gaierror as e:
    print(type(e).__name__)
```

```text
('127.0.0.1', 80)
127.0.0.1
gaierror
```

Домен `.invalid` зарезервирован и никогда не существует, поэтому ошибка гарантирована. Ошибка разрешения имени в Python — `socket.gaierror`.

## Сообщение DNS

Запрос и ответ имеют один формат: заголовок из 12 байт, затем секции вопроса, ответа, полномочных серверов и дополнительная. Имя кодируется метками: перед каждой стоит её длина, в конце — нулевой байт.

```python
import struct

def encode_name(name):
    out = b""
    for label in name.rstrip(".").split("."):
        out += bytes([len(label)]) + label.encode()
    return out + b"\x00"

def build_query(name, qtype=1, ident=0x1234):
    header = struct.pack("!HHHHHH", ident, 0x0100, 1, 0, 0, 0)     # RD (recursion desired) flag set
    return header + encode_name(name) + struct.pack("!HH", qtype, 1)

q = build_query("example.test")
print(len(q), q.hex())
```

```text
30 123401000001000000000000076578616d706c6504746573740000010001
```

Заголовок: идентификатор `1234`, флаги `0100` (бит «желательна рекурсия»), по одному вопросу и ноль записей в остальных секциях. Затем идёт имя `7example4test0`, тип `0001` (A) и класс `0001` (IN, интернет).

## Кеш и TTL

В каждой записи есть **TTL** (time to live) — сколько секунд ответ можно хранить. Пока TTL не истёк, резолвер отвечает из кеша, не обращаясь к авторитетным серверам:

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

r = Resolver({"www.example.test": ("203.0.113.7", 300)})
for t in (0, 100, 299, 300, 301):
    r.now = t
    r.resolve("www.example.test")
    print(t, r.upstream_calls)
```

```text
0 1
100 1
299 1
300 2
301 2
```

С момента 0 до 299 с резолвер обращался к авторитетному серверу один раз; на 300-й секунде TTL истёк, и запрос ушёл снова. Поэтому после смены адреса часть клиентов ещё до TTL секунд видит старый.

## Ошибки новичка

- ❌ Менять запись и ждать мгновенного эффекта → ✅ учитывать TTL: заранее уменьшить его, затем менять.
- ❌ Путать «имя не существует» (NXDOMAIN) и «сервер не ответил» → ✅ это разные ситуации с разными причинами.
- ❌ Думать, что `ping` и DNS — одно и то же → ✅ `ping` использует DNS только для получения адреса.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 1034: Domain Names — Concepts and Facilities](https://www.rfc-editor.org/rfc/rfc1034)
- [RFC 1035: Domain Names — Implementation and Specification](https://www.rfc-editor.org/rfc/rfc1035)
- [RFC 2606: Reserved Top Level DNS Names](https://www.rfc-editor.org/rfc/rfc2606)
- [Python: socket.getaddrinfo](https://docs.python.org/3/library/socket.html#socket.getaddrinfo)
