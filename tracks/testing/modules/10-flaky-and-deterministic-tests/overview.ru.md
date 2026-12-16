---
title: "Нестабильные и детерминированные тесты"
lang: ru
track: testing
kind: module
doc: overview
slug: 10-flaky-and-deterministic-tests
part: 2
levels: [1, 2, 3, 4]
tags: [flaky-tests, determinism, timeprovider, concurrency-testing]
versions: "Python 3.15, pytest 9, .NET 11, Microsoft.Extensions.TimeProvider.Testing 10"
status: draft
updated: 2026-12-16
---

# Нестабильные и детерминированные тесты

🌐 **Русский** · [English](overview.en.md)

## Коротко

**Flaky-тест** то проходит, то падает при одном и том же коде. Причины: время, случайность, порядок и общее состояние, гонки, сеть. Лекарство — сделать источники неопределённости **управляемыми**: внедрить часы и генератор случайных чисел, ждать условия, а не время.

## Ключевые идеи

- Одинаковый код — одинаковый результат
- Внедряйте часы и случайность
- Ждите условие
- Гонки есть и в production
- Повторы скрывают

## Минимальный пример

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

## Когда это нужно

- **Нужно:** любой CI, где падения должны значить ошибку.
- **Не годится:** повтор как постоянное решение.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | время, случайность, гонка |
| [2. Продвинутая](advanced.ru.md) | ожидание, TimeProvider, причины |
| [3. Экспертная](expert.ru.md) | CI, карантин, гонки |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: организация тестов](../11-test-organisation/overview.ru.md)
- [Тестирование распределённых систем](../../../distributed-systems/modules/16-testing-distributed-systems/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
