---
title: "Структурированный вывод: продвинутый уровень"
lang: ru
track: llm
kind: module
doc: advanced
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Структурированный вывод: продвинутый уровень

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md).

## Извлечение JSON и повтор

Модель часто оборачивает JSON в пояснения или кодовые блоки. Берём самый внешний объект, а при неудаче повторяем запрос, добавляя причину:

```python
import json

def extract_json(text):
    # models often wrap JSON in prose or code fences; take the outermost object
    start, end = text.find("{"), text.rfind("}")
    if start == -1 or end < start:
        raise ValueError("no JSON object found")
    return json.loads(text[start:end + 1])

def ask_with_retry(model, prompt, attempts=3):
    last = None
    for n in range(attempts):
        text = model(prompt if last is None else f"{prompt}\nPrevious answer was invalid: {last}")
        try:
            return extract_json(text), n + 1
        except ValueError as e:
            last = str(e)
    raise RuntimeError("gave up")

answers = iter(["Sorry, I cannot.", 'Here you go:\n```json\n{"ok": true}\n```'])
print(ask_with_retry(lambda p: next(answers), "give json"))
```

```text
({'ok': True}, 2)
```

Заглушка сначала отказалась, со второй попытки вернула JSON в блоке; функция вернула результат и число попыток. Ограничивайте число попыток ([модуль 03](../03-llm-apis/advanced.ru.md#повторы-и-лимиты)).

## Принуждение к схеме в API

Многие провайдеры позволяют передать схему и получить ответ, соответствующий ей, либо через режим JSON, либо через вызов инструмента ([модуль 05](../05-tool-use/overview.ru.md)). Это резко уменьшает число ошибок, но поддержка подмножества схемы и название параметров зависят от провайдера: сверяйтесь с документацией ([Claude](../../../claude/modules/04-structured-output/overview.ru.md)). Проверка в коде остаётся: значения могут быть формально верны, но бессмысленны.

## Что проверять помимо типов

- диапазоны и форматы (дата, e-mail);
- допустимые значения перечислений;
- согласованность полей между собой;
- что ответ не обрезан лимитом токенов.

## Лучшие практики

- Схема минимальна и плоская.
- Ошибки валидации показывают модели дословно.
- Число повторов ограничено.
- Тесты проверяют валидатор на плохих ответах.

## Частые ошибки

- ❌ Бесконечные повторы → ✅ предел.
- ❌ Проверять только синтаксис JSON → ✅ ещё и смысл.
- ❌ Игнорировать обрезанный ответ → ✅ проверять причину остановки.

## Связанные материалы

- Раньше: [основы](basics.ru.md)
- Дальше: [экспертная теория](expert.ru.md)

## Источники

- [JSON Schema — Understanding JSON Schema](https://json-schema.org/understanding-json-schema)
- [Structured outputs — Anthropic](https://docs.anthropic.com/en/docs/build-with-claude/structured-outputs)
