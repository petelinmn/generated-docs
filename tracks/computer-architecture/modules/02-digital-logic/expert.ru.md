---
title: "Цифровая логика: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 02-digital-logic
part: 1
tags: [computer-science, computer-architecture, logic-gates, adder, flip-flop, finite-state-machine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Цифровая логика: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Перенос — узкое место.** В сумматоре с последовательным переносом старший бит ждёт все младшие. Схемы с опережающим переносом вычисляют переносы из сигналов «порождает» и «пропускает», уменьшая глубину.

```python
def carries(x, y, width=4):
    g = [x >> i & y >> i & 1 for i in range(width)]            # generate
    p = [(x >> i | y >> i) & 1 for i in range(width)]          # propagate
    c = [0]
    for i in range(width):
        c.append(g[i] | (p[i] & c[i]))
    return c

print(carries(0b1111, 0b0001))
```

```text
[0, 1, 1, 1, 1]
```

**Конечный автомат** = регистр состояния + комбинационная логика переходов. Так устроено управляющее устройство процессора.

```python
TABLE = {("idle", "1"): "got1", ("got1", "0"): "got10", ("got10", "1"): "got1"}

def detect_101(bits):
    state, found = "idle", []
    for i, b in enumerate(bits):
        if state == "got10" and b == "1":
            found.append(i - 2)
        state = TABLE.get((state, b), "got1" if b == "1" else "idle")
    return found

print(detect_101("1101011"))
```

```text
[1, 3]
```

## Справочник

| Вентиль | Выход 1, когда |
|---|---|
| NOT | вход 0 |
| AND | оба 1 |
| OR | хотя бы один 1 |
| XOR | входы различны |
| NAND | не оба 1 |
| NOR | оба 0 |

| Блок | Тип | Роль |
|---|---|---|
| сумматор, АЛУ | комбинационный | вычисления |
| мультиплексор | комбинационный | выбор источника |
| дешифратор | комбинационный | выбор регистра или команды |
| триггер, регистр | последовательностный | хранение |
| счётчик | последовательностный | номер следующей инструкции |

```python
from itertools import product

print(all((not (a and b)) == ((not a) or (not b)) for a, b in product([False, True], repeat=2)))
print(all((a ^ b ^ b) == a for a, b in product(range(16), repeat=2)))
```

```text
True
True
```

## Подвохи

### Кратковременные ложные значения

```python
def signal_over_time(a_changes_to):
    not_a_old = 1 - (1 - a_changes_to)       # the inverter still shows the old value
    transient = a_changes_to | not_a_old
    settled = a_changes_to | (1 - a_changes_to)
    return transient, settled

print(signal_over_time(0), "-> a short 0 appears on a circuit that should always output 1")
```

```text
(0, 1) -> a short 0 appears on a circuit that should always output 1
```

### Перенос и переполнение — не одно и то же

```python
def overflow(a, b, width=8):
    mask, sign = (1 << width) - 1, 1 << (width - 1)
    r = (a + b) & mask
    return {"result": r, "carry": a + b > mask, "signed_overflow": bool(~(a ^ b) & (a ^ r) & sign)}

print(overflow(127, 1))
print(overflow(255, 1))
```

```text
{'result': 128, 'carry': False, 'signed_overflow': True}
{'result': 0, 'carry': True, 'signed_overflow': False}
```

### Задержка ограничивает частоту

```python
def ripple_delay(width, gate_ps=10):
    return (2 * width + 1) * gate_ps       # roughly two gate levels per bit

for width in (8, 32, 64):
    ps = ripple_delay(width)
    print(width, ps, "ps ->", round(1000 / ps, 2), "GHz max")
```

```text
8 170 ps -> 5.88 GHz max
32 650 ps -> 1.54 GHz max
64 1290 ps -> 0.78 GHz max
```

Числа условны: реальные задержки зависят от технологии.

### Асинхронный вход

Если сигнал меняется около фронта такта, триггер может оказаться в метастабильном состоянии. Внешние сигналы пропускают через цепочку синхронизирующих триггеров.

## Компромиссы и альтернативы

- **Скорость или площадь:** быстрые сумматоры требуют больше вентилей и энергии.
- **Частота или длина пути:** длинную схему разрезают регистрами на стадии — это конвейер.
- **Специализированная схема или программа:** аппаратный блок быстрее, но негибок.

## Вопросы с собеседований

**1. Почему NAND универсален?**

<details><summary>Ответ</summary>

Из него строятся NOT, AND и OR.

</details>

**2. Полусумматор и полный сумматор?**

<details><summary>Ответ</summary>

Полный учитывает входной перенос.

</details>

**3. Комбинационная и последовательностная схема?**

<details><summary>Ответ</summary>

У второй есть состояние.

</details>

**4. Как вычитают на сумматоре?**

<details><summary>Ответ</summary>

Прибавляют инвертированное второе число и 1.

</details>

**5. Что такое критический путь?**

<details><summary>Ответ</summary>

Самая долгая цепочка между регистрами.

</details>

**6. Чем триггер отличается от защёлки?**

<details><summary>Ответ</summary>

Триггер реагирует на фронт, защёлка — на уровень.

</details>

**7. Что делает дешифратор?**

<details><summary>Ответ</summary>

Превращает `n` бит в один из `2ⁿ` выходов.

</details>

**8. Как определить знаковое переполнение?**

<details><summary>Ответ</summary>

Операнды одного знака дали результат другого.

</details>

**9. Что такое метастабильность?**

<details><summary>Ответ</summary>

Неопределённое состояние триггера из-за нарушения времени установки.

</details>

**10. Сколько функций двух переменных?**

<details><summary>Ответ</summary>

16\.

</details>

## Шпаргалка

| Тождество | Запись |
|---|---|
| де Морган | `¬(a∧b) = ¬a∨¬b` |
| XOR дважды | `a⊕b⊕b = a` |
| сумма | `a⊕b⊕c` |
| перенос | `ab ∨ c(a⊕b)` |

## Связанные материалы

- [XOR в симметричном шифровании](../../../cryptography/modules/03-symmetric-encryption/overview.ru.md)
- [Булева логика](../../../theory-of-computation/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Nand2Tetris: Course](https://www.nand2tetris.org/course)
