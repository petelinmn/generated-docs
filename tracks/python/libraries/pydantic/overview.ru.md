---
title: "Pydantic"
lang: ru
track: python
kind: library
doc: overview
slug: pydantic
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [pydantic,validation,serialization,settings,json-schema]
versions: "Pydantic 2.14, pydantic-settings 2.16, Python 3.15"
status: draft
updated: 2026-12-11
---

# Pydantic

🌐 **Русский** · [English](overview.en.md)

> Pydantic — валидация и сериализация данных по аннотациям типов; pydantic-settings — типизированные настройки из окружения.

## Коротко

Модель Pydantic — класс с аннотациями. При создании объекта данные проверяются и приводятся к типам, ошибки собираются в `ValidationError` с путями к полям. Модель умеет `model_dump()` / `model_dump_json()` и JSON Schema. На Pydantic построены FastAPI, pydantic-settings и множество SDK.

## Ключевые идеи

- Аннотации типов = схема и проверка во время выполнения.
- Lax-режим приводит `"42"` к `42`; strict — нет.
- `Field(...)` — ограничения, значения по умолчанию, описание.
- Валидаторы `field_validator` / `model_validator` для своих правил.
- `BaseSettings` читает конфигурацию из переменных окружения и `.env`.

## Минимальный пример

```python
from datetime import date

from pydantic import BaseModel


class User(BaseModel):
    id: int
    name: str
    birthday: date | None = None
    tags: list[str] = []


u = User(id="42", name="Ann", birthday="2000-05-17")    # strings are converted (lax mode)
print(u)
print(u.id + 1, u.birthday.year, u.tags)
```

```text
id=42 name='Ann' birthday=datetime.date(2000, 5, 17) tags=[]
43 2000 []
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Данные извне: JSON API, формы, файлы, переменные окружения | Pydantic |
| Внутренние структуры без внешних данных | `dataclass` |
| Очень горячий путь с доверенными данными | `dataclass`, `msgspec` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | модели `BaseModel`, типы и преобразование, `Field`, ошибки валидации, сериализация в dict и JSON |
| [2. Продвинутая теория](advanced.ru.md) | валидаторы полей и моделей, вычисляемые поля, вложенные модели и дискриминированные объединения, `TypeAdapter`, настройки через pydantic-settings |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [09 · Аннотации типов](../../modules/09-type-hints/overview.ru.md)
- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md)
- Рецепт: конфигурация приложения
- Аналоги: [C#: FluentValidation](../../../csharp/libraries/fluentvalidation/overview.ru.md)
- [Рецепт: управление конфигурацией](../../recipes/config-management/overview.ru.md) — pydantic-settings на практике
Аналог в JavaScript: [Zod](../../../javascript/libraries/zod/overview.ru.md)
- [03 · Модели и ответы (FastAPI)](../../../fastapi/modules/03-pydantic-models/overview.ru.md)
