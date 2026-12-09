---
title: "IP, подсети и маршрутизация: продвинутая теория"
lang: ru
track: networks
kind: module
doc: advanced
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# IP, подсети и маршрутизация: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Планирование подсетей

Сеть делят по числу узлов. Для `h` узлов нужен префикс `32 − ⌈log₂(h + 2)⌉` (два адреса — сеть и широковещательный). Если нужны подсети разных размеров (**VLSM**, variable-length subnet masks), сначала выделяют самые большие: так границы остаются выровненными.

```python
import ipaddress
import math

nets = [ipaddress.ip_network(x) for x in ("192.168.0.0/24", "192.168.1.0/24", "192.168.2.0/24", "192.168.3.0/24")]
print(list(ipaddress.collapse_addresses(nets)))
print([32 - math.ceil(math.log2(h + 2)) for h in (100, 50, 10)])
print(ipaddress.ip_network("10.0.0.0/24").overlaps(ipaddress.ip_network("10.0.0.128/25")))
```

```text
[IPv4Network('192.168.0.0/22')]
[25, 26, 28]
True
```

Четыре смежные `/24` сворачиваются в одну `/22` (**суммирование маршрутов**, route summarization): так таблицы маршрутов остаются короткими. Пересекающиеся диапазоны (`overlaps`) — частая причина проблем при объединении сетей и VPN.

## IPv6

IPv6 использует 128 бит. Запись сокращают: ведущие нули в группах убирают, одну последовательность нулевых групп заменяют на `::`.

```python
import ipaddress

a = ipaddress.ip_address("2001:db8::1")
print(a.exploded, a.version)
print(ipaddress.ip_network("2001:db8:abcd:12::/64").num_addresses)
print(ipaddress.ip_address("::ffff:192.0.2.1").ipv4_mapped)
```

```text
2001:0db8:0000:0000:0000:0000:0000:0001 6
18446744073709551616
192.0.2.1
```

- Стандартная подсеть — `/64`: 2⁶⁴ адресов на сегмент, поэтому о нехватке адресов речь не идёт.
- Широковещания нет: вместо него многоадресная рассылка (multicast).
- Вместо ARP работает **NDP** (Neighbor Discovery Protocol) поверх ICMPv6.
- Узел обычно имеет несколько адресов: link-local (`fe80::/10`) и глобальный.
- Адрес вида `::ffff:192.0.2.1` — IPv4-адрес, отображённый в IPv6 (так программы с сокетом IPv6 видят IPv4-клиентов).

Подробные диапазоны — в [экспертной теории](expert.ru.md).

## NAT

**NAT** (network address translation) подменяет адрес и порт пакетов на границе сети. Самая частая форма — **PAT** (port address translation, он же masquerade): много частных адресов делят один публичный, различаясь по порту.

```python
class Nat:
    """Source NAT: maps (private ip, port) to (public ip, public port)."""
    def __init__(self, public_ip, first_port=40000):
        self.public_ip, self.next_port = public_ip, first_port
        self.out, self.back = {}, {}

    def outbound(self, src_ip, src_port):
        key = (src_ip, src_port)
        if key not in self.out:
            self.out[key] = (self.public_ip, self.next_port)
            self.back[self.next_port] = key
            self.next_port += 1
        return self.out[key]

    def inbound(self, dst_port):
        return self.back.get(dst_port)       # None: no mapping, packet is dropped

nat = Nat("203.0.113.5")
print(nat.outbound("192.168.1.10", 51000))
print(nat.outbound("192.168.1.11", 51000))
print(nat.outbound("192.168.1.10", 51000))
print(nat.inbound(40001), nat.inbound(45555))
```

```text
('203.0.113.5', 40000)
('203.0.113.5', 40001)
('203.0.113.5', 40000)
('192.168.1.11', 51000) None
```

Одинаковые порты двух машин (51000) получили разные внешние порты. Входящий пакет без записи в таблице отбрасывается — поэтому из интернета нельзя просто так подключиться к машине за NAT (нужны проброс портов или обход NAT). NAT ломает сквозную адресацию; IPv6 создан, чтобы NAT не требовался.

## Фрагментация и PMTUD

Если пакет не помещается в MTU канала, IPv4 может его фрагментировать. Размер данных в фрагменте (кроме последнего) кратен 8 байтам. Для 4000 байт данных при MTU 1500:

```python
payload, mtu = 4000, 1500
per = (mtu - 20) // 8 * 8          # data per fragment, multiple of 8
off, frags = 0, []
while off < payload:
    n = min(per, payload - off)
    frags.append((off, n, off + n < payload))   # (offset, size, more fragments)
    off += n
print(per, frags)
```

```text
1480 [(0, 1480, True), (1480, 1480, True), (2960, 1040, False)]
```

Потеря одного фрагмента ведёт к потере всего пакета, а межсетевые экраны часто блокируют фрагменты. Поэтому применяют **Path MTU Discovery** (PMTUD): отправитель ставит бит DF («не фрагментировать»), а маршрутизатор с меньшим MTU возвращает ICMP «Fragmentation needed» с допустимым размером. Если ICMP фильтруется, соединение «зависает» на больших пакетах — классическая проблема «ping проходит, а страница не грузится». Для IPv6 маршрутизаторы вообще не фрагментируют: только отправитель.

## Маршрутизация

- **Статические маршруты** задаёт администратор.
- **Динамические** протоколы обмениваются информацией: внутри организации (IGP) — **OSPF**, **IS-IS**; между организациями (автономными системами, AS) — **BGP**.
- BGP обменивается маршрутами к префиксам, выбирая путь по политикам и длине пути между AS (AS path).
- Узел-хост обычно имеет таблицу из двух-трёх записей: своя сеть, шлюз по умолчанию, петля.

## Лучшие практики

- Планируй адреса с запасом и без пересечений: частные диапазоны разных площадок и VPN не должны совпадать.
- Не фильтруй ICMP целиком: без «Fragmentation needed» ломается PMTUD.
- Для новых систем закладывай IPv6; не рассчитывай на сквозную адресацию IPv4.

## Частые ошибки

- ❌ Блокировать весь ICMP «для безопасности» → ✅ разрешить типы, нужные для PMTUD и диагностики.
- ❌ Выбрать для VPN диапазон `192.168.0.0/24`, как у домашних сетей → ✅ редкий диапазон из `10.0.0.0/8` или `172.16.0.0/12`.
- ❌ Раздавать IPv6-сети мельче `/64` → ✅ `/64` — стандарт для сегмента (автонастройка адресов на нём рассчитана).

## Сравнение с другими треками

- В [Kubernetes](../../../kubernetes/overview.ru.md) у каждого пода свой IP, а сервисы и CIDR-диапазоны подов и сервисов не должны пересекаться с внешними сетями.
- В [Linux](../../../linux/overview.ru.md) таблицу маршрутов смотрят командой `ip route`, соседей — `ip neigh`.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная теория](expert.ru.md)
- [Уровни и модели](../01-layers-and-model/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)

## Источники

- [RFC 8200: IPv6](https://www.rfc-editor.org/rfc/rfc8200)
- [RFC 4861: Neighbor Discovery for IPv6](https://www.rfc-editor.org/rfc/rfc4861)
- [RFC 4271: BGP-4](https://www.rfc-editor.org/rfc/rfc4271)
- [RFC 1191: Path MTU Discovery](https://www.rfc-editor.org/rfc/rfc1191)
- [RFC 3022: Traditional IP NAT](https://www.rfc-editor.org/rfc/rfc3022)
