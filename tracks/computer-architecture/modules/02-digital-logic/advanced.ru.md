---
title: "Цифровая логика: продвинутая теория"
lang: ru
track: computer-architecture
kind: module
doc: advanced
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Цифровая логика: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Мультиплексор и дешифратор

Мультиплексор выбирает один из входов по управляющему сигналу; дешифратор активирует ровно один выход по номеру.

```python
def mux(select, a, b):
    return (a & (1 - select)) | (b & select)

def decoder(x1, x0):
    return [int((x1, x0) == (hi, lo)) for hi in (0, 1) for lo in (0, 1)]

print(mux(0, 1, 0), mux(1, 1, 0))
print(decoder(1, 0))
```

```text
1 0
[0, 0, 1, 0]
```

## Арифметико-логическое устройство

АЛУ выполняет выбранную операцию и выставляет флаги. Вычитание — это сложение с инверсией и единицей.

```python
def alu(op, a, b, width=8):
    mask = (1 << width) - 1
    result = {"add": a + b, "sub": a + (~b & mask) + 1, "and": a & b, "or": a | b}[op]
    out = result & mask
    flags = {"zero": out == 0, "carry": result > mask, "negative": bool(out >> (width - 1))}
    return out, flags

print(alu("add", 200, 100))
print(alu("sub", 5, 5))
```

```text
(44, {'zero': False, 'carry': True, 'negative': False})
(0, {'zero': True, 'carry': True, 'negative': False})
```

## Защёлка

Две схемы NOR, замкнутые друг на друга, хранят бит: это уже память.

```python
def nor(a, b):
    return int(not (a or b))

def sr_latch(s, r, q=0):
    not_q = 1 - q
    for _ in range(4):                  # let the feedback settle
        q = nor(r, not_q)
        not_q = nor(s, q)
    return q

q = sr_latch(s=1, r=0)
print(q, sr_latch(0, 0, q), sr_latch(0, 1, q), sr_latch(0, 0, 0))
```

```text
1 1 0 0
```

## Триггер и регистр

Триггер меняет значение только по фронту тактового сигнала, поэтому всё состояние обновляется одновременно.

```python
class Register:
    def __init__(self):
        self.value, self._previous_clock = 0, 0

    def tick(self, clock, data):
        if clock and not self._previous_clock:      # rising edge only
            self.value = data
        self._previous_clock = clock
        return self.value

r = Register()
print([r.tick(c, d) for c, d in [(0, 5), (1, 5), (1, 9), (0, 9), (1, 9)]])
```

```text
[0, 5, 5, 5, 9]
```

## Лучшие практики

- Разделять в голове: что вычисляется комбинационно, а что хранится.
- Проверять схемы полным перебором таблицы истинности.
- Помнить о флагах: перенос и знаковое переполнение — разные вещи.

## Частые ошибки

- ❌ Запретная комбинация S=1, R=1 у SR-защёлки → ✅ использовать D-триггер.
- ❌ Читать выход до установления сигналов → ✅ ждать такта.

## Сравнение с другими треками

FPGA позволяют собрать собственную схему; языки Verilog и VHDL описывают именно такие элементы.

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Битовые операции](../01-data-representation/overview.ru.md)

## Источники

- [Nand2Tetris: Course](https://www.nand2tetris.org/course)
