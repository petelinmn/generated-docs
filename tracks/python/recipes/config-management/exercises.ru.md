---
title: "Упражнения: Управление конфигурацией"
lang: ru
track: python
kind: recipe
doc: exercises
slug: config-management
part: 2
tags: [configuration,pydantic-settings,environment-variables,twelve-factor,secrets]
versions: "Python 3.15, pydantic-settings 2.16.4"
status: draft
updated: 2026-12-04
---

# Упражнения: Управление конфигурацией

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Три настройки

**Задача:** опишите `Settings` с префиксом `SVC_`: `port: int = 8000`, `debug: bool = False`, `name: str` (обязательное). Создайте из окружения `SVC_NAME=api SVC_DEBUG=1`.

**Ожидаемый результат:** `port=8000 debug=True name='api'`.

<details><summary>Подсказка</summary>

`SettingsConfigDict(env_prefix="SVC_")`.

</details>

<details><summary>Решение</summary>

```python
from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="SVC_")

    port: int = 8000
    debug: bool = False
    name: str


print(Settings())
```

```text
port=8000 debug=True name='api'
```

</details>

## 2. 🟡 Допустимые значения

**Задача:** добавьте `env: Literal["dev", "prod"]` и `workers: int` в диапазоне 1–8; для `ENV=test` и `WORKERS=20` покажите обе ошибки (путь и тип).

**Ожидаемый результат:** `('env',) literal_error` и `('workers',) less_than_equal`.

<details><summary>Подсказка</summary>

`Field(ge=1, le=8)`; `e.errors()`.

</details>

<details><summary>Решение</summary>

```python
from typing import Literal

from pydantic import Field, ValidationError
from pydantic_settings import BaseSettings


class Settings(BaseSettings):
    env: Literal["dev", "prod"]
    workers: int = Field(default=2, ge=1, le=8)


try:
    Settings()
except ValidationError as e:
    for error in e.errors():
        print(error["loc"], error["type"])
```

```text
('env',) literal_error
('workers',) less_than_equal
```

</details>

## 3. 🔴 Профили окружений

**Задача:** выберите файл по переменной `APP_ENV`: `.env.dev` или `.env.prod`; значения из файла перекрываются окружением. Покажите `workers` для `dev` (файл), для `prod` (файл) и для `prod` с `APP_WORKERS=16`.

**Ожидаемый результат:** `1`, `4`, `16`.

<details><summary>Подсказка</summary>

`env_file` можно передать при создании: `Settings(_env_file=".env.prod")`.

</details>

<details><summary>Решение</summary>

```python
import os

from pydantic_settings import BaseSettings, SettingsConfigDict


class Settings(BaseSettings):
    model_config = SettingsConfigDict(env_prefix="APP_", extra="ignore")
    workers: int = 2


def load(profile: str) -> Settings:
    return Settings(_env_file=f".env.{profile}")


print(load("dev").workers)
print(load("prod").workers)
os.environ["APP_WORKERS"] = "16"
print(load("prod").workers)
```

```text
1
4
16
```

</details>
