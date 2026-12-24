---
title: "Разбор целой системы: базовая теория"
lang: ru
track: microservices
kind: module
doc: basics
slug: 19-case-study
part: 3
tags: [case-study, architecture, saga, outbox, idempotency, modular-monolith]
versions: "Python 3.13"
status: draft
updated: 2026-12-23
---

# Разбор целой системы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [Обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## О чём этот модуль

Предыдущие модули разбирали паттерны по одному. В реальной системе они работают вместе: сага без идемпотентности создаст дубликаты, события без outbox потеряются, сервисы без наблюдаемости неуправляемы. Модуль собирает их в одной модели заказа и показывает порядок введения. К концу модуля читатель умеет:

- проследить путь запроса через систему и назвать паттерн, закрывающий каждый риск;
- ввести паттерны в разумном порядке;
- решить, нужны ли микросервисы в конкретной ситуации.

Модуль опирается на весь трек: границы ([02 · Декомпозиция](../02-decomposition/overview.ru.md)), коммуникации ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)), данные ([04 · Данные в микросервисах](../04-data-management/overview.ru.md)), шлюз ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md)), устойчивость ([06 · Устойчивость](../06-resilience/overview.ru.md)), саги ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)), события ([08 · Событийная архитектура](../08-event-driven/overview.ru.md)), наблюдаемость ([09 · Наблюдаемость](../09-observability/overview.ru.md)), безопасность ([10 · Безопасность](../10-security/overview.ru.md)), тестирование ([11 · Тестирование](../11-testing/overview.ru.md)), развёртывание ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)), миграцию ([13 · Миграция с монолита](../13-migration/overview.ru.md)), mesh ([14 · Sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)), контракты ([15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)), организацию ([16 · Организация и владение](../16-organization/overview.ru.md)), антипаттерны ([17 · Антипаттерны](../17-antipatterns/overview.ru.md)) и регионы ([18 · Много регионов и стоимость](../18-multi-region-and-cost/overview.ru.md)).

## Система интернет-магазина

Сквозной пример трека — интернет-магазин: заказы, склад, оплата, доставка ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md)). Границы проведены по возможностям ([02 · Декомпозиция](../02-decomposition/overview.ru.md)): «оформление заказа», «склад», «оплата». Запрос проходит так:

```mermaid
flowchart LR
    C[Клиент] --> GW[Шлюз: аутентификация, ключ идемпотентности]
    GW --> O[Заказы: сага]
    O --> S[Склад: резерв]
    O --> P[Оплата: списание]
    O -->|outbox| B[(Брокер событий)]
    B --> R[Проекция: чтение заказов]
```

Ниже тот же путь в одной модели.

```python
# End to end: gateway -> orders saga (stock, payment) with idempotency key, outbox events and a read model.
import itertools

stock = {"book": 3}
payments, orders, outbox, seen_keys, logs = {}, {}, [], {}, []
order_ids = itertools.count(1)
CARD_OK = True

def log(cid, msg): logs.append(f"[{cid}] {msg}")

def reserve(sku, cid):
    if stock[sku] <= 0:
        raise RuntimeError("out of stock")
    stock[sku] -= 1; log(cid, "stock reserved")

def release(sku, cid):
    stock[sku] += 1; log(cid, "stock released (compensation)")

def charge(oid, cid):
    if not CARD_OK:
        raise RuntimeError("card declined")
    payments[oid] = "paid"; log(cid, "payment taken")

def place_order(sku, idem_key):
    if idem_key in seen_keys:                          # idempotency: a retry returns the first result
        return seen_keys[idem_key]
    oid = next(order_ids)
    cid = f"req-{oid}"                                  # correlation id, passed to every step
    try:
        reserve(sku, cid)
        try:
            charge(oid, cid)
        except RuntimeError:
            release(sku, cid)                          # saga compensation
            raise
        orders[oid] = "confirmed"
        outbox.append({"event": "OrderConfirmed", "order": oid})   # same unit of work as the state change
        result = f"order {oid} confirmed"
    except RuntimeError as e:
        orders[oid] = "rejected"
        result = f"order {oid} rejected: {e}"
    seen_keys[idem_key] = result
    return result

print(place_order("book", "k1"))
print(place_order("book", "k1"), "(retry, same key)")
CARD_OK = False
print(place_order("book", "k2"))
CARD_OK = True
print(place_order("book", "k3"))
print(place_order("book", "k4"))
print(place_order("book", "k5"))
print("stock:", stock, "| orders:", orders)
read_model = {}                                        # projection built from the outbox events
for e in outbox:
    read_model[e["order"]] = "confirmed"
print("events published:", len(outbox), "| read model:", read_model)
print("log lines for req-2 (the declined one):")
print("\n".join("  " + l for l in logs if l.startswith("[req-2]")))
```

