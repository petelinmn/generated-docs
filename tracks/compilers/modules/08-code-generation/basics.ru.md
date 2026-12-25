---
title: "Генерация кода: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-24
---

# Генерация кода: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [промежуточное представление](../07-intermediate-representation/basics.ru.md), [процессор и команды](../../../computer-architecture/modules/03-cpu-and-instructions/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

[Модуль 07](../07-intermediate-representation/basics.ru.md) довёл программу до трёхадресного кода. Теперь её нужно выразить командами процессора, у которого свой набор команд и ограниченное число регистров. Пререквизиты — промежуточное представление и [устройство процессора](../../../computer-architecture/modules/03-cpu-and-instructions/overview.ru.md). К концу модуля читатель умеет:

- назвать задачи генератора кода: выбор инструкций, распределение регистров, выдача;
- сгенерировать код для учебной регистровой машины из IR;
- объяснить интервалы жизни и вытеснение в память;
- запустить результат в симуляторе и сравнить стоимость вариантов.

## Модель: перевод для исполнителя с малым числом рук

**Генератор кода** (back end) превращает IR в команды конкретного процессора. В IR сколько угодно временных переменных, а у процессора есть лишь несколько **регистров** — быстрых ячеек в самом процессоре. Аналогия — повар с четырьмя конфорками и сколь угодно большой кухней: пока блюдо готовится, кастрюля стоит на конфорке (регистр), остальное убрано на полки (память); перенос на полку и обратно стоит времени. Основные задачи: **выбор инструкций** (какими командами процессора выразить операцию IR), **распределение регистров** (какое значение где живёт) и **выдача кода** с прологом и эпилогом функции. Значение живо от момента вычисления до последнего чтения: пока оно живо, оно занимает регистр. Когда живых значений больше, чем регистров, часть **вытесняется** (spill) в память, и код получает дополнительные команды записи и чтения.

```mermaid
flowchart LR
  IR["IR<br/>(бесконечно много переменных)"] --> S["выбор инструкций"] --> R["распределение регистров<br/>(K штук)"] --> E["выдача<br/>(пролог, команды, эпилог)"] --> M["машинный код"]
```

## Что делает back end

После оптимизаций на [IR](../07-intermediate-representation/basics.ru.md) программу нужно выразить командами процессора. У процессора свой набор команд, ограниченное число регистров и правила вызова функций, а у IR этих ограничений нет. Back end (генератор кода) решает несколько задач:

| Задача | Вопрос | Пример |
|---|---|---|
| Выбор инструкций (instruction selection) | какими командами выразить операцию IR | `t = x + 1` → `addi r1, r1, 1` |
| Распределение регистров (register allocation) | где держать каждое значение: в регистре или в памяти | `x` → `r2`, `y` → стек |
| Планирование (instruction scheduling) | в каком порядке выдавать команды, чтобы не простаивал конвейер | загрузку из памяти — пораньше |
| Выдача кода (emission) | текст ассемблера или байты машинного кода, пролог и эпилог функции | `push rbp` … `ret` |

В этом модуле вход — трёхадресный код из [модуля 07](../07-intermediate-representation/basics.ru.md), а выход — команды учебной регистровой машины. У машины есть симулятор, поэтому сгенерированный код можно запустить и посчитать, во что он обходится.

<details>
<summary>Подготовка: понижение дерева в IR (код из модуля 07)</summary>

