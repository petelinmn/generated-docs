---
title: "Observability: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 15-observability
part: 3
tags: [claude, observability, opentelemetry, usage, cost]
versions: "Claude Code 2.1.332; anthropic 2.14.0; Usage and Cost Analytics API"
status: draft
updated: 2026-12-24
---

# Observability: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md), [14 · Evals](../14-evals/overview.ru.md)

## О чём этот модуль

Приложение на API стоит денег и иногда ошибается, а без записей невозможно ответить, сколько стоил запрос, как быстро он выполнился и чем закончился. Модуль объясняет, что стоит наблюдать, как писать одну JSON-строку на запрос с учётом кэша и как не записать в журнал лишнего; сквозной сценарий на Python запускает функцию `logged_create` из модуля на поддельном клиенте и считает стоимость. Опирается на [модуль 02](../02-messages-api/basics.ru.md) (поля ответа: `usage`, `stop_reason`) и [модуль 05](../05-prompt-caching/basics.ru.md) (чтение и запись кэша тарифицируются по-разному). Общие принципы журналов и метрик — в треке [наблюдаемости](../../../observability/overview.ru.md).

К концу модуля читатель умеет:

- назвать, что наблюдать у вызовов API;
- писать структурированную строку журнала на каждый запрос;
- считать стоимость с учётом кэшированных токенов;
- не записывать тексты запросов и ключи.

## Как проверялся материал

Функция логирования запускалась с SDK `anthropic` 2.14.0 против локальной заглушки. Телеметрия Claude Code 2.1.332 проверена по-настоящему: она отправлялась в локальный OTLP-приёмник. Analytics API требует ключа администратора и не вызывался.

## Что наблюдать

| Вопрос | Откуда ответ |
|---|---|
| сколько стоит | `usage` |
| насколько быстро | время запроса и до первого токена |
| чем закончилось | `stop_reason`, код ошибки |
| какой это был запрос | `request-id` |

## Записывать каждый запрос

```python
# usage_log.py
import json
import time

# USD per million tokens: (input, output, cache read). Check the pricing page before relying on it.
PRICES = {"claude-opus-5-5": (4.00, 20.00, 0.20), "claude-sonnet-5-5": (2.00, 10.00, 0.10)}


def cost_usd(model, input_tokens, output_tokens, cache_read=0, cache_write_5m=0):
    price_in, price_out, price_read = PRICES[model]
    return (input_tokens * price_in + output_tokens * price_out
            + cache_read * price_read + cache_write_5m * price_in * 1.25) / 1_000_000


def logged_create(client, log=print, **params):
    started = time.perf_counter()
    response = client.messages.create(**params)
    u = response.usage
    log(json.dumps({
        "model": response.model, "request_id": response._request_id, "stop_reason": response.stop_reason,
        "latency_ms": round((time.perf_counter() - started) * 1000),
        "input_tokens": u.input_tokens, "output_tokens": u.output_tokens,
        "cache_read": u.cache_read_input_tokens or 0, "cache_write": u.cache_creation_input_tokens or 0,
        "cost_usd": round(cost_usd(response.model, u.input_tokens, u.output_tokens,
                                   u.cache_read_input_tokens or 0, u.cache_creation_input_tokens or 0), 6),
    }))
    return response
```

Каждая строка — один JSON: такие логи легко искать и суммировать. Тексты промптов и ответов здесь намеренно не пишутся: в них могут быть персональные данные.

Все входные токены складываются из трёх полей: `input_tokens` (после последней точки кэша), `cache_creation_input_tokens` и `cache_read_input_tokens`. Они стоят по-разному.

Цены в коде — снимок на момент подготовки (USD за миллион токенов); они меняются, а модели с длинным контекстом могут иметь свои правила.

## Console

Расход и стоимость по организации видны в Claude Console без своего кода.

## Частые ошибки новичков

- Считать только `input_tokens` и терять кэшированную часть.
- Не сохранять `request-id`.
- Писать в лог промпты и ключи.

## Аналогия: счётчик и чек

Каждый запрос — поездка на такси: по чеку видно маршрут, время и стоимость. Если чек потерян, спор с водителем не разрешить. `request-id` — номер чека, по которому поддержка находит конкретную поездку, а в чеке нет адреса пассажира: личные данные туда не переписывают.

```mermaid
flowchart TD
  A[application] --> L[logged_create]
  L --> API[messages.create]
  API --> L
  L --> J[one JSON line: model, request_id, stop_reason, tokens, cost]
  J --> S[log storage]
  S --> Q[search and aggregation]
```

## Сценарий: одна строка журнала на запрос

`cost_usd` и `logged_create` взяты из модуля без изменений. Класс `FakeMessages` подменяет клиента: возвращает ответ с заданным `usage` и номером запроса, поэтому сценарий не требует ключа и сети. Первый запрос записывает 5000 токенов в кэш, второй их читает. Цены в `PRICES` — снимок из модуля, перед использованием сверьте их со страницей тарифов. Скрипт `usage_log.py` использует только стандартную библиотеку (Python 3.13):

