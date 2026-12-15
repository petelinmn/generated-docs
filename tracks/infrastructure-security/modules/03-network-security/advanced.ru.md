---
title: "Сетевая безопасность: продвинутая теория"
lang: ru
track: infrastructure-security
kind: module
doc: advanced
slug: 03-network-security
part: 1
tags: [network-segmentation, firewall, vpn, wireguard, zero-trust-network, cidr, default-deny, bastion, x25519]
versions: "Python 3.14, cryptography 51, WireGuard (протокол / protocol)"
status: draft
updated: 2026-12-15
---

# Сетевая безопасность: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Состояния и порядок правил

Межсетевой экран с отслеживанием состояния (stateful) пропускает ответы на разрешённые соединения автоматически; без отслеживания (stateless) нужны правила в обе стороны. В модели выше порядок важен: первое совпадение побеждает, поэтому конкретные запреты ставят раньше общих разрешений.

## Маршрутизация в WireGuard

Параметр `AllowedIPs` пира одновременно фильтр входящих адресов и таблица исходящих маршрутов: выбирается наиболее длинный префикс. Проверено на модели:

```python
peers = {"10.8.0.2/32": "alice", "10.8.0.0/24": "office", "0.0.0.0/0": "gateway"}
def route(ip):
    a = ipaddress.ip_address(ip)
    best = max((ipaddress.ip_network(k) for k in peers if a in ipaddress.ip_network(k)), key=lambda n: n.prefixlen)
    return peers[str(best)]
```

```text
10.8.0.2 -> alice
10.8.0.9 -> office
8.8.8.8 -> gateway
```

`10.8.0.2` попадает на `/32` (alice), а не на `/24` — самый длинный префикс побеждает; всё остальное уходит на шлюз.

## Сетевые политики вне хоста

В облаке и Kubernetes зоны задают группы безопасности и сетевые политики ([Kubernetes](../06-kubernetes-security/overview.ru.md), [облако](../07-cloud-security/overview.ru.md)); принцип тот же: запрет по умолчанию, явные потоки.

## DNS, исходящий трафик и обнаружение

- Контролируйте DNS: аномальные запросы выдают туннелирование данных.
- Исходящий трафик через прокси или с белым списком адресов.
- Журналы соединений между зонами нужны для обнаружения ([обнаружение](../11-detection-and-monitoring/overview.ru.md)).

## Zero trust для сетей

Сетевое расположение не даёт доверия: каждый запрос аутентифицируют и авторизуют, трафик шифруют даже внутри (mTLS, [PKI](../13-pki-operations/overview.ru.md)). Сегментация остаётся: она ограничивает ущерб, когда аутентификацию обошли.

## Ошибки

- Правило «любой → любой» «временно».
- Общий плоский диапазон для всех сред (разработка и production).
- Порт управления в интернете.
- Забытые правила: ревизия правил раз в квартал.

## Связанные материалы

- [Базовая теория](basics.ru.md), [экспертная](expert.ru.md).

## Источники

- [WireGuard: Quick Start](https://www.wireguard.com/quickstart/)
- [WireGuard: Protocol & Cryptography](https://www.wireguard.com/protocol/)
- [Python: ipaddress](https://docs.python.org/3/library/ipaddress.html)
- [NIST SP 800-207: Zero Trust Architecture](https://csrc.nist.gov/pubs/sp/800/207/final)
- [nftables wiki](https://wiki.nftables.org/wiki-nftables/index.php/Main_Page)
