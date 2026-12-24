---
title: "LLM в production: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 15-production
part: 3
tags: [llm,production,cost,latency,observability,guardrails,fallback,reliability]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-24
---

# LLM в production: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-llm-apis/advanced.ru.md). Код запускался на Python 3.15; сети и моделей нет.

## О чём этот модуль

Прототип с моделью работает на десяти запросах. В продакшене появляются деньги за каждый токен, медленные запросы, сбои поставщика и журналы, куда по неосторожности попадают персональные данные. Модуль показывает, как обернуть вызов модели «шлюзом»: бюджет, кэш, запасная модель при таймауте, структурированный журнал без текстов запросов и метрики задержки по процентилям. Сквозной пример — шлюз справочной магазина. Опирается на [модуль 03](../03-llm-apis/basics.ru.md) (повторы, ограничение скорости и `max_tokens`), [модуль 12](../12-context-engineering/basics.ru.md) (токены определяют стоимость) и [модуль 10](../10-evals/basics.ru.md) (замену модели проверяют оценкой); словари и исключения — из [трека Python](../../../python/modules/06-exceptions-and-context-managers/basics.ru.md).

К концу модуля читатель умеет:

- посчитать стоимость запроса и остановить траты по бюджету до их совершения;
- объяснить, почему задержку смотрят по p95, а не по среднему;
- построить запасной путь при таймауте основной модели;
- вести журнал без текстов запросов и ключей;
- назвать риски кэширования ответов.

## Стоимость

