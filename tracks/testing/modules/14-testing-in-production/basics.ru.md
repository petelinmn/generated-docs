---
title: "Тестирование в production: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 14-testing-in-production
part: 3
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Тестирование в production: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Нагрузочное тестирование](../13-load-testing/overview.ru.md) · **Время:** ~2 ч

Модуль о том, как проверять изменения на живой системе, ограничивая ущерб. Вывод скопирован из запуска: Python 3.15. Это упрощённые модели; production-инструменты не запускались.

## Флаг с процентной раскаткой

```python
import hashlib


def bucket(user_id: str, flag: str) -> int:
    digest = hashlib.sha256(f"{flag}:{user_id}".encode()).digest()
    return int.from_bytes(digest[:4]) % 100  # stable across processes and restarts


def enabled(user_id: str, flag: str, percent: int) -> bool:
    return bucket(user_id, flag) < percent


users = [f"user-{i}" for i in range(1000)]
for percent in (1, 10, 50):
    print(percent, sum(enabled(u, "new-checkout", percent) for u in users))
at_10 = {u for u in users if enabled(u, "new-checkout", 10)}
print(at_10 <= {u for u in users if enabled(u, "new-checkout", 50)})
```

```text
1 11
10 101
50 480
True
```

Пользователь всегда попадает в одну корзину, поэтому при росте процента уже включённые не отключаются.

## Canary

Новую версию получает малая доля трафика и сравнивается с текущей:

```python
def verdict(base_errors, base_total, canary_errors, canary_total,
            max_extra=0.01, min_requests=500):
    if canary_total < min_requests:
        return "wait: not enough traffic"
    extra = canary_errors / canary_total - base_errors / base_total
    return "rollback" if extra > max_extra else "promote"


print(verdict(20, 10_000, 1, 100))
print(verdict(20, 10_000, 3, 1_000))
print(verdict(20, 10_000, 40, 1_000))
```

```text
wait: not enough traffic
promote
rollback
```

Мало запросов — решения нет: иначе случайная ошибка выглядит как 1%.

## Что запомнить

- Ограничивайте ущерб
- Метрики решают, не ощущения
- Откат заранее
- Shadow без эффектов
- Удаляйте старые флаги

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Martin Fowler: Canary Release](https://martinfowler.com/bliki/CanaryRelease.html)
- [Martin Fowler: Feature Toggles](https://martinfowler.com/articles/feature-toggles.html)
- [Principles of Chaos Engineering](https://principlesofchaos.org/)
- [Google SRE Workbook: Canarying Releases](https://sre.google/workbook/canarying-releases/)
