---
title: "Основы распределённых систем: базовая теория"
lang: ru
track: distributed-systems
kind: module
doc: basics
slug: 01-fundamentals
part: 1
tags: [distributed-systems, failure-models, partial-failure, idempotency, tail-latency, availability, timeout, fallacies-of-distributed-computing]
versions: "Python 3.14"
status: draft
updated: 2026-12-24
---

# Основы распределённых систем: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Сети](../../../networks/overview.ru.md) (общее представление) · **Время:** ~2 ч

Программа на одной машине либо работает, либо падает целиком. Распределённая система — набор машин, общающихся по сети, — ведёт себя иначе: часть узлов может работать, часть — нет, сообщения теряются, задерживаются и дублируются, а определить, что случилось, часто **невозможно**. Этот модуль объясняет, почему это трудно, на симуляциях Python 3.14 (с фиксированным начальным значением генератора, поэтому числа воспроизводимы). Вывод скопирован из запусков.

## О чём этот модуль

Программа на одной машине либо работает, либо падает целиком. Распределённая система — набор машин, общающихся по сети, — ведёт себя иначе: часть узлов жива, часть нет, сообщения теряются, задерживаются и дублируются, а то, что произошло, часто невозможно узнать. Модуль объясняет, почему это принципиально трудно, и вводит три инструмента: тайм-аут как единственный сигнал, идемпотентность как способ безопасно повторять запросы и арифметику доступности для цепочек и реплик. Сквозной пример — списание денег за заказ интернет-магазина. Пререквизит — общее представление о [сетях](../../../networks/overview.ru.md): запрос и ответ идут по ненадёжному каналу. Основы Python (классы, словари) — из [трека Python](../../../python/modules/05-oop/basics.ru.md).

К концу модуля читатель умеет:

- перечислить исходы одного запроса и объяснить, почему клиент их не различает;
- объяснить, чем опасен повтор запроса без идемпотентности;
- посчитать доступность цепочки зависимостей и набора реплик;
- назвать допущение независимости отказов и когда оно нарушается.

## Частичный отказ

На одной машине отказ — «всё или ничего». В распределённой системе возможен **частичный отказ** (partial failure): один узел упал, другой медленный, сеть между третьим и четвёртым разорвана, а остальное работает. Хуже того, отказы **недетерминированы**: один и тот же запрос то проходит, то нет.

Главная трудность: клиент отправил запрос и не получил ответа. Что случилось?

1. запрос потерян — работа не выполнена;
2. сервер выполнил работу, но ответ потерян — работа **выполнена**;
3. сервер ещё работает или завис — ответ придёт позже;
4. сервер упал.

С точки зрения клиента все четыре случая выглядят одинаково: **таймаут**. Проверим на симуляции сети, теряющей 10% сообщений в каждую сторону:

```python
import random

class Server:
    def __init__(self):
        self.balance, self.executed, self.seen = 1000, 0, {}

    def withdraw(self, amount, request_id=None):
        if request_id is not None and request_id in self.seen:      # idempotent: a repeated request is answered, not executed again
            return self.seen[request_id]
        self.balance -= amount
        self.executed += 1
        if request_id is not None:
            self.seen[request_id] = "ok"
        return "ok"

def call(server, amount, rng, loss=0.1, request_id=None):
    """The network may lose the request or the response. The client only sees "ok" or "timeout"."""
    if rng.random() < loss:
        return "timeout"                                            # the request was lost: nothing happened
    server.withdraw(amount, request_id)
    if rng.random() < loss:
        return "timeout"                                            # the response was lost: the work WAS done
    return "ok"
```

```python
# (Server, call from above)
rng = random.Random(7)
server, outcomes = Server(), {"ok": 0, "timeout": 0}
for _ in range(1000):
    outcomes[call(server, 1, rng)] += 1
timeouts_but_done = server.executed - outcomes["ok"]
print("calls: 1000   ok:", outcomes["ok"], "  timeouts:", outcomes["timeout"])
print("withdrawals actually executed:", server.executed)
print("timeouts where the work WAS done:", timeouts_but_done, "of", outcomes["timeout"])
```