```python
class Lowering:
    def __init__(self):
        self.code, self.temps, self.labels = [], 0, 0

    def temp(self):
        self.temps += 1
        return f"t{self.temps - 1}"

    def label(self, hint):
        self.labels += 1
        return f"{hint}{self.labels - 1}"

    def expression(self, node):
        if node[0] == "num":
            return node[1]
        if node[0] == "var":
            return node[1]
        left, right = self.expression(node[1]), self.expression(node[2])
        target = self.temp()
        self.code.append(("op", target, node[0], left, right))
        return target

    def statements(self, nodes):
        for node in nodes:
            self.statement(node)

    def statement(self, node):
        kind = node[0]
        if kind == "assign":
            value = self.expression(node[2])
            if self.code and self.code[-1][0] == "op" and self.code[-1][1] == value:
                self.code[-1] = ("op", node[1], *self.code[-1][2:])
                self.temps -= 1
            else:
                self.code.append(("copy", node[1], value))
        elif kind == "print":
            self.code.append(("print", self.expression(node[1])))
        elif kind == "if":
            condition = self.expression(node[1])
            then, otherwise, end = self.label("then"), self.label("else"), self.label("end")
            self.code += [("branch", condition, then, otherwise), ("label", then)]
            self.statements(node[2])
            self.code += [("jump", end), ("label", otherwise)]
            self.statements(node[3])
            self.code.append(("label", end))
        elif kind == "while":
            start, body, end = self.label("loop"), self.label("body"), self.label("end")
            self.code.append(("label", start))
            condition = self.expression(node[1])
            self.code += [("branch", condition, body, end), ("label", body)]
            self.statements(node[2])
            self.code += [("jump", start), ("label", end)]

def lower(program):
    lowering = Lowering()
    lowering.statements(program)
    return lowering.code
```

</details>

## Учебная целевая машина

Машина похожа на RISC-процессор (RISC-V, ARM): арифметика работает только с регистрами, а память доступна лишь через отдельные команды загрузки и сохранения. Память здесь — именованные ячейки: так проще читать листинги.

| Команда | Смысл |
|---|---|
| `li rd, k` | загрузить константу: `rd = k` |
| `mov rd, rs` | `rd = rs` |
| `ld rd, [x]` / `st rs, [x]` | загрузить из ячейки `x` / сохранить в неё |
| `add`, `sub`, `mul`, `rem`, `slt`, `seq` `rd, ra, rb` | `rd = ra op rb`; `slt` — «меньше», `seq` — «равно», результат 1 или 0 |
| `addi`, `subi`, `muli`, `slti` `rd, ra, k` | то же с константой внутри команды (непосредственный операнд, immediate) |
| `out rs` | вывести значение |
| `j L` / `bnez rs, L` | переход / переход, если `rs` не ноль |

```python
import operator

# Target machine: registers, a memory of named slots, three-address register instructions.
#   ("li", rd, imm)        rd = imm
#   ("mov", rd, rs)        rd = rs
#   ("ld", rd, name)       rd = memory[name]
#   ("st", rs, name)       memory[name] = rs
#   (alu, rd, ra, rb)      rd = ra <op> rb        alu: add sub mul rem slt seq
#   (alu + "i", rd, ra, k) rd = ra <op> k         addi subi muli slti
#   ("out", rs)            print rs
#   ("label", L) ("j", L) ("bnez", rs, L)
ALU = {"add": operator.add, "sub": operator.sub, "mul": operator.mul,
       "rem": operator.mod, "slt": lambda a, b: int(a < b), "seq": lambda a, b: int(a == b),
       "sll": lambda a, b: a << b}
MNEMONIC = {"+": "add", "-": "sub", "*": "mul", "%": "rem", "<": "slt", "==": "seq"}

def run(asm, memory=None):
    """Execute target code; return printed values and cost counters."""
    regs, mem = {}, dict(memory or {})
    labels = {ins[1]: i for i, ins in enumerate(asm) if ins[0] == "label"}
    out, pc = [], 0
    cost = {"instructions": 0, "memory": 0}
    while pc < len(asm):
        ins, pc = asm[pc], pc + 1
        op = ins[0]
        if op == "label":
            continue
        cost["instructions"] += 1
        if op == "li":
            regs[ins[1]] = ins[2]
        elif op == "mov":
            regs[ins[1]] = regs[ins[2]]
        elif op == "ld":
            regs[ins[1]] = mem[ins[2]]
            cost["memory"] += 1
        elif op == "st":
            mem[ins[2]] = regs[ins[1]]
            cost["memory"] += 1
        elif op in ALU:
            regs[ins[1]] = ALU[op](regs[ins[2]], regs[ins[3]])
        elif op[:-1] in ALU and op.endswith("i"):
            regs[ins[1]] = ALU[op[:-1]](regs[ins[2]], ins[3])
        elif op == "out":
            out.append(regs[ins[1]])
        elif op == "j":
            pc = labels[ins[1]]
        elif op == "bnez":
            if regs[ins[1]]:
                pc = labels[ins[2]]
        else:
            raise ValueError(f"unknown instruction {ins}")
    return out, cost

def show(asm):
    lines = []
    for ins in asm:
        if ins[0] == "label":
            lines.append(f"{ins[1]}:")
        elif ins[0] in ("ld", "st"):
            lines.append(f"    {ins[0]:5} {ins[1]}, [{ins[2]}]")
        else:
            lines.append(f"    {ins[0]:5} " + ", ".join(str(x) for x in ins[1:]))
    return "\n".join(lines)
```

