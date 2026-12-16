---
title: "Стратегия тестирования: продвинутая теория"
lang: ru
track: testing
kind: module
doc: advanced
slug: 15-testing-strategy
part: 3
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
versions: "Python 3.15, pytest 9, pytest-cov 7"
status: draft
updated: 2026-12-16
---

# Стратегия тестирования: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Порог покрытия

```bash
python -m pytest -q -p no:cacheprovider --cov=billing --cov-branch --cov-fail-under=90 test_billing.py | tail -3
```

```text
TOTAL            6      2      4      2    60%
FAIL Required test coverage of 90% not reached. Total coverage: 60.00%
1 passed in 0.75s
```

Порог, заданный как цель, ведёт к тестам без проверок. Лучше требовать покрытия **изменённого** кода и следить, что общее не падает.

## Этапы в CI

| Этап | Тесты | Время |
|---|---|---|
| сохранение файла | юнит для изменённого | секунды |
| коммит / PR | юнит, интеграционные, линтеры | до 10 минут |
| слияние в main | + контрактные, smoke E2E | десятки минут |
| по расписанию | нагрузочные, мутационные, soak | часы |
| после деплоя | synthetic, canary | постоянно |

## Метрики набора

| Метрика | О чём говорит |
|---|---|
| время обратной связи | будут ли запускать |
| доля flaky | доверяют ли результату |
| ошибки, ушедшие в production | пробелы стратегии |
| время восстановления | цена пропущенной ошибки |

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [coverage.py: Branch coverage](https://coverage.readthedocs.io/en/latest/branch.html)
- [Martin Fowler: Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
- [Martin Fowler: The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
- [DORA: Test automation](https://dora.dev/capabilities/test-automation/)