Платят за входные и выходные токены ([экономика токенов](../01-how-llms-work/advanced.ru.md#экономика-токенов)). Приёмы: короткие промпты, кэширование префикса ([модуль 12](../12-context-engineering/advanced.ru.md#кэширование-промпта)), маленькая модель для простого, лимит `max_tokens`. Защита от неожиданных счетов — бюджет, который отказывает **до** траты:

```python
class BudgetExceeded(Exception):
    pass

class Budget:
    def __init__(self, limit):
        self.limit, self.spent = limit, 0.0

    def charge(self, cost):
        # refuse before spending, not after
        if self.spent + cost > self.limit:
            raise BudgetExceeded(f"{self.spent + cost:.2f} > {self.limit:.2f}")
        self.spent += cost

b = Budget(1.00)
for c in (0.4, 0.4, 0.4):
    try:
        b.charge(c)
        print("ok, spent", round(b.spent, 2))
    except BudgetExceeded as e:
        print("blocked:", e)
```

```text
ok, spent 0.4
ok, spent 0.8
blocked: 1.20 > 1.00
```

## Задержка

Пользователи чувствуют хвост: пара медленных запросов портит впечатление, а среднее его скрывает. Смотрите перцентили:

```python
import math

def percentile(values, p):
    # nearest-rank definition
    s = sorted(values)
    k = max(1, math.ceil(p / 100 * len(s)))
    return s[k - 1]

latencies = [0.8, 0.9, 1.0, 1.1, 1.2, 1.0, 0.9, 1.1, 1.0, 9.5]
print("mean", round(sum(latencies) / len(latencies), 2))
print("p50", percentile(latencies, 50), "p95", percentile(latencies, 95))
```

```text
mean 1.85
p50 1.0 p95 9.5
```

Среднее 1.85 с выглядит приемлемо, но p95 равен 9.5 с: один из десяти запросов был в разы медленнее. Для длинных ответов важно время до первого токена: потоковый вывод ([модуль 03](../03-llm-apis/advanced.ru.md#потоковый-вывод)) улучшает ощущение скорости.

## Логи

Пишите структурные записи: идентификатор запроса, модель, токены, задержка, статус. Не пишите тексты промптов, ответы с персональными данными и ключи:

```python
import json

def log_record(request_id, model, tokens_in, tokens_out, latency_s, status):
    # no prompt text and no keys: store ids and numbers
    return json.dumps({"request_id": request_id, "model": model, "tokens_in": tokens_in,
                       "tokens_out": tokens_out, "latency_s": latency_s, "status": status},
                      sort_keys=True)

print(log_record("r-1", "<model>", 120, 80, 1.2, "ok"))
```

```text
{"latency_s": 1.2, "model": "<model>", "request_id": "r-1", "status": "ok", "tokens_in": 120, "tokens_out": 80}
```

## Типичные ошибки новичков

- ❌ Смотреть только на среднее → ✅ перцентили.
- ❌ Нет лимита расходов → ✅ бюджет.
- ❌ Логировать промпты целиком → ✅ идентификаторы и числа.

## Аналогия: касса с лимитом и запасной кассой

Магазин, в котором покупатели платят за каждое слово консультанта, ставит между покупателем и консультантом администратора. Тот ведёт счётчик расходов и закрывает кассу, когда лимит исчерпан; не задаёт повторно вопрос, на который уже есть ответ в блокноте (кэш); отправляет покупателя к младшему консультанту, если старший не отвечает; записывает в журнал номер обращения, длительность и итог, но не пересказ разговора. Администратор — это шлюз.

```mermaid
flowchart TD
    R[request] --> C{in cache?}
    C -->|yes| A[answer, cost 0]
    C -->|no| B[big model]
    B -->|timeout| S[small model]
    B --> BU{budget allows?}
    S --> BU
    BU -->|no| P[service paused]
    BU -->|yes| A2[answer + cache + log]
```

## Сценарий: шлюз с бюджетом, кэшем и запасной моделью

`Gateway.ask` проверяет кэш по хэшу запроса, вызывает большую модель, при `TimeoutError` переходит на малую, перед записью результата списывает стоимость с `Budget` (отказ происходит до траты) и пишет JSON-запись без текста запроса. Модели — детерминированные заглушки: у большой модели таймаут на запросах длиннее 300 символов, задержка растёт с длиной. Цены в `PRICE` придуманы для примера. Скрипт `gateway.py` использует только стандартную библиотеку (Python 3.13):

```python
import hashlib
import json
import math

PRICE = {"big": (3.0, 15.0), "small": (0.25, 1.25)}      # dollars per million tokens (in, out), made-up

class BudgetExceeded(Exception):
    pass

class Budget:
    def __init__(self, limit):
        self.limit, self.spent = limit, 0.0
    def charge(self, cost):
        if self.spent + cost > self.limit:                 # refuse before spending
            raise BudgetExceeded(f"{self.spent + cost:.4f} > {self.limit:.4f}")
        self.spent += cost

def cost_of(model, tin, tout):
    pin, pout = PRICE[model]
    return (tin * pin + tout * pout) / 1e6

def percentile(values, p):
    s = sorted(values)
    return s[max(1, math.ceil(p / 100 * len(s))) - 1]

class FakeModel:
    """Deterministic stand-in: latency depends on the prompt, 'big' is flaky on long prompts."""
    def __init__(self, name):
        self.name = name
    def __call__(self, prompt):
        tin, tout = len(prompt) // 4, 40
        latency = (0.5 if self.name == "small" else 1.0) + tin / 100
        if self.name == "big" and len(prompt) > 300:
            raise TimeoutError("upstream timeout")
        return {"text": f"answer from {self.name}", "tin": tin, "tout": tout, "latency": round(latency, 2)}

class Gateway:
    def __init__(self, budget):
        self.budget, self.cache, self.logs, self.latencies = budget, {}, [], []
    def ask(self, request_id, prompt):
        key = hashlib.sha256(prompt.encode()).hexdigest()[:8]
        if key in self.cache:
            self._log(request_id, "cache", 0, 0, 0.0, "hit")
            return self.cache[key]
        for model in ("big", "small"):                     # fallback to the cheaper model
            try:
                r = FakeModel(model)(prompt)
            except TimeoutError:
                self._log(request_id, model, 0, 0, 0.0, "timeout")
                continue
            try:
                self.budget.charge(cost_of(model, r["tin"], r["tout"]))
            except BudgetExceeded:
                self._log(request_id, model, r["tin"], r["tout"], r["latency"], "budget")
                return "service paused: budget used up"
            self.cache[key] = r["text"]
            self.latencies.append(r["latency"])
            self._log(request_id, model, r["tin"], r["tout"], r["latency"], "ok")
            return r["text"]
        return "service unavailable"
    def _log(self, rid, model, tin, tout, lat, status):
        # ids and numbers only: no prompt text, no personal data
        self.logs.append(json.dumps({"id": rid, "model": model, "in": tin, "out": tout,
                                     "lat": lat, "status": status}, sort_keys=True))

gw = Gateway(Budget(0.0016))
requests = [("r1", "Where is my parcel?"),
            ("r2", "Where is my parcel?"),                  # same prompt: served from the cache
            ("r3", "x" * 400),                              # long prompt: big times out, small answers
            ("r4", "Refund policy? " * 20),
            ("r5", "Can I change my email?")]
for rid, prompt in requests:
    print(rid, "->", gw.ask(rid, prompt))
print()
print("\n".join(gw.logs))
print(f"spent {gw.budget.spent:.4f} of {gw.budget.limit}; "
      f"p50 {percentile(gw.latencies, 50)} p95 {percentile(gw.latencies, 95)}")
```

```text
r1 -> answer from big
r2 -> answer from big
r3 -> answer from small
r4 -> answer from big
r5 -> service paused: budget used up

{"id": "r1", "in": 4, "lat": 1.04, "model": "big", "out": 40, "status": "ok"}
{"id": "r2", "in": 0, "lat": 0.0, "model": "cache", "out": 0, "status": "hit"}
{"id": "r3", "in": 0, "lat": 0.0, "model": "big", "out": 0, "status": "timeout"}
{"id": "r3", "in": 100, "lat": 1.5, "model": "small", "out": 40, "status": "ok"}
{"id": "r4", "in": 75, "lat": 1.75, "model": "big", "out": 40, "status": "ok"}
{"id": "r5", "in": 5, "lat": 1.05, "model": "big", "out": 40, "status": "budget"}
spent 0.0015 of 0.0016; p50 1.5 p95 1.75
```

### Разбор

- `r2` повторяет `r1`: ответ взят из кэша, в журнале `model: cache`, `status: hit`, токены и задержка нулевые, бюджет не тронут. Кэшируют только то, что не зависит от пользователя: ответ, в котором есть данные конкретного заказа, нельзя отдавать другому, и такие запросы в кэш не кладут.
- У `r3` большая модель вернула таймаут: в журнале две записи — `timeout` у `big` и `ok` у `small`. Пользователь получил ответ, хотя основная модель недоступна. Замена модели меняет качество, поэтому запасную модель проверяют оценкой на том же датасете ([модуль 10](../10-evals/basics.ru.md)).
- На `r5` бюджет 0.0016 исчерпан: потрачено 0.0015, а очередной запрос стоит больше остатка. Шлюз вернул «service paused» и записал `status: budget`. Отказ происходит до траты, поэтому лимит не превышен ни на цент. Без такой защиты ошибка в цикле агента ([модуль 08](../08-agents/basics.ru.md)) приводит к неожиданному счёту.
- Журнал содержит идентификатор, модель, число токенов, задержку и статус, но не текст запроса и не ответ. По таким записям строят панели и разбирают инциденты, не рискуя утечкой персональных данных. Если нужны тексты для отладки, их хранят отдельно, с ограниченным доступом и сроком хранения.
- Метрики: `p50` 1.5 и `p95` 1.75 считаются по успешным ответам. Среднее скрывает хвост: десять быстрых и один медленный запрос дают приемлемое среднее, а пользователь запомнит медленный. Поэтому цели по задержке ставят на p95 и p99.

## Когда что использовать

| Приём | Что даёт | Риск |
|---|---|---|
| бюджет | предел расходов | отказ полезным пользователям, когда лимит мал |
| кэш | дешевле и быстрее | устаревший ответ, утечка между пользователями |
| запасная модель | доступность | другое качество |
| малая модель для простых задач | экономия | ошибки на сложных запросах |
| ограничение `max_tokens` | предел стоимости ответа | обрезанный ответ |
| журнал без текстов | безопасность | сложнее отладка |

Сравнение: шлюз к модели — то же, что слой устойчивости перед любым внешним сервисом: таймауты, повторы, предохранитель, кэш, метрики. Отличие в том, что у модели ещё и цена зависит от объёма текста, поэтому бюджет — обязательная часть. Похожие приёмы для обычных сервисов описаны в [наблюдаемости](../../../observability/overview.ru.md) и [надёжности микросервисов](../../../microservices/overview.ru.md).

## Попробуйте сами

1. Подайте запросы длиной 300 и 301 символ. Какая модель ответит на каждый?
2. Поставьте бюджет 1.0 и повторите пять запросов. Что получит `r5`?
3. Сравните `cost_of("big", 1000, 1000)` и `cost_of("small", 1000, 1000)`.

<details>
<summary>Ответы</summary>

1. 300 символов — `big`, 301 — `small`: порог таймаута задан строгим неравенством `> 300`.
2. Нормальный ответ от `big`: расходов хватает, пауза не включается.
3. `0.018` и `0.0015`: большая модель в двенадцать раз дороже на тех же токенах — отсюда выгода от малой модели для простых задач.

</details>

## Итоги

- Стоимость зависит от токенов; бюджет отказывает до траты.
- Задержку смотрят по процентилям, а не по среднему.
- Запасная модель сохраняет доступность, но меняет качество — его проверяют оценкой.
- Журнал — идентификаторы и числа, без текстов, персональных данных и ключей.
- Кэш допустим только для ответов, не зависящих от пользователя.

**Дальше:** шлюз защищает от сбоев и расходов, но не от злого текста во входных данных: документ или письмо может содержать команды для модели. Эти угрозы — в модуле [«Безопасность»](../16-security/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [14 · Дообучение](../14-fine-tuning/overview.ru.md)

## Источники

- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [Site Reliability Engineering: Monitoring Distributed Systems — Google](https://sre.google/sre-book/monitoring-distributed-systems/)