```python
"""logged_create from the module, run against a fake client (no network, no key)."""
import json
import time
from types import SimpleNamespace as NS

# USD per million tokens: (input, output, cache read). Snapshot from the module; check the pricing page.
PRICES = {"claude-opus-5-5": (4.00, 20.00, 0.20), "claude-sonnet-5-5": (2.00, 10.00, 0.10)}

def cost_usd(model, input_tokens, output_tokens, cache_read=0, cache_write_5m=0):
    price_in, price_out, price_read = PRICES[model]
    return (input_tokens * price_in + output_tokens * price_out
            + cache_read * price_read + cache_write_5m * price_in * 1.25) / 1_000_000

def logged_create(client, log=print, **params):
    started = time.perf_counter()
    response = client.messages.create(**params)
    u = response.usage
    log(json.dumps({
        "model": response.model, "request_id": response._request_id, "stop_reason": response.stop_reason,
        "latency_ms": round((time.perf_counter() - started) * 1000),
        "input_tokens": u.input_tokens, "output_tokens": u.output_tokens,
        "cache_read": u.cache_read_input_tokens or 0, "cache_write": u.cache_creation_input_tokens or 0,
        "cost_usd": round(cost_usd(response.model, u.input_tokens, u.output_tokens,
                                   u.cache_read_input_tokens or 0, u.cache_creation_input_tokens or 0), 6),
    }))
    return response

class FakeMessages:
    def __init__(self, usages):
        self.usages = list(usages)
        self.n = 0
    def create(self, **params):
        u = self.usages.pop(0)
        self.n += 1
        return NS(model=params["model"], _request_id=f"req_demo_{self.n}",
                  stop_reason="end_turn", usage=NS(**u))

usages = [
    dict(input_tokens=200, output_tokens=300, cache_read_input_tokens=None, cache_creation_input_tokens=5000),
    dict(input_tokens=200, output_tokens=300, cache_read_input_tokens=5000, cache_creation_input_tokens=None),
]
client = NS(messages=FakeMessages(usages))
lines = []
for _ in usages:
    logged_create(client, log=lines.append, model="claude-sonnet-5-5", max_tokens=1024, messages=[])
for line in lines:
    print(line)
total = sum(json.loads(l)["cost_usd"] for l in lines)
print("total:", round(total, 6))
print("naive, input_tokens only:", cost_usd("claude-sonnet-5-5", 200, 300) * 2)
print("prompt and key in log:", any("messages" in l or "sk-" in l for l in lines))
```

```text
{"model": "claude-sonnet-5-5", "request_id": "req_demo_1", "stop_reason": "end_turn", "latency_ms": 0, "input_tokens": 200, "output_tokens": 300, "cache_read": 0, "cache_write": 5000, "cost_usd": 0.0159}
{"model": "claude-sonnet-5-5", "request_id": "req_demo_2", "stop_reason": "end_turn", "latency_ms": 0, "input_tokens": 200, "output_tokens": 300, "cache_read": 5000, "cache_write": 0, "cost_usd": 0.0039}
total: 0.0198
naive, input_tokens only: 0.0068
prompt and key in log: False
```

### Разбор

- В первой строке `cache_write: 5000`, стоимость 0.0159 доллара; во второй `cache_read: 5000`, стоимость 0.0039. Чтение кэша стоит в десять раз дешевле входа, поэтому второй запрос заметно дешевле.
- Наивный расчёт только по `input_tokens` даёт 0.0068 вместо 0.0198: кэшированная часть потеряна. `latency_ms` равен 0, потому что поддельный клиент отвечает мгновенно. Последняя строка подтверждает, что в журнале нет текстов сообщений и ключей.

## Когда что использовать

| Способ | Подходит | Не подходит, лучше |
|---|---|---|
| своя строка журнала на запрос | детализация по запросам, свои метрики | быстрый обзор расходов: Console |
| Claude Console | расходы и использование организации без кода | разбор отдельного запроса: `request-id` в логе |
| логирование текстов запросов | отладка в изолированной среде | продакшен с персональными данными |

Сравнение: обычный лог веб-сервера фиксирует путь и время, а здесь добавляются токены и стоимость, потому что цена запроса зависит от его содержимого. В больших системах такие строки собирает общий стек ([наблюдаемость](../../../observability/overview.ru.md)).

## Попробуйте сами

1. Сделайте второй запрос без кэша: `cache_read_input_tokens=None`, `input_tokens=5200`. Какова стоимость?
2. Передайте модель, которой нет в `PRICES`. Что произойдёт?
3. Зачем в журнале `request_id`, если есть время и модель?

<details>
<summary>Ответы</summary>

1. 5200·2 + 300·10 = 13400 микродолларов: 0.0134. Дороже строки с чтением кэша (0.0039): это и есть экономия.
2. `KeyError`: сценарий не знает цены. В реальном коде неизвестную модель лучше логировать с пустой стоимостью, чем ронять запрос.
3. По номеру запроса поддержка находит именно его; время и модель совпадают у многих запросов.

</details>

## Итоги

- Наблюдают стоимость (`usage`), скорость, исход (`stop_reason`, статус) и `request-id`.
- Один запрос — одна JSON-строка: удобно искать и агрегировать.
- Вход складывается из трёх полей, цена у них разная; считать только `input_tokens` нельзя.
- Тексты запросов, ответы и ключи в журнал не пишут.

**Дальше:** как защитить само приложение и ключи, когда в запрос попадает чужой текст, — в модуле [«Безопасность»](../16-security/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [05 · Prompt caching](../05-prompt-caching/overview.ru.md)

## Источники

- [Prompt caching](https://platform.claude.com/docs/en/build-with-claude/prompt-caching)
- [Errors: request id](https://platform.claude.com/docs/en/api/errors)
