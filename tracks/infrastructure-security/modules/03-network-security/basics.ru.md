---
title: "Сетевая безопасность: базовая теория"
lang: ru
track: infrastructure-security
kind: module
doc: basics
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
versions: "Python 3.14, cryptography 51, WireGuard (протокол / protocol)"
status: draft
updated: 2026-12-15
---

# Сетевая безопасность: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы безопасности инфраструктуры](../01-fundamentals/basics.ru.md), [сети](../../../networks/overview.ru.md) · **Время:** ~2 ч

Код ниже проверен запуском (Python 3.14, `ipaddress` и `cryptography`); вывод скопирован из запуска.

## Сегментация

Сегмент — группа узлов с общим уровнем доверия и общими правилами. Диапазон адресов в нотации CIDR делят на подсети по зонам.

```python
import ipaddress, base64
from cryptography.hazmat.primitives.asymmetric.x25519 import X25519PrivateKey
from cryptography.hazmat.primitives import serialization

# --- segmentation: split a /22 into zones ---
vpc = ipaddress.ip_network("10.20.0.0/22")
zones = dict(zip(["web", "app", "data", "mgmt"], vpc.subnets(new_prefix=24)))
for n, s in zones.items():
    print(n, s, s.num_addresses - 2, "hosts")
print("overlap web/app:", zones["web"].overlaps(zones["app"]))
print("10.20.1.7 in:", [n for n, s in zones.items() if ipaddress.ip_address("10.20.1.7") in s])
```

```text
web 10.20.0.0/24 254 hosts
app 10.20.1.0/24 254 hosts
data 10.20.2.0/24 254 hosts
mgmt 10.20.3.0/24 254 hosts
overlap web/app: False
10.20.1.7 in: ['app']
```

Зоны не пересекаются, а по адресу всегда понятно, какой это сегмент.

## Правила «запретить по умолчанию»

Правила проверяются по порядку; нет совпадения — трафик запрещён. Разрешены только нужные потоки: из интернета на web (443), web → app (8080), app → data (5432), mgmt → всё по SSH.

```python
RULES = [
    ("allow", "any", "web", 443),
    ("allow", "web", "app", 8080),
    ("allow", "app", "data", 5432),
    ("allow", "mgmt", "any", 22),
]

def zone_of(ip):
    a = ipaddress.ip_address(ip)
    for n, s in zones.items():
        if a in s:
            return n
    return "internet"

def decide(src, dst, port):
    zs, zd = zone_of(src), zone_of(dst)
    for act, rs, rd, rp in RULES:
        if rs in ("any", zs) and rd in ("any", zd) and rp == port:
            return act
    return "deny"

for t in [("198.51.100.9", "10.20.0.5", 443), ("10.20.0.5", "10.20.1.5", 8080),
          ("10.20.0.5", "10.20.2.5", 5432), ("10.20.1.5", "10.20.2.5", 5432),
          ("198.51.100.9", "10.20.2.5", 5432), ("10.20.3.5", "10.20.2.5", 22)]:
    print(t, "->", decide(*t))
```

```text
('198.51.100.9', '10.20.0.5', 443) -> allow
('10.20.0.5', '10.20.1.5', 8080) -> allow
('10.20.0.5', '10.20.2.5', 5432) -> deny
('10.20.1.5', '10.20.2.5', 5432) -> allow
('198.51.100.9', '10.20.2.5', 5432) -> deny
('10.20.3.5', '10.20.2.5', 22) -> allow
```

Прямой путь web → data (5432) запрещён, хотя оба узла «внутри»: взлом web-узла не даёт доступа к базе напрямую. Это и есть цель сегментации.

## VPN и бастион

VPN создаёт зашифрованный туннель, и люди обращаются к внутренним ресурсам как из сети. WireGuard использует ключи Curve25519: закрытый и открытый по 32 байта, в тексте — Base64 по 44 символа.

```python
priv = X25519PrivateKey.generate()
pb = priv.private_bytes(serialization.Encoding.Raw, serialization.PrivateFormat.Raw, serialization.NoEncryption())
pub = priv.public_key().public_bytes(serialization.Encoding.Raw, serialization.PublicFormat.Raw)
print("private b64 length:", len(base64.b64encode(pb)), "| public b64 length:", len(base64.b64encode(pub)))
other = X25519PrivateKey.generate()
s1 = priv.exchange(other.public_key()); s2 = other.exchange(priv.public_key())
print("shared secret equal:", s1 == s2, "| bytes:", len(s1))
```

```text
private b64 length: 44 | public b64 length: 44
shared secret equal: True | bytes: 32
```

Обе стороны получают одинаковый общий секрет из своего закрытого и чужого открытого ключа.

**Бастион** — узел-вход в управляющую зону: единственное место с доступом по SSH снаружи, там усиленная защита и подробный журнал.

> ⚠️ Проверить: настройка самого WireGuard (`wg`, `wg-quick`, интерфейс `wg0`) и правил `nftables`/`ufw` не запускалась: в тестовой среде нет `wg` и прав на сетевые интерфейсы. Формат файла конфигурации сверьте с документацией WireGuard (`wg(8)`, `wg-quick(8)`). Проверена только модель: формат ключей и выбор маршрута.

## Не только входящий трафик

Ограничивайте исходящие соединения: серверу баз данных обычно не нужен доступ в интернет. Это мешает вывозу данных и связи вредоносной программы с управляющим сервером.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- [WireGuard: Quick Start](https://www.wireguard.com/quickstart/)
- [WireGuard: Protocol & Cryptography](https://www.wireguard.com/protocol/)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
