---
title: "Компьютерные сети"
lang: ru
track: networks
kind: track
doc: overview
slug: networks
tags: [computer-science, networking, tcp, http]
versions: "Python 3.12+"
default_level: 4
status: draft
updated: 2026-12-30
---

# Компьютерные сети

🌐 **Русский** · [English](overview.en.md)

## Коротко

Компьютерные сети — это набор протоколов, по которым программы на разных машинах обмениваются данными через ненадёжную среду. Протоколы сложены в уровни: каждый решает свою задачу и опирается на нижний. Трек идёт от адресов и пакетов к TCP, DNS, TLS и HTTP и учит искать, на каком уровне сломалось.

**Пререквизиты:** базовое программирование и командная строка.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Язык примеров | Python 3.12+ |
| Менеджер проектов | [uv](https://docs.astral.sh/uv/) |
| Код модуля | `code/`: `examples/exNN_name.py`, `solutions/`, `tests/test_*.py` |
| Запустить все тесты модуля | `uv run pytest` в `code/` |
| Запустить один пример | `uv run python examples/ex01_name.py` |

## Дорожная карта

Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Уровни и модели](modules/01-layers-and-model/overview.ru.md) — OSI и TCP/IP, инкапсуляция, задержка и пропускная способность
- [02 · IP, подсети и маршрутизация](modules/02-ip-and-routing/overview.ru.md) — IPv4 и IPv6, CIDR, NAT, ARP, ICMP, BGP обзорно
- [03 · TCP и UDP](modules/03-tcp-and-udp/overview.ru.md) — порты, рукопожатие, надёжность, окна, состояния соединения
- [04 · DNS](modules/04-dns/overview.ru.md) — иерархия, типы записей, рекурсия, TTL и кеширование
- [05 · HTTP](modules/05-http/overview.ru.md) — методы, статусы, заголовки, кеширование, cookies, CORS

### Часть 2. Продвинутые темы

- [06 · TLS и сертификаты](modules/06-tls/overview.ru.md) — симметричное и асимметричное шифрование, цепочка доверия, TLS 1.3, mTLS
- [07 · HTTP/2, HTTP/3 и QUIC](modules/07-http2-http3/overview.ru.md) — мультиплексирование, head-of-line blocking, 0-RTT
- [08 · Программирование сокетов](modules/08-sockets/overview.ru.md) — клиент и сервер, границы сообщений, таймауты, мультиплексирование
- [09 · Обмен в реальном времени и RPC](modules/09-realtime-and-rpc/overview.ru.md) — WebSocket, Server-Sent Events, gRPC

### Часть 3. Темы для опытных

- [10 · Управление перегрузкой](modules/10-congestion-control/overview.ru.md) — slow start, CUBIC, BBR, bufferbloat
- [11 · Балансировка, прокси и CDN](modules/11-load-balancing-and-cdn/overview.ru.md) — L4 и L7, обратный прокси, anycast
- [12 · Диагностика и сетевая безопасность](modules/12-troubleshooting-and-security/overview.ru.md) — ping, traceroute, tcpdump, Wireshark, межсетевые экраны, VPN, типовые атаки

## Связанные треки

- [Архитектура и system design](../system-design/overview.ru.md) — балансировка, кеширование и надёжность на уровне системы
- [Linux](../linux/overview.ru.md) — сетевые инструменты и настройка
- [Kubernetes](../kubernetes/overview.ru.md) — сеть кластера строится на тех же протоколах
- [TLS на практике](../cryptography/modules/09-tls/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Unity](../unity/overview.ru.md)
- [Веб-платформа](../web-platform/overview.ru.md) — что браузер делает с полученными по HTTP файлами

## Источники

- [RFC 9293: TCP](https://www.rfc-editor.org/rfc/rfc9293)
- [RFC 9110: HTTP Semantics](https://www.rfc-editor.org/rfc/rfc9110)
- [RFC 8446: TLS 1.3](https://www.rfc-editor.org/rfc/rfc8446)
- [RFC 1034: DNS concepts](https://www.rfc-editor.org/rfc/rfc1034)
