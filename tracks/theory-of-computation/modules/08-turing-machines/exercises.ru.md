---
title: "Упражнения: машины Тьюринга и вычислимость"
lang: ru
track: theory-of-computation
kind: module
doc: exercises
slug: 08-turing-machines
part: 3
tags: [turing-machine, halting-problem, bounded-halting, self-application, rice-theorem]
status: draft
updated: 2026-12-09
---

# Упражнения: машины Тьюринга и вычислимость

🌐 **Русский** · [English](exercises.en.md)

> Сначала попробуйте сами; подсказки и решения — под спойлерами. Заготовка:

```python
def run_tm(delta, tape, state="q0", halt=("halt",), blank="_", max_steps=10_000):
    cells = dict(enumerate(tape))
    head = 0
    steps = 0
    while state not in halt:
        if steps >= max_steps:
            return None
        sym = cells.get(head, blank)
        state, write, move = delta[(state, sym)]
        cells[head] = write
        head += {"L": -1, "R": 1, "S": 0}[move]
        steps += 1
    lo, hi = min(cells), max(cells)
    return "".join(cells.get(i, blank) for i in range(lo, hi + 1)).strip(blank), steps
```

## 1. Инверсия битов

Постройте МТ, которая заменяет каждый `0` на `1` и каждый `1` на `0`, и запустите на `10110`.

<details><summary>Подсказка</summary>

Одно рабочее состояние: пройти вправо, меняя символы; на пустой клетке остановиться. См. [устройство машины](basics.ru.md#устройство-машины).
</details>

<details><summary>Решение</summary>

```python
flip = {("q0", "0"): ("q0", "1", "R"), ("q0", "1"): ("q0", "0", "R"), ("q0", "_"): ("halt", "_", "S")}
print(run_tm(flip, "10110"))
```

```text
('01001', 6)
```
</details>

## 2. Увеличение на 1

Используйте таблицу для увеличения двоичного числа (из [базового уровня](basics.ru.md#пример-увеличение-двоичного-числа-на-1)) и найдите результат для `1111`. Объясните, почему длина результата больше.

<details><summary>Подсказка</summary>

Все единицы превращаются в нули, а перенос записывается в пустую клетку слева.
</details>

<details><summary>Решение</summary>

```python
inc = {
    ("q0", "0"): ("q0", "0", "R"), ("q0", "1"): ("q0", "1", "R"), ("q0", "_"): ("q1", "_", "L"),
    ("q1", "1"): ("q1", "0", "L"), ("q1", "0"): ("halt", "1", "S"), ("q1", "_"): ("halt", "1", "S"),
}
print(run_tm(inc, "1111"))
```

```text
('10000', 10)
```

15 + 1 = 16: перенос выходит за левую границу числа, и единица записывается в ранее пустую ячейку.
</details>

## 3. Квадратичный рост

Для распознавателя `aⁿbⁿ` из [продвинутого уровня](advanced.ru.md#распознаватель-aⁿbⁿ) найдите число шагов для `n = 1…5` и подберите формулу.

<details><summary>Подсказка</summary>

Выпишите 5, 13, 25 и посмотрите на разности: 8, 12, … Разности растут линейно, значит, формула квадратична.
</details>

<details><summary>Решение</summary>

```python
acc = {
    ("q0", "a"): ("q1", "X", "R"), ("q0", "Y"): ("q3", "Y", "R"), ("q0", "_"): ("yes", "_", "S"),
    ("q1", "a"): ("q1", "a", "R"), ("q1", "Y"): ("q1", "Y", "R"), ("q1", "b"): ("q2", "Y", "L"),
    ("q2", "a"): ("q2", "a", "L"), ("q2", "Y"): ("q2", "Y", "L"), ("q2", "X"): ("q0", "X", "R"),
    ("q3", "Y"): ("q3", "Y", "R"), ("q3", "_"): ("yes", "_", "S"),
}
steps = [run_tm(acc, "a" * n + "b" * n, halt=("yes",))[1] for n in range(1, 6)]
print(steps, [2 * n * n + 2 * n + 1 for n in range(1, 6)])
```

```text
[5, 13, 25, 41, 61] [5, 13, 25, 41, 61]
```

Формула `2n² + 2n + 1` совпадает на проверенных значениях `n = 1…5`.
</details>

## 4. Ограниченная остановка

Напишите `halts_within(delta, tape, n)`: остановится ли машина не более чем за `n` шагов. Проверьте на `inc` и на машине, которая бесконечно идёт вправо. Почему «нет» на лимите `10⁵` не доказывает бесконечный цикл?

<details><summary>Подсказка</summary>

Используйте `max_steps`. Вывод «нет» означает «не успела остановиться»; он совместим с остановкой на следующем шаге. См. [проблема остановки](advanced.ru.md#проблема-остановки).
</details>

<details><summary>Решение</summary>

```python
loop = {("q0", "_"): ("q0", "_", "R"), ("q0", "0"): ("q0", "0", "R"), ("q0", "1"): ("q0", "1", "R")}

def halts_within(delta, tape, n):
    return run_tm(delta, tape, max_steps=n) is not None

print(halts_within(inc, "1011", 100), halts_within(loop, "1011", 100), halts_within(loop, "1011", 10**5))
```

```text
True False False
```

Ответ `False` для `loop` верен, но по тесту с лимитом мы бы не отличили эту машину от той, что остановится на шаге `10⁵ + 1`. Именно эта неразличимость и делает общую задачу неразрешимой.
</details>

## 5. Решатель против самого себя

Постройте «решатель» `h(f)` как запуск `f` на 100 шагов и построенную из него программу `paradox`. Что произойдёт при вызове `h(paradox)`?

<details><summary>Подсказка</summary>

Чтобы вычислить `h(paradox)`, надо запустить `paradox`, а она сама вызывает `h(paradox)`. См. [проблема остановки](advanced.ru.md#проблема-остановки).
</details>

<details><summary>Решение</summary>

```python
def run_bounded(gen_fn, limit=100):
    g = gen_fn()
    for i in range(limit):
        try:
            next(g)
        except StopIteration:
            return True
    return False

def make_paradox(h):
    def paradox():
        if h(paradox):
            while True:
                yield
        return
        yield
    return paradox

h = lambda f: run_bounded(f, 100)
p = make_paradox(h)
try:
    h(p)
except RecursionError:
    print("RecursionError")
```

```text
RecursionError
```

«Решатель» не может даже ответить на вопрос о самой программе: его запуск бесконечно рекурсивно обращается к себе. Это конструктивная иллюстрация диагонального аргумента.
</details>
