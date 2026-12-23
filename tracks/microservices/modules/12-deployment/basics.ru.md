---
title: "Развёртывание микросервисов: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 12-deployment
part: 2
tags: [deployment, rolling-update, blue-green, canary, feature-flag, gitops, expand-contract]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Развёртывание микросервисов: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Независимое развёртывание ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)) означает много выпусков, а значит много возможностей что-то сломать. Если заменить все экземпляры сразу и версия оказалась плохой, система падает целиком. Модуль учит выпускать постепенно и откатываться быстро. К концу модуля читатель умеет:

- объяснить плавное обновление, blue-green и канареечный выпуск и выбрать подходящий;
- отделить развёртывание кода от включения функции выключателем;
- понимать идею GitOps.

Из прошлых модулей нужны независимость сервисов ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)), проверки здоровья и метрики ([09 · Наблюдаемость](../09-observability/overview.ru.md)) и контрактные тесты ([11 · Тестирование](../11-testing/overview.ru.md)).

## Неизменяемый образ

Каждый сервис собирается в **образ контейнера** ([Docker](../../../docker/overview.ru.md)): пакет с кодом и зависимостями. Правило: образ **неизменяем** и проходит все среды без пересборки; различается только конфигурация. Тогда проверенное в тестовой среде — то же, что работает в промышленной. Запуском образов управляет оркестратор ([Kubernetes](../../../kubernetes/overview.ru.md)).

## Плавное обновление

Аналогия: ремонт эскалаторов в метро по одному. Остальные работают, а если ремонт идёт плохо, его останавливают.

**Плавное обновление** (rolling update) заменяет экземпляры новой версией по одному; после каждого шага проверяет здоровье и, если оно ухудшилось, останавливается.

```mermaid
flowchart LR
    A[10 × v1] --> B[9 × v1 + 1 × v2] --> C[8 × v1 + 2 × v2] --> D[... 10 × v2]
    C -. проверка здоровья провалена .-> H[остановка и откат]
```

```python
# Rolling update with a health gate vs replacing everything at once.
import random
random.seed(3)

def handle(version):
    return version != "v2-bad" or random.random() > 0.5      # the bad build fails half of the requests

def deploy(gate, instances=10, per_step=20):
    versions = ["v1"] * instances
    failed = total = 0
    for step in range(1, instances + 1):
        # replace one instance per step (all-at-once: all of them in the first step)
        upto = step if gate else instances
        for i in range(upto):
            versions[i] = "v2-bad"
        for _ in range(per_step):
            total += 1
            failed += not handle(random.choice(versions))
        if gate and failed / total > 0.05:
            return f"gated rolling : halted after {step}/{instances} instances, failed {failed}/{total}"
        if not gate and step == 1:
            break
    return f"all at once   : replaced {instances}/{instances}, failed {failed}/{total}"

print(deploy(gate=False))
print(deploy(gate=True))
```

Вывод:

```text
all at once   : replaced 10/10, failed 13/20
gated rolling : halted after 2/10 instances, failed 6/40
```

### Разбор

- «Всё сразу» заменило все 10 экземпляров плохой версией: 13 из 20 запросов провалились. Откат возможен, но пользователи уже пострадали.
- Плавное обновление с проверкой остановилось после замены 2 из 10 экземпляров: провалилось 6 из 40 запросов. Остальные 8 экземпляров остались на рабочей версии.
- Условие остановки — доля ошибок выше 5 %. Без проверки здоровья плавное обновление не защищает: оно просто медленнее катит плохую версию.

## Blue-green

**Blue-green** держит два полных комплекта: действующий («синий») и новый («зелёный»). Новый проверяют, пока он не получает трафика, затем маршрутизатор **целиком** переключается на него. Откат — обратное переключение.

```mermaid
flowchart LR
    U[Пользователи] --> R{Маршрутизатор}
    R -->|сейчас| B[Синий: v1]
    R -.->|после переключения| G[Зелёный: v2]
```

Плюсы: мгновенное переключение и откат, проверка до трафика. Минусы: двойной комплект ресурсов на время выпуска; общая база данных должна поддерживать обе версии.

## Канареечный выпуск

**Канарейка** (canary) направляет на новую версию малую долю трафика (например, 5 %) и сравнивает метрики с стабильной версией. Если всё хорошо, долю наращивают; если плохо, возвращают.

```python
# Canary: send a small share of traffic to the new version and compare error rates.
import random
random.seed(11)

def request(version):
    fail_rate = {"stable": 0.01, "canary": 0.20}[version]       # the canary build is faulty
    return random.random() > fail_rate

def run(share, n=1000):
    stats = {"stable": [0, 0], "canary": [0, 0]}                # [requests, failures]
    for _ in range(n):
        v = "canary" if random.random() < share else "stable"
        stats[v][0] += 1
        stats[v][1] += not request(v)
    return stats

stats = run(share=0.05)
for v, (r, f) in stats.items():
    print(f"{v:7} requests={r:4} failures={f:3} rate={f / r:.1%}")
total_fail = sum(f for _, f in stats.values())
print(f"users affected by the faulty build: {stats['canary'][1]} of 1000 requests (total failures {total_fail})")
```

Вывод:

```text
stable  requests= 955 failures=  3 rate=0.3%
canary  requests=  45 failures=  7 rate=15.6%
users affected by the faulty build: 7 of 1000 requests (total failures 10)
```

### Разбор