Симулятор считает выполненные команды и обращения к памяти. В настоящем процессоре загрузка из памяти стоит от нескольких тактов (кеш L1) до сотен (оперативная память), см. [иерархию памяти](../../../computer-architecture/modules/05-memory-hierarchy/overview.ru.md). Поэтому число обращений к памяти — главный показатель качества кода в этом модуле.

## Простейший выбор инструкций: всё в памяти

Самый простой генератор держит **каждую** переменную в памяти. Для каждой инструкции IR он загружает операнды в рабочие регистры `r0` и `r1`, вычисляет и сохраняет результат обратно. Такой подход называют **макрорасширением** (macro expansion): каждая инструкция IR независимо разворачивается в шаблон.

```python
def select_naive(ir):
    """Every variable lives in memory; r0 and r1 are scratch registers."""
    asm = []

    def load(operand, reg):
        asm.append(("li", reg, operand) if isinstance(operand, int) else ("ld", reg, operand))

    for ins in ir:
        kind = ins[0]
        if kind == "op":
            _, dst, op, a, b = ins
            load(a, "r0")
            load(b, "r1")
            asm += [(MNEMONIC[op], "r0", "r0", "r1"), ("st", "r0", dst)]
        elif kind == "copy":
            load(ins[2], "r0")
            asm.append(("st", "r0", ins[1]))
        elif kind == "print":
            load(ins[1], "r0")
            asm.append(("out", "r0"))
        elif kind == "branch":
            load(ins[1], "r0")
            asm += [("bnez", "r0", ins[2]), ("j", ins[3])]
        elif kind == "jump":
            asm.append(("j", ins[1]))
        else:
            asm.append(ins)                       # labels pass through
    return asm

ir = lower([("assign", "x", ("*", ("+", ("var", "a"), ("var", "b")), ("-", ("var", "a"), ("num", 1)))),
            ("print", ("var", "x"))])
asm = select_naive(ir)
print(show(asm))
print(run(asm, {"a": 5, "b": 3}))
```

```text
    ld    r0, [a]
    ld    r1, [b]
    add   r0, r0, r1
    st    r0, [t0]
    ld    r0, [a]
    li    r1, 1
    sub   r0, r0, r1
    st    r0, [t1]
    ld    r0, [t0]
    ld    r1, [t1]
    mul   r0, r0, r1
    st    r0, [x]
    ld    r0, [x]
    out   r0
([32], {'instructions': 14, 'memory': 9})
```

Код верный: `(5 + 3) * (5 - 1) = 32`. Но 9 из 14 команд обращаются к памяти: `t0` сохраняется, чтобы через две команды быть загруженным снова, а `x` сохраняется и тут же читается. Каждый генератор кода начинает с чего-то похожего, а дальше избавляется от этих потерь.

## Шаблоны для констант

У большинства процессоров есть команды с константой внутри (непосредственным операндом): `addi r0, r0, 1` вместо пары `li r1, 1` и `add r0, r0, r1`. Выбор инструкций — это поиск шаблона, который покрывает операцию IR **меньшим числом команд**. Для коммутативных операций константу можно перенести вправо: `2 * x` — то же, что `x * 2`.

