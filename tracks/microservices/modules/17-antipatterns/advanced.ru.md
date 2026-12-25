---
title: "Антипаттерны микросервисов: продвинутая теория"
lang: ru
track: microservices
kind: module
doc: advanced
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-25
---

# Антипаттерны микросервисов: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [Обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовый уровень](basics.ru.md): распределённый монолит, болтливость, цена дробления.

## Диагностика

| Вопрос | Что показывает |
|---|---|
| можно ли выпустить сервис один? | независимость выпуска |
| сколько сервисов затрагивает типичное изменение? | связность границ ([02 · Декомпозиция](../02-decomposition/overview.ru.md)) |
| сколько вызовов в типичном сценарии? | болтливость |
| есть ли общие базы и общие схемы? | связность через данные |
| кто владелец и дежурный? | организационная зрелость |
| какая доля времени разработчиков уходит на инфраструктуру? | издержки сервисов |

## Метрики для обнаружения

- **Частота совместных выпусков**: доля релизов, затрагивающих несколько сервисов.
- **Связность изменений** (change coupling): сервисы, которые меняются вместе ([02 · Декомпозиция](../02-decomposition/overview.ru.md)).
- **Глубина цепочки** вызовов в трассах ([09 · Наблюдаемость](../09-observability/overview.ru.md)).
- **Время до выпуска** одного сервиса от коммита до продукции.

## Подробнее о типичных антипаттернах

- **Общая библиотека бизнес-логики**: любое изменение требует пересборки и выпуска всех потребителей; библиотеки допустимы для технического (клиенты, логирование), но не для предметной логики.
- **Сервис-«бог»**: один сервис знает слишком много (оркестратор с правилами всех сервисов, [07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)).
- **Конвейер синхронных вызовов**: цепочка из пяти сервисов — доступность произведение ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)).
- **Зависимость от порядка запуска**: сервис не стартует без соседей; устойчивые сервисы стартуют независимо ([06 · Устойчивость](../06-resilience/overview.ru.md)).
- **Общий кэш или очередь как скрытая связь**: данные и сообщения без владельца и контракта.

## Лечение

| Проблема | Решение |
|---|---|
| связность по данным | база на сервис, события и реплики ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)) |
| цикл зависимостей | выделить общее в отдельный сервис или объединить; разорвать событиями |
| болтливость | агрегирование, укрупнение, реплика данных |
| нано-сервисы | объединить в сервис по возможности |
| общая библиотека | вынести в сервис или дублировать малые части |

## Поиск циклов и длинных цепочек по трассам

Трассы знают, кто кого вызывает на самом деле, в отличие от диаграммы. Из них строят граф и проверяют его автоматически.

```python
# Find dependency cycles and long synchronous chains in a call graph from traces.
calls = {
    "gateway": ["orders"],
    "orders": ["pricing", "stock"],
    "pricing": ["customers"],
    "customers": ["orders"],            # closes a cycle
    "stock": [],
}

def cycles(graph):
    found = set()
    def walk(node, path):
        if node in path:
            loop = path[path.index(node):]
            start = loop.index(min(loop))
            found.add(tuple(loop[start:] + loop[:start]))
            return
        for child in graph[node]:
            walk(child, path + [node])
    for node in graph:
        walk(node, [])
    return sorted(found)

def longest_chain(graph, node, seen=()):
    chains = [longest_chain(graph, c, seen + (node,)) for c in graph[node] if c not in seen]
    return [node] + max(chains, key=len, default=[])

for loop in cycles(calls):
    print("cycle:", " -> ".join(loop + loop[:1]))
chain = longest_chain(calls, "gateway")
print("longest chain:", " -> ".join(chain))
print(f"availability at 99.9% per service: {0.999 ** len(chain):.2%}")
```

Вывод:

```text
cycle: customers -> orders -> pricing -> customers
longest chain: gateway -> orders -> pricing -> customers
availability at 99.9% per service: 99.60%
```

Цикл `customers → orders → pricing → customers` означает, что эти три сервиса нельзя ни выложить, ни запустить по отдельности. Цепочка из четырёх синхронных вызовов при доступности каждого 99,9 % даёт не лучше 99,60 % — если отказы независимы и нет повторов и запасных ответов.

Такую проверку удобно запускать по расписанию и сравнивать с разрешённым списком связей: новая стрелка становится заметной в день появления, а не после инцидента. Трассы показывают только выполнявшиеся пути, поэтому редкий вызов может не попасть в граф при семплировании.

## Когда использовать

| Ситуация | Подход |
|---|---|
| подозрение на распределённый монолит | измерить совместные выпуски и change coupling |
| выросла задержка сценария | трассировка и подсчёт вызовов |
| цель — независимость команд | проверять совпадение границ команд и сервисов ([16 · Организация и владение](../16-organization/overview.ru.md)) |
| сервисов стало слишком много | оценить издержки, объединить |
| не подходит: «исправить» антипаттерн, не определив причину | перенос проблемы |

## Попробуйте сами

1. Какая метрика покажет распределённый монолит?
2. Почему общая библиотека с бизнес-логикой — антипаттерн?
3. Как разорвать цикл зависимостей между сервисами?

<details><summary>Ответы</summary>

1. Высокая доля совместных выпусков и связность изменений между сервисами.
2. Любое её изменение требует выпуска всех потребителей: скрытая связь и согласованные релизы.
3. Выделить общую часть в отдельный сервис, объединить сервисы или заменить одну из зависимостей событиями.

</details>

## Типичные ошибки

- ❌ «Лечение» без диагностики.
- ❌ Выделение общей библиотеки ради «переиспользования» предметной логики.
- ❌ Цикл, замаскированный асинхронным обменом.

## Связанные материалы

- [Предыдущий модуль: организация и закон Конвея](../16-organization/overview.ru.md)
- Следующий модуль: [18 · Много регионов и стоимость](../18-multi-region-and-cost/overview.ru.md)
- [Что такое микросервисы](../01-what-are-microservices/overview.ru.md)
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Данные](../04-data-management/overview.ru.md)

## Источники

- [Microsoft. Microservices antipatterns](https://learn.microsoft.com/azure/architecture/antipatterns/)
- [Martin Fowler. MonolithFirst](https://martinfowler.com/bliki/MonolithFirst.html)
- [Martin Fowler. Microservice Premium](https://martinfowler.com/bliki/MicroservicePremium.html)
- [Chris Richardson. Microservices anti-patterns](https://microservices.io/post/architecture/2023/03/28/microservice-architecture-essentials-microservices-anti-patterns.html)
