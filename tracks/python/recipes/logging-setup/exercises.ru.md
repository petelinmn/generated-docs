---
title: "Упражнения: Настройка логирования"
lang: ru
track: python
kind: recipe
doc: exercises
slug: logging-setup
part: 2
tags: [logging,dictconfig,handlers,json-logging,caplog]
versions: "Python 3.15, structlog 26.1.0"
status: draft
updated: 2026-12-04
---

# Упражнения: Настройка логирования

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском на Python 3.15.

## 1. 🟢 Уровни

**Задача:** настройте `basicConfig` на WARNING и запишите по одной записи каждого уровня; выведите, какие дошли до вывода.

**Ожидаемый результат:** Только `WARNING`, `ERROR`, `CRITICAL`.

<details><summary>Подсказка</summary>

`logging.basicConfig(level=..., format=..., stream=sys.stdout)`.

</details>

<details><summary>Решение</summary>

```python
import logging
import sys

logging.basicConfig(level=logging.WARNING, format="%(levelname)s", stream=sys.stdout)
log = logging.getLogger("app")
for level in ("debug", "info", "warning", "error", "critical"):
    getattr(log, level)("message")
```

```text
WARNING
ERROR
CRITICAL
```

</details>

## 2. 🟡 Два обработчика

**Задача:** логгер `app`: консоль показывает INFO и выше, файл `app.log` — DEBUG и выше. Запишите DEBUG и INFO; покажите, что попало в консоль и в файл.

**Ожидаемый результат:** Консоль: `info`; файл: `debug`, `info`.

<details><summary>Подсказка</summary>

уровень логгера — минимум из уровней обработчиков (`DEBUG`).

</details>

<details><summary>Решение</summary>

```python
import logging
import sys
from pathlib import Path

log = logging.getLogger("app")
log.setLevel(logging.DEBUG)

console = logging.StreamHandler(sys.stdout)
console.setLevel(logging.INFO)
console.setFormatter(logging.Formatter("console: %(message)s"))
file_handler = logging.FileHandler("app.log", encoding="utf-8")
file_handler.setFormatter(logging.Formatter("%(levelname)s %(message)s"))
log.addHandler(console)
log.addHandler(file_handler)

log.debug("debug")
log.info("info")
file_handler.close()
print("file:", Path("app.log").read_text().splitlines())
```

```text
console: info
file: ['DEBUG debug', 'INFO info']
```

</details>

## 3. 🔴 Маскировка секретов

**Задача:** фильтр заменяет в сообщениях `password=...` на `password=***`; проверьте через `caplog` в pytest, что в записях нет секрета.

**Ожидаемый результат:** `1 passed`.

<details><summary>Подсказка</summary>

`record.msg = re.sub(...)` в `filter`; обработчик `caplog` ставится на корневой логгер, фильтр — на него же.

</details>

<details><summary>Решение</summary>

`test_mask.py`:

```python
import logging
import re


class MaskPasswords(logging.Filter):
    def filter(self, record: logging.LogRecord) -> bool:
        record.msg = re.sub(r"password=\S+", "password=***", record.getMessage())
        record.args = None
        return True


def test_secret_is_masked(caplog):
    caplog.handler.addFilter(MaskPasswords())
    logging.getLogger("auth").warning("login password=%s", "s3cret")
    assert caplog.messages == ["login password=***"]
```

```python
import sys

import pytest

sys.exit(pytest.main(["-q", "-p", "no:cacheprovider", "-p", "no:asyncio", "-p", "no:hypothesispytest", "test_mask.py"]))
```

```text
.                                                                        [100%]
1 passed in 0.01s
```

</details>