Вывод:

```text
order 1 confirmed
order 1 confirmed (retry, same key)
order 2 rejected: card declined
order 3 confirmed
order 4 confirmed
order 5 rejected: out of stock
stock: {'book': 0} | orders: {1: 'confirmed', 2: 'rejected', 3: 'confirmed', 4: 'confirmed', 5: 'rejected'}
events published: 3 | read model: {1: 'confirmed', 3: 'confirmed', 4: 'confirmed'}
log lines for req-2 (the declined one):
  [req-2] stock reserved
  [req-2] stock released (compensation)
```

### Разбор

- **Заказ 1** прошёл: резерв, оплата, подтверждение. **Повторный запрос с тем же ключом** вернул прежний результат (`order 1 confirmed`) и не создал второй заказ: это идемпотентность ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)).
- **Заказ 2**: карта отклонена. Склад резервирован, оплата не прошла, срабатывает компенсация `stock released` ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)); заказ отклонён, остаток возвращён.
- **Заказы 3 и 4** подтверждены, склад опустел (`book: 0`). **Заказ 5** отклонён: нет товара. Резерв сделан до оплаты, поэтому оплата не списывается за товар, которого нет.
- Подтверждённые заказы записали события в `outbox` в том же действии, что и состояние (3 события). Проекция построила модель чтения из событий (`read model`): чтение отстаёт от записи, но его можно перестроить ([08 · Событийная архитектура](../08-event-driven/overview.ru.md)).
- Строки лога по `req-2` показывают всю историю одного запроса по сквозному идентификатору ([09 · Наблюдаемость](../09-observability/overview.ru.md)). Для брокера и сервисов то же значение передаётся в заголовках.

## Какой паттерн закрывает какой риск

| Риск | Паттерн | Модуль |
|---|---|---|
| сервисы связаны, нельзя менять независимо | границы по возможностям, база на сервис | [02 · Декомпозиция](../02-decomposition/overview.ru.md), [04 · Данные в микросервисах](../04-data-management/overview.ru.md) |
| сервис медленный или недоступен | таймауты, повторы с задержкой, circuit breaker | [06 · Устойчивость](../06-resilience/overview.ru.md) |
| операция через несколько сервисов | сага с компенсациями | [07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md) |
| событие потерялось между записью и публикацией | outbox | [07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md) |
| дубликаты сообщений и повторы | идемпотентные потребители и ключи | [03 · Взаимодействие сервисов](../03-communication/overview.ru.md) |
| не понять, где сбой | логи, метрики, трассировка | [09 · Наблюдаемость](../09-observability/overview.ru.md) |
| недоверенная сеть | аутентификация на входе, авторизация в сервисах, mTLS | [10 · Безопасность](../10-security/overview.ru.md) |
| поломка на стыках | контрактные тесты | [11 · Тестирование](../11-testing/overview.ru.md) |
| рискованный выпуск | канарейка, выключатели функций | [12 · Развёртывание и релизы](../12-deployment/overview.ru.md) |
| меняются интерфейсы | совместимая эволюция контрактов | [15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md) |
| команды ждут друг друга | границы команд = границы сервисов | [16 · Организация и владение](../16-organization/overview.ru.md) |

## Порядок введения

Не нужно вводить всё сразу. Реалистичный путь:

1. **Модульный монолит** с чёткими границами модулей.
2. **Платформа**: автоматический выпуск, логи, метрики, дежурства ([09 · Наблюдаемость](../09-observability/overview.ru.md), [12 · Развёртывание и релизы](../12-deployment/overview.ru.md)).
3. **Извлечение первых сервисов** постепенно (strangler fig, [13 · Миграция с монолита](../13-migration/overview.ru.md)).
4. По мере роста: саги и outbox, контрактные тесты, шлюз, устойчивость.
5. На большом масштабе: mesh, регионы, FinOps ([14 · Sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md), [18 · Много регионов и стоимость](../18-multi-region-and-cost/overview.ru.md)).

Каждый следующий шаг оправдан только появившейся проблемой, которую решает.

## Нужны ли микросервисы

