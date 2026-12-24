---
title: "Агенты: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 08-agents
part: 2
tags: [llm,agent,agent-loop,planning,memory,multi-agent,guardrails]
versions: "Python 3.12+ (checked on 3.15); stdlib only, scripted model"
status: draft
updated: 2026-12-24
---

# Агенты: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 05](../05-tool-use/overview.ru.md). Модель в примерах — сценарная заглушка; код запускался на Python 3.15.

## О чём этот модуль

Вопрос «сколько стоит заказ A-101 с доставкой?» требует нескольких шагов: найти заказ, узнать тариф по стране, сложить. В [RAG](../07-rag/basics.ru.md) шаги заданы кодом заранее. Агент — это программа, в которой модель сама выбирает следующий шаг по тому, что уже узнала. Модуль показывает цикл агента, защиту от зацикливания, трассу шагов и память, которая сжимается, когда контекст растёт. Сквозной пример — подсчёт стоимости заказа с доставкой. Опирается на [модуль 05](../05-tool-use/basics.ru.md) (вызов инструментов и ограничение шагов), [модуль 07](../07-rag/basics.ru.md) (поиск как один из шагов) и [модуль 01](../01-how-llms-work/basics.ru.md) (контекстное окно ограничено).

К концу модуля читатель умеет:

- отличить агента от цепочки заранее заданных шагов;
- написать цикл агента с остановкой по лимиту и по повторному вызову;
- вести трассу шагов и читать её при отладке;
- сжимать историю в сводку и назвать цену такого сжатия;
- решить, нужен ли агент в задаче.

## Цикл агента

1. Модель получает цель и накопленные наблюдения.
2. Выбирает действие: вызвать инструмент или завершить.
3. Код выполняет действие и добавляет результат в наблюдения.
4. Повтор до завершения или предела.

```python
def scripted_planner(goal, observations):
    # stand-in for a model: plan is fixed, next step depends on observations so far
    plan = ["search", "calculate", "finish"]
    return plan[len(observations)] if len(observations) < len(plan) else "finish"

ACTIONS = {
    "search": lambda: "price=40, qty=3",
    "calculate": lambda: str(40 * 3),
    "finish": lambda: "done",
}

def run_agent(goal, max_steps=5):
    observations, trace = [], []
    for step in range(1, max_steps + 1):
        action = scripted_planner(goal, observations)
        result = ACTIONS[action]()
        trace.append((step, action, result))
        if action == "finish":
            return observations, trace
        observations.append(result)
    raise RuntimeError("step limit reached")

obs, trace = run_agent("total cost")
for t in trace:
    print(t)
print("observations:", obs)
```

```text
(1, 'search', 'price=40, qty=3')
(2, 'calculate', '120')
(3, 'finish', 'done')
observations: ['price=40, qty=3', '120']
```

Трассировка (`trace`) показывает каждый шаг: её сохраняют в логах, это главный инструмент отладки.

## Планирование

Два приёма: сначала составить план и выполнять его (с пересмотром при неудаче) или решать по шагу, глядя на результат. План проще проверять, пошаговый подход гибче.

## Память

