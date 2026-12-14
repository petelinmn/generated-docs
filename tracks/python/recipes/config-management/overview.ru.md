---
title: "Управление конфигурацией"
lang: ru
track: python
kind: recipe
doc: overview
slug: config-management
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-11
---

# Управление конфигурацией

🌐 **Русский** · [English](overview.en.md)

> Рецепт: как читать настройки приложения из переменных окружения и `.env` с проверкой типов — через `pydantic-settings`.

## Коротко

Адреса баз, ключи и флаги отличаются между окружениями, поэтому их не хранят в коде. `BaseSettings` из [pydantic-settings](../../libraries/pydantic/overview.ru.md) читает значения из окружения, `.env`, файлов секретов и TOML, приводит их к типам и падает при старте, если чего-то не хватает или значение неверно.

## Ключевые идеи

- Один класс `Settings` — единственное место, где описаны все настройки.
- Источники по приоритету: аргументы, окружение, `.env`, секреты, значения по умолчанию.
- Типы и ограничения (`int`, `bool`, `Field(ge=1)`) проверяются при создании.
- Секреты — `SecretStr` и файлы секретов; их нет в `repr` и логах.
- `get_settings()` с кэшем; в тестах — подмена через окружение.
- Быстрый отказ при старте лучше, чем ошибка в середине работы.

## Минимальный пример

```python
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_")

    debug: bool = False
    workers: int = 2
    database_url: str


settings = Settings()
print(settings)
```

```text
debug=True workers=8 database_url='sqlite:///app.db'
```

## Когда применять и когда нет

| Ситуация | Выбор |
|---|---|
| Сервис или утилита с несколькими окружениями | pydantic-settings |
| Две-три настройки в маленьком скрипте | `os.environ.get` |
| Иерархические конфиги с композицией и экспериментами | Hydra, Dynaconf |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | настройки из переменных окружения и `.env` через `pydantic-settings`, типы, значения по умолчанию, ошибка при пропуске |
| [2. Продвинутая теория](advanced.ru.md) | порядок источников, вложенные настройки, секреты, проверки, TOML, кэш `get_settings`, подмена в тестах |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | запускаемые примеры; решения упражнений — в [упражнениях](exercises.ru.md) |
| [6. Тесты](code/tests/) | проверки `uv run pytest` |

## Связанные материалы

- [Pydantic](../../libraries/pydantic/overview.ru.md) — модели и проверка
- [Рецепт: CLI-приложение](../cli-app/overview.ru.md)
- [19 · Веб на FastAPI](../../modules/19-web-fastapi/overview.ru.md) — настройки как зависимость
- Аналоги: [C#: Options pattern в DI и конфигурации](../../../csharp/modules/13-di-config-logging/overview.ru.md)
- [Рецепт: аутентификация в FastAPI](../fastapi-auth/overview.ru.md) — ключи и секреты
Аналог в JavaScript: [Конфигурация из окружения](../../../javascript/recipes/config-from-env/overview.ru.md)
- Безопасность приложений: [Секреты и конфигурация](../../../application-security/modules/09-secrets-and-configuration/overview.ru.md)
