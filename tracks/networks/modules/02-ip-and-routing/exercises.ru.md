---
title: "Упражнения: IP, подсети и маршрутизация"
lang: ru
track: networks
kind: module
doc: exercises
slug: 02-ip-and-routing
part: 1
tags: [networking, ipv4, ipv6, cidr, subnet, routing, nat, arp, icmp]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Упражнения: IP, подсети и маршрутизация

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Сеть и узлы по адресу

**Задача:** для интерфейса `192.168.5.200/27` найди сеть и число адресов для узлов.

**Ожидаемый результат:**

```text
192.168.5.192/27 30
```

<details><summary>Подсказка</summary>

`ipaddress.ip_interface` даёт свойство `network`; узлов на два меньше, чем адресов.

</details>

<details><summary>Решение</summary>

```python
import ipaddress

iface = ipaddress.ip_interface("192.168.5.200/27")
print(iface.network, iface.network.num_addresses - 2)
```

```text
192.168.5.192/27 30
```

`/27` — 32 адреса блоками по 32: 200 попадает в блок, начинающийся с 192.

</details>

## 2. 🟡 Раздать подсети

**Задача:** из блока `10.0.0.0/24` выдели подсети для 10, 100 и 50 узлов. Выделяй от большей к меньшей, чтобы границы были выровнены.

**Ожидаемый результат:**

```text
100 10.0.0.0/25
50 10.0.0.128/26
10 10.0.0.192/28
```

<details><summary>Подсказка</summary>

Префикс — `32 − ⌈log₂(h + 2)⌉`. Следующая подсеть начинается сразу за широковещательным адресом предыдущей.

</details>

<details><summary>Решение</summary>

```python
import ipaddress
import math


def vlsm(block, host_counts):
    """Allocate subnets for the given host counts, largest first, from one block."""
    free = ipaddress.ip_network(block)
    result = {}
    cursor = int(free.network_address)
    for hosts in sorted(host_counts, reverse=True):
        prefix = 32 - math.ceil(math.log2(hosts + 2))
        net = ipaddress.ip_network((cursor, prefix))
        result[hosts] = net
        cursor = int(net.broadcast_address) + 1
    return result


for hosts, net in vlsm("10.0.0.0/24", [10, 100, 50]).items():
    print(hosts, net)
```

```text
100 10.0.0.0/25
50 10.0.0.128/26
10 10.0.0.192/28
```

Сначала самые крупные подсети: каждая следующая начинается на границе, кратной её размеру.

</details>

## 3. 🔴 Таблица маршрутов на префиксном дереве

**Задача:** реализуй `TrieRouter` с методами `add(prefix, hop)` и `lookup(dst)`, находящий самый длинный совпадающий префикс обходом по битам адреса, а не перебором всех маршрутов.

**Ожидаемый результат:**

```text
10.1.2.9 lab
10.1.9.9 office
10.9.9.9 vpn
8.8.8.8 gateway
```

<details><summary>Подсказка</summary>

Каждый бит адреса — шаг по дереву (`"0"` или `"1"`). В узле, где заканчивается префикс, храни следующий узел маршрута. При поиске запоминай последний встреченный.

</details>

<details><summary>Решение</summary>

```python
import ipaddress


class TrieRouter:
    """Longest-prefix match on a binary trie of address bits."""

    def __init__(self):
        self.root = {}

    def add(self, prefix, hop):
        net = ipaddress.ip_network(prefix)
        bits = format(int(net.network_address), "032b")[:net.prefixlen]
        node = self.root
        for b in bits:
            node = node.setdefault(b, {})
        node["hop"] = hop

    def lookup(self, dst):
        bits = format(int(ipaddress.ip_address(dst)), "032b")
        node, best = self.root, self.root.get("hop")
        for b in bits:
            node = node.get(b)
            if node is None:
                break
            best = node.get("hop", best)
        return best


r = TrieRouter()
for p, h in [("0.0.0.0/0", "gateway"), ("10.0.0.0/8", "vpn"), ("10.1.0.0/16", "office"), ("10.1.2.0/24", "lab")]:
    r.add(p, h)
for d in ("10.1.2.9", "10.1.9.9", "10.9.9.9", "8.8.8.8"):
    print(d, r.lookup(d))
```

```text
10.1.2.9 lab
10.1.9.9 office
10.9.9.9 vpn
8.8.8.8 gateway
```

Поиск делает не больше 32 шагов независимо от числа маршрутов — так устроены таблицы реальных маршрутизаторов (в упрощённом виде).

</details>
