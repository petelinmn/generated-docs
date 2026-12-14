---
title: "DNS"
lang: ru
track: networks
kind: module
doc: overview
slug: 04-dns
part: 1
levels: [1, 2, 3, 4]
tags: [networking, dns, resolver, ttl, caching, recursion, record-types]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# DNS

🌐 **Русский** · [English](overview.en.md)

## Коротко

**DNS** (Domain Name System) переводит имена вроде `www.example.com` в IP-адреса и хранит другие данные о доменах (почтовые серверы, текстовые метки). Это распределённая иерархическая база: корень, домены верхнего уровня, серверы владельцев доменов. Клиент обычно спрашивает не сам, а **рекурсивный резолвер**, который обходит иерархию и **кеширует** ответы на время, заданное в записи (TTL).

## Ключевые идеи

- Имя читается справа налево: `www.example.com.` — корень, затем `com`, затем `example`, затем `www`.
- Три роли серверов: корневые, серверы доменов верхнего уровня (TLD) и **авторитетные** серверы владельца зоны.
- Основные записи: `A` (IPv4), `AAAA` (IPv6), `CNAME` (псевдоним), `MX` (почта), `NS` (серверы зоны), `TXT` (текст).
- Ответ кешируется на **TTL** секунд; поэтому изменения доменов распространяются не мгновенно.
- Запросы идут по **UDP** (порт 53); большие ответы и некоторые операции — по TCP.
- Ответ «такого имени нет» (**NXDOMAIN**) тоже кешируется.
- Приложение обычно вызывает системный резолвер (`getaddrinfo`), а не говорит с DNS само.

## Минимальный пример

```python
import socket

print(socket.getaddrinfo("localhost", 80, socket.AF_INET, socket.SOCK_STREAM)[0][4])
try:
    socket.getaddrinfo("name.invalid", 80)
except socket.gaierror as e:
    print(type(e).__name__)
```

```text
('127.0.0.1', 80)
gaierror
```

## Когда применять, а когда нет

- ✅ Имена вместо адресов, смена серверов без смены имени, балансировка по нескольким адресам.
- ❌ DNS не гарантирует мгновенного обновления и не шифрует запросы по умолчанию; не годится как единственный механизм быстрого переключения при отказах.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | иерархия, записи, сообщение DNS, кеш и TTL, рекурсия |
| [2. Продвинутая теория](advanced.ru.md) | мини-сервер на сокетах, негативное кеширование, TCP и EDNS, стратегия TTL, обратные запросы |
| [3. Экспертная теория](expert.ru.md) | форматы, коды ответов, сжатие имён, DNSSEC, DoT и DoH, подвохи |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | не создан — `/learn networks 04-dns level 5` |
| 6. Тесты | не создан — `/learn networks 04-dns level 6` |

## Связанные материалы

- Пререквизиты: [IP и маршрутизация](../02-ip-and-routing/overview.ru.md), [TCP и UDP](../03-tcp-and-udp/overview.ru.md)
- Дальше: [HTTP](../05-http/overview.ru.md) и [TLS](../06-tls/overview.ru.md) (см. дорожную карту [трека](../../overview.ru.md))
- В других треках: [Linux](../../../linux/overview.ru.md), [Kubernetes](../../../kubernetes/overview.ru.md) (DNS кластера), [system design](../../../system-design/overview.ru.md)
- Безопасность приложений: [SSRF](../../../application-security/modules/06-ssrf/overview.ru.md)
