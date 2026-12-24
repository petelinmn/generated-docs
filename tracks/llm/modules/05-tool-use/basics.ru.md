---
title: "Tool use: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 05-tool-use
part: 1
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-24
---

# Tool use: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-llm-apis/overview.ru.md). Модель в примерах — сценарная заглушка; сеть не вызывалась, код запускался на Python 3.15.

## О чём этот модуль

Модель знает только то, что было в обучении и в запросе: статуса заказа A-100 она не знает и считает арифметику приблизительно. Вызов инструментов (tool use, function calling) даёт ей возможность попросить программу выполнить функцию и получить результат. Модуль показывает описание инструмента, цикл «модель — инструмент — модель», возврат ошибок как данных и ограничение числа шагов. Сквозной пример — справочная по заказам: инструмент `get_order`. Опирается на [модуль 03](../03-llm-apis/basics.ru.md) (история сообщений: модель сама ничего не помнит) и [модуль 04](../04-structured-output/basics.ru.md) (аргументы вызова — это структурированные данные, которые надо проверять); исключения — из [трека Python](../../../python/modules/06-exceptions-and-context-managers/basics.ru.md).

К концу модуля читатель умеет:

- описать инструмент так, чтобы модель выбирала его вовремя;
- написать цикл вызова инструментов с ограничением шагов;
- вернуть ошибку модели как данные и дать ей исправить вызов;
- объяснить, кто на самом деле выполняет действие и почему это важно для безопасности.

## Описание инструмента

| Часть | Зачем |
|---|---|
| Имя | по нему идёт вызов |
| Описание | по нему модель решает, когда вызывать |
| Схема аргументов | какие поля и типы ждёт инструмент |

Точный формат (поля `input_schema` или `parameters`, названия блоков) зависит от провайдера ([Claude](../../../claude/modules/07-tool-use/overview.ru.md)). Хорошее описание — главный рычаг: говорите, что делает инструмент, когда его использовать и когда нет.

## Цикл

1. Отправить сообщение и описания инструментов.
2. Если модель вернула запрос вызова — выполнить инструмент.
3. Отправить результат как новое сообщение и вызвать модель снова.
4. Повторять, пока не придёт обычный текст.

```python
import json

TOOLS = {"add": lambda a, b: a + b, "upper": lambda s: s.upper()}

def run_tool(call):
    fn = TOOLS.get(call["name"])
    if fn is None:
        return {"is_error": True, "content": f"unknown tool: {call['name']}"}
    try:
        return {"is_error": False, "content": str(fn(**call["args"]))}
    except Exception as e:
        # errors go back to the model as data so it can recover
        return {"is_error": True, "content": f"{type(e).__name__}: {e}"}

def scripted_model(messages):
    # stand-in model: asks for a tool first, then answers using the result
    if not any(m["role"] == "tool" for m in messages):
        return {"type": "tool_call", "name": "add", "args": {"a": 2, "b": 3}}
    return {"type": "text", "text": "The sum is " + messages[-1]["content"]}

def agent(model, question, max_steps=5):
    messages = [{"role": "user", "content": question}]
    for _ in range(max_steps):
        out = model(messages)
        if out["type"] == "text":
            return out["text"], len(messages)
        res = run_tool(out)
        print("tool:", out["name"], out["args"], "->", res)
        messages += [{"role": "assistant", "content": json.dumps(out)},
                     {"role": "tool", "content": res["content"]}]
    raise RuntimeError("step limit reached")

print(agent(scripted_model, "2+3?"))
print(run_tool({"name": "add", "args": {"a": 1}}))
print(run_tool({"name": "rm", "args": {}}))
```

```text
tool: add {'a': 2, 'b': 3} -> {'is_error': False, 'content': '5'}
('The sum is 5', 3)
{'is_error': True, 'content': "TypeError: <lambda>() missing 1 required positional argument: 'b'"}
{'is_error': True, 'content': 'unknown tool: rm'}
```

В реальном API у каждого вызова есть идентификатор, по которому результат связывается с запросом; в заглушке он опущен.

## Результаты и ошибки

Результат возвращается строкой (или структурой, которую принимает API). Ошибка — тоже результат: модель получит текст исключения и может исправить аргументы. Так отработали вызов `add` без аргумента и несуществующий `rm`.

## Типичные ошибки новичков

- ❌ Считать, что модель сама выполнила действие → ✅ выполняет ваш код.
- ❌ Расплывчатое описание → ✅ когда и зачем вызывать.
- ❌ Не вернуть ошибку модели → ✅ вернуть как данные.

## Аналогия: помощник и телефонная справочная

