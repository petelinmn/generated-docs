---
title: "Tool use"
lang: ru
track: llm
kind: module
doc: overview
slug: 05-tool-use
part: 1
levels: [1, 2, 3, 4]
tags: [llm,tool-use,function-calling,agent-loop,error-handling,prompt-injection]
versions: "Python 3.12+ (checked on 3.15); provider-neutral, scripted model"
status: draft
updated: 2026-12-07
---

# Tool use

🌐 **Русский** · [English](overview.en.md)

> Модель не выполняет действия сама: она просит вызвать инструмент, а ваш код вызывает его и возвращает результат.

## Коротко

**Tool use** (вызов функций) даёт модели возможность запрашивать внешние действия: поиск, вычисление, запрос к базе. Вы описываете инструменты (имя, назначение, схема аргументов), модель возвращает запрос на вызов, **ваш код** выполняет его и отправляет результат обратно; цикл идёт, пока модель не ответит текстом.

## Ключевые идеи

- **Модель только просит:** выполняет всегда ваш код.
- **Описание инструмента** — это промпт: по нему модель решает, что вызвать.
- **Цикл:** запрос → вызов → результат → ответ.
- **Ошибки инструмента возвращают модели** как данные, чтобы она могла исправиться.
- **Предел шагов** защищает от бесконечного цикла.
- **Аргументы нельзя доверять:** их проверяют, как ввод пользователя.
- **Опасные действия** требуют подтверждения человеком.

## Минимальный пример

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

Модель-заглушка запросила `add`, код выполнил вызов и вернул результат, затем модель ответила текстом. Ошибки (`TypeError`, неизвестный инструмент) вернулись как данные. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Нужны свежие данные или точные вычисления | инструмент |
| Ответ целиком в тексте | инструмент не нужен |
| Нужен только формат | [структурированный вывод](../04-structured-output/overview.ru.md) |

- ❌ Не давайте инструментам больше прав, чем нужно задаче.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | описание инструмента, цикл, результаты |
| [2. Продвинутая теория](advanced.ru.md) | ошибки, пределы, безопасность, несколько вызовов |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 05-tool-use level 5` |
| 6. Тесты | пока не созданы — `/learn llm 05-tool-use level 6` |

## Связанные материалы

- Раньше: [03 · Работа с API](../03-llm-apis/overview.ru.md), [04 · Структурированный вывод](../04-structured-output/overview.ru.md)
- Дальше: [06 · Эмбеддинги](../06-embeddings/overview.ru.md)
- В треке Claude: [Tool use](../../../claude/modules/07-tool-use/overview.ru.md)
- Безопасность: [16 · Безопасность LLM](../16-security/overview.ru.md)
- [MCP SDK](../../libraries/mcp-sdk/overview.ru.md)
- [Агентные фреймворки](../../libraries/agent-frameworks/overview.ru.md)
- [Рецепт: агент с инструментами](../../recipes/agent-with-tools/overview.ru.md)
- [03 · Вызов инструментов (.NET AI)](../../../dotnet-ai/modules/03-tool-calling/overview.ru.md)
