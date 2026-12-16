---
title: "Тестирование в production"
lang: ru
track: testing
kind: module
doc: overview
slug: 14-testing-in-production
part: 3
levels: [1, 2, 3, 4]
tags: [testing-in-production, canary-release, feature-flags, chaos-engineering, synthetic-monitoring]
versions: "Python 3.15"
status: draft
updated: 2026-12-16
---

# Тестирование в production

🌐 **Русский** · [English](overview.en.md)

## Коротко

Часть ошибок проявляется только на настоящем трафике и данных. Их ловят осторожно: **feature flags**, **canary**, **теневой запуск**, **синтетические проверки** и **chaos engineering** — всегда с наблюдаемостью и быстрым откатом.

## Ключевые идеи

- Ограничивайте ущерб
- Метрики решают, не ощущения
- Откат заранее
- Shadow без эффектов
- Удаляйте старые флаги

## Минимальный пример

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

## Когда это нужно

- **Нужно:** риск высокий, а поведение зависит от реального трафика.
- **Нельзя:** без мониторинга и отката.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | флаги и canary |
| [2. Продвинутая](advanced.ru.md) | shadow, synthetic, chaos |
| [3. Экспертная](expert.ru.md) | безопасность и долг флагов |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: стратегия тестирования](../15-testing-strategy/overview.ru.md)
- [Observability](../../../observability/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Kubernetes](../../../kubernetes/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