Модель — помощник в закрытой комнате. Он не может выйти и посмотреть заказ, но может написать записку: «позвоните в склад, спросите про A-100». Программа (посыльный) звонит, приносит ответ, и помощник составляет итог. Если записка составлена неверно («заказ A-999»), посыльный приносит «такого нет», и помощник пишет новую. Выполняет работу всегда посыльный, а не помощник; поэтому именно посыльный решает, какие звонки разрешены.

```mermaid
sequenceDiagram
    participant P as Program
    participant M as Model
    participant T as Tool
    P->>M: question + tool descriptions
    M-->>P: tool call get_order(A-100)
    P->>T: run get_order
    T-->>P: result or error
    P->>M: messages + tool result
    M-->>P: final text
```

## Сценарий: справочная по заказам

Словарь `TOOLS` хранит для каждого инструмента описание, схему аргументов и функцию. `run_tool` выполняет вызов и превращает исключение в результат с флагом `is_error`. `agent` — цикл: вызвать модель, при запросе инструмента выполнить его, добавить результат в историю и повторить; не более `max_steps` раз. Модель заменена `ScriptedModel` с заготовленными шагами, поэтому вывод воспроизводим без сети и ключа (Python 3.13). В настоящем API у каждого вызова есть идентификатор, связывающий результат с запросом; в заглушке он опущен.

```python
import json

ORDERS = {"A-100": {"status": "shipped", "total": 40.0}, "A-101": {"status": "new", "total": 15.5}}

TOOLS = {
    "get_order": {
        "description": "Look up an order by id. Use when the user names an order id. Returns status and total.",
        "schema": {"order_id": "string"},
        "fn": lambda order_id: json.dumps(ORDERS[order_id]),
    },
    "add": {
        "description": "Add two numbers. Use for any arithmetic.",
        "schema": {"a": "number", "b": "number"},
        "fn": lambda a, b: a + b,
    },
}

def run_tool(call):
    tool = TOOLS.get(call["name"])
    if tool is None:
        return {"is_error": True, "content": f"unknown tool: {call['name']}"}
    try:
        return {"is_error": False, "content": str(tool["fn"](**call["args"]))}
    except Exception as e:
        return {"is_error": True, "content": f"{type(e).__name__}: {e}"}

class ScriptedModel:
    """Returns prepared steps; records how many messages it saw each call."""
    def __init__(self, steps):
        self.steps = list(steps)
        self.seen = []
    def __call__(self, messages):
        self.seen.append(len(messages))
        step = self.steps.pop(0)
        return step(messages) if callable(step) else step

def agent(model, question, max_steps=5):
    messages = [{"role": "user", "content": question}]
    for step in range(1, max_steps + 1):
        out = model(messages)
        if out["type"] == "text":
            return out["text"]
        res = run_tool(out)
        print(f"  step {step}: {out['name']}({out['args']}) -> {'ERROR ' if res['is_error'] else ''}{res['content']}")
        messages += [{"role": "assistant", "content": json.dumps(out)},
                     {"role": "tool", "content": res["content"]}]
    raise RuntimeError(f"step limit {max_steps} reached")

def call(name, **args):
    return {"type": "tool_call", "name": name, "args": args}

def text(t):
    return {"type": "text", "text": t}

print("1. one tool call")
m = ScriptedModel([call("get_order", order_id="A-100"),
                   lambda msgs: text("Order A-100 is " + json.loads(msgs[-1]["content"])["status"] + ".")])
print(" ", agent(m, "Where is A-100?"), "| model calls:", len(m.seen), "| messages seen:", m.seen)

print("2. error returned to the model, then fixed")
m = ScriptedModel([call("get_order", order_id="A-999"),
                   call("get_order", order_id="A-101"),
                   text("A-101 is new.")])
print(" ", agent(m, "Status of the order?"))

print("3. unknown tool")
m = ScriptedModel([call("delete_order", order_id="A-100"), text("I cannot delete orders.")])
print(" ", agent(m, "Delete A-100"))

print("4. step limit")
m = ScriptedModel([call("add", a=1, b=1)] * 10)
try:
    agent(m, "loop forever", max_steps=3)
except RuntimeError as e:
    print("  ", e)
```

