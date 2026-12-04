---
title: "Exercises: Logging setup"
lang: en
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

# Exercises: Logging setup

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were run on Python 3.15.

## 1. 🟢 Levels

**Task:** set `basicConfig` to WARNING and log one record of each level; show which reached the output.

**Expected result:** Only `WARNING`, `ERROR`, `CRITICAL`.

<details><summary>Hint</summary>

`logging.basicConfig(level=..., format=..., stream=sys.stdout)`.

</details>

<details><summary>Solution</summary>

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

## 2. 🟡 Two handlers

**Task:** the logger `app`: the console shows INFO and above, the file `app.log` — DEBUG and above. Log DEBUG and INFO; show what went to the console and to the file.

**Expected result:** Console: `info`; file: `debug`, `info`.

<details><summary>Hint</summary>

the logger's level is the minimum of the handlers' levels (`DEBUG`).

</details>

<details><summary>Solution</summary>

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

## 3. 🔴 Masking secrets

**Task:** a filter replaces `password=...` with `password=***` in messages; check through `caplog` in pytest that the records do not contain the secret.

**Expected result:** `1 passed`.

<details><summary>Hint</summary>

`record.msg = re.sub(...)` in `filter`; the `caplog` handler sits on the root logger, put the filter on it too.

</details>

<details><summary>Solution</summary>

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
