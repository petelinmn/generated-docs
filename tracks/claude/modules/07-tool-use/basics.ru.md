---
title: "Tool use: основы"
lang: ru
track: claude
kind: module
doc: basics
slug: 07-tool-use
part: 1
tags: [claude, tool-use, function-calling, tool-choice, parallel-tool-calls, agent-loop]
versions: "Claude 5.5 family; Messages API, anthropic-version 2026-10-21; Python SDK anthropic 2.13.0"
status: draft
updated: 2026-12-24
---

# Tool use: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [overview](overview.ru.md) · **1. Основы** · [2. Продвинутый](advanced.ru.md) · [3. Эксперт](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [02 · Messages API](../02-messages-api/overview.ru.md) · **Время:** ~1,5 ч

## О чём этот модуль

Модель знает только то, что есть в её обучении и в запросе: она не видит погоду, базу заказов или файловую систему. Tool use позволяет описать функции, которые приложение выполняет по просьбе модели: модель выбирает инструмент и аргументы, приложение выполняет вызов и возвращает результат. Модуль разбирает цикл из четырёх шагов, описание инструмента, параллельные вызовы, ошибки и выбор инструмента; сквозной сценарий на Python запускает этот цикл с заготовленной «моделью», обрабатывает ошибку одного из двух параллельных вызовов и ограничивает число шагов. Опирается на [модуль 02](../02-messages-api/basics.ru.md) (блоки ответа, `stop_reason`) и [модуль 04](../04-structured-output/basics.ru.md) (`input_schema` — тоже JSON Schema); тот же механизм в общем виде описан в треке [«LLM»](../../../llm/modules/05-tool-use/basics.ru.md).

К концу модуля читатель умеет:

- описать инструмент с именем, описанием и схемой параметров;
- выполнить цикл «запрос — вызов — результат — ответ»;
- вернуть все результаты параллельных вызовов одним сообщением;
- сообщать об ошибке инструмента через `is_error`;
- ограничивать цикл числом шагов.

## Как проверялся код

Ключа API нет, поэтому примеры запускались на Python 3 с SDK `anthropic` 2.13.0 против **локального mock-сервера**. Мок отдаёт заготовленные ответы (`tool_use` на первый запрос, финальный текст после `tool_result`) и применяет два правила из документации: результаты должны идти сразу за вызовом инструмента, а принудительный вызов инструмента отклоняется для `claude-opus-5-5`/`claude-sonnet-5-5`. Значит, проверены *формы запросов* и логика цикла; решения реальной модели — нет. Выводы ниже — ответы мока.

## Зачем это нужно

Модель сама знает только обучающие данные и разговор. Инструмент даёт ей руки: узнать погоду, спросить базу, прочитать файл. Модель ничего не выполняет: она **просит**, а ваш код решает, выполнять ли и как. Это разделение — вся модель безопасности tool use.

## Цикл из четырёх шагов

```mermaid
sequenceDiagram
    participant A as Ваше приложение
    participant C as Claude API
    A->>C: messages + tools
    C-->>A: tool_use (stop_reason = tool_use)
    A->>A: выполнить функцию
    A->>C: ход ассистента + ход пользователя с tool_result
    C-->>A: итоговый текст (stop_reason = end_turn)
```

1. Отправьте запрос с `tools`.
2. Если `stop_reason == "tool_use"`, добавьте `content` ответа **без изменений** как сообщение `assistant`.
3. Выполните каждый блок `tool_use` и соберите по одному `tool_result` на блок.
4. Отправьте их одним сообщением `user`; повторяйте, пока ответ не перестанет быть `tool_use`.

## Описание инструмента

```python
tools = [{
    "name": "get_weather",
    "description": "Get the current weather in a city. Use it when the user asks about weather.",
    "input_schema": {"type": "object",
                     "properties": {"location": {"type": "string"}},
                     "required": ["location"]},
}]
```

- `name` — 1–128 символов из `a-z A-Z 0-9 _ -`.
- `description` — важнейшее поле: что делает инструмент, когда его применять, что он возвращает. Документация советует не меньше 3–4 предложений.
- `input_schema` — объект JSON Schema с параметрами.

## Вызов и результат