```python
# A decision helper: a heuristic, not a law. It encodes the questions from the whole track.
def recommend(teams, independent_releases_needed, boundaries_clear, can_operate):
    if teams <= 1 or not independent_releases_needed:
        return "modular monolith"
    if not boundaries_clear:
        return "modular monolith first; find boundaries, then extract"
    if not can_operate:
        return "build the platform first (CI/CD, observability, on-call), then extract"
    return "microservices, extracted gradually (strangler fig)"

cases = {
    "startup, 1 team":                   (1, False, False, False),
    "5 teams, unclear domain":           (5, True,  False, True),
    "5 teams, clear domain, no platform":(5, True,  True,  False),
    "12 teams, clear domain, platform":  (12, True, True,  True),
}
for name, args in cases.items():
    print(f"{name:36} -> {recommend(*args)}")
```

Вывод:

```text
startup, 1 team                      -> modular monolith
5 teams, unclear domain              -> modular monolith first; find boundaries, then extract
5 teams, clear domain, no platform   -> build the platform first (CI/CD, observability, on-call), then extract
12 teams, clear domain, platform     -> microservices, extracted gradually (strangler fig)
```

### Разбор

- Один стартап с одной командой остаётся на модульном монолите.
- Пять команд с неясной областью: сначала искать границы внутри монолита, а потом выделять.
- Пять команд с ясной областью, но без платформы: сначала платформа (выпуск, наблюдаемость, дежурства), и только потом сервисы.
- Двенадцать команд с ясной областью и платформой: микросервисы, извлекаемые постепенно.
- Это эвристика: она кодирует вопросы всего трека ([01 · Что такое микросервисы](../01-what-are-microservices/overview.ru.md), [13 · Миграция с монолита](../13-migration/overview.ru.md), [16 · Организация и владение](../16-organization/overview.ru.md), [17 · Антипаттерны](../17-antipatterns/overview.ru.md)), а не заменяет анализ конкретной ситуации.

## Сценарий: первые двенадцать месяцев

Чтобы увидеть, как паттерны вводятся во времени, проследим вымышленный, но типичный путь магазина. Это иллюстрация порядка решений, а не отчёт о реальной компании.

### Месяцы 1–3: монолит с модулями

Одна команда выпускает модульный монолит: заказы, склад, оплата — отдельные модули с чёткими интерфейсами внутри. Транзакции обычные, наблюдаемость — логи и несколько метрик. Паттернов распределённых систем нет, и они не нужны: операции атомарны, выпуск один. Команда учится выделять границы по возможностям ([02 · Декомпозиция](../02-decomposition/overview.ru.md)).

### Месяцы 4–6: рост и платформа

Команд стало три, релизы мешают друг другу. Решение — не сразу микросервисы, а платформа: автоматический выпуск, структурные логи, метрики с перцентилями, дежурства ([09 · Наблюдаемость](../09-observability/overview.ru.md), [12 · Развёртывание и релизы](../12-deployment/overview.ru.md)). Меряют: доля релизов с несколькими командами, время от коммита до продукции. Модули монолита подтверждают границы: изменения в основном затрагивают один модуль.

### Месяцы 7–9: первые сервисы

Из монолита выносят отзывы и рассылки: слабо связанные части ([13 · Миграция с монолита](../13-migration/overview.ru.md)). Появляются шлюз, база на сервис, таймауты и повторы, контрактные тесты на первых стыках ([05 · Шлюз и обнаружение сервисов](../05-gateway-and-discovery/overview.ru.md), [06 · Устойчивость](../06-resilience/overview.ru.md), [11 · Тестирование](../11-testing/overview.ru.md)). Команда впервые сталкивается с итоговой согласованностью и идемпотентностью ([03 · Взаимодействие сервисов](../03-communication/overview.ru.md)).

### Месяцы 10–12: согласованность и выпуски

Оформление заказа затрагивает несколько сервисов — вводят сагу с компенсациями и outbox ([07 · Саги и согласованность](../07-sagas-and-consistency/overview.ru.md)). Выпуски становятся канареечными, рискованные функции прячут за выключателями ([12 · Развёртывание и релизы](../12-deployment/overview.ru.md)). Контракты событий проходят проверку совместимости ([15 · Версионирование и эволюция контрактов](../15-versioning-and-evolution/overview.ru.md)). Границы команд подгоняют под сервисы ([16 · Организация и владение](../16-organization/overview.ru.md)).

### Что не вводили и почему

| Что | Почему не нужно на этом этапе |
|---|---|
| service mesh | мало сервисов и языков, библиотеки справляются ([14 · Sidecar и service mesh](../14-sidecar-and-service-mesh/overview.ru.md)) |
| несколько регионов | клиенты рядом, требование доступности умеренное ([18 · Много регионов и стоимость](../18-multi-region-and-cost/overview.ru.md)) |
| event sourcing | нет домена, где история ценна сама по себе ([08 · Событийная архитектура](../08-event-driven/overview.ru.md)) |
| вынос ядра (заказы и оплата) | границы ещё уточняются, риск максимален |

