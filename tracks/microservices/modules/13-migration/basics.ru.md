---
title: "Миграция с монолита: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 13-migration
part: 3
tags: [migration, strangler-fig, anti-corruption-layer, branch-by-abstraction, shadow-mode, monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Миграция с монолита: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Большинство систем начинаются как монолит ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)), и перейти на микросервисы нужно, не останавливая бизнес. Модуль показывает приёмы постепенного перехода. К концу модуля читатель умеет:

- объяснить, почему «переписать с нуля» опасно;
- применить strangler fig: фасад с переключаемыми маршрутами;
- защитить новую модель слоем-переводчиком (anti-corruption layer);
- заменить реализацию за интерфейсом с теневым сравнением.

Из прошлых модулей нужны границы сервисов ([02 · Декомпозиция](../02-decomposition/overview.ru.md)), шлюз ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)), данные ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)) и безопасные выпуски ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)).

## Почему не «переписать с нуля»

Аналогия: ремонт квартиры, в которой живут. Можно переехать на год и построить новую, но за год требования изменятся, старая останется без развития, а новая окажется неполной. Практичнее ремонтировать комнату за комнатой.

У большого переписывания есть недостатки: ценность появляется только в конце, два года копятся отложенные изменения, а скрытые правила старой системы забываются. Поэтому миграцию делают **постепенно**: каждый шаг маленький, выпускается и откатывается отдельно.

## Strangler fig

Название — от фикуса-душителя, который обвивает дерево и постепенно заменяет его. **Strangler fig**: перед монолитом ставят **фасад** (шлюз, [05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)). Он направляет запросы либо в монолит, либо в новый сервис. По маршруту переносят возможность и переключают маршрут.

```mermaid
flowchart LR
    U[Клиенты] --> F{Фасад}
    F -->|/orders| M[Монолит]
    F -->|/reviews| N[Новый сервис отзывов]
```

```python
# Strangler fig: a facade routes each route to the monolith or to a new service; migration is incremental.
def monolith(path):
    return f"monolith handled {path}"

def new_reviews(path):
    return f"reviews-service handled {path}"

MIGRATED = set()

def facade(path):
    handler = new_reviews if path in MIGRATED else monolith
    return handler(path)

print(facade("/reviews"))
print(facade("/orders"))
MIGRATED.add("/reviews")                 # switch one route, the rest stays untouched
print(facade("/reviews"))
print(facade("/orders"))
MIGRATED.discard("/reviews")             # rollback is removing the route from the set
print(facade("/reviews"))
```

Вывод:

```text
monolith handled /reviews
monolith handled /orders
reviews-service handled /reviews
monolith handled /orders
monolith handled /reviews
```

### Разбор

- Пока `MIGRATED` пуст, оба маршрута обслуживает монолит.
- Добавили `/reviews` в набор: этот маршрут пошёл в новый сервис, а `/orders` остался в монолите. Остальной код не менялся.
- Откат — удаление маршрута из набора: `/reviews` снова обслуживает монолит. Переключение и откат мгновенные.
- Порядок выбора: сначала часть с чёткими границами, которая часто меняется или требует масштабирования ([02 · Декомпозиция](../02-decomposition/overview.ru.md)); не самая запутанная.

## Anti-corruption layer

Старая система использует свою модель: странные имена полей, коды статусов. Если новый сервис начнёт использовать их напрямую, старые понятия «просочатся» и испортят новую модель. **Anti-corruption layer** (слой защиты от повреждения) — переводчик на границе: единственное место, знающее старый формат.

```python
# Anti-corruption layer: translate the legacy model into the new bounded context's own model.
legacy_row = {"CUST_NM": "LOVELACE, ADA", "CUST_STAT": "A", "CR_LMT_X100": 150000}

class Customer:                           # the new service's clean model
    def __init__(self, name, active, credit_limit):
        self.name, self.active, self.credit_limit = name, active, credit_limit

def from_legacy(row):                     # the only place that knows the legacy format
    last, first = [p.strip().title() for p in row["CUST_NM"].split(",")]
    return Customer(f"{first} {last}", row["CUST_STAT"] == "A", row["CR_LMT_X100"] / 100)

c = from_legacy(legacy_row)
print(c.name, c.active, c.credit_limit)
```

Вывод:

```text
Ada Lovelace True 1500.0
```

### Разбор

- Из строки монолита (`CUST_NM: "LOVELACE, ADA"`, `CUST_STAT: "A"`, `CR_LMT_X100: 150000`) слой собрал чистую модель: `Ada Lovelace`, активен, лимит `1500.0`.
- Всё знание старого формата (порядок имени, код статуса, масштаб ×100) сосредоточено в `from_legacy`. Новый сервис работает только с `Customer`.
- Когда монолит исчезнет, переписывается только слой, а не весь сервис. Это и есть защита границы ограниченного контекста ([02 · Декомпозиция](../02-decomposition/overview.ru.md)).

## Ветвление по абстракции

Нужно заменить модуль внутри монолита, не создавая долгоживущей ветки. **Ветвление по абстракции** (branch by abstraction): 1) выделить интерфейс; 2) спрятать за ним старую реализацию; 3) добавить новую (например, вызов нового сервиса); 4) переключить; 5) удалить старую.

