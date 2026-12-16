---
title: "Мутационное тестирование: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 09-mutation-testing
part: 2
tags: [mutation-testing, stryker, mutmut, code-coverage, test-quality]
versions: "Python 3.15, pytest 9, Stryker.NET 5.2, mutmut 3"
status: draft
updated: 2026-12-16
---

# Мутационное тестирование: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Дизайн тестов](../05-test-design/overview.ru.md) · **Время:** ~2 ч

Модуль о том, как проверять сами тесты. Вывод скопирован из запуска: учебный мутатор на Python 3.15 и Stryker.NET 5.2 на .NET SDK 11 (проект `net10.0`). mutmut не запускался.

## Код и два теста

`price.py`:

```python
def price(total: int) -> int:
    if total >= 100:
        return total - total // 10
    return total
```

```python
from price import price


def test_big_order_gets_a_discount():
    assert price(200) == 180


def test_small_order_does_not():
    assert price(50) == 50
```

Покрытие строк 100%. Посмотрим, что заметят тесты.

## Мутатор за 20 строк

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

Выжил мутант `>=` → `>`: граница 100 не проверена.

## Добавляем тест на границу

`test_boundary.py`:

```python
from price import price


def test_discount_starts_at_exactly_100():
    assert price(100) == 90
```

```python
import pathlib

text = pathlib.Path("mutate.py").read_text()
exec(compile(text.replace('"test_price.py"', '"test_price.py", "test_boundary.py"'), "mutate", "exec"))
```

```text
killed   '>= 100' -> '> 100'
killed   '>= 100' -> '< 100'
killed   'total -' -> 'total +'
killed   '// 10' -> '// 11'
killed   'return total' -> 'return 0'
score: 100%
```

## Что запомнить

- Тесты тоже проверяют
- Выживший мутант — слабое место
- Покрытие не равно проверке
- Начинайте с важной логики
- 100% не цель

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Stryker.NET: Introduction](https://stryker-mutator.io/docs/stryker-net/introduction/)
- [Stryker: Mutant states and metrics](https://stryker-mutator.io/docs/mutation-testing-elements/mutant-states-and-metrics/)
- [mutmut documentation](https://mutmut.readthedocs.io/en/latest/)