- Канарейка получила 45 из 1000 запросов (около 5 %); у неё 15,6 % ошибок против 0,3 % у стабильной версии.
- Разница очевидна по метрикам, а пострадали только 7 запросов из 1000. При выкате на всех плохая версия затронула бы десятки процентов трафика.
- Ограничение: канарейка требует наблюдаемости ([09 · Наблюдаемость](../09-observability/overview.ru.md)) и достаточного трафика, чтобы разница стала заметной.

## Выключатель функции

Иногда проблему лучше не откатывать развёртыванием. **Выключатель функции** (feature flag) — условие в коде, которое включает функцию без нового развёртывания. Код с новой возможностью выкатывают «выключенным», потом включают для тестировщиков, затем для всех. При проблемах функцию выключают сразу.

```python
# Feature flag: deploy the code dark, turn the feature on for a group without a new deployment.
flags = {"new_checkout": {"enabled": False, "users": set()}}

def checkout(user):
    f = flags["new_checkout"]
    if f["enabled"] or user in f["users"]:
        return "new checkout"
    return "old checkout"

print("before :", checkout("ada"), "|", checkout("bob"))
flags["new_checkout"]["users"].add("ada")             # internal tester only
print("tester :", checkout("ada"), "|", checkout("bob"))
flags["new_checkout"]["enabled"] = True               # open for everyone
print("all    :", checkout("ada"), "|", checkout("bob"))
flags["new_checkout"].update(enabled=False, users=set())   # instant "rollback" without redeploy
print("off    :", checkout("ada"), "|", checkout("bob"))
```

Вывод:

```text
before : old checkout | old checkout
tester : new checkout | old checkout
all    : new checkout | new checkout
off    : old checkout | old checkout
```

### Разбор

- Сначала новое оформление заказа выключено у всех (`before`).
- Для тестировщика `ada` включено, у `bob` нет (`tester`), затем включено для всех (`all`).
- Выключение сбрасывает и включение для отдельных пользователей (`off`: у `ada` тоже старое). Если сбросить только общий флаг, список тестировщиков продолжит работать: выключатель должен выключать полностью.
- Развёртывание кода и включение возможности разделены: выпуск перестаёт быть событием риска.

## GitOps

**GitOps** — подход, при котором желаемое состояние среды (версии образов, настройки) хранится в Git. Оператор в кластере следит за репозиторием и приводит кластер в соответствие. Выпуск — коммит, откат — отмена коммита. Это даёт историю, обзор изменений и воспроизводимость.

## Когда использовать

| Ситуация | Стратегия |
|---|---|
| обычный выпуск, есть проверки здоровья | плавное обновление |
| нужно мгновенное переключение и откат | blue-green |
| рискованное изменение, нужно сравнить метрики | канарейка |
| хочется включать функцию по группам и выключать мгновенно | выключатель функции |
| не подходит: замена всех экземпляров сразу | любая ошибка видна всем |

Сравнение стратегий:

| Критерий | Плавное | Blue-green | Канарейка |
|---|---|---|---|
| ресурсы | почти без запаса | двойной комплект | небольшой запас |
| скорость отката | минуты | мгновенно | быстро |
| охват пользователей при ошибке | растёт по шагам | все после переключения | малая доля |
| сложность | низкая | средняя | высокая (метрики, маршрутизация) |

Платформы: [Kubernetes](../../../kubernetes/overview.ru.md), конвейеры — [CI/CD](../../../cicd/overview.ru.md).

## Попробуйте сами

1. В модели канарейки увеличьте долю до 50 %. Сколько запросов пострадает?
2. В модели выключателя после `off` сбросьте только `enabled`, но не `users`. Что увидит `ada`?
3. Сколько экземпляров нужно на время выпуска в blue-green, если сервис работает на 10?

<details><summary>Ответы</summary>

1. 91 из 1000 запросов (против 7 при 5 %): чем больше доля, тем больше ущерб от плохой версии.
2. Старого оформления не будет: `ada` по-прежнему видит новое, потому что список тестировщиков остался. Выключатель должен сбрасывать всё.
3. Около 20: два полных комплекта (текущий и новый) на время переключения.

</details>

## Типичные ошибки новичков

- ❌ Выкатывать на 100 % без проверки здоровья.
- ❌ Пересобирать образ для каждой среды.
- ❌ Канарейка без метрик для сравнения.
- ❌ Выключатели функций, которые забывают удалять.
- ❌ Миграция базы, ломающая предыдущую версию кода.

## Итоги

- Постепенные стратегии снижают риск: плавное обновление, blue-green, канарейка.
- Остановку обновления определяет проверка здоровья и метрики.
- Выключатель функции отделяет развёртывание от включения.
- Образ неизменяем; различается только конфигурация.
- GitOps: желаемое состояние в Git, выпуск — коммит.

**Дальше:** как перейти от монолита к такой системе постепенно — в модуле 13 · Миграция с монолита.

## Связанные материалы

- [Предыдущий модуль: тестирование](../11-testing/overview.ru.md)
- Следующий модуль: 13 · Миграция с монолита
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)

## Источники

- [Kubernetes. Performing a Rolling Update](https://kubernetes.io/docs/tutorials/kubernetes-basics/update/update-intro/)
- [Martin Fowler. BlueGreenDeployment](https://martinfowler.com/bliki/BlueGreenDeployment.html)
- [Martin Fowler. CanaryRelease](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler. Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [OpenGitOps. Principles](https://opengitops.dev/)
