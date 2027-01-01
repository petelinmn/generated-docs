---
title: "Структурированный вывод"
lang: ru
track: llm
kind: module
doc: overview
slug: 04-structured-output
part: 1
levels: [1, 2, 3, 4]
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-07
---

# Структурированный вывод

🌐 **Русский** · [English](overview.en.md)

> Если ответ читает код, а не человек, его формат нужно описать, проверить и уметь починить.

## Коротко

**Структурированный вывод** — ответ модели в машинном формате (обычно JSON) по заданной схеме. Модель не гарантирует формат сама, поэтому цепочка такая: описать схему в промпте или API, получить текст, извлечь JSON, **проверить** его, при ошибке повторить запрос с описанием проблемы.

## Ключевые идеи

- **Схема** — договор: поля, типы, обязательность.
- **Описание формата** в промпте и пример снижают число ошибок.
- **Режимы API** могут принуждать к схеме, но проверка в коде всё равно нужна.
- **Валидация возвращает список ошибок**, а не падает на первой.
- **Повтор с обратной связью:** ошибку показывают модели.
- **Извлечение JSON** из окружающего текста и кодовых блоков.
- **Простые поля надёжнее вложенных:** схему делают минимальной.

## Минимальный пример

```python
import json

SCHEMA = {"name": str, "age": int, "tags": list}

def validate(raw):
    try:
        data = json.loads(raw)
    except json.JSONDecodeError as e:
        return None, [f"invalid JSON: {e.msg}"]
    if not isinstance(data, dict):
        return None, ["top level must be an object"]
    errors = []
    for key, typ in SCHEMA.items():
        if key not in data:
            errors.append(f"missing: {key}")
        elif not isinstance(data[key], typ) or isinstance(data[key], bool):
            errors.append(f"{key}: expected {typ.__name__}")
    return (data if not errors else None), errors

for raw in ['{"name": "Ann", "age": 30, "tags": ["a"]}',
            '{"name": "Ann", "age": "30"}',
            'Sure! Here is the JSON: {"name": "Ann"}',
            '[1, 2]']:
    print(validate(raw))
```

```text
({'name': 'Ann', 'age': 30, 'tags': ['a']}, [])
(None, ['age: expected int', 'missing: tags'])
(None, ['invalid JSON: Expecting value'])
(None, ['top level must be an object'])
```

Проверка не просто разбирает JSON, а сверяет поля и типы; `bool` отдельно отсекается, потому что в Python это подкласс `int`. Подробности — в [базовой теории](basics.ru.md).

## Когда нужно и когда нет

| Ситуация | Что делать |
|---|---|
| Ответ читает код | схема и валидация |
| Ответ читает человек | свободный текст |
| Нужна жёсткая гарантия формата | режим принуждения к схеме плюс проверка |

- ❌ Не парсите ответ регулярными выражениями, если можно потребовать JSON.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | схема, JSON, валидация |
| [2. Продвинутая теория](advanced.ru.md) | извлечение, повтор с обратной связью, схемы в API |
| [3. Экспертная теория](expert.ru.md) | справочник, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn llm 04-structured-output level 5` |
| 6. Тесты | пока не созданы — `/learn llm 04-structured-output level 6` |

## Связанные материалы

- Раньше: [02 · Промпт-инжиниринг](../02-prompt-engineering/overview.ru.md), [03 · Работа с API](../03-llm-apis/overview.ru.md)
- Дальше: [05 · Tool use](../05-tool-use/overview.ru.md)
- В треке Claude: [Структурированный вывод](../../../claude/modules/04-structured-output/overview.ru.md)
- [Рецепт: извлечение данных](../../recipes/data-extraction/overview.ru.md)
- [02 · Промпты и структурированный ответ (.NET AI)](../../../dotnet-ai/modules/02-prompts-and-structured-output/overview.ru.md)