```text
calls: 1000   ok: 800   timeouts: 200
withdrawals actually executed: 896
timeouts where the work WAS done: 96 of 200
```

Из 1000 вызовов 200 завершились таймаутом, но сервер выполнил 896 списаний, а успешных ответов клиент получил 800. Значит, в **96 из 200** таймаутов работа была выполнена: клиент не знает, выполнена она или нет.

## Повтор опасен без идемпотентности

Самое простое решение — повторять запрос, пока не придёт «ok». Но повтор после потери **ответа** выполнит работу дважды:

```python
# (Server, call from above)
def pay_with_retries(request_id=None, n=1000, seed=7):
    rng, server = random.Random(seed), Server()
    for i in range(n):
        while call(server, 1, rng, request_id=None if request_id is None else i) != "ok":
            pass                                                    # retry until we see "ok"
    return server

naive = pay_with_retries()
safe = pay_with_retries(request_id=True)
print("naive retries : 1000 payments requested, withdrawn =", naive.executed, " balance =", naive.balance)
print("with request id: 1000 payments requested, withdrawn =", safe.executed, " balance =", safe.balance)
```

```text
naive retries : 1000 payments requested, withdrawn = 1107  balance = -107
with request id: 1000 payments requested, withdrawn = 1000  balance = 0
```

Наивные повторы списали 1107 раз вместо 1000, и баланс ушёл в минус (−107). Если у запроса есть уникальный **идентификатор**, а сервер запоминает уже обработанные, повтор безвреден: 1000 списаний, баланс 0. Это свойство называется **идемпотентностью** (idempotency): повторное выполнение даёт тот же результат, что одно. Подробнее — в [модуле 03](../03-communication/basics.ru.md).

## Хвостовая задержка и веер запросов

Пользовательский запрос часто обращается к десяткам сервисов. Если каждый вызов медленный с вероятностью 1%, то запрос с веером в 100 вызовов окажется медленным почти всегда:

```python
import random
rng = random.Random(1)
P_SLOW = 0.01                                    # each backend call is slow (>1 s) with probability 1%
def request(fanout):
    return any(rng.random() < P_SLOW for _ in range(fanout))
for fanout in (1, 10, 100):
    slow = sum(request(fanout) for _ in range(20_000)) / 20_000
    print(f"fan-out {fanout:>3}: share of slow user requests = {slow:6.3f}   (theory {1 - (1 - P_SLOW) ** fanout:.3f})")
```

```text
fan-out   1: share of slow user requests =  0.011   (theory 0.010)
fan-out  10: share of slow user requests =  0.095   (theory 0.096)
fan-out 100: share of slow user requests =  0.631   (theory 0.634)
```

При веере 1 медленных запросов около 1%, при веере 10 — около 9,5%, при веере 100 — **63%** (теория: 1 − 0,99ⁿ). Поэтому в распределённых системах важна не средняя, а **хвостовая задержка** (tail latency): редкие медленные вызовы доминируют, когда их много.

## Доступность: цепочка и резервирование

```python
def serial(*a):                                  # all components must work
    r = 1.0
    for x in a: r *= x
    return r
def parallel(*a):                                # it is enough that one works
    r = 1.0
    for x in a: r *= (1 - x)
    return 1 - r
print("3 services in a chain, each 99.9%       :", f"{serial(.999, .999, .999):.5f}")
print("one 99% server                          :", f"{.99:.5f}")
print("three independent 99% replicas (any one) :", f"{parallel(.99, .99, .99):.6f}")
minutes = lambda a: (1 - a) * 365 * 24 * 60
print("downtime per year, 99.9% chain of 3      :", round(minutes(serial(.999, .999, .999))), "min")
print("downtime per year, 3 replicas of 99%     :", round(minutes(parallel(.99, .99, .99)), 1), "min")
```

```text
3 services in a chain, each 99.9%       : 0.99700
one 99% server                          : 0.99000
three independent 99% replicas (any one) : 0.999999
downtime per year, 99.9% chain of 3      : 1575 min
downtime per year, 3 replicas of 99%     : 0.5 min
```

