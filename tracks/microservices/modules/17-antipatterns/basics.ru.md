---
title: "Антипаттерны микросервисов: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 17-antipatterns
part: 3
tags: [anti-patterns, distributed-monolith, nanoservices, chatty-services, shared-database, microservice-premium]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Антипаттерны микросервисов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Каждый антипаттерн в этом модуле — чья-то реальная неудача. Знать их полезно заранее: большинство повторяется. К концу модуля читатель умеет:

- распознать распределённый монолит по конкретным признакам;
- оценить цену дробления сервисов;
- объяснить, почему болтливость и цепочки вызовов снижают доступность;
- отличать симптом от причины.

Из прошлых модулей нужны определения микросервисов ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)), границы ([02 · Декомпозиция](../02-decomposition/overview.ru.md)), данные ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)) и организация ([16 · Организация и владение](../16-organization/overview.ru.md)).

## Распределённый монолит

Главный антипаттерн: система разделена на сервисы по сети, но сервисы **нельзя развернуть независимо**: у них общая база данных, циклические зависимости или общий релиз. Получается монолит с издержками сети.

```python
# Distributed monolith detector: a dependency cycle or a shared database means services deploy together.
deps = {"orders": {"payment", "stock"}, "payment": {"customers"}, "customers": {"orders"}, "stock": set()}
shared_db = {"orders": "db1", "payment": "db1", "stock": "db2", "customers": "db3"}

def cycles(deps):
    found = set()
    def dfs(node, path):
        for nxt in deps.get(node, ()):
            if nxt in path:
                cyc = path[path.index(nxt):] + [nxt]
                found.add(tuple(cyc))
            else:
                dfs(nxt, path + [nxt])
    for n in deps:
        dfs(n, [n])
    return {tuple(sorted(set(c))) for c in found}

print("cycles:", [" ".join(c) for c in cycles(deps)])
by_db = {}
for svc, db in shared_db.items():
    by_db.setdefault(db, []).append(svc)
print("shared databases:", {db: s for db, s in by_db.items() if len(s) > 1})
```

Вывод:

```text
cycles: ['customers orders payment']
shared databases: {'db1': ['orders', 'payment']}
```

### Разбор

- Обнаружен цикл `orders → payment → customers → orders`: выпустить один из сервисов без остальных нельзя, потому что каждый зависит от остальных.
- Сервисы `orders` и `payment` используют одну базу (`db1`): изменение схемы затрагивает обоих и требует согласованного выпуска.
- Признаки распределённого монолита: согласованные релизы, общая схема данных, циклы зависимостей. Вылечить их можно пересмотром границ ([02 · Декомпозиция](../02-decomposition/overview.ru.md)) и данных ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)), а не добавлением инфраструктуры.

## Болтливость

Если один сценарий требует многих мелких вызовов, задержка и вероятность отказа накапливаются.

```python
# Chatty services: one screen needs many small calls; latency adds up and availability drops.
CALL_MS = 15          # assumed round-trip per call
AVAIL = 0.999         # availability of each service

def screen(calls_in_sequence, parallel_groups=1):
    latency = calls_in_sequence * CALL_MS / parallel_groups
    availability = AVAIL ** calls_in_sequence
    return latency, availability

for label, calls, groups in (("nano services, sequential", 12, 1), ("nano services, parallel", 12, 4), ("coarser services", 3, 1)):
    ms, av = screen(calls, groups)
    print(f"{label:27} calls={calls:2} latency={ms:5.1f} ms availability={av:.4%}")
```

Вывод:

```text
nano services, sequential   calls=12 latency=180.0 ms availability=98.8066%
nano services, parallel     calls=12 latency= 45.0 ms availability=98.8066%
coarser services            calls= 3 latency= 45.0 ms availability=99.7003%
```

### Разбор

- Двенадцать последовательных вызовов дают 180 мс задержки и доступность 98,81 % (каждая из зависимостей 99,9 %), как в расчёте цепочки из модуля [01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md).
- Параллельные вызовы (4 группы) возвращают задержку к 45 мс, но доступность остаётся прежней: все 12 зависимостей всё равно нужны.
- Укрупнение сервисов до 3 вызовов улучшает и задержку (45 мс), и доступность (99,70 %). Значения задержки на вызов — допущение (15 мс): в реальной системе их измеряют ([09 · Наблюдаемость](../09-observability/overview.ru.md)).
- Лечение: объединить сервисы, которые всегда вызываются вместе, использовать агрегирование ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)) или асинхронную репликацию данных.

## Слишком мелкие сервисы

Крайность: сервис на каждую сущность или функцию («нано-сервисы»). Каждый сервис — это развёртывание, наблюдаемость, дежурства, безопасность и фиксированные ресурсы.

```python
# Cost of splitting: the same useful work, split into more services, pays the fixed overhead more times.
OVERHEAD_MB = 150          # assumed per instance: runtime + sidecar + agents
USEFUL_MB = 2000           # memory the actual business logic needs in total
INSTANCES = 2              # replicas per service

for services in (5, 20, 100):
    overhead = services * INSTANCES * OVERHEAD_MB
    total = USEFUL_MB * INSTANCES + overhead
    print(f"{services:3} services: total {total / 1024:5.1f} GB, overhead share {overhead / total:4.0%}")
```