```python
import anthropic
client = anthropic.Anthropic()

def run_tool(name, args):
    if name == "get_weather":
        return f"15 degrees in {args['location']}"
    raise ValueError(f"unknown tool {name}")

def ask(question, **kw):
    messages = [{"role": "user", "content": question}]
    for step in range(10):                      # always cap the loop
        r = client.messages.create(model="claude-opus-5-5", max_tokens=1024,
                                   tools=tools, messages=messages, **kw)
        print(step, r.stop_reason, [b.type for b in r.content])
        if r.stop_reason != "tool_use":
            return "".join(b.text for b in r.content if b.type == "text")
        messages.append({"role": "assistant", "content": r.content})
        results = []
        for b in r.content:
            if b.type == "tool_use":
                try:
                    results.append({"type": "tool_result", "tool_use_id": b.id, "content": run_tool(b.name, b.input)})
                except Exception as e:
                    results.append({"type": "tool_result", "tool_use_id": b.id, "content": str(e), "is_error": True})
        messages.append({"role": "user", "content": results})
    raise RuntimeError("too many steps")

print(ask("Weather in Paris?"))
```

```text
0 tool_use ['text', 'tool_use']
1 end_turn ['text']
It is 15 degrees in Paris.
```

Замечания:

- Блок `tool_use` содержит `id`, `name` и `input` (объект по схеме). Перед ним в ответе может быть текст («Let me check.»).
- Блок `tool_result` содержит `tool_use_id` (`id` вызова), `content` (строка или список блоков) и необязательный `is_error`.
- Сообщение `assistant` — это `content` ответа как есть: следующий запрос должен повторить его в точности.

## Параллельные вызовы

Модель может запросить несколько независимых инструментов в одном ответе. Возвращайте **все** результаты в **одном** сообщении пользователя:

```python
print(ask("PARALLEL Weather in Paris and Rome?"))
```

```text
0 tool_use ['text', 'tool_use', 'tool_use']
1 end_turn ['text']
It is 15 degrees in Paris.
```

Последний запрос содержал три сообщения (вопрос, ход ассистента, одно сообщение пользователя) и результаты `['toolu_01', 'toolu_02']`. Не отправляйте каждый результат отдельным сообщением: это ломает соответствие и приучает модель реже вызывать инструменты параллельно. С `tool_choice={"type": "auto", "disable_parallel_tool_use": True}` тот же вопрос дал в моке один вызов.

## Ошибки инструментов

Если инструмент упал, на вызов всё равно нужно ответить: `is_error: true` и сообщение, с которым модель может что-то сделать (что случилось, что попробовать). Claude может повторить с другими аргументами или объяснить сбой пользователю. «failed» не помогает никому; «Rate limit exceeded. Retry after 60 seconds.» помогает.

**Нарушение порядка** — ошибка клиента. С текстом перед результатом мок (по документированному правилу) ответил:

```text
BadRequestError 400 tool_use ids were found without tool_result blocks immediately after.
```

Формулировка — из документации; строка статуса — мока.

## Выбор инструмента

`tool_choice` управляет тем, использовать ли инструмент и какой:

| Значение | Смысл |
|---|---|
| `{"type": "auto"}` | решает модель (по умолчанию при заданных `tools`) |
| `{"type": "any"}` | обязана вызвать какой-нибудь инструмент |
| `{"type": "tool", "name": "get_weather"}` | обязана вызвать именно этот |
| `{"type": "none"}` | инструменты не используются |

```python
r = client.messages.create(..., tool_choice={"type": "none"})
```

```text
I cannot check the weather.
```