Три последовательных сервиса по 99,9% дают всего 99,7% (около 1575 минут простоя в год): надёжность цепочки **ниже** любого звена. Три независимые реплики по 99% дают 99,9999% (около 0,5 минуты в год): резервирование повышает доступность. Но «независимые» — сильное допущение: общие причины (одна стойка, одно обновление, один баг) делают отказы зависимыми.

## Что запомнить

- Распределённую систему отличают частичные отказы и ненадёжная сеть.
- Таймаут не говорит, выполнена ли работа; решение — идемпотентные запросы.
- Хвостовая задержка нарастает с веером запросов.
- Цепочка зависимостей снижает доступность, независимые реплики повышают её.

## Аналогия: письмо без уведомления о вручении

Вы отправили заказное письмо с просьбой перевести деньги и не получили ответа. Возможны три случая: письмо не дошло, адресат выполнил просьбу, но ответ потерялся, или он ещё не ответил. Снаружи они неотличимы. Отправить второе письмо «на всякий случай» опасно: если первое дошло, деньги переведут дважды. Выход — писать в каждом письме номер обращения: адресат, увидев повторный номер, ответит «уже сделано», а не переведёт ещё раз.

```mermaid
sequenceDiagram
    participant C as Client
    participant N as Network
    participant S as Server
    C->>N: pay(30, key)
    N--xS: request lost (case 1)
    C->>N: pay(30, key)
    N->>S: delivered
    S-->>N: ok
    N--xC: response lost (case 2)
    Note over C: timeout in both cases
    C->>N: retry pay(30, key)
    N->>S: delivered
    S-->>C: ok (already done, balance unchanged)
```

## Сценарий: списание денег и три исхода вызова

`Server.pay` списывает сумму и, если передан ключ идемпотентности, запоминает результат. Словарь `FATES` описывает судьбу вызова: запрос потерян, потерян ответ, всё дошло. Функция `call` моделирует сеть детерминированно (без случайности), чтобы вывод был воспроизводим. Скрипт `ambiguity.py` использует только стандартную библиотеку (Python 3.13):

```python
class Server:
    def __init__(self):
        self.balance, self.seen = 100, {}
    def pay(self, amount, key=None):
        if key is not None and key in self.seen:
            return self.seen[key]              # answered again, not executed again
        self.balance -= amount
        if key is not None:
            self.seen[key] = "ok"
        return "ok"

# One call has four possible fates; the client sees only "ok" or "timeout".
FATES = {
    "request lost":  dict(req_arrives=False, resp_arrives=False),
    "response lost": dict(req_arrives=True,  resp_arrives=False),
    "all fine":      dict(req_arrives=True,  resp_arrives=True),
}

def call(server, amount, fate, key=None):
    if not fate["req_arrives"]:
        return "timeout"
    result = server.pay(amount, key)
    return result if fate["resp_arrives"] else "timeout"

print("1. what the client sees vs what happened")
for name, fate in FATES.items():
    s = Server()
    seen = call(s, 30, fate)
    print(f"  {name:14} client sees {seen:8} server balance {s.balance}")

print("2. retry after a timeout")
for use_key in (False, True):
    s = Server()
    key = "pay-42" if use_key else None
    fate_first = FATES["response lost"]                 # the worst case: work done, answer lost
    first = call(s, 30, fate_first, key)
    second = call(s, 30, FATES["all fine"], key) if first == "timeout" else first
    print(f"  idempotency key: {str(use_key):5} -> {second}, balance {s.balance} (expected 70)")

print("3. availability of a chain vs redundancy")
chain = 0.999 ** 3
replicas = 1 - (1 - 0.99) ** 3
print(f"  3 services in a chain at 99.9%: {chain:.4%}")
print(f"  3 independent replicas at 99%:  {replicas:.4%}")
```

```text
1. what the client sees vs what happened
  request lost   client sees timeout  server balance 100
  response lost  client sees timeout  server balance 70
  all fine       client sees ok       server balance 70
2. retry after a timeout
  idempotency key: False -> ok, balance 40 (expected 70)
  idempotency key: True  -> ok, balance 70 (expected 70)
3. availability of a chain vs redundancy
  3 services in a chain at 99.9%: 99.7003%
  3 independent replicas at 99%:  99.9999%
```