```python
IMMEDIATE = {"+": "addi", "-": "subi", "*": "muli", "<": "slti"}
COMMUTATIVE = {"+", "*", "=="}

def select(ir):
    """Like select_naive, but a constant operand goes into the instruction itself."""
    asm = []

    def load(operand, reg):
        asm.append(("li", reg, operand) if isinstance(operand, int) else ("ld", reg, operand))

    for ins in ir:
        if ins[0] != "op":
            asm += select_naive([ins])
            continue
        _, dst, op, a, b = ins
        if isinstance(a, int) and not isinstance(b, int) and op in COMMUTATIVE:
            a, b = b, a                                    # 2 * x == x * 2
        load(a, "r0")
        if isinstance(b, int) and op in IMMEDIATE:
            asm.append((IMMEDIATE[op], "r0", "r0", b))     # one instruction instead of li + op
        else:
            load(b, "r1")
            asm.append((MNEMONIC[op], "r0", "r0", "r1"))
        asm.append(("st", "r0", dst))
    return asm

asm = select(ir)
print(show(asm))
print(run(asm, {"a": 5, "b": 3}))
```

```text
    ld    r0, [a]
    ld    r1, [b]
    add   r0, r0, r1
    st    r0, [t0]
    ld    r0, [a]
    subi  r0, r0, 1
    st    r0, [t1]
    ld    r0, [t0]
    ld    r1, [t1]
    mul   r0, r0, r1
    st    r0, [x]
    ld    r0, [x]
    out   r0
([32], {'instructions': 13, 'memory': 9})
```

`li` и `sub` слились в `subi`. Настоящие генераторы держат сотни таких шаблонов. На x86-64 сложение часто выбирают как `lea`, умножение на 8 — как сдвиг адреса, а деление на константу — как умножение на «магическое» число. Всё это видно в [экспертной теории](expert.ru.md).

## Цикл

```python
loop = [("assign", "s", ("num", 0)), ("assign", "i", ("num", 0)),
        ("while", ("<", ("var", "i"), ("var", "n")),
         [("assign", "s", ("+", ("var", "s"), ("*", ("var", "i"), ("var", "i")))),
          ("assign", "i", ("+", ("var", "i"), ("num", 1)))]),
        ("print", ("var", "s"))]
ir = lower(loop)
for name, selector in (("naive", select_naive), ("immediates", select)):
    out, cost = run(selector(ir), {"n": 10})
    print(f"{name:10} output={out} {cost}")
print(show(select(ir)))
```

```text
naive      output=[285] {'instructions': 203, 'memory': 127}
immediates output=[285] {'instructions': 193, 'memory': 127}
    li    r0, 0
    st    r0, [s]
    li    r0, 0
    st    r0, [i]
loop0:
    ld    r0, [i]
    ld    r1, [n]
    slt   r0, r0, r1
    st    r0, [t0]
    ld    r0, [t0]
    bnez  r0, body1
    j     end2
body1:
    ld    r0, [i]
    ld    r1, [i]
    mul   r0, r0, r1
    st    r0, [t1]
    ld    r0, [s]
    ld    r1, [t1]
    add   r0, r0, r1
    st    r0, [s]
    ld    r0, [i]
    addi  r0, r0, 1
    st    r0, [i]
    j     loop0
end2:
    ld    r0, [s]
    out   r0
```

Сумма квадратов от 0 до 9 — 285. Шаблоны с константами сэкономили 10 команд, но обращений к памяти по-прежнему 127: `i`, `s` и `n` на каждой итерации читаются из памяти и записываются обратно. Регистров у машины достаточно, чтобы держать их все. Решить, какую переменную в какой регистр положить, — задача распределения регистров из [продвинутой теории](advanced.ru.md). Она сокращает 127 обращений до одного.

## Типичные ошибки новичков

- ❌ Считать, что одной операции IR соответствует одна команда → ✅ одна операция может стать несколькими командами (`li` + `add`), а несколько операций — одной (`lea` складывает и умножает сразу).
- ❌ Забыть, что рабочие регистры перезаписываются → ✅ значение в `r0` живёт только до следующей инструкции IR, всё долгоживущее хранится в памяти.
- ❌ Оценивать код по числу команд → ✅ обращение к памяти стоит дороже арифметики.
- ❌ Путать непосредственный операнд с адресом → ✅ `addi r0, r0, 1` прибавляет число 1, а `ld r0, [x]` читает ячейку `x`.

## Подготовка к сценарию

Нужен Python 3.12 или новее; пример запускается командой `python app.py` и не требует библиотек. Число регистров у x86-64 и ARM64 указано по документации архитектур.

