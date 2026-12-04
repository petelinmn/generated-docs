---
title: "Exercises: Configuration management"
lang: en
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

# Exercises: Configuration management

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Three settings

**Task:** describe `Settings` with the prefix `SVC_`: `port: int = 8000`, `debug: bool = False`, `name: str` (required). Create it from the environment `SVC_NAME=api SVC_DEBUG=1`.

**Expected result:** `port=8000 debug=True name='api'`.

<details><summary>Hint</summary>

`SettingsConfigDict(env_prefix="SVC_")`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Allowed values

**Task:** add `env: Literal["dev", "prod"]` and `workers: int` in the range 1–8; for `ENV=test` and `WORKERS=20` show both errors (path and type).

**Expected result:** `('env',) literal_error` and `('workers',) less_than_equal`.

<details><summary>Hint</summary>

`Field(ge=1, le=8)`; `e.errors()`.

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Environment profiles

**Task:** choose the file by the `APP_ENV` variable: `.env.dev` or `.env.prod`; values from the file are overridden by the environment. Show `workers` for `dev` (file), for `prod` (file) and for `prod` with `APP_WORKERS=16`.

**Expected result:** `1`, `4`, `16`.

<details><summary>Hint</summary>

`env_file` can be passed on creation: `Settings(_env_file=".env.prod")`.

</details>

<details><summary>Solution</summary>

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
