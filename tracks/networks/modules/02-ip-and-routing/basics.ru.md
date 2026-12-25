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
updated: 2026-12-24
---

# IP, подсети и маршрутизация: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Уровни и модели](../01-layers-and-model/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

[Модуль 01](../01-layers-and-model/basics.ru.md) показал, что IP-адрес — задача сетевого уровня. Здесь разбирается устройство адресов, подсетей и таблицы маршрутов. К концу модуля читатель умеет:

- читать адрес с префиксом (`/24`) и вычислять сеть, широковещательный адрес и число узлов;
- разбивать пул на подсети под заданные размеры;
- предсказывать маршрут по правилу самого длинного префикса;
- объяснить роли ARP, ICMP и TTL.

## Модель: почтовые индексы

IP-адрес устроен как адрес с индексом: старшая часть (**префикс**) — номер сети, младшая — номер узла в ней. Запись `192.168.10.77/24` говорит: первые 24 бита — сеть, остальные 8 — узел. Сеть объединяет узлы, которые общаются напрямую (по канальному уровню); между сетями пакеты передают **маршрутизаторы**. У каждого узла есть **таблица маршрутов**: «для адресов из такой сети отправляй на такой следующий узел». Подходящих строк может быть несколько, побеждает **самый длинный префикс** (наиболее конкретный). Строка `0.0.0.0/0` — **маршрут по умолчанию** на **шлюз** (default gateway). Адреса из частных диапазонов (`10.0.0.0/8`, `172.16.0.0/12`, `192.168.0.0/16`) в интернете не маршрутизируются.

```mermaid
flowchart LR
  H["узел 10.20.0.5"] --> T["таблица маршрутов<br/>самый длинный префикс"]
  T -->|10.20.0.0/16| L["локальная сеть"]
  T -->|10.20.1.0/24| V["VPN к партнёру"]
  T -->|0.0.0.0/0| G["шлюз в интернет"]
```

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

## Подготовка к сценарию

Нужен Python 3.12 или новее; библиотеки не требуются (`ipaddress`, `math`). Запуск: `python app.py`.

## Сценарий: план адресов для компании и подключение партнёра

Компании выделен пул `10.20.0.0/16`. Нужно разбить его на подсети для веб-серверов (500 узлов), приложений (200), баз данных (60) и управления (20) так, чтобы каждая подсеть вместила нужное число узлов и не тратила пул зря. Затем к компании по VPN подключается партнёр с сетью `10.20.1.0/24`; проверяется пересечение адресов и то, куда уйдёт трафик по таблице маршрутов.

`app.py`:

```python
import ipaddress
import math

POOL = ipaddress.ip_network("10.20.0.0/16")
NEEDS = {"web": 500, "app": 200, "db": 60, "mgmt": 20}

def plan(pool, needs):
    """VLSM: largest subnet first, each aligned on its own size."""
    result, cursor = {}, int(pool.network_address)
    for name, hosts in sorted(needs.items(), key=lambda kv: -kv[1]):
        prefix = 32 - math.ceil(math.log2(hosts + 2))     # +2: network and broadcast
        net = ipaddress.ip_network((cursor, prefix))
        result[name] = net
        cursor = int(net.broadcast_address) + 1
    return result

subnets = plan(POOL, NEEDS)
for name, net in subnets.items():
    print(f"{name:5} {str(net):16} usable hosts {net.num_addresses - 2:4} (needed {NEEDS[name]})")

used = sum(n.num_addresses for n in subnets.values())
print("pool used:", f"{used / POOL.num_addresses:.1%}")

# a partner network arrives over a VPN
partner = ipaddress.ip_network("10.20.1.0/24")
clash = [name for name, net in subnets.items() if net.overlaps(partner)]
print("partner", partner, "overlaps with:", clash)

# routing: the longest prefix wins, even when it is a mistake
ROUTES = [("0.0.0.0/0", "internet"), ("10.20.0.0/16", "local"), (str(partner), "vpn")]

def lookup(dst, routes):
    addr = ipaddress.ip_address(dst)
    best = max((ipaddress.ip_network(p) for p, _ in routes if addr in ipaddress.ip_network(p)),
               key=lambda n: n.prefixlen)
    return dict(routes)[str(best)]

web_hosts = ["10.20.0.5", "10.20.1.5"]           # both inside the web subnet 10.20.0.0/23
for h in web_hosts:
    print("web host", h, "->", lookup(h, ROUTES))
print("8.8.8.8 ->", lookup("8.8.8.8", ROUTES))

# the fix: choose a pool that does not clash with the partner
fixed = plan(ipaddress.ip_network("10.30.0.0/16"), NEEDS)
print("clash after moving the pool:", any(n.overlaps(partner) for n in fixed.values()))
```