## Сценарий: распределение регистров и вытеснение значений в память

Выражение `(a + b) * (c + d) + (a - b) * (c - d)` записано трёхадресным кодом из семи инструкций с четырьмя входными значениями. Для каждого значения вычисляется **интервал жизни**: от позиции, где оно появилось, до последнего чтения. Затем алгоритм линейного сканирования раздаёт `K` регистров: если свободного нет, в память (на стек) вытесняется значение, которое будет нужно дольше всех. Подсчитывается число вытесненных значений при `K = 2, 3, 4, 6`.

`app.py`:

```python
# result = (a + b) * (c + d) + (a - b) * (c - d), as three-address code
CODE = [
    ("t0", "+", "a", "b"),
    ("t1", "+", "c", "d"),
    ("t2", "*", "t0", "t1"),
    ("t3", "-", "a", "b"),
    ("t4", "-", "c", "d"),
    ("t5", "*", "t3", "t4"),
    ("result", "+", "t2", "t5"),
]
INPUTS = ["a", "b", "c", "d"]            # live on entry

def live_intervals(code):
    """For every value: (first position where it exists, last position where it is read)."""
    start = {name: -1 for name in INPUTS}
    end = {}
    for pos, (dst, _, x, y) in enumerate(code):
        start.setdefault(dst, pos)
        for operand in (x, y):
            end[operand] = pos
    end[code[-1][0]] = len(code)          # the result is needed after the block
    return {name: (start[name], end[name]) for name in start}

def linear_scan(intervals, registers):
    """Give registers in order of start; when none is free, spill the interval that ends last."""
    free, active, where, spills = list(range(registers)), [], {}, 0
    for name, (s, e) in sorted(intervals.items(), key=lambda kv: kv[1][0]):
        for old in [x for x in active if intervals[x][1] <= s]:       # intervals that already ended
            active.remove(old)
            free.append(where[old])
        if free:
            where[name] = free.pop(0)
            active.append(name)
        else:
            victim = max(active + [name], key=lambda x: intervals[x][1])
            spills += 1
            if victim == name:
                where[name] = "stack"
            else:
                where[name], where[victim] = where[victim], "stack"
                active.remove(victim)
                active.append(name)
    return where, spills

intervals = live_intervals(CODE)
print("live intervals:", intervals)
pressure = max(sum(1 for s, e in intervals.values() if s <= p < e) for p in range(len(CODE)))
print("registers needed at the busiest point:", pressure)

for k in (2, 3, 4, 6):
    where, spills = linear_scan(intervals, k)
    print(f"{k} registers: {spills} spilled -> {sorted(n for n, w in where.items() if w == 'stack')}")
```

```text
live intervals: {'a': (-1, 3), 'b': (-1, 3), 'c': (-1, 4), 'd': (-1, 4), 't0': (0, 2), 't1': (1, 2), 't2': (2, 6), 't3': (3, 5), 't4': (4, 5), 't5': (5, 6), 'result': (6, 7)}
registers needed at the busiest point: 6
2 registers: 5 spilled -> ['a', 'b', 'c', 'd', 't2']
3 registers: 3 spilled -> ['a', 'c', 'd']
4 registers: 2 spilled -> ['c', 'd']
6 registers: 0 spilled -> []
```

### Разбор