### Какие вопросы задавали на каждом шаге

1. Какую проблему мы решаем сейчас?
2. Какой самый простой приём её решает?
3. Что нужно иметь заранее (платформа, мониторинг)?
4. Как мы поймём, что стало лучше?
5. Как откатиться, если нет?

### Почему этот путь устойчив

Каждый шаг решает уже ощутимую проблему, выпускается малыми порциями и сопровождается измерением. Команда накапливает опыт вместе со сложностью. Не появляется паттернов «на вырост», которые стоят денег и не дают выгоды. При этом нет «момента миграции»: система эволюционирует непрерывно ([13 · Миграция с монолита](../13-migration/overview.ru.md), [17 · Антипаттерны](../17-antipatterns/overview.ru.md)).

### Чему учит этот путь

Микросервисы — не цель, а средство снять конкретные ограничения. Путь от монолита к сервисам состоит из решений, которые можно обосновать, измерить и при необходимости отменить. Если в какой-то момент монолит перестал мешать, дальнейшее дробление не требуется.

## Когда использовать

| Ситуация | Что делать |
|---|---|
| одна команда, нет потребности в независимых релизах | модульный монолит |
| несколько команд мешают друг другу | искать границы, строить платформу, извлекать |
| нужно оформить операцию через несколько сервисов | сага, outbox, идемпотентность |
| нужно знать, где сбой | логи с общим идентификатором, метрики, трассировка |
| не подходит: копировать архитектуру крупной компании | её проблемы и ресурсы не ваши |

Сравнение подходов к архитектуре:

| Критерий | Модульный монолит | Микросервисы | Распределённый монолит |
|---|---|---|---|
| независимые команды | ограниченно | да | нет |
| сложность эксплуатации | низкая | высокая | высокая |
| согласованность | транзакции | саги, итоговая | смешанная |
| когда уместно | малые и средние команды | много команд, ясные границы | почти никогда |

## Попробуйте сами

1. В сквозной модели отправьте повторный запрос с новым ключом (`k1-retry`). Что произойдёт со складом и событиями?
2. В модели «Нужны ли микросервисы» поставьте 8 команд, ясную область, платформу есть, но независимые релизы не нужны. Какая рекомендация?
3. Что изменится в логе заказа 2, если оплата пройдёт?

<details><summary>Ответы</summary>

1. Создаётся второй заказ (`order 2 confirmed`), склад уменьшается до 1, событий два: без одного и того же ключа система не отличает повтор от нового заказа. Поэтому ключ должен создавать клиент и повторно отправлять неизменным.
2. `modular monolith`: независимые релизы не нужны, значит нет потребности платить за распределённость.
3. Строки компенсации (`stock released`) не появятся: будут `stock reserved` и `payment taken`.

</details>

## Типичные ошибки новичков

- ❌ Вводить все паттерны сразу.
- ❌ Копировать архитектуру большой компании.
- ❌ Начинать с технологий, а не с границ по возможностям.
- ❌ Строить сервисы без платформы и наблюдаемости.
- ❌ Не проверять, что команды и границы совпадают.

## Итоги

- Паттерны работают вместе: каждый закрывает риск, возникающий из-за другого.
- Операция через несколько сервисов: сага, идемпотентность, outbox.
- Наблюдаемость и безопасность — часть системы, а не надстройка.
- Паттерны вводят по мере нужды: монолит, платформа, извлечение, масштаб.
- Микросервисы оправданы многими командами, ясными границами и зрелой платформой.

**Дальше:** закрепление — квиз и упражнения этого модуля; затем стоит вернуться к [обзору трека](../../overview.ru.md) и пройти материал, в котором есть пробелы.

## Связанные материалы

- [Предыдущий модуль: несколько регионов и стоимость](../18-multi-region-and-cost/overview.ru.md)
- [Обзор трека](../../../microservices/overview.ru.md)
- [System design: архитектурные стили](../../../system-design/modules/11-architecture-styles/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)

## Источники

- [Microsoft. Microservices architecture style](https://learn.microsoft.com/azure/architecture/guide/architecture-styles/microservices)
- [Martin Fowler. Microservices](https://martinfowler.com/articles/microservices.html)
- [Microservices.io. Pattern language](https://microservices.io/patterns/index.html)
- [Sam Newman. Building Microservices (2nd ed.), O'Reilly 2021](https://www.oreilly.com/library/view/building-microservices-2nd/9781492034018/)
