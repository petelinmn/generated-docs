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
updated: 2026-12-03
---

# LLM в production: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-llm-apis/advanced.ru.md). Код запускался на Python 3.15; сети и моделей нет.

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

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [14 · Дообучение](../14-fine-tuning/overview.ru.md)

## Источники

- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
- [Site Reliability Engineering: Monitoring Distributed Systems — Google](https://sre.google/sre-book/monitoring-distributed-systems/)