### Разбор

- Блок 1: в двух случаях клиент видит одно и то же — `timeout`, но состояние сервера разное: баланс 100 (запрос потерян) и 70 (ответ потерян). Клиент по своему наблюдению не может узнать, списаны ли деньги. Это главная трудность распределённых систем: тайм-аут говорит «я не получил ответ», а не «работа не сделана».
- Блок 2: худший случай — работа сделана, ответ потерян. Клиент повторяет запрос. Без ключа деньги списаны дважды: баланс 40 вместо 70. С ключом `pay-42` сервер нашёл повторный ключ, вернул прежний результат и не списывал заново: баланс 70. Идемпотентной называют операцию, повтор которой даёт тот же эффект, что и однократное выполнение; для списания её обеспечивает ключ, который клиент генерирует один раз на логическую операцию.
- Блок 3: цепочка из трёх сервисов по 99,9% даёт 99,7%: доступность цепочки ниже любого звена, потому что для успеха нужны все (`0.999³`). Три независимые реплики по 99% дают 99,9999%: отказ всех трёх маловероятен (`1 − 0.01³`). Но «независимые» — сильное допущение: общая стойка, общее обновление и общая ошибка делают отказы зависимыми, и выигрыш исчезает.

## Когда что использовать

| Подход | Подходит | Не подходит, лучше |
|---|---|---|
| повтор с ключом идемпотентности | платежи, создание заказов | безопасные чтения: ключ не нужен |
| повтор без ключа | идемпотентные по природе операции (`PUT` значения, чтение) | списание, отправка письма: нужен ключ |
| не повторять, показать ошибку | действие не критично, пользователь повторит сам | автоматические фоновые процессы |
| избыточность (реплики) | нужна высокая доступность | отказы зависимы: нужны разные зоны, версии |
| одна машина | данные помещаются, допустим простой | требования к доступности выше, чем у одной машины |

Сравнение: на одной машине вызов функции либо вернул результат, либо бросил исключение; в сети есть третий исход — «неизвестно». Идемпотентность — аналог транзакции «ровно один раз», которую сеть сама дать не может: её имитируют ключом и таблицей уже выполненных запросов ([сообщения в системном дизайне](../../../system-design/modules/08-messaging-and-events/basics.ru.md)).

## Попробуйте сами

1. Повторите платёж с другим ключом (`pay-43`) вместо `pay-42`. Каким будет баланс?
2. Посчитайте доступность цепочки из пяти сервисов по 99,9%.
3. Посчитайте доступность трёх независимых реплик по 90%.

<details>
<summary>Ответы</summary>

1. 40: для сервера это новая операция, и она выполняется второй раз. Ключ должен быть постоянным для одной логической операции и генерироваться клиентом один раз, до первой попытки.
2. `0.999⁵ ≈ 0.995`, то есть 99,5%: каждое звено цепочки отнимает долю доступности.
3. `1 − 0.1³ = 0.999`, то есть 99,9%: даже ненадёжные реплики вместе дают высокую доступность — при условии независимости отказов.

</details>

## Итоги

- Распределённая система отличается частичными отказами и ненадёжной сетью.
- Тайм-аут не сообщает, сделана ли работа; безопасный повтор требует идемпотентности.
- Цепочка зависимостей снижает доступность, независимые реплики повышают.
- Независимость отказов — допущение, а не данность.

**Дальше:** если события в разных узлах нельзя упорядочить по часам, как вообще сказать, что произошло раньше? Это тема модуля [«Время и порядок»](../02-time-and-ordering/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md), [экспертная](expert.ru.md).

## Источники

- Deutsch, Gosling. The Eight Fallacies of Distributed Computing (Sun Microsystems, 1994–97)
- Martin Kleppmann. Designing Data-Intensive Applications, chapter 8 (O'Reilly)
- Dean, Barroso. The Tail at Scale, Communications of the ACM, 2013
- Chandra, Toueg. Unreliable Failure Detectors for Reliable Distributed Systems, JACM 1996
- Python: random
- Lamport. Distribution (email, 1987)
