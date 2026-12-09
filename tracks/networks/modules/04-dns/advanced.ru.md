---
title: "DNS: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 04-dns
part: 1
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# DNS: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Мини-сервер DNS на сокетах

Протокол простой настолько, что авторитетный сервер умещается в несколько строк. Этот сервер на loopback отвечает на запросы A-записей из словаря и возвращает код 3 (NXDOMAIN) для неизвестных имён; клиент вручную собирает запрос:

```python
import socket
import struct
import threading

ZONE = {"www.example.test": ("203.0.113.7", 300), "api.example.test": ("203.0.113.8", 60)}


def qname(msg):
    """Read the question name (queries carry no compression pointers)."""
    pos, labels = 12, []
    while msg[pos]:
        n = msg[pos]
        labels.append(msg[pos + 1:pos + 1 + n].decode())
        pos += 1 + n
    return ".".join(labels)


def serve(sock, seen):
    while True:
        data, addr = sock.recvfrom(512)
        if data == b"stop":
            return
        ident = data[:2]
        name = qname(data)
        seen.append(name)
        record = ZONE.get(name)
        question = data[12:]
        if record is None:                                   # NXDOMAIN: response code 3
            sock.sendto(ident + struct.pack("!HHHHH", 0x8183, 1, 0, 0, 0) + question, addr)
        else:
            ip, ttl = record
            sock.sendto(ident + struct.pack("!HHHHH", 0x8180, 1, 1, 0, 0) + question
                        + b"\xc0\x0c" + struct.pack("!HHIH", 1, 1, ttl, 4)
                        + bytes(int(x) for x in ip.split(".")), addr)


def query(name, addr):
    q = struct.pack("!HHHHHH", 0xABCD, 0x0100, 1, 0, 0, 0)
    q += b"".join(bytes([len(p)]) + p.encode() for p in name.split(".")) + b"\x00" + struct.pack("!HH", 1, 1)
    c = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
    c.settimeout(2)
    c.sendto(q, addr)
    resp = c.recvfrom(512)[0]
    rcode = struct.unpack("!H", resp[2:4])[0] & 0xF
    answer_count = struct.unpack("!H", resp[6:8])[0]
    ip = ".".join(str(b) for b in resp[-4:]) if answer_count else None
    return rcode, ip


sock = socket.socket(socket.AF_INET, socket.SOCK_DGRAM)
sock.bind(("127.0.0.1", 0))
seen = []
t = threading.Thread(target=serve, args=(sock, seen))
t.start()
print(query("www.example.test", sock.getsockname()))
print(query("nope.example.test", sock.getsockname()))
socket.socket(socket.AF_INET, socket.SOCK_DGRAM).sendto(b"stop", sock.getsockname())
t.join()
print(seen)
```

```text
(0, '203.0.113.7')
(3, None)
['www.example.test', 'nope.example.test']
```

Две вещи стоит заметить. Во-первых, ответ повторяет вопрос и ссылается на имя из него указателем `c0 0c` («имя по смещению 12»), чтобы не дублировать байты (сжатие имён, [экспертная теория](expert.ru.md)). Во-вторых, всё это — один UDP-пакет в каждую сторону.

## Негативное кеширование

Резолвер кеширует и **отрицательные** ответы: NXDOMAIN запоминается на время, указанное в записи SOA зоны (RFC 2308). Поэтому только что созданная запись может быть «невидима» у клиентов, которые недавно спрашивали несуществующее имя. Чтобы не ждать, заранее создавай записи до того, как на них начнут ссылаться.

## TCP и EDNS

Классический ответ DNS по UDP ограничен 512 байтами. Если ответ больше, сервер ставит бит **TC** (truncated), и клиент повторяет запрос по TCP. Расширение **EDNS(0)** (RFC 6891) позволяет клиенту объявить больший размер UDP-ответа; чтобы избежать фрагментации IP, его обычно ограничивают значениями около 1232 байт. TCP нужен также для переноса зон между серверами и, в современных реализациях, для DNS поверх TLS.

## Стратегия TTL

- **Длинный TTL** (часы, сутки) снижает нагрузку на авторитетные серверы и ускоряет разрешение, но замедляет смену адресов.
- **Короткий TTL** (секунды, минуты) позволяет быстро переключать трафик, но увеличивает число запросов.
- Перед плановой миграцией заранее (на время не менее прежнего TTL) снижают TTL, затем меняют запись, затем возвращают большое значение.
- Некоторые клиенты и приложения (JVM, браузеры, собственные кеши) держат адреса дольше TTL: не стоит рассчитывать на мгновенное переключение через DNS.

## Балансировка и CNAME

- Несколько `A`-записей для одного имени дают **DNS round robin**: резолверы возвращают адреса в разном порядке. Это грубая балансировка: DNS не знает, жив ли сервер.
- `CNAME` указывает имя на другое имя; в корне зоны (`example.com`) CNAME нельзя, потому что там обязаны быть другие записи (SOA, NS). Для этого есть провайдерские обходы вроде ALIAS или ANAME.
- Цепочка `CNAME` увеличивает число запросов; её стараются держать короткой.

## Обратные запросы

Чтобы по адресу узнать имя, используют запись `PTR` в специальной зоне: адрес записывают в обратном порядке и добавляют `in-addr.arpa`.

```python
def reverse_name(ip):
    return ".".join(reversed(ip.split("."))) + ".in-addr.arpa"

print(reverse_name("203.0.113.7"))
```

```text
7.113.0.203.in-addr.arpa
```

Обратные записи нужны, например, почтовым серверам для проверки отправителя и журналам для читаемых имён.

## Лучшие практики

- Меняй TTL заранее, а не в момент переключения.
- Держи минимум два авторитетных сервера в разных сетях.
- Не используй DNS как единственную проверку живости: для этого есть проверки состояния на балансировщике.
- Проверяй результат разными резолверами, а не только локальным кешем.

## Частые ошибки

- ❌ Ставить CNAME в корне домена → ✅ использовать A/AAAA или ALIAS у провайдера.
- ❌ Ждать, что после смены записи все увидят новый адрес сразу → ✅ учитывать TTL и негативный кеш.
- ❌ Забывать про IPv6: есть `AAAA` с неверным адресом, а `A` правильный → ✅ следить за обоими типами.

## Сравнение с другими треками

- В [Kubernetes](../../../kubernetes/overview.ru.md) внутренний DNS кластера даёт имена сервисам и подам; правила поиска (`search`, `ndots`) влияют на число лишних запросов.
- В [Linux](../../../linux/overview.ru.md) настройки резолвера хранятся в `/etc/resolv.conf`, статические имена — в `/etc/hosts`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 2308: Negative Caching of DNS Queries](https://www.rfc-editor.org/rfc/rfc2308)
- [RFC 6891: Extension Mechanisms for DNS (EDNS(0))](https://www.rfc-editor.org/rfc/rfc6891)
- [RFC 1035: Domain Names — Implementation and Specification](https://www.rfc-editor.org/rfc/rfc1035)
- [RFC 1912: Common DNS Operational and Configuration Errors](https://www.rfc-editor.org/rfc/rfc1912)
