---
title: "Тесты для унаследованного кода: базовая теория"
lang: ru
track: testing
kind: module
doc: basics
slug: 16-testing-legacy-code
part: 3
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Тесты для унаследованного кода: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Тестовые дублёры](../03-test-doubles/overview.ru.md), [TDD](../04-tdd/overview.ru.md) · **Время:** ~3 ч

Модуль о том, как безопасно менять код, который никто не понимает до конца. Вывод скопирован из запуска: pytest 9 на Python 3.15.

## Код, который надо менять

`invoice.py`:

```python
import datetime


def make_invoice(c, items):
    t = 0
    for i in items:
        t += i[1] * i[2]
    if c[1] == "vip":
        t = t * 0.9
    if t > 1000:
        t -= 50
    d = datetime.date.today()
    return "%s|%s|%.2f|%s" % (c[0], len(items), t, d.isoformat())
```

Что он должен делать, неизвестно, и дата меняется каждый день.

## Зафиксировать текущее поведение

```python
import datetime
import itertools

import invoice


class FixedDate(datetime.date):
    @classmethod
    def today(cls):
        return cls(2026, 1, 1)


invoice.datetime.date = FixedDate  # a seam: replace the clock without editing the code

customers = [("Ada", "vip"), ("Bob", "std")]
carts = [[], [("pen", 1, 2)], [("pc", 1, 1200)], [("pc", 1, 1111.12)]]
for customer, items in itertools.product(customers, carts):
    print(invoice.make_invoice(customer, items))
```

```text
Ada|0|0.00|2026-01-01
Ada|1|1.80|2026-01-01
Ada|1|1030.00|2026-01-01
Ada|1|950.01|2026-01-01
Bob|0|0.00|2026-01-01
Bob|1|2.00|2026-01-01
Bob|1|1150.00|2026-01-01
Bob|1|1061.12|2026-01-01
```

Тест описывает **что код делает сейчас**, а не что должен. Подмена `date` — это шов.

## Golden master

```python
import subprocess
import sys
from pathlib import Path


def test_behaviour_is_unchanged():
    actual = subprocess.run([sys.executable, "record.py"], capture_output=True,
                            text=True, check=True).stdout
    master = Path("golden.txt")
    if not master.exists():
        master.write_text(actual)  # the first run records the current behaviour
    assert actual == master.read_text()
```

```text
.                                                                        [100%]
1 passed in 0.66s
```

Первый запуск записывает эталон `golden.txt`, следующие сравнивают с ним. Эталон читают глазами и кладут в репозиторий.

## Что запомнить

- Сначала зафиксировать
- Ищите швы
- Маленькие шаги
- Баг меняют отдельно
- Читайте diff эталона

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [Michael Feathers: Working Effectively with Legacy Code](https://www.oreilly.com/library/view/working-effectively-with/0131177052/)
- [Martin Fowler: Legacy Seam](https://martinfowler.com/bliki/LegacySeam.html)
- [ApprovalTests](https://approvaltests.com/)
