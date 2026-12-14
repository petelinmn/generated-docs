---
title: "Балансировка, прокси и CDN"
lang: ru
track: networks
kind: module
doc: overview
slug: 11-load-balancing-and-cdn
part: 3
levels: [1, 2, 3, 4]
tags: [networking, load-balancing, reverse-proxy, cdn, anycast, consistent-hashing, health-checks, l4-l7, caching]
versions: "Python 3.12+"
status: draft
updated: 2026-12-09
---

# Балансировка, прокси и CDN

🌐 **Русский** · [English](overview.en.md)

## Коротко

Один сервер не выдерживает нагрузку и не переживает собственный отказ, поэтому перед группой серверов ставят **балансировщик нагрузки** (load balancer): он принимает соединения и распределяет их по серверам, проверяя их состояние. Балансировщик может работать на уровне **TCP** (L4: видит адреса и порты, байты не разбирает) или **HTTP** (L7: читает запрос, может маршрутизировать по пути и заголовкам). **Обратный прокси** (reverse proxy) — сервер, который стоит перед приложением и от его имени отвечает клиентам: терминирует [TLS](../06-tls/overview.ru.md), кэширует, сжимает, балансирует. **CDN** (content delivery network) — множество таких прокси по всему миру, ближе к пользователям; запросы к ним направляет DNS или **anycast**.

## Ключевые идеи

- Алгоритмы распределения: по кругу, взвешенный, по наименьшему числу соединений, по хэшу адреса или ключа; для кэшей и шардов важен **консистентный хэш**.
- Балансировщик ведёт **проверки здоровья** и выводит неисправные серверы из пула; перед обновлением сервер «сливают» (connection draining).
- L4-балансировщик быстрее и универсальнее (любой протокол поверх TCP), L7 умнее: маршрутизация по пути, заголовки, повторные попытки, терминация TLS.
- Прокси скрывает адрес клиента, поэтому он передаёт его в заголовке `X-Forwarded-For` (или `Forwarded`), и доверять этому заголовку можно только от своих прокси.
- CDN кэширует ответы на границе сети: меньше задержка и нагрузка на источник; ключ кэша и `Cache-Control` управляют поведением.
- Anycast: один IP-адрес анонсируется из многих мест, а маршрутизаторы направляют клиента к ближайшему.
- Балансировщик сам не должен быть единой точкой отказа: его дублируют.

## Минимальный пример

Три алгоритма распределения на трёх серверах:

```python
import hashlib
from collections import Counter
from itertools import cycle

servers = ["a", "b", "c"]

# round robin: take servers in turn
rr = cycle(servers)
print(Counter(next(rr) for _ in range(9)))

# weighted round robin: a server with weight 3 gets three turns for one of the others
weighted = cycle([s for s, w in {"a": 3, "b": 1, "c": 1}.items() for _ in range(w)])
print(Counter(next(weighted) for _ in range(10)))

# least connections: send the request to the server with the fewest active requests
active = {"a": 5, "b": 2, "c": 7}
print(min(active, key=active.get))

# IP hash: the same client address always lands on the same server (while the pool is unchanged)
def by_ip(ip):
    return servers[int(hashlib.sha256(ip.encode()).hexdigest(), 16) % len(servers)]


print(by_ip("203.0.113.7") == by_ip("203.0.113.7"), by_ip("203.0.113.7") in servers)
```

```text
Counter({'a': 3, 'b': 3, 'c': 3})
Counter({'a': 6, 'b': 2, 'c': 2})
b
True True
```

## Когда использовать и когда нет

- ✅ Несколько экземпляров сервиса, требования к доступности, плавные обновления.
- ✅ CDN для статики, медиа и кэшируемых API при географически распределённых пользователях.
- ❌ Для одного небольшого сервиса без требований к отказоустойчивости балансировщик добавляет лишнее звено.
- ❌ Не кэшируйте в CDN персональные ответы без правильного ключа кэша и `Vary`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | зачем нужна балансировка, алгоритмы, проверки здоровья, L4 и L7 |
| [2. Продвинутая теория](advanced.ru.md) | обратный прокси, консистентный хэш, CDN и кэш, anycast, `X-Forwarded-For`, отказоустойчивость |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи (поддельный заголовок, лавина запросов, слив соединений), вопросы с собеседований |
| 4. Самопроверка | [квиз](quiz.ru.md), [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не сгенерированы — `/learn networks 11-load-balancing-and-cdn level 5` |
| 6. Тесты | пока не сгенерированы — `/learn networks 11-load-balancing-and-cdn level 6` |

## Связанные материалы

- Пререквизиты: [HTTP](../05-http/overview.ru.md), [TLS](../06-tls/overview.ru.md), [DNS](../04-dns/overview.ru.md), [программирование сокетов](../08-sockets/overview.ru.md)
- Дальше: [диагностика и сетевая безопасность](../12-troubleshooting-and-security/overview.ru.md) (см. [дорожную карту трека](../../overview.ru.md))
- В других треках: [масштабируемость и балансировка](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md), [кэширование](../../../system-design/modules/03-caching/overview.ru.md), [Kubernetes: Service](../../../kubernetes/modules/06-services/overview.ru.md) и [Ingress](../../../kubernetes/modules/09-ingress-and-gateway-api/overview.ru.md)
- Инструмент: [nginx](../../../linux/tools/nginx/overview.ru.md)
