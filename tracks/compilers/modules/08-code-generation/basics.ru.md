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
updated: 2026-12-10
---

# Генерация кода: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [промежуточное представление](../07-intermediate-representation/basics.ru.md), [процессор и команды](../../../computer-architecture/modules/03-cpu-and-instructions/overview.ru.md) · **Время:** ~2 ч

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

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Промежуточное представление](../07-intermediate-representation/basics.ru.md), [байт-код и VM: стековая и регистровая машины](../06-bytecode-and-vm/advanced.ru.md)
- [Архитектура компьютера: ассемблер и вызовы функций](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)

## Источники

- [LLVM: The LLVM Target-Independent Code Generator](https://llvm.org/docs/CodeGenerator.html)
- [Wikipedia: Instruction selection](https://en.wikipedia.org/wiki/Instruction_selection)
- [RISC-V: The RISC-V Instruction Set Manual](https://github.com/riscv/riscv-isa-manual)
