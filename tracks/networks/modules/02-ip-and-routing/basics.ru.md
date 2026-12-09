---
title: "IP, подсети и маршрутизация: базовая теория"
lang: ru
track: networks
kind: module
doc: basics
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# IP, подсети и маршрутизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Уровни и модели](../01-layers-and-model/overview.ru.md) · **Время:** ~1,5 ч

## Зачем это нужно

Чтобы понять, почему один сервер доступен, а другой нет, нужно знать, как адрес превращается в маршрут: свой ли это сегмент, куда уходит остальное, кто отвечает.

## Адрес и префикс

IPv4-адрес — четыре байта: `192.168.10.77` — это одно 32-битное число. Префикс `/24` означает «первые 24 бита — номер сети, остальные 8 — номер узла».

```python
import ipaddress

net = ipaddress.ip_network("192.168.10.0/24")
print(net.network_address, net.broadcast_address, net.netmask, net.num_addresses)
print(len(list(net.hosts())), next(net.hosts()))
print(ipaddress.ip_address("192.168.10.77") in net, ipaddress.ip_address("192.168.11.1") in net)
```

```text
192.168.10.0 192.168.10.255 255.255.255.0 256
254 192.168.10.1
True False
```

В сети `/24` 256 адресов; первый (адрес сети) и последний (широковещательный) узлам не выдаются, поэтому узлов 254.

## Подсети

Одну сеть можно разрезать на более мелкие, увеличив префикс, или объединить в более крупную, уменьшив его:

```python
import ipaddress

net = ipaddress.ip_network("10.0.0.0/22")
for s in net.subnets(new_prefix=24):
    print(s)
print(ipaddress.ip_network("10.0.0.0/24").supernet())
iface = ipaddress.ip_interface("172.16.5.130/26")
print(iface.ip, iface.network, iface.network.broadcast_address)
```

```text
10.0.0.0/24
10.0.1.0/24
10.0.2.0/24
10.0.3.0/24
10.0.0.0/23
172.16.5.130 172.16.5.128/26 172.16.5.191
```

Адрес `172.16.5.130/26` лежит в сети `172.16.5.128/26` (64 адреса: от .128 до .191).

## Частные и особые адреса

```python
import ipaddress

print(ipaddress.ip_network("10.0.0.0/8").is_private, ipaddress.ip_address("8.8.8.8").is_private)
print(ipaddress.ip_address("169.254.1.1").is_link_local, ipaddress.ip_address("127.0.0.1").is_loopback)
```

```text
True False
True True
```

Частные диапазоны: `10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`. `127.0.0.0/8` — петля (loopback) на своей машине. `169.254.0.0/16` — адреса, которые узел назначает себе сам, если не получил настройки.

## Таблица маршрутов

Для каждого пакета узел выбирает маршрут из таблицы. Если подходят несколько, побеждает самый длинный префикс:

```python
import ipaddress

ROUTES = [
    ("0.0.0.0/0", "gateway"),
    ("10.0.0.0/8", "vpn"),
    ("10.1.0.0/16", "office"),
    ("10.1.2.0/24", "lab"),
]

def lookup(dst, routes=ROUTES):
    addr = ipaddress.ip_address(dst)
    best = None
    for prefix, hop in routes:
        net = ipaddress.ip_network(prefix)
        if addr in net and (best is None or net.prefixlen > best[0].prefixlen):
            best = (net, hop)
    return best[1]

for d in ("10.1.2.9", "10.1.9.9", "10.9.9.9", "8.8.8.8"):
    print(d, lookup(d))
```

```text
10.1.2.9 lab
10.1.9.9 office
10.9.9.9 vpn
8.8.8.8 gateway
```

Маршрут `0.0.0.0/0` — **маршрут по умолчанию**: подходит всему, но самый «короткий», поэтому используется последним. Его следующий узел — **шлюз по умолчанию** (default gateway).

## ARP, ICMP и TTL

- **ARP** (Address Resolution Protocol) по IP-адресу соседа узнаёт его MAC-адрес: узел спрашивает всех в сети «кто имеет адрес 192.168.1.1?», владелец отвечает.
- **ICMP** (Internet Control Message Protocol) сообщает об ошибках («узел недоступен», «время истекло») и обслуживает `ping` (эхо-запрос и эхо-ответ).
- **TTL** (time to live) — счётчик в IP-заголовке. Каждый маршрутизатор уменьшает его на 1; при нуле пакет отбрасывается, и отправителю уходит ICMP «время истекло». На этом работает `traceroute`: он шлёт пакеты с TTL 1, 2, 3… и по ответам узнаёт путь.

```python
route = ["r1", "r2", "r3", "dest"]

def send(ttl):
    for hop in route:
        ttl -= 1
        if hop == "dest":
            return "reply from dest"
        if ttl == 0:
            return f"time exceeded from {hop}"

for ttl in (1, 2, 3, 4):
    print(ttl, send(ttl))
```

```text
1 time exceeded from r1
2 time exceeded from r2
3 time exceeded from r3
4 reply from dest
```

## Ошибки новичка

- ❌ Считать `/24` «256 узлами» → ✅ 254: адрес сети и широковещательный заняты.
- ❌ Думать, что IP гарантирует доставку → ✅ пакет может исчезнуть; надёжность — задача TCP.
- ❌ Путать адрес сети и адрес узла: `10.0.0.1/24` как сеть — ошибка → ✅ у адреса сети биты узла нулевые.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- Дальше: [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 791: Internet Protocol](https://www.rfc-editor.org/rfc/rfc791)
- [RFC 4632: CIDR](https://www.rfc-editor.org/rfc/rfc4632)
- [RFC 1918: Address Allocation for Private Internets](https://www.rfc-editor.org/rfc/rfc1918)
- [RFC 826: ARP](https://www.rfc-editor.org/rfc/rfc826)
- [RFC 792: ICMP](https://www.rfc-editor.org/rfc/rfc792)
- [Python: модуль ipaddress](https://docs.python.org/3/library/ipaddress.html)
