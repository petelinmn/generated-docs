---
title: "Структурированный вывод: основы"
lang: ru
track: llm
kind: module
doc: basics
slug: 04-structured-output
part: 1
tags: [llm,structured-output,json,schema,validation,retry]
versions: "Python 3.12+ (checked on 3.15); stdlib only"
status: draft
updated: 2026-12-03
---

# Структурированный вывод: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [модуль 02](../02-prompt-engineering/overview.ru.md). Код запускался на Python 3.15, только стандартная библиотека; библиотеки схем (Pydantic и подобные) здесь не запускались.

## Зачем

Программе нужны поля, а не абзац. Свободный текст приходится разбирать эвристиками, они ломаются. JSON с описанной схемой разбирается стандартным парсером.

## Схема

Схема перечисляет поля, их типы и обязательность. Её дают модели в промпте (с примером) и используют для проверки в коде:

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

Четыре случая показывают типичные сбои: неверный тип (`age` строкой), пропущенное поле, текст вокруг JSON и неверный корневой тип. Все ошибки собираются списком, чтобы их можно было показать модели целиком.

## Правила описания

- Назовите поля и типы, дайте один пример.
- Скажите, что вернуть **только** JSON.
- Задайте значения для «нет данных» (`null` или пустой список).
- Для перечислений укажите допустимые значения.

## Типичные ошибки новичков

- ❌ Доверять JSON без проверки → ✅ валидировать.
- ❌ Огромная вложенная схема → ✅ минимальная.
- ❌ Не описать «нет данных» → ✅ явное значение.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- В треке Claude: [Структурированный вывод](../../../claude/modules/04-structured-output/overview.ru.md)

## Источники

- [JSON Schema — Understanding JSON Schema](https://json-schema.org/understanding-json-schema)
- [json — Python documentation](https://docs.python.org/3/library/json.html)
