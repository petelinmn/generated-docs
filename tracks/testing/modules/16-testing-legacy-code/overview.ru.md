---
title: "Тесты для унаследованного кода"
lang: ru
track: testing
kind: module
doc: overview
slug: 16-testing-legacy-code
part: 3
levels: [1, 2, 3, 4]
tags: [legacy-code, characterization-tests, golden-master, seams, refactoring]
versions: "Python 3.15, pytest 9"
status: draft
updated: 2026-12-16
---

# Тесты для унаследованного кода

🌐 **Русский** · [English](overview.en.md)

## Коротко

Унаследованный код — код без тестов, который страшно менять. Сначала его поведение **фиксируют** (characterization tests, golden master), затем ищут **швы** для подмены зависимостей и только потом рефакторят.

## Ключевые идеи

- Сначала зафиксировать
- Ищите швы
- Маленькие шаги
- Баг меняют отдельно
- Читайте diff эталона

## Минимальный пример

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

## Когда это нужно

- **Нужно:** перед изменением кода без тестов.
- **Не нужно:** переписывать то, что не меняется.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | поведение и golden master |
| [2. Продвинутая](advanced.ru.md) | рефакторинг и швы |
| [3. Экспертная](expert.ru.md) | эталоны, баги, границы усилий |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Стратегия тестирования](../15-testing-strategy/overview.ru.md)
- [Проектирование ПО](../../../software-design/overview.ru.md)
- [Git](../../../git/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