```text
web   10.20.0.0/23     usable hosts  510 (needed 500)
app   10.20.2.0/24     usable hosts  254 (needed 200)
db    10.20.3.0/26     usable hosts   62 (needed 60)
mgmt  10.20.3.64/27    usable hosts   30 (needed 20)
pool used: 1.3%
partner 10.20.1.0/24 overlaps with: ['web']
web host 10.20.0.5 -> local
web host 10.20.1.5 -> vpn
8.8.8.8 -> internet
clash after moving the pool: False
```

### Разбор

- Размер подсети — наименьшая степень двойки, вмещающая узлы и два служебных адреса: для 500 узлов это 512 адресов, `/23` (510 пригодных); для 200 — `/24`; для 60 — `/26` (62 пригодных); для 20 — `/27`. Подсети выдаются от большей к меньшей и выровнены по своему размеру (адрес сети делится на размер блока), поэтому между ними нет щелей. Использовано 1,3% пула: запас на рост огромен.
- Сеть партнёра `10.20.1.0/24` пересекается с подсетью `web` (`10.20.0.0/23` включает адреса `10.20.0.0–10.20.1.255`). Это не ошибка конфигурации одной из сторон, а конфликт адресов: оба считают эти адреса своими.
- По таблице маршрутов `10.20.0.5` идёт `local`, а `10.20.1.5` — в `vpn`, хотя оба узла из подсети `web`: побеждает самый длинный префикс (`/24` против `/16`). Часть собственных серверов становится недоступной изнутри, а запросы к ним уходят партнёру. Адрес `8.8.8.8` идёт по маршруту по умолчанию (`internet`).
- Исправление — другой пул без пересечения (`10.30.0.0/16`): `clash after moving the pool: False`. Подсети планируют так, чтобы они не пересекались с сетями, к которым будет подключение (VPN, партнёры, облака): переадресация (NAT) решает проблему частично и усложняет диагностику.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| разделить сеть по назначению (веб, БД, управление) | подсети разных размеров (VLSM) | одна плоская сеть |
| внутренние адреса компании | частные диапазоны RFC 1918 | публичные адреса без нужды |
| подключение партнёров, VPN, облаков | непересекающиеся пулы, план заранее | пересекающиеся сети + NAT |
| достучаться до соседа в сети | ARP по MAC | маршрутизатор |
| найти, где обрывается путь | `traceroute` (TTL) и `ping` (ICMP) | перезапуск всего подряд |
| имена вместо адресов | [DNS](../04-dns/overview.ru.md) | адреса в коде |

Сравнение с аналогами: IPv4 даёт 32 бита (около 4,3 млрд адресов), IPv6 — 128 бит и убирает нужду в NAT, но принципы префикса и маршрутов те же. Подсети разных размеров экономят адреса, но усложняют план; одинаковые (например, `/24` везде) проще, но тратят пул. Статические маршруты хороши для малых сетей, динамические протоколы (BGP, OSPF) — для больших. Адресацию внутри кластера и контейнеров разбирают в [Kubernetes](../../../kubernetes/overview.ru.md) и [Docker](../../../docker/overview.ru.md).

## Попробуйте сами

1. Добавьте в `NEEDS` подсеть `analytics` на 1000 узлов. Что произойдёт с планом?
2. Измените потребность `db` на 63 узла. Какой префикс получится?
3. Добавьте маршрут `("10.20.1.0/25", "dmz")`. Куда пойдёт `10.20.1.5`?

<details>
<summary>Ответы</summary>

1. `analytics` получит `10.20.0.0/22` (1022 пригодных), остальные сдвинутся: `web` — `10.20.4.0/23`, `app` — `10.20.6.0/24`, `db` — `10.20.7.0/26`, `mgmt` — `10.20.7.64/27`. Теперь партнёр `10.20.1.0/24` пересекается уже с `analytics`: порядок выделения меняет, кто конфликтует.
2. `/25` (126 пригодных): 63 + 2 = 65 адресов не умещается в 64, нужно 128. Граница степени двойки даёт скачок в размере подсети.
3. В `dmz`: префикс `/25` длиннее `/24`, поэтому побеждает более конкретный маршрут. Такие «дыры» в больших маршрутах удобны для исключений, но их легко создать по ошибке.

</details>

## Итоги

- Адрес с префиксом делится на сеть и узел; `/24` даёт 254 узла (два адреса служебные).
- Подсети выделяют от большей к меньшей и выравнивают по размеру.
- Маршрут выбирает самый длинный подходящий префикс; `0.0.0.0/0` — маршрут по умолчанию.
- Пересекающиеся сети ломают маршрутизацию: их проверяют до подключения.
- ARP находит MAC соседа, ICMP сообщает об ошибках, TTL защищает от петель и лежит в основе `traceroute`.

**Дальше:** как данные доставляются надёжно поверх ненадёжного IP — в [модуле 03](../03-tcp-and-udp/basics.ru.md).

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
