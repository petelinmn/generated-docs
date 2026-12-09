"""Example: functions that are easy to test (pure logic plus an injected clock).

Module: python/12-testing-pytest (basics)
Tests: uv run pytest -k slugify
"""

import os
from datetime import datetime


def slugify(text: str) -> str:
    return "-".join(text.lower().split())


def greeting(now: datetime | None = None) -> str:
    now = now or datetime.now()
    return "Good morning" if now.hour < 12 else "Good day"


def data_dir() -> str:
    return os.environ.get("APP_DATA_DIR", "/var/lib/app")


if __name__ == "__main__":
    print(slugify("Hello  World"), greeting(), data_dir())
