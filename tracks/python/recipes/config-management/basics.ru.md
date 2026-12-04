---
title: "Управление конфигурацией: минимальное решение"
lang: ru
track: python
kind: recipe
doc: basics
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Управление конфигурацией: минимальное решение

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры запускались на Python 3.15.2, pydantic 2.14.4, pydantic-settings 2.16.4. **Время:** ~25 мин.

## Задача

Приложению нужны адрес базы, число воркеров и флаг отладки. Значения должны меняться без правки кода (разные окружения), быть проверенными (число — это число) и не теряться: пропущенная обязательная настройка должна сразу бросаться в глаза.

## Минимальное решение

```console
uv add pydantic-settings
```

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

- Класс-наследник `BaseSettings` описывает настройки типами.
- `env_prefix="APP_"`: поле `workers` читается из `APP_WORKERS` (регистр не важен).
- Строки из окружения приводятся к типам: `yes` → `True`, `8` → `8`.
- Поле без значения по умолчанию (`database_url`) обязательно.

## Файл .env

```python
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", env_file=".env")

    workers: int = 2
    database_url: str


print(Settings())
```

```text
workers=1 database_url='sqlite:///dev.db'
```

`env_file=".env"` подхватывает файл в текущей папке. Для разработки это удобно, в продакшене настройки приходят из окружения. Файл `.env` с секретами не коммитят (добавьте в `.gitignore`).

## Ошибки конфигурации

```python
from pydantic import ValidationError
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_")

    workers: int = 2
    database_url: str


try:
    Settings()
except ValidationError as e:
    for error in e.errors():
        print(error["loc"], "->", error["type"])
```

```text
('workers',) -> int_parsing
('database_url',) -> missing
```

Все ошибки собираются сразу: пропущенная `database_url` и неверный `workers`. Приложение падает при старте — и это хорошо: лучше узнать об ошибке сразу, чем получить `None` в середине работы.

## Ошибки новичка

- Читать `os.environ["X"]` по всему коду: нет единого места, нет типов, нет проверки.
- Хранить секреты в репозитории (`.env` без `.gitignore`).
- Заводить `Settings()` на каждый запрос: настройки читаются заново и медленно (см. кэш на уровне 2).
- Забыть, что значения из окружения — строки: `"False"` в `os.environ` истинно, пока не приведено к `bool` (`BaseSettings` приводит сам).

## Связанные материалы

- [Production](advanced.ru.md)
- [Pydantic](../../libraries/pydantic/overview.ru.md)

## Источники

- [pydantic-settings: Settings Management](https://docs.pydantic.dev/latest/concepts/pydantic_settings/)
- [The Twelve-Factor App: Config](https://12factor.net/config)
- [Python: os.environ](https://docs.python.org/3/library/os.html#os.environ)
