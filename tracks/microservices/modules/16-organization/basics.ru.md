---
title: "Организация и закон Конвея: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 16-organization
part: 3
tags: [conways-law, team-topologies, ownership, cognitive-load, platform-team, organization]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Организация и закон Конвея: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Предыдущие модули были о технике. Но микросервисы нужны прежде всего для того, чтобы команды работали независимо ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)). Если команды остаются связанными, независимость сервисов исчезает. Модуль показывает, как организация и архитектура влияют друг на друга. К концу модуля читатель умеет:

- объяснить закон Конвея и его обратное применение;
- сравнить команды по слоям и по функциональности;
- оценить нагрузку на команду и число сервисов, которыми она может владеть.

Из прошлых модулей нужны ограниченные контексты ([02 · Декомпозиция](../02-decomposition/overview.ru.md)), независимое развёртывание ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)) и контракты ([15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)).

## Закон Конвея

В 1968 году Мелвин Конвей заметил: *организация, проектирующая систему, создаёт проект, копирующий структуру коммуникаций этой организации*. Аналогия: если четыре отдела пишут компилятор, получится четырёхпроходный компилятор.

Как следствие, если команды разделены по слоям (интерфейс, серверная часть, база данных), система окажется разделена по слоям, а каждая функциональность потребует работы всех команд.

```python
# Conway's law: the system copies the communication structure of the teams that build it.
features = ["gift cards", "split payments", "stock alerts", "faster delivery"]

# Every feature needs UI, business logic and data changes.
layers = ("web", "backend", "db")

def handoffs_layered():
    # layered teams: each feature crosses every layer team
    return {f: len(layers) for f in features}

def handoffs_feature_teams():
    # feature teams: one team owns UI, logic and data of its area
    return {f: 1 for f in features}

layered, owned = handoffs_layered(), handoffs_feature_teams()
print("teams touched per feature, layered teams :", layered)
print("teams touched per feature, feature teams :", owned)
print("handoffs between teams for these 4 features:", sum(layered.values()) - len(features), "vs", sum(owned.values()) - len(features))
```

Вывод:

```text
teams touched per feature, layered teams : {'gift cards': 3, 'split payments': 3, 'stock alerts': 3, 'faster delivery': 3}
teams touched per feature, feature teams : {'gift cards': 1, 'split payments': 1, 'stock alerts': 1, 'faster delivery': 1}
handoffs between teams for these 4 features: 8 vs 0
```

### Разбор

- Команды по слоям: каждая из четырёх функций затрагивает три команды (`web`, `backend`, `db`). Между командами нужны передачи работы: 8 передач на эти четыре функции.
- Команды по функциональности (feature teams): каждая команда владеет интерфейсом, логикой и данными своей области; передач нет.
- Модель задаёт структуру, а не измеряет реальные сроки. В жизни передачи означают ожидание, согласования и очереди, поэтому независимость сервисов теряется.

## Обратный манёвр Конвея

Если структура организации определяет структуру системы, то можно действовать в обратном порядке: сначала **спроектировать команды**, чтобы получить нужную архитектуру. Это называют **обратным манёвром Конвея** (inverse Conway maneuver). Границы команд выбирают по бизнес-возможностям и ограниченным контекстам ([02 · Декомпозиция](../02-decomposition/overview.ru.md)).

```python
# Inverse Conway: design the team structure to get the architecture you want.
changes = [
    {"feature": "gift cards",       "touches": {"orders", "payment"}},
    {"feature": "faster delivery",  "touches": {"shipping"}},
    {"feature": "stock alerts",     "touches": {"stock"}},
    {"feature": "split payments",   "touches": {"orders", "payment", "shipping"}},
]

def teams_needed(changes, ownership):
    return {c["feature"]: len({ownership[s] for s in c["touches"]}) for c in changes}

by_layer   = {"orders": "backend", "payment": "backend", "shipping": "backend", "stock": "backend"}
by_service = {"orders": "orders-team", "payment": "payment-team", "shipping": "shipping-team", "stock": "stock-team"}
by_domain  = {"orders": "checkout-team", "payment": "checkout-team", "shipping": "fulfilment-team", "stock": "fulfilment-team"}

for name, own in (("by service", by_service), ("by domain ", by_domain)):
    res = teams_needed(changes, own)
    print(name, res, "cross-team changes:", sum(v > 1 for v in res.values()))
```

Вывод:

```text
by service {'gift cards': 2, 'faster delivery': 1, 'stock alerts': 1, 'split payments': 3} cross-team changes: 2
by domain  {'gift cards': 1, 'faster delivery': 1, 'stock alerts': 1, 'split payments': 2} cross-team changes: 1
```

### Разбор

- Типичные изменения затрагивают разные сервисы. При владении «по сервисам» функция «gift cards» требует двух команд, «split payments» — трёх: две межкомандные функции из четырёх.
- Если сгруппировать сервисы по домену (заказы и оплата — «checkout», доставка и склад — «fulfilment»), межкомандных функций становится одна: «split payments» всё ещё затрагивает обе области.
- Вывод: границы владения выбирают так, чтобы типичные изменения укладывались в одну команду. Остаточные межкомандные изменения решают контрактами и договорённостями ([15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)).

