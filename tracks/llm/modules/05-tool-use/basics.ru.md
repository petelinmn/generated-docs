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
updated: 2026-12-03
---

# Tool use: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 03](../03-llm-apis/overview.ru.md). Модель в примерах — сценарная заглушка; сеть не вызывалась, код запускался на Python 3.15.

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

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- Раньше: [04 · Структурированный вывод](../04-structured-output/overview.ru.md)

## Источники

- [Tool use with Claude — Anthropic](https://docs.anthropic.com/en/docs/agents-and-tools/tool-use/overview)
- [Function calling — OpenAI](https://platform.openai.com/docs/guides/function-calling)
