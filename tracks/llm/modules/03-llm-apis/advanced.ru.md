---
title: "Работа с API LLM: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 03-llm-apis
part: 1
tags: [llm,api,rest,streaming,sse,rate-limit,retry,backoff,token-cost]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, no network calls"
status: draft
updated: 2026-12-03
---

# Работа с API LLM: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## Потоковый вывод

Сервер может отдавать ответ по частям как **Server-Sent Events** (SSE): строки `data: ...`, разделённые пустыми строками. Клиент разбирает их и показывает текст по мере прихода. Ниже — **упрощённый** формат: у реальных провайдеров события типизированы и устроены сложнее, сверяйте с документацией.

```python
import json

RAW = [
    'event: content_block_delta',
    'data: {"delta": {"text": "Hel"}}',
    '',
    'data: {"delta": {"text": "lo"}}',
    '',
    ': keep-alive comment',
    'data: {"delta": {"text": "!"}}',
    '',
    'data: [DONE]',
]

def parse_sse(lines):
    for line in lines:
        if line.startswith("data: "):
            payload = line[6:]
            if payload == "[DONE]":
                return
            yield json.loads(payload)

text = ""
for event in parse_sse(RAW):
    text += event["delta"]["text"]
    print("partial:", text)
print("final:", text)
```

```text
partial: Hel
partial: Hello
partial: Hello!
final: Hello!
```

Строки-комментарии (`: ...`) и служебные события пропускаются, `[DONE]` завершает поток.

## Повторы и лимиты

Ошибки `429` (лимит) и `5xx` (сбой сервера) временные. Повторяйте с **экспоненциальной задержкой и джиттером** и уважайте подсказку сервера о времени ожидания, если она есть (заголовок `retry-after`). Задержка и «сон» передаются параметром, поэтому код легко тестировать:

```python
import random

class RateLimited(Exception):
    def __init__(self, retry_after=None):
        self.retry_after = retry_after

def call_with_retry(fn, attempts=4, base=1.0, cap=30.0, sleep=lambda s: None, rng=random.Random(0)):
    for n in range(attempts):
        try:
            return fn()
        except RateLimited as e:
            if n == attempts - 1:
                raise
            # honour the server hint, else exponential backoff with full jitter
            delay = e.retry_after if e.retry_after is not None else rng.uniform(0, min(cap, base * 2 ** n))
            print(f"attempt {n + 1} limited, sleeping {delay:.2f}s")
            sleep(delay)

state = {"calls": 0}
def flaky():
    state["calls"] += 1
    if state["calls"] < 3:
        raise RateLimited(retry_after=2.0 if state["calls"] == 1 else None)
    return "ok"

print(call_with_retry(flaky), "after", state["calls"], "calls")
```

```text
attempt 1 limited, sleeping 2.00s
attempt 2 limited, sleeping 1.69s
ok after 3 calls
```

Первый раз сработала подсказка сервера (2.00 с), во второй — случайная задержка. Не повторяйте ошибки клиента (`400`, `401`): повтор не поможет. Для запросов, меняющих состояние, нужна идемпотентность.

## Стоимость

Цена считается отдельно по входным и выходным токенам. Цены в примере **условные**:

```python
# illustrative prices, NOT real: dollars per million tokens
PRICE_IN, PRICE_OUT = 3.0, 15.0

def cost(tokens_in, tokens_out):
    return tokens_in / 1e6 * PRICE_IN + tokens_out / 1e6 * PRICE_OUT

def chat_cost(turns, user_tokens=100, answer_tokens=200):
    total, history = 0.0, 0
    for _ in range(turns):
        total += cost(history + user_tokens, answer_tokens)  # whole history is resent
        history += user_tokens + answer_tokens
    return total

for t in (1, 10, 20):
    print(f"{t:2} turns: ${chat_cost(t):.4f}")
print("20 turns vs 20 x one turn:", round(chat_cost(20) / (20 * chat_cost(1)), 2))
```

```text
 1 turns: $0.0033
10 turns: $0.0735
20 turns: $0.2370
20 turns vs 20 x one turn: 3.59
```

За 20 ходов диалог стоит в 3.59 раза больше, чем 20 независимых одноходовых запросов, потому что история отправляется заново. Снижают расходы обрезкой истории, краткими сводками и кэшированием ([кэширование у Claude](../../../claude/modules/05-prompt-caching/overview.ru.md)).

## Таймауты

Задавайте таймаут на соединение и на ответ; для потока — на паузу между событиями. Без таймаута зависший вызов блокирует поток.

## Лучшие практики

- Подменяйте клиент заглушкой в тестах.
- Логируйте идентификатор запроса и число токенов, не секреты.
- Ограничивайте число повторов и общее время.
- Считайте стоимость до масштабирования.

## Частые ошибки

- ❌ Повтор без задержки → ✅ экспонента с джиттером.
- ❌ Повтор любой ошибки → ✅ только временных.
- ❌ Бесконечные повторы → ✅ предел.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)
- В Python: [Управление потоком и функции](../../../python/modules/03-control-flow-and-functions/overview.ru.md)

## Источники

- [Server-sent events — MDN](https://developer.mozilla.org/en-US/docs/Web/API/Server-sent_events/Using_server-sent_events)
- [Exponential Backoff And Jitter — AWS Architecture Blog](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
- [Rate limits — Anthropic](https://docs.anthropic.com/en/api/rate-limits)