## Владение «от кода до эксплуатации»

Принцип «вы построили — вы запускаете». Команда отвечает за сервис в промышленной среде: деплой, мониторинг, дежурства ([09 · Наблюдаемость](../09-observability/overview.ru.md)). Если эксплуатацией занимается другая команда, исчезает обратная связь: авторам не больно от собственных ошибок.

## Нагрузка на команду

Команда способна вместить ограниченный объём. Чем больше сервисов она поддерживает, тем больше инцидентов, изменений и знаний.

```python
# Cognitive load: how many services one team can own before it drowns.
def load(team_size, services, incidents_per_service=0.5, change_per_service=2):
    # a crude model: load = work per service / people, flagged above a threshold
    work = services * (incidents_per_service + change_per_service)
    return work / team_size

TEAM = 5
for services in (2, 4, 8, 16):
    l = load(team_size=TEAM, services=services)
    status = "ok" if l <= 3 else "overloaded"
    print(f"{services:2} services, team of {TEAM}: load {l:4.1f} per person -> {status}")
```

Вывод:

```text
 2 services, team of 5: load  1.0 per person -> ok
 4 services, team of 5: load  2.0 per person -> ok
 8 services, team of 5: load  4.0 per person -> overloaded
16 services, team of 5: load  8.0 per person -> overloaded
```

### Разбор

- Модель грубая: нагрузка на человека растёт пропорционально числу сервисов и обратно пропорциональна размеру команды. Порог 3 взят условно.
- Команда из пяти человек справляется с 2–4 сервисами и перегружена на 8 и больше.
- Если сервисов больше, чем команда способна держать, нужно объединить сервисы, а не раздавать их большему числу чужих команд. Это сигнал, что границы слишком мелкие (17 · Антипаттерны).

## Платформенная команда

Если каждая команда решает задачи развёртывания, мониторинга и безопасности заново, нагрузка растёт. Выделяют **платформенную команду**, которая даёт остальным самообслуживаемые инструменты (шаблон сервиса, конвейер, наблюдаемость). Она работает как поставщик продукта для других команд, а не как очередь заявок.

## Когда использовать

| Ситуация | Подход |
|---|---|
| изменения часто затрагивают несколько команд | пересмотреть границы владения |
| нужно получить конкретную архитектуру | обратный манёвр Конвея |
| у команды слишком много сервисов | объединить сервисы или добавить команду |
| все команды заново решают инфраструктуру | платформенная команда |
| не подходит: микросервисы при одной маленькой команде | издержки без выгоды |

Сравнение моделей:

| Критерий | Команды по слоям | Команды по функциональности | Общий код без владельца |
|---|---|---|---|
| передачи работы | много | мало | конфликты |
| независимое развёртывание | нет | да | нет |
| ответственность | размыта | ясна | отсутствует |
| когда уместно | малая система | микросервисы | никогда |

Архитектурные стили — в [system design](../../../system-design/modules/11-architecture-styles/overview.ru.md).

## Попробуйте сами

1. В модели нагрузки поставьте команду из 10 человек. Сколько сервисов она выдержит при том же пороге?
2. В модели владения переведите оплату в «fulfilment». Сколько станет межкомандных функций?
3. Добавьте в модель закона Конвея пятую функцию. Сколько передач будет при командах по слоям?

<details><summary>Ответы</summary>

1. До 8 сервисов (нагрузка 2,0 — в норме); на 16 сервисах нагрузка 4,0 и команда перегружена.
2. Две: «gift cards» (заказы в checkout, оплата в fulfilment) и «split payments» остаются межкомандными, поэтому выигрыша от перегруппировки нет. Границы нужно выбирать по тому, что реально меняется вместе.
3. Десять передач: пять функций по три команды дают 15 касаний минус пять функций.

</details>

## Типичные ошибки новичков

- ❌ Делить систему на сервисы, не меняя структуру команд.
- ❌ Команды по слоям при микросервисах.
- ❌ Отдавать сервис без владельца или нескольким командам сразу.
- ❌ Поручить эксплуатацию другой команде, а не авторам.
- ❌ Раздавать команде столько сервисов, сколько удобно, не измеряя нагрузку.

## Итоги

- Система повторяет структуру коммуникаций команд (закон Конвея).
- Команды проектируют вместе с архитектурой: обратный манёвр Конвея.
- Команда владеет сервисом от кода до эксплуатации.
- Нагрузка на команду ограничивает число её сервисов.
- Платформенная команда даёт самообслуживаемые инструменты.

**Дальше:** как не превратить микросервисы в проблему, и какие ошибки бывают чаще всего, — в модуле 17 · Антипаттерны.

## Связанные материалы

- [Предыдущий модуль: версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)
- Следующий модуль: 17 · Антипаттерны
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Миграция](../13-migration/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники

- [Melvin Conway. How Do Committees Invent? (1968)](https://www.melconway.com/Home/Committees_Paper.html)
- [Martin Fowler. Conway's Law](https://martinfowler.com/bliki/ConwaysLaw.html)
- [Team Topologies. Key concepts](https://teamtopologies.com/key-concepts)
- [Microsoft. Microservices architecture: team organization](https://learn.microsoft.com/azure/architecture/microservices/design/)