- Интервалы жизни показывают, сколько значений живо одновременно: `a` и `b` нужны до позиции 3 (ими считается и `t3`), `c` и `d` — до 4, `t2` живёт с позиции 2 до конца. В самой напряжённой точке (позиция 2) живы шесть значений: `a`, `b`, `c`, `d`, `t0`, `t1`. Это нижняя граница числа регистров без вытеснения.
- При шести регистрах вытеснений нет. При четырёх вытесняются два значения (`c`, `d`), при трёх — три (`a`, `c`, `d`), при двух — пять: каждое вытеснение — лишние команды записи в память и чтения из неё, а память на два порядка медленнее регистра ([иерархия памяти](../../../computer-architecture/modules/05-memory-hierarchy/basics.ru.md)).
- Вытесняется то значение, которое нужно дальше всех: оно дольше всех занимает регистр, а его вытеснение освобождает место для тех, кого понадобится раньше. Это эвристика Полетто и Сарканара; для некоторых программ она неоптимальна, но работает за линейное время, поэтому ею пользуются JIT-компиляторы.
- Выбор инструкций и распределение регистров вместе определяют качество кода. Число регистров — свойство процессора: у x86-64 их 16 общего назначения, у ARM64 — 31.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| быстрая JIT-компиляция | линейное сканирование регистров | раскраска графа: дороже по времени компиляции |
| максимальное качество кода (AOT) | раскраска графа, сложный выбор инструкций | простое «всё в памяти» |
| простой учебный компилятор | «все переменные в памяти» + шаблоны | оптимизирующий генератор: избыточен |
| несколько целевых процессоров | общий IR + отдельный back end | переписывать компилятор на каждый |
| машина с очень малым числом регистров | вытеснение и стековая модель | считать, что регистров хватит |
| встроенные системы (микроконтроллеры) | генератор кода под конкретный набор команд | универсальный генератор |

Сравнение с аналогами: В [Rust](../../../rust/overview.ru.md) и многих других языках генерацию кода делает LLVM; [Go](../../../golang/overview.ru.md) использует собственный back end. Виртуальные машины ([модуль 06](../06-bytecode-and-vm/overview.ru.md)) обходятся без распределения регистров: стековый байт-код держит значения на стеке. Число регистров и набор команд определяются [архитектурой процессора](../../../computer-architecture/modules/03-cpu-and-instructions/overview.ru.md); программа на ассемблере — ровно то, что получается на выходе back end, как показывает [модуль об ассемблере и вызовах](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md). Оптимизации из [модуля 07](../07-intermediate-representation/overview.ru.md) уменьшают число живых значений и тем самым число вытеснений.

## Попробуйте сами

1. Добавьте в `CODE` порядок `[CODE[0], CODE[3], CODE[1], CODE[4], CODE[2], CODE[5], CODE[6]]` (сначала обе операции над `a` и `b`). Изменится ли напряжённость?
2. Поставьте `K = 5`. Сколько значений вытесняется?
3. Что произойдёт при `K = 1`?

<details>
<summary>Ответы</summary>

1. Напряжённость упадёт до 5 значений, а вытеснений станет меньше: при `K = 4` одно вместо двух, при `K = 3` два вместо трёх, при `K = 2` четыре вместо пяти. Порядок команд меняет время жизни значений: `a` и `b` освобождаются раньше. Планирование команд и распределение регистров влияют друг на друга.
2. Одно значение: при пяти регистрах не хватает одного места в самой напряжённой точке (там живы шесть значений). Каждый регистр, добавленный сверх нужного, не даёт выигрыша, а каждый недостающий добавляет вытеснение.
3. Вытесняются 7 из 11 значений: один регистр держит одно значение за раз, и большая часть живёт в памяти; код перегружен обращениями к ней. Практически это моделирует машины с очень малым числом регистров, где генератор вынужден всё держать на стеке.

</details>

## Итоги

- Back end превращает IR в команды процессора: выбор инструкций, распределение регистров, выдача кода.
- Значение живо от вычисления до последнего чтения; одновременно живые значения занимают регистры.
- Если живых значений больше, чем регистров, часть вытесняется в память: код медленнее на каждое чтение и запись.
- Линейное сканирование быстро, раскраска графа точнее; JIT предпочитает первое, AOT — второе.
- Порядок инструкций влияет на число вытеснений: сокращение времени жизни значений экономит регистры.

**Дальше:** что происходит с программой после запуска: память, сборка мусора и вызовы функций — в [модуле 09](../09-runtime-and-gc/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Промежуточное представление](../07-intermediate-representation/basics.ru.md), [байт-код и VM: стековая и регистровая машины](../06-bytecode-and-vm/advanced.ru.md)
- [Архитектура компьютера: ассемблер и вызовы функций](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)

## Источники

- [LLVM: The LLVM Target-Independent Code Generator](https://llvm.org/docs/CodeGenerator.html)
- [Wikipedia: Instruction selection](https://en.wikipedia.org/wiki/Instruction_selection)
- [RISC-V: The RISC-V Instruction Set Manual](https://github.com/riscv/riscv-isa-manual)
