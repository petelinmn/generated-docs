---
title: "Шлюз и обнаружение сервисов"
lang: ru
track: microservices
kind: module
doc: overview
slug: 05-gateway-and-discovery
part: 1
levels: [1, 2, 3, 4]
tags: [api-gateway, bff, service-discovery, load-balancing, health-checks]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Шлюз и обнаружение сервисов

🌐 **Русский** · [English](overview.en.md)

## Коротко

Клиенту не нужно знать десятки сервисов и их адреса. API-шлюз даёт единую точку входа: маршрутизирует запросы, проверяет аутентификацию, собирает ответы. BFF — отдельный шлюз под каждого клиента. Обнаружение сервисов (service discovery) отвечает на вопрос «где сейчас живёт сервис»: реестр хранит адреса живых экземпляров, а балансировщик распределяет между ними нагрузку.

## Ключевые идеи

- API-шлюз — единая точка входа: маршрутизация, аутентификация, ограничение частоты, сборка ответов.
- BFF (backend for frontend) — шлюз под конкретный клиент: веб, мобильное приложение, партнёры.
- Экземпляры сервисов приходят и уходят: адреса нельзя зашивать в конфигурацию.
- Реестр сервисов хранит живые адреса; запись с временем жизни пропадает, если экземпляр не продлевает её.
- Балансировка на клиенте или на стороне инфраструктуры; «наименее загруженный» лучше «по кругу» при неравных экземплярах.
- Шлюз не место для бизнес-логики: иначе он становится новым монолитом.
- Конфигурацию хранят отдельно от кода и доставляют сервисам при запуске.

## Минимальный пример

```python
import itertools

class Registry:
    """Service registry: instances register with a time-to-live and must renew it."""
    def __init__(self, ttl=10): self.ttl = ttl; self.now = 0; self.items = {}
    def register(self, service, address): self.items[(service, address)] = self.now + self.ttl
    def renew(self, service, address): self.register(service, address)
    def lookup(self, service):
        return sorted(a for (s, a), exp in self.items.items() if s == service and exp > self.now)

reg = Registry(ttl=10)
for addr in ("10.0.0.1", "10.0.0.2", "10.0.0.3"):
    reg.register("orders", addr)
print("t=0  instances:", reg.lookup("orders"))

reg.now = 8
reg.renew("orders", "10.0.0.1"); reg.renew("orders", "10.0.0.3")   # .2 stopped renewing (crashed)
reg.now = 12
print("t=12 instances:", reg.lookup("orders"))

# Client-side load balancing: rotate over what the registry returns.
rr = itertools.cycle(reg.lookup("orders"))
print("requests go to:", [next(rr) for _ in range(5)])
```

Вывод:

```text
t=0  instances: ['10.0.0.1', '10.0.0.2', '10.0.0.3']
t=12 instances: ['10.0.0.1', '10.0.0.3']
requests go to: ['10.0.0.1', '10.0.0.3', '10.0.0.1', '10.0.0.3', '10.0.0.1']
```

## Когда применять, а когда нет

- ✅ Нескольким клиентам нужен единый вход и общие проверки (аутентификация, лимиты).
- ✅ Экземпляры сервисов меняются (масштабирование, перезапуски): нужен реестр или оркестратор с обнаружением.
- ❌ Шлюз с бизнес-правилами: он станет узким местом и точкой споров между командами.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | шлюз, BFF, реестр и балансировка на моделях |
| [2. Продвинутая](advanced.ru.md) | паттерны шлюза, обнаружение на стороне клиента и сервера, конфигурация |
| [3. Экспертная](expert.ru.md) | отказы шлюза и реестра, подвохи, вопросы с собеседований |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: данные в микросервисах](../04-data-management/overview.ru.md)
- Следующий модуль: 06 · Устойчивость
- Безопасность на границе: 10 · Безопасность
- [Kubernetes: Service и Ingress](../../../kubernetes/overview.ru.md)
- [Масштабирование и балансировка нагрузки](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [Проектирование API](../../../system-design/modules/05-api-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
