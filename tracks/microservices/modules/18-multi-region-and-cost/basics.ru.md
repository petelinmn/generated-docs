---
title: "Несколько регионов и стоимость: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 18-multi-region-and-cost
part: 3
tags: [multi-region, replication, rpo-rto, active-active, finops, data-residency]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Несколько регионов и стоимость: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

В предыдущих модулях система жила в одном регионе. Но у одного региона две проблемы: пользователи вдали получают большую задержку, а отказ региона останавливает сервис. Модуль показывает, как несколько регионов решают эти проблемы и чего это стоит. К концу модуля читатель умеет:

- объяснить, как регионы улучшают задержку и устойчивость;
- различать active-active и active-passive;
- оценить потерю данных при отказе (RPO) и выбрать тип репликации;
- прикинуть стоимость конфигурации.

Из прошлых модулей нужны устойчивость ([06 · Устойчивость](../06-resilience/overview.ru.md)), данные ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)), согласованность ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)) и развёртывание ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)); теория репликации — в [распределённых системах](../../../distributed-systems/overview.ru.md).

## Задержка и отказоустойчивость

Аналогия: сеть магазинов. Если магазин один, жителям другого города далеко ехать, а закрытие магазина оставляет всех без покупок. Несколько магазинов в разных городах решают обе проблемы, но их содержание дороже.

**Регион** — отдельная географическая площадка облака с собственными дата-центрами. Скорость света ограничивает задержку: между континентами она измеряется сотнями миллисекунд.

```python
# Multi-region latency and failover: nearest region wins; when it fails, users pay a latency penalty.
RTT_MS = {("eu", "eu"): 10, ("eu", "us"): 110, ("eu", "asia"): 220, ("us", "us"): 10, ("us", "eu"): 110, ("us", "asia"): 180,
          ("asia", "asia"): 10, ("asia", "eu"): 220, ("asia", "us"): 180}

def serve(user_region, regions_up):
    best = min(regions_up, key=lambda r: RTT_MS[(user_region, r)])
    return best, RTT_MS[(user_region, best)]

print("all regions up, asia user:", serve("asia", ["eu", "us", "asia"]))
print("asia down, asia user      :", serve("asia", ["eu", "us"]))
print("only eu left, us user     :", serve("us", ["eu"]))
print("single region (eu), asia  :", serve("asia", ["eu"]))
```

Вывод:

```text
all regions up, asia user: ('asia', 10)
asia down, asia user      : ('us', 180)
only eu left, us user     : ('eu', 110)
single region (eu), asia  : ('eu', 220)
```

### Разбор

- Пока все регионы работают, пользователь из Азии обслуживается ближайшим регионом (`asia`, 10 мс).
- Если регион `asia` отказал, трафик уходит в ближайший из оставшихся (`us`, 180 мс): сервис доступен, но медленнее.
- Если остался только `eu`, американский пользователь получает 110 мс.
- Единственный регион `eu` даёт азиатскому пользователю 220 мс всегда, а его отказ остановил бы сервис.
- Значения задержек условные; реальные зависят от расстояния и сети.

## Модели размещения

| Модель | Как работает | Плюсы | Минусы |
|---|---|---|---|
| один регион | всё в одном месте | просто и дёшево | далёкая задержка, отказ региона останавливает всё |
| active-passive | один регион обслуживает, второй в резерве | проще согласованность, переживает отказ | резерв простаивает, переключение занимает время |
| active-active | регионы обслуживают трафик одновременно | малая задержка, высокая доступность | сложная согласованность, конфликты записей |

## Репликация данных

Чтобы регион мог принять трафик, в нём должны быть данные. Их реплицируют из региона в регион.

```python
# Cross-region replication: asynchronous replication is fast but can lose the last writes on failover.
def failover(writes_per_sec, replication_lag_s):
    lost = writes_per_sec * replication_lag_s       # writes not yet replicated when the primary dies
    return lost

for lag in (0.05, 1, 5):
    print(f"lag {lag:4}s at 200 writes/s -> up to {failover(200, lag):6.0f} writes lost on failover (RPO)")
print("synchronous replication: 0 lost, but every write waits for the remote region (+110 ms RTT)")
```

Вывод:

```text
lag 0.05s at 200 writes/s -> up to     10 writes lost on failover (RPO)
lag    1s at 200 writes/s -> up to    200 writes lost on failover (RPO)
lag    5s at 200 writes/s -> up to   1000 writes lost on failover (RPO)
synchronous replication: 0 lost, but every write waits for the remote region (+110 ms RTT)
```

### Разбор

- **Асинхронная репликация**: запись подтверждается сразу, копия отстаёт на `lag`. Если основной регион отказал, последние записи в пределах отставания теряются. При 200 записях в секунду и отставании 1 с теряется до 200 записей, при 5 с — до 1000. Допустимая потеря по времени называется **RPO** (recovery point objective).
- **Синхронная репликация**: запись подтверждается после записи в удалённый регион. Потерь нет, но каждая запись ждёт удалённый регион (+110 мс в модели).
- Выбор зависит от данных: платёжные записи обычно требуют нулевой потери, ленты и кэши допускают отставание ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)).
- **RTO** (recovery time objective) — допустимое время восстановления после отказа.

## Стоимость

