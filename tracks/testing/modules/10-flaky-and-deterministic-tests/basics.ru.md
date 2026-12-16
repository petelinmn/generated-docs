---
title: "Нестабильные и детерминированные тесты: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 10-flaky-and-deterministic-tests
part: 2
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
versions: "Python 3.15, pytest 9, .NET 11, Microsoft.Extensions.TimeProvider.Testing 10"
status: draft
updated: 2026-12-16
---

# Нестабильные и детерминированные тесты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Тестовые дублёры](../03-test-doubles/overview.ru.md) · **Время:** ~2 ч

Модуль о том, откуда берётся нестабильность и как её убирают. Вывод скопирован из запуска: Python 3.15, .NET 11 SDK.

## Время

```python
from datetime import datetime, timezone


def greeting(now=lambda: datetime.now(timezone.utc)) -> str:
    return "Good morning" if now().hour < 12 else "Good afternoon"


def at(hour):
    return lambda: datetime(2026, 1, 1, hour, tzinfo=timezone.utc)


def test_greeting_boundary():
    assert greeting(at(11)) == "Good morning"
    assert greeting(at(12)) == "Good afternoon"
```

```text
.                                                                        [100%]
1 passed in 0.53s
```

Часы внедрены, поэтому граница 12:00 проверяется всегда, а не только если тест запущен вовремя.

## Случайность

```python
import random


def shuffle_deck(rng: random.Random) -> list[int]:
    deck = list(range(10))
    rng.shuffle(deck)
    return deck


def test_same_seed_same_deck():
    assert shuffle_deck(random.Random(42)) == shuffle_deck(random.Random(42))


def test_shuffle_keeps_cards():
    assert sorted(shuffle_deck(random.Random(1))) == list(range(10))
```

```text
..                                                                       [100%]
2 passed in 0.53s
```

Генератор передают параметром с известным seed; проверяют свойства, а не конкретную перестановку.

## Гонка

```python
import threading
import time

counter = 0


def increment():
    global counter
    value = counter
    time.sleep(0.001)  # widens the window between read and write
    counter = value + 1


threads = [threading.Thread(target=increment) for _ in range(50)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print("lost updates" if counter < 50 else "no lost updates", "| expected 50")
```

```text
lost updates | expected 50
```

`sleep` только расширяет окно; без него гонка остаётся, но проявляется редко — это и есть нестабильность.

С блокировкой:

```python
import threading
import time

counter = 0
lock = threading.Lock()


def increment():
    global counter
    with lock:
        value = counter
        time.sleep(0.001)
        counter = value + 1


threads = [threading.Thread(target=increment) for _ in range(50)]
for t in threads:
    t.start()
for t in threads:
    t.join()
print(counter)
```

```text
50
```

## Что запомнить

- Одинаковый код — одинаковый результат
- Внедряйте часы и случайность
- Ждите условие
- Гонки есть и в production
- Повторы скрывают

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Martin Fowler: Eradicating Non-Determinism in Tests](https://martinfowler.com/articles/nonDeterminism.html)
- [.NET: What is TimeProvider](https://learn.microsoft.com/en-us/dotnet/standard/datetime/timeprovider-overview)
- [pytest: Flaky tests](https://docs.pytest.org/en/stable/explanation/flaky.html)