```python
# Branch by abstraction: hide the old implementation behind an interface, then swap it.
class OldTax:
    def tax(self, amount): return round(amount * 0.20, 2)

class NewTaxService:                      # stands for a call to the extracted service
    def tax(self, amount): return round(amount * 0.20, 2)

class Compare:                            # shadow mode: both run, differences are logged, the old result is returned
    def __init__(self, old, new): self.old, self.new, self.diffs = old, new, 0
    def tax(self, amount):
        a, b = self.old.tax(amount), self.new.tax(amount)
        if a != b: self.diffs += 1
        return a

def invoice(tax_calc, amount):
    return amount + tax_calc.tax(amount)

shadow = Compare(OldTax(), NewTaxService())
print([invoice(shadow, x) for x in (100, 250.5)], "diffs:", shadow.diffs)
print("switched:", invoice(NewTaxService(), 100))
```

Вывод:

```text
[120.0, 300.6] diffs: 0
switched: 120.0
```

### Разбор

- `invoice` зависит только от интерфейса `tax`, поэтому реализацию можно менять.
- В **теневом режиме** (`Compare`) выполняются обе реализации, пользователю возвращается результат старой, а расхождения считаются. Здесь `diffs: 0`: новая считает так же, можно переключаться.
- После переключения (`switched: 120.0`) работает новая реализация. Теневой режим даёт уверенность до переключения и обнаруживает скрытые правила старой системы.

## Данные

Сложнее всего — данные. Типичный порядок: сначала вынести **поведение** (сервис читает данные монолита через слой перевода), затем завести собственное хранилище и синхронизировать, сверять результаты, переключить запись и только потом убрать данные из монолита ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)). Общую базу не оставляют надолго: это распределённый монолит ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)).

## Когда использовать

| Ситуация | Подход |
|---|---|
| нужно постепенно выносить функциональность | strangler fig с фасадом |
| новая модель не должна заимствовать чужие понятия | anti-corruption layer |
| заменить реализацию внутри кода | ветвление по абстракции |
| неясно, одинаково ли считает новая версия | теневой режим |
| не подходит: большое переписывание с одним переключением | высокий риск и поздняя ценность |

Сравнение подходов:

| Критерий | Большое переписывание | Strangler fig | Модульный монолит |
|---|---|---|---|
| ценность | в конце | с каждым шагом | сразу |
| риск | высокий | низкий | низкий |
| откат | почти нет | по маршруту | по модулю |
| итог | микросервисы | микросервисы | единое приложение с границами |

Теория стилей — [system design](../../../system-design/modules/11-architecture-styles/overview.ru.md).

## Попробуйте сами

1. В модели теневого режима измените ставку нового налога на 0,21. Что покажут расхождения и что получит пользователь?
2. Что произойдёт при откате маршрута в strangler fig?
3. Где в anti-corruption layer должна быть логика разбора старого формата?

<details><summary>Ответы</summary>

1. `diffs: 2`: оба вызова разошлись. Пользователю при этом возвращается результат старой реализации (`[120.0, 300.6]`), а после переключения получил бы `121.0`: ошибка найдена до выпуска.
2. Маршрут удаляется из набора, и фасад снова направляет его в монолит: откат мгновенный.
3. Только в слое-переводчике (`from_legacy`): остальной код не знает о старом формате.

</details>

## Типичные ошибки новичков

- ❌ Большое переписывание с одним переключением.
- ❌ Выносить самую запутанную часть первой.
- ❌ Оставить общую базу между монолитом и новым сервисом.
- ❌ Не сравнивать новую реализацию со старой.
- ❌ Не удалять старый код после переключения.

## Итоги

- Миграция должна быть постепенной: малые шаги, каждый откатывается.
- Strangler fig: фасад переключает маршруты между монолитом и новыми сервисами.
- Anti-corruption layer не пускает старую модель в новую.
- Ветвление по абстракции с теневым режимом заменяет реализацию безопасно.
- Данные выносят последними, с синхронизацией и сверкой.

**Дальше:** как вынести сквозные задачи (шифрование, повторы, телеметрию) из кода сервисов — в модуле 14 · Sidecar и service mesh.

## Связанные материалы

- [Предыдущий модуль: развёртывание](../12-deployment/overview.ru.md)
- Следующий модуль: 14 · Sidecar и service mesh
- [Декомпозиция](../02-decomposition/overview.ru.md)
- [Данные](../04-data-management/overview.ru.md)
- [Архитектурные стили в system design](../../../system-design/modules/11-architecture-styles/overview.ru.md)

## Источники

- [Martin Fowler. StranglerFigApplication](https://martinfowler.com/bliki/StranglerFigApplication.html)
- [Microsoft. Strangler Fig pattern](https://learn.microsoft.com/azure/architecture/patterns/strangler-fig)
- [Microsoft. Anti-corruption Layer pattern](https://learn.microsoft.com/azure/architecture/patterns/anti-corruption-layer)
- [Martin Fowler. BranchByAbstraction](https://martinfowler.com/bliki/BranchByAbstraction.html)