Несколько регионов стоят дороже: больше вычислительных ресурсов, трафик между регионами, резерв.

```python
# Cost model: replicas, cross-region traffic and idle standby capacity add up.
NODE_COST = 100        # assumed monthly cost of one node
TRAFFIC_GB_COST = 0.02 # assumed cost of 1 GB of cross-region traffic

def monthly(regions, nodes_per_region, replicated_gb, active_active=True):
    nodes = regions * nodes_per_region
    idle_share = 0 if active_active else (regions - 1) / regions
    compute = nodes * NODE_COST
    traffic = replicated_gb * (regions - 1) * TRAFFIC_GB_COST
    return compute, traffic, compute * idle_share

for label, regions, active in (("single region", 1, True), ("active-passive x2", 2, False), ("active-active x3", 3, True)):
    compute, traffic, idle = monthly(regions, 10, 5000, active)
    print(f"{label:18} compute={compute:5.0f} traffic={traffic:5.0f} total={compute + traffic:5.0f} idle={idle:5.0f}")
```

Вывод:

```text
single region      compute= 1000 traffic=    0 total= 1000 idle=    0
active-passive x2  compute= 2000 traffic=  100 total= 2100 idle= 1000
active-active x3   compute= 3000 traffic=  200 total= 3200 idle=    0
```

### Разбор

- Значения условные (100 за узел, 0,02 за ГБ), но структура верна.
- Два региона active-passive стоят вдвое больше по вычислениям, и половина мощности простаивает как резерв (`idle=1000`).
- Три региона active-active стоят втрое больше, зато нагрузка используется везде, а простоя резерва нет. Платой становятся трафик репликации и сложность согласованности.
- Основной вывод: многорегиональность оправдана требованиями доступности и задержки, а не «на всякий случай».

## Данные и закон

Законы о защите данных (например, GDPR) могут требовать хранить данные граждан в определённой юрисдикции. Это **резидентность данных**. Тогда данные пользователя привязаны к «домашнему» региону, а не реплицируются везде, и модель делится по региону пользователя.

## Когда использовать

| Ситуация | Подход |
|---|---|
| пользователи на нескольких континентах | active-active или региональные кластеры |
| нужно переживать отказ региона, трафик в основном в одном | active-passive |
| платежи и заказы | синхронная репликация или единый основной регион для записи |
| данные пользователей регулируются законом | резидентность данных, региональные базы |
| не подходит: несколько регионов для небольшой системы | издержки без выгоды |

Сравнение подходов:

| Критерий | Один регион | Active-passive | Active-active |
|---|---|---|---|
| задержка для удалённых | высокая | высокая (до отказа) | низкая |
| переживает отказ региона | нет | да (с задержкой переключения) | да |
| потеря данных при отказе | н/д | возможна (RPO) | возможна, конфликты |
| стоимость | базовая | ×2 с простоем резерва | ×N, нагрузка используется |
| сложность | низкая | средняя | высокая |

## Попробуйте сами

1. В модели задержки отключите регион `asia`, но пусть пользователь живёт в `us`. Что получится?
2. В модели репликации поставьте отставание 0,5 с. Сколько записей может потеряться?
3. В модели стоимости поставьте 5 узлов на регион. Сколько стоит конфигурация active-passive?

<details><summary>Ответы</summary>

1. `('us', 10)`: пользователя обслуживает его собственный регион, отказ `asia` его не касается.
2. До 100 записей (200 × 0,5).
3. Вычисления 1000 и трафик 100, итого 1100: две площадки по 5 узлов по 100 и репликация 5000 ГБ по 0,02.

</details>

## Типичные ошибки новичков

- ❌ Считать, что несколько регионов автоматически дают отказоустойчивость без проверки отказа.
- ❌ Не задавать RPO и RTO.
- ❌ Синхронная репликация везде: каждая запись платит задержкой.
- ❌ Забыть о стоимости трафика между регионами.
- ❌ Не учесть закон о размещении данных.

## Итоги

- Регионы приближают сервис к пользователям и позволяют пережить отказ региона.
- Active-active обслуживает везде, active-passive держит резерв.
- Асинхронная репликация быстра, но имеет RPO; синхронная не теряет данные, но медленна.
- Стоимость растёт с регионами, трафиком и простаивающим резервом.
- Данные могут быть привязаны к региону законом.

**Дальше:** как собрать все паттерны в одну систему, и в каком порядке их вводить, — в модуле 19 · Разбор системы целиком.

## Связанные материалы

- [Предыдущий модуль: антипаттерны](../17-antipatterns/overview.ru.md)
- Следующий модуль: 19 · Разбор системы целиком
- [Репликация в распределённых системах](../../../distributed-systems/overview.ru.md)
- [System design](../../../system-design/overview.ru.md)
- [Облако](../../../cloud/overview.ru.md)

## Источники

- [Microsoft. Multi-region deployment](https://learn.microsoft.com/azure/architecture/reference-architectures/containers/aks-multi-region/aks-multi-cluster)
- [AWS. Multi-Region fundamentals](https://docs.aws.amazon.com/whitepapers/latest/aws-multi-region-fundamentals/aws-multi-region-fundamentals.html)
- [Google SRE Book. Managing Critical State](https://sre.google/sre-book/managing-critical-state/)
- [FinOps Foundation. Framework](https://www.finops.org/framework/)