> ⚠️ Проверить: по документации `any` и `tool` дают 400 на Claude Fable 5.2, Opus 5.5, Sonnet 5.5 (и некоторых других); мок воспроизводит это для первых двух идентификаторов моделей, реальный текст ошибки не видели. Там используйте `auto`. Подробности — в [продвинутой теории](advanced.ru.md#принудительный-вызов-и-модели).

## Типичные ошибки новичков

- ❌ Добавлять в историю только текст ответа вместо всего `content` → ✅ весь `content`.
- ❌ Текст перед блоками `tool_result` → ✅ сначала результаты.
- ❌ Одно сообщение на результат → ✅ все результаты в одном сообщении.
- ❌ Пропускать упавший вызов → ✅ `tool_result` с `is_error`.
- ❌ Цикл `while True` → ✅ лимит шагов.
- ❌ Расплывчатое описание («weather») → ✅ когда применять и что возвращает.

## Аналогия: помощник с телефоном

Помощник сам не знает погоды, но может попросить вас позвонить в справочную. Он говорит: «Узнайте погоду в Париже и в Атлантиде». Вы звоните по обоим номерам, возвращаетесь с двумя записями — «в Париже 15 градусов» и «такого города нет» — и он составляет ответ с учётом обеих. Если помощник начнёт просить звонки бесконечно, вы вправе остановить его после нескольких раз.

```mermaid
sequenceDiagram
  participant A as app
  participant M as model
  A->>M: messages + tools
  M-->>A: tool_use t1, t2 (stop_reason = tool_use)
  A->>A: run both, one fails
  A->>M: assistant turn + ONE user turn with tool_result t1, t2 (t2 is_error)
  M-->>A: final text (end_turn)
```

## Сценарий: цикл с двумя параллельными вызовами

`ScriptedModel` заменяет API: возвращает заготовленные ответы, поэтому сценарий детерминирован и не требует ключа. Функция `ask` реализует цикл: добавляет ответ модели без изменений, выполняет каждый `tool_use`, превращает исключение в `tool_result` с `is_error` и отправляет все результаты одним сообщением; число шагов ограничено. Инструмент `get_weather` для города `Atlantis` намеренно падает. Скрипт `tools.py` использует только стандартную библиотеку (Python 3.13):

```python
import re

TOOLS = [{"name": "get_weather", "description": "Get the current weather in a city.",
          "input_schema": {"type": "object", "properties": {"location": {"type": "string"}}, "required": ["location"]}}]

def valid_tool_name(name):
    return bool(re.fullmatch(r"[A-Za-z0-9_-]{1,128}", name))

def run_tool(name, args):
    if name == "get_weather":
        if args["location"] == "Atlantis":
            raise LookupError("unknown city")
        return f"15 degrees in {args['location']}"
    raise ValueError(f"unknown tool {name}")

class ScriptedModel:
    """Stands in for the API: returns prepared replies, one per call."""
    def __init__(self, replies): self.replies, self.calls = list(replies), 0
    def create(self, messages):
        self.calls += 1
        return self.replies.pop(0)

def tool_use(id_, city):
    return {"type": "tool_use", "id": id_, "name": "get_weather", "input": {"location": city}}

def ask(model, question, max_steps=10):
    messages = [{"role": "user", "content": question}]
    for step in range(max_steps):                         # always cap the loop
        reply = model.create(messages)
        if reply["stop_reason"] != "tool_use":
            return reply["content"][0]["text"], messages
        messages.append({"role": "assistant", "content": reply["content"]})   # unchanged
        results = []
        for block in reply["content"]:
            if block["type"] != "tool_use":
                continue
            try:
                results.append({"type": "tool_result", "tool_use_id": block["id"], "content": run_tool(block["name"], block["input"])})
            except Exception as e:                        # report the error to the model, do not crash
                results.append({"type": "tool_result", "tool_use_id": block["id"], "content": str(e), "is_error": True})
        messages.append({"role": "user", "content": results})                 # ONE message for all results
    return "stopped: step limit", messages

parallel = ScriptedModel([
    {"stop_reason": "tool_use", "content": [tool_use("t1", "Paris"), tool_use("t2", "Atlantis")]},
    {"stop_reason": "end_turn", "content": [{"type": "text", "text": "Paris: 15 degrees; I could not find Atlantis."}]},
])
answer, messages = ask(parallel, "Weather in Paris and Atlantis?")
print("answer:", answer)
print("API calls:", parallel.calls, "| messages:", [m["role"] for m in messages])
print("results in one message:", [(r["tool_use_id"], r.get("is_error", False), r["content"]) for r in messages[-1]["content"]])

loop = ScriptedModel([{"stop_reason": "tool_use", "content": [tool_use("t", "Paris")]}] * 3)
print("endless model:", ask(loop, "?", max_steps=3)[0], "| calls:", loop.calls)
print("names:", {"get_weather": valid_tool_name("get_weather"), "get weather": valid_tool_name("get weather"), "129 characters": valid_tool_name("x" * 129)})
```

```text
answer: Paris: 15 degrees; I could not find Atlantis.
API calls: 2 | messages: ['user', 'assistant', 'user']
results in one message: [('t1', False, '15 degrees in Paris'), ('t2', True, 'unknown city')]
endless model: stopped: step limit | calls: 3
names: {'get_weather': True, 'get weather': False, '129 characters': False}
```

### Разбор

- Цикл: за два обращения к модели (`API calls: 2`) в истории накопились три сообщения — вопрос пользователя, ход ассистента с вызовами и сообщение пользователя с результатами. Результаты обоих вызовов лежат в одном сообщении, каждый привязан к своему `tool_use_id`.
- Ошибка: вызов для `Atlantis` вернул `is_error: True` с текстом `unknown city`, а не оборвал программу. Модель увидела причину и в итоговом ответе честно сказала, что город не найден. Сообщение об ошибке должно подсказывать, что делать дальше, а не просто «ошибка».
- Предел шагов: «бесконечная» модель, всё время просящая инструмент, остановлена после трёх вызовов (`stopped: step limit`). Без предела цикл может расходовать деньги и время неограниченно. Имена инструментов проверяются по правилу `[A-Za-z0-9_-]{1,128}`.

## Когда что использовать

| Решение | Подходит | Не подходит, лучше |
|---|---|---|
| tool use | нужны внешние данные или действия | достаточно текста запроса: просто промпт |
| параллельные вызовы | независимые вызовы | вызов B зависит от результата A: по шагам |
| `is_error` с подсказкой | сбой, который модель может обойти | фатальная ошибка: остановить цикл |
| предел шагов | всегда | — |
| MCP-сервер ([модуль 08](../08-mcp/basics.ru.md)) | общий набор инструментов для многих клиентов | один инструмент в одном приложении |

Сравнение: инструмент выполняет ваш код, поэтому все его аргументы — недоверенные данные, их проверяют как ввод пользователя ([безопасность, модуль 16](../16-security/basics.ru.md)). Агентный цикл ([модуль 12](../12-agents/basics.ru.md)) — тот же цикл, но с планом и несколькими инструментами и подагентами.

## Попробуйте сами

1. Сделайте `max_steps=1` в первом вызове `ask`. Что вернётся?
2. Уберите `try/except` вокруг `run_tool`. Что произойдёт на `Atlantis`?
3. Почему ответ модели добавляется «без изменений»?

<details>
<summary>Ответы</summary>

1. `stopped: step limit`: за один шаг модель ещё не дала финальный ответ, и цикл остановился.
2. Исключение `LookupError` прервёт программу, результат для `Paris` потеряется, а модель не получит шанса объяснить сбой пользователю.
3. Блоки `tool_use` содержат идентификаторы, на которые ссылаются результаты; если изменить или потерять блок, `tool_use_id` перестанет соответствовать, и API отвергнет запрос.

</details>

## Итоги

- Модель просит вызов (`stop_reason == "tool_use"`), приложение выполняет его и возвращает `tool_result`.
- Результаты всех параллельных вызовов отправляют одним сообщением пользователя.
- Ошибка инструмента — это `tool_result` с `is_error` и понятным текстом, а не исключение.
- Цикл всегда ограничивают числом шагов, а аргументы инструмента считают недоверенными.

**Дальше:** инструменты каждый раз описываются в приложении; как вынести их в общий сервер, подключаемый к разным клиентам, — в модуле [«MCP»](../08-mcp/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md) — серверные инструменты, стоимость в токенах, кэширование, runner в SDK
- Раньше: [02 · Messages API](../02-messages-api/basics.ru.md), [04 · Structured outputs](../04-structured-output/basics.ru.md)
- Параллели: [LLM](../../../llm/overview.ru.md)

## Источники

- [Tool use overview](https://platform.claude.com/docs/en/agents-and-tools/tool-use/overview)
- [Define tools](https://platform.claude.com/docs/en/agents-and-tools/tool-use/define-tools)
- [Handle tool calls](https://platform.claude.com/docs/en/agents-and-tools/tool-use/handle-tool-calls)
- [Parallel tool use](https://platform.claude.com/docs/en/agents-and-tools/tool-use/parallel-tool-use)