Рабочая память — это контекст ([модуль 01](../01-how-llms-work/basics.ru.md#окно-контекста)). Когда он растёт, старые ходы заменяют сводкой:

```python
def compact(messages, keep_last, summarize):
    # long-term memory by summarizing old turns; recent turns stay verbatim
    if len(messages) <= keep_last:
        return messages
    old, recent = messages[:-keep_last], messages[-keep_last:]
    return [{"role": "system", "content": "Summary: " + summarize(old)}] + recent

history = [{"role": "user", "content": f"msg {i}"} for i in range(1, 7)]
short = compact(history, 2, lambda old: f"{len(old)} earlier messages")
for m in short:
    print(m["role"], "|", m["content"])
print(len(history), "->", len(short))
```

```text
system | Summary: 4 earlier messages
user | msg 5
user | msg 6
6 -> 3
```

Шесть сообщений стали тремя: сводка и два последних. Что сводка потеряла, то потеряно для модели.

## Типичные ошибки новичков

- ❌ Агент там, где хватило бы цепочки → ✅ простое решение.
- ❌ Нет предела шагов → ✅ лимит.
- ❌ Нет трассировки → ✅ логировать шаги.

## Аналогия: курьер с навигатором

Цепочка — маршрут, расписанный заранее: «заехать на склад, потом к клиенту». Агент — курьер с навигатором: на каждом перекрёстке он смотрит, что изменилось (пробка, закрытый склад), и выбирает следующий поворот. Гибкость оплачивается непредсказуемостью: курьер может кружить по району. Поэтому у него есть ограничение — не больше N поворотов и запрет ехать по тому же кругу дважды — и бортовой журнал, по которому потом разбирают поездку.

```mermaid
flowchart TD
    G[goal] --> P[model chooses an action]
    P -->|tool call| X{limit or repeat?}
    X -->|no| T[run the tool]
    T --> O[observation to history]
    O --> P
    X -->|yes| S[stop]
    P -->|finish| A[answer]
```

## Сценарий: стоимость заказа с доставкой

Два инструмента: `get_order` возвращает состав заказа и страну, `shipping_rate` — тариф страны. Функция `planner` стоит на месте модели: она смотрит на накопленные наблюдения и возвращает следующее действие либо `finish`. `run_agent` выполняет цикл, ведёт трассу и останавливается в двух случаях: исчерпан лимит шагов или один и тот же вызов повторён. Скрипт `agent.py` использует только стандартную библиотеку (Python 3.13):

```python
import json

ORDERS = {"A-101": {"items": [("book", 2, 12.5), ("pen", 4, 1.5)], "country": "DE"}}
SHIPPING = {"DE": 4.9, "FR": 6.9}

def get_order(order_id):
    return ORDERS[order_id]

def shipping_rate(country):
    return SHIPPING[country]

TOOLS = {"get_order": get_order, "shipping_rate": shipping_rate}

def planner(goal, observations):
    """Stands in for a model: the next action depends on what was observed."""
    names = [o["tool"] for o in observations]
    if "get_order" not in names:
        return {"tool": "get_order", "args": {"order_id": "A-101"}}
    order = next(o["result"] for o in observations if o["tool"] == "get_order")
    if "shipping_rate" not in names:
        return {"tool": "shipping_rate", "args": {"country": order["country"]}}
    goods = sum(q * p for _, q, p in order["items"])
    rate = next(o["result"] for o in observations if o["tool"] == "shipping_rate")
    return {"finish": f"total = {goods + rate:.2f} (goods {goods:.2f} + shipping {rate})"}

def run_agent(goal, planner, max_steps=6):
    observations, trace = [], []
    for step in range(1, max_steps + 1):
        action = planner(goal, observations)
        if "finish" in action:
            trace.append((step, "finish", action["finish"]))
            return action["finish"], trace
        key = json.dumps(action, sort_keys=True)
        if any(t[3] == key for t in trace if len(t) > 3):
            trace.append((step, "stop", "same call repeated", key))
            return None, trace
        try:
            result = TOOLS[action["tool"]](**action["args"])
        except Exception as e:
            result = {"error": f"{type(e).__name__}: {e}"}
        observations.append({"tool": action["tool"], "result": result})
        trace.append((step, action["tool"], result, key))
    trace.append((max_steps, "stop", "step limit"))
    return None, trace

def show(trace):
    for t in trace:
        print("  ", t[:3])

print("1. a normal run")
answer, trace = run_agent("total for A-101", planner)
show(trace)
print("  answer:", answer)

print("2. a stuck planner repeats the same call")
def stuck(goal, obs):
    return {"tool": "shipping_rate", "args": {"country": "XX"}}
answer, trace = run_agent("x", stuck)
show(trace)

print("3. a planner that never finishes")
counter = iter(range(100))
def endless(goal, obs):
    return {"tool": "shipping_rate", "args": {"country": "DE" if next(counter) % 2 else "FR"}}
answer, trace = run_agent("x", endless, max_steps=4)
show(trace)

def compact(messages, keep_last, summarize):
    if len(messages) <= keep_last:
        return messages
    old, recent = messages[:-keep_last], messages[-keep_last:]
    return [{"role": "system", "content": "Summary: " + summarize(old)}] + recent

print("4. memory")
history = [{"role": "user", "content": f"msg {i}"} for i in range(1, 7)]
short = compact(history, 2, lambda old: f"{len(old)} earlier messages")
for m in short:
    print("  ", m["role"], "|", m["content"])
```

```text
1. a normal run
   (1, 'get_order', {'items': [('book', 2, 12.5), ('pen', 4, 1.5)], 'country': 'DE'})
   (2, 'shipping_rate', 4.9)
   (3, 'finish', 'total = 35.90 (goods 31.00 + shipping 4.9)')
  answer: total = 35.90 (goods 31.00 + shipping 4.9)
2. a stuck planner repeats the same call
   (1, 'shipping_rate', {'error': "KeyError: 'XX'"})
   (2, 'stop', 'same call repeated')
3. a planner that never finishes
   (1, 'shipping_rate', 6.9)
   (2, 'shipping_rate', 4.9)
   (3, 'stop', 'same call repeated')
4. memory
   system | Summary: 4 earlier messages
   user | msg 5
   user | msg 6
```

### Разбор

- Сценарий 1: три шага. Планировщик сначала запросил заказ, затем тариф для страны `DE`, взятой из результата первого шага, и только потом закончил: `31.00 + 4.9 = 35.90`. Второй шаг невозможно было записать заранее — страна стала известна только из наблюдения. В этом и состоит отличие от цепочки.
- Сценарий 2: «застрявший» планировщик просит тариф для страны `XX`. Инструмент вернул ошибку как данные (`KeyError`), и планировщик повторил тот же вызов. Второй раз `run_agent` остановился: «same call repeated». Без такой проверки модель, не понимающая ошибку, повторяла бы вызов до лимита шагов — каждый раз платно.
- Сценарий 3: планировщик чередует `FR` и `DE` и не собирается заканчивать. Остановка сработала на третьем шаге, потому что вызов для `FR` повторился. Лимит шагов — запасной предохранитель на случай, когда вызовы каждый раз новые (его работу показывает вторая попытка из «Попробуйте сами»).
- Сценарий 4: память. Шесть сообщений превратились в три — сводку и два последних. Сводка не заменяет фактов: что в неё не вошло, модель больше не увидит. Поэтому важные данные (идентификаторы, цифры) оставляют в `recent` или в отдельном хранилище, а не только в пересказе.
- Трасса `trace` — главный инструмент отладки: по ней видно, какие шаги выбрала модель, что вернули инструменты и на каком шаге всё пошло не так. Её пишут в журнал вместе с идентификатором запуска.

## Когда что использовать

| Подход | Подходит | Не подходит |
|---|---|---|
| агент | путь к ответу заранее неизвестен | шаги известны заранее |
| цепочка шагов в коде | предсказуемость, дешевле, проще тестировать | нужна адаптация к результатам |
| один вызов модели с инструментом ([модуль 05](../05-tool-use/basics.ru.md)) | один-два шага | длинные задачи |
| RAG ([модуль 07](../07-rag/basics.ru.md)) | ответ по документам | нужны действия и расчёты |
| ручная обработка | редкие, рискованные операции | массовые запросы |

Сравнение: агент — это цикл `while` с недетерминированным выбором ветви. Всё, что вы знаете об ограничении циклов (лимиты, таймауты, идемпотентность), применимо; а проще всего сначала написать цепочку и переходить к агенту, только когда ветвление не получается описать кодом.

## Попробуйте сами

1. Запустите `run_agent("x", planner, max_steps=2)`. Что вернётся и что будет в трассе?
2. Поменяйте страну заказа на `"FR"` и повторите сценарий 1. Какой будет итог?
3. Вызовите `compact(history, 6, ...)` для шести сообщений. Что вернётся?

<details>
<summary>Ответы</summary>

1. `None` и последняя запись трассы `(2, 'stop', 'step limit')`: два шага ушли на инструменты, на финал шагов не осталось. Лимит выбирают с запасом.
2. `total = 37.90 (goods 31.00 + shipping 6.9)`: планировщик взял страну из наблюдения, код менять не пришлось.
3. Исходный список без изменений: `len(messages) <= keep_last`, сжимать нечего.

</details>

## Итоги

- Агент — цикл, в котором модель выбирает следующий шаг по наблюдениям; цепочка — шаги, заданные кодом.
- Цикл всегда ограничивают: лимит шагов, запрет повторного вызова, таймаут.
- Ошибки инструментов возвращают как данные; трасса шагов нужна для отладки.
- Память сжимают в сводку, но потерянное в ней модель не увидит.
- Агент нужен, когда путь заранее неизвестен; иначе проще цепочка.

**Дальше:** каждый инструмент пока приходится подключать к агенту вручную, отдельно для каждого приложения. Единый протокол подключения инструментов и данных — в модуле [«MCP»](../09-mcp/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [07 · RAG](../07-rag/overview.ru.md)

## Источники

- [Building effective agents — Anthropic](https://www.anthropic.com/engineering/building-effective-agents)
- [ReAct: Synergizing Reasoning and Acting in Language Models (Yao et al., 2022)](https://arxiv.org/abs/2210.03629)
