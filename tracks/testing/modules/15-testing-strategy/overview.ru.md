---
title: "Стратегия тестирования"
lang: ru
track: testing
kind: module
doc: overview
slug: 15-testing-strategy
part: 3
levels: [1, 2, 3, 4]
tags: [testing-strategy, code-coverage, risk-based-testing, test-pyramid, ci-cd]
versions: "Python 3.15, pytest 9, pytest-cov 7"
status: draft
updated: 2026-12-16
---

# Стратегия тестирования

🌐 **Русский** · [English](overview.en.md)

## Коротко

Стратегия отвечает, **что** проверять, **каким** тестом и **когда**. Усилия распределяют по риску, быстрые тесты гоняют на каждый коммит, медленные — реже. Покрытие — инструмент поиска пробелов, а не цель.

## Ключевые идеи

- Риск решает, что тестировать
- Покрытие — фонарик, не цель
- Быстрое раньше
- Инциденты становятся тестами
- Ответственность команды

## Минимальный пример

```bash
python -m pytest -q -p no:cacheprovider --cov=billing --cov-branch --cov-report=term-missing test_billing.py
```

```text
.                                                                        [100%]
=============================== tests coverage ================================
_______________ coverage: platform win32, python 3.15.2-final-0 _______________

Name         Stmts   Miss Branch BrPart  Cover   Missing
--------------------------------------------------------
billing.py       6      2      4      2    60%   3, 5
--------------------------------------------------------
TOTAL            6      2      4      2    60%
1 passed in 0.68s
```

## Когда это нужно

- **Нужно:** команда, несколько видов тестов, долгий конвейер.
- **Излишне:** небольшой скрипт.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | покрытие и риски |
| [2. Продвинутая](advanced.ru.md) | пороги, этапы CI, метрики |
| [3. Экспертная](expert.ru.md) | формы пирамиды и ответственность |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: тесты для унаследованного кода](../16-testing-legacy-code/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [Мутационное тестирование](../09-mutation-testing/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
