---
title: "Мутационное тестирование"
lang: ru
track: testing
kind: module
doc: overview
slug: 09-mutation-testing
part: 2
levels: [1, 2, 3, 4]
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
versions: "Python 3.15, pytest 9, Stryker.NET 5.2, mutmut 3"
status: draft
updated: 2026-12-16
---

# Мутационное тестирование

🌐 **Русский** · [English](overview.en.md)

## Коротко

Покрытие показывает, что код выполнялся. **Мутационное тестирование** проверяет, заметят ли тесты ошибку: инструмент вносит мелкие изменения (мутанты) и запускает тесты. Если тесты остались зелёными, мутант **выжил** — там слабая проверка.

## Ключевые идеи

- Тесты тоже проверяют
- Выживший мутант — слабое место
- Покрытие не равно проверке
- Начинайте с важной логики
- 100% не цель

## Минимальный пример

```python
import pathlib
import subprocess
import sys

SOURCE = pathlib.Path("price.py")
MUTANTS = [(">= 100", "> 100"), (">= 100", "< 100"), ("total - ", "total + "),
           ("// 10", "// 11"), ("return total\n", "return 0\n")]

original = SOURCE.read_text()
survived = 0
try:
    for before, after in MUTANTS:
        SOURCE.write_text(original.replace(before, after, 1))
        run = subprocess.run([sys.executable, "-B", "-m", "pytest", "-q", "-x", "-p",
                              "no:cacheprovider", "test_price.py"], capture_output=True)
        status = "SURVIVED" if run.returncode == 0 else "killed"
        survived += run.returncode == 0
        print(f"{status:8} {before.strip()!r} -> {after.strip()!r}")
finally:
    SOURCE.write_text(original)  # always restore the code
print(f"score: {(len(MUTANTS) - survived) / len(MUTANTS):.0%}")
```

```text
SURVIVED '>= 100' -> '> 100'
killed   '>= 100' -> '< 100'
killed   'total -' -> 'total +'
killed   '// 10' -> '// 11'
killed   'return total' -> 'return 0'
score: 80%
```

## Когда это нужно

- **Нужно:** критичная бизнес-логика, проверка качества тестов.
- **Не стоит:** UI-склейка и медленные интеграционные тесты.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | мутатор и граница |
| [2. Продвинутая](advanced.ru.md) | Stryker.NET, mutmut, применение |
| [3. Экспертная](expert.ru.md) | мутанты и оценка |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Следующий модуль: нестабильные тесты](../10-flaky-and-deterministic-tests/overview.ru.md)
- [CI/CD](../../../cicd/overview.ru.md)
- [Property-based тесты](../08-property-based-testing/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