```text
1. one tool call
  step 1: get_order({'order_id': 'A-100'}) -> {"status": "shipped", "total": 40.0}
  Order A-100 is shipped. | model calls: 2 | messages seen: [1, 3]
2. error returned to the model, then fixed
  step 1: get_order({'order_id': 'A-999'}) -> ERROR KeyError: 'A-999'
  step 2: get_order({'order_id': 'A-101'}) -> {"status": "new", "total": 15.5}
  A-101 is new.
3. unknown tool
  step 1: delete_order({'order_id': 'A-100'}) -> ERROR unknown tool: delete_order
  I cannot delete orders.
4. step limit
  step 1: add({'a': 1, 'b': 1}) -> 2
  step 2: add({'a': 1, 'b': 1}) -> 2
  step 3: add({'a': 1, 'b': 1}) -> 2
   step limit 3 reached
```

### Разбор

- Сценарий 1: модель вызывается дважды. Первый раз она видит 1 сообщение (вопрос) и просит `get_order`; второй раз видит 3 сообщения — вопрос, свой запрос и результат — и отвечает текстом (`messages seen: [1, 3]`). Результат попал в историю: модель не помнит ничего между вызовами, как и в [модуле 03](../03-llm-apis/basics.ru.md).
- Сценарий 2: запрос заказа `A-999` вызвал `KeyError`, но программа не упала: ошибка вернулась модели строкой `ERROR KeyError: 'A-999'`, и следующий шаг запросил `A-101`. Если бы исключение вышло из `run_tool`, весь диалог оборвался бы; как данные, ошибка позволяет модели исправиться.
- Сценарий 3: модель попросила `delete_order`, которого нет в `TOOLS`. Программа ответила `unknown tool`, и модель сообщила, что удалять не может. Список инструментов — единственная граница возможностей: модель не выполнит ничего, чего нет в словаре. Поэтому в `TOOLS` не кладут опасные функции без проверок.
- Сценарий 4: модель в цикле запрашивает `add` бесконечно. После трёх шагов `agent` выбросил `RuntimeError: step limit 3 reached`. Без ограничения такой цикл тратил бы деньги и время, пока не кончится лимит запросов.

## Когда что использовать

| Подход | Что даёт | Когда |
|---|---|---|
| вызов инструментов | свежие данные и действия из программы | справочные, поиск, расчёты |
| данные прямо в промпте | проще, без цикла | данных мало и они известны заранее |
| поиск по документам ([модуль 07](../07-rag/basics.ru.md)) | знания из большого корпуса | вопросы по документации |
| структурированный ответ ([модуль 04](../04-structured-output/basics.ru.md)) | данные из текста | нужны поля, а не действия |
| жёсткий сценарий в коде | предсказуемость | шаги известны заранее |

Сравнение: инструменты — как публичный API, который вызывает ненадёжный клиент. Всё, что относится к API (проверка аргументов, права, лимиты), относится и к инструментам: модели нельзя доверять больше, чем стороннему клиенту. Если порядок шагов известен заранее, обычный код надёжнее и дешевле, чем модель, выбирающая шаги.

## Попробуйте сами

1. Вызовите `run_tool(call("add", a="2", b=3))`. Что вернётся и почему?
2. Добавьте к вызову `add` лишний аргумент `c=1`. Что получит модель?
3. Запустите `agent` с `max_steps=1` и сценарием «вызов, затем текст». Чем кончится?

<details>
<summary>Ответы</summary>

1. `{'is_error': True, 'content': 'TypeError: can only concatenate str (not "int") to str'}`: JSON-схема в описании не защищает сама, типы аргументов проверяет программа (см. [модуль 04](../04-structured-output/basics.ru.md)).
2. Ошибку `TypeError: <lambda>() got an unexpected keyword argument 'c'`, и модель может повторить вызов без `c`.
3. `RuntimeError: step limit 1 reached`: один шаг ушёл на вызов инструмента, на финальный ответ шагов не осталось. Лимит считается в вызовах модели, и его выбирают с запасом.

</details>

## Итоги

- Инструмент — это имя, описание и схема аргументов; по описанию модель решает, когда его вызвать.
- Модель только просит вызов, выполняет его программа; список `TOOLS` — граница возможностей.
- Цикл: вызов модели, выполнение инструмента, результат в историю, повтор до текста.
- Ошибки возвращаются модели как данные, а число шагов ограничено.
- Аргументы вызова проверяются как любой внешний ввод.

**Дальше:** инструмент может найти данные по точному идентификатору, но как найти нужный текст по смыслу, когда идентификатора нет? Это задача векторных представлений — в модуле [«Эмбеддинги»](../06-embeddings/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Структурированный вывод](../04-structured-output/overview.ru.md)

## Источники

- [Tool use with Claude — Anthropic](https://docs.anthropic.com/en/docs/agents-and-tools/tool-use/overview)
- [Function calling — OpenAI](https://platform.openai.com/docs/guides/function-calling)