Вывод:

```text
  5 services: total   5.4 GB, overhead share  27%
 20 services: total   9.8 GB, overhead share  60%
100 services: total  33.2 GB, overhead share  88%
```

### Разбор

- Полезная работа (2 ГБ на реплику) одна и та же. Пять сервисов тратят на фиксированные издержки 27 % ресурсов, двадцать — 60 %, сто — 88 %.
- Значения издержек (150 МБ на экземпляр) условные, но закономерность общая: чем больше сервисов, тем большая доля уходит на издержки.
- Помимо ресурсов растут организационные издержки: больше интерфейсов, согласований и дежурств ([16 · Организация и владение](../16-organization/overview.ru.md)).

## Каталог типичных ошибок

| Антипаттерн | Признак | Лечение |
|---|---|---|
| распределённый монолит | согласованные релизы, общая схема, циклы | пересмотреть границы и данные |
| нано-сервисы | много сервисов, мало логики, болтливость | объединить по возможностям ([02 · Декомпозиция](../02-decomposition/overview.ru.md)) |
| общая база | изменение схемы требует нескольких команд | база на сервис, события ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)) |
| цепочки синхронных вызовов | низкая доступность, высокий хвост задержки | асинхронность, кэш, укрупнение ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)) |
| сервисы без владельца | никто не дежурит и не обновляет | владелец и каталог ([16 · Организация и владение](../16-organization/overview.ru.md)) |
| общая библиотека с бизнес-логикой | её обновление требует выпуска всех | библиотеки только для технических задач |
| переход «по моде» | не названа проблема, которую решаем | сформулировать цель и метрики ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)) |
| без наблюдаемости | не найти причину сбоя | логи, метрики, трассировка ([09 · Наблюдаемость](../09-observability/overview.ru.md)) |

## Когда использовать

| Ситуация | Что делать |
|---|---|
| релизы приходится согласовывать | искать общие базы, циклы, общие библиотеки |
| сценарий требует десятка вызовов | укрупнить сервисы или агрегировать |
| ресурсов уходит больше, чем полезной работы | объединить мелкие сервисы |
| команда небольшая | рассмотреть модульный монолит |
| не подходит: лечить границы инфраструктурой | проблема останется |

Сравнение подходов:

| Критерий | Распределённый монолит | Модульный монолит | Грамотные микросервисы |
|---|---|---|---|
| независимые релизы | нет | нет (один релиз) | да |
| издержки сети | есть | нет | есть |
| сложность эксплуатации | высокая | низкая | высокая |
| польза | отсутствует | простота | независимость команд |

## Попробуйте сами

1. В модели болтливости увеличьте доступность каждой зависимости до 99,99 %. Какова доступность 12 вызовов?
2. В модели распределённого монолита уберите зависимость `customers → orders`. Что покажет проверка цикла?
3. В модели стоимости поставьте одну реплику вместо двух. Изменится ли доля издержек?

<details><summary>Ответы</summary>

1. 99,88 %: при 12 зависимостях потери накапливаются, хотя меньше, чем при 99,9 %.
2. `cycles: []`: цикл исчез, но общая база `db1` у `orders` и `payment` остаётся признаком связности.
3. Доля издержек не изменится (27 %, 60 %, 88 %), общий объём уменьшится вдвое: издержки пропорциональны числу экземпляров, как и полезная работа.

</details>

## Типичные ошибки новичков

- ❌ Считать любой набор сервисов за микросервисную архитектуру.
- ❌ Делить по сущностям, а не по возможностям.
- ❌ Оставлять общую базу «временно».
- ❌ Лечить связность сервис-мешем и другой инфраструктурой.
- ❌ Не измерять издержки на сервис.

## Итоги

- Распределённый монолит: сервисы нельзя выпустить независимо.
- Болтливость и цепочки вызовов снижают доступность и увеличивают задержку.
- Слишком мелкие сервисы тонут в фиксированных издержках.
- Лечение — пересмотр границ и данных, а не инфраструктура.
- Каждый шаг дробления нужно подкреплять выгодой.

**Дальше:** как масштабировать систему на несколько регионов и считать стоимость — в модуле 18 · Много регионов и стоимость.

## Связанные материалы

- [Предыдущий модуль: организация и закон Конвея](../16-organization/overview.ru.md)
- Следующий модуль: 18 · Много регионов и стоимость
- [Что такое микросервисы](../01-what-are-microservices/overview.ru.md)
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Данные](../04-data-management/overview.ru.md)

## Источники

- [Microsoft. Microservices antipatterns](https://learn.microsoft.com/azure/architecture/antipatterns/)
- [Martin Fowler. MonolithFirst](https://martinfowler.com/bliki/MonolithFirst.html)
- [Martin Fowler. Microservice Premium](https://martinfowler.com/bliki/MicroservicePremium.html)
- [Chris Richardson. Microservices anti-patterns](https://microservices.io/post/architecture/2023/03/28/microservice-architecture-essentials-microservices-anti-patterns.html)
