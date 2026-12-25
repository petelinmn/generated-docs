---
title: "Промежуточное представление: основы"
lang: ru
track: compilers
kind: module
doc: basics
slug: 07-intermediate-representation
part: 2
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-24
---

# Промежуточное представление: основы

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [семантический анализ](../05-semantic-analysis-and-types/basics.ru.md), [байт-код и VM](../06-bytecode-and-vm/basics.ru.md) · **Время:** ~2 ч

## О чём этот модуль

[Модуль 06](../06-bytecode-and-vm/basics.ru.md) переводил дерево прямо в байт-код. Между деревом и машиной удобно ставить ещё одну форму — промежуточное представление, на котором оптимизации и генерация кода проще. Пререквизиты — семантический анализ и байт-код. К концу модуля читатель умеет:

- объяснить, зачем нужно промежуточное представление (IR);
- понизить дерево до трёхадресного кода с метками и переходами;
- выделять базовые блоки и строить граф потока управления;
- применять простые оптимизации: свёртку констант, общие подвыражения, удаление мёртвого кода.

## Модель: чертёж между идеей и деталью

**Промежуточное представление** (IR, intermediate representation) — форма программы, не привязанная ни к исходному языку, ни к целевой машине. Аналогия — чертёж: заказчик описывает дом словами (исходный язык), строители работают с деталями (машинный код), а чертёж — общий понятный обеим сторонам язык, по которому можно проверять и улучшать план. Одна часть компилятора (**фронтенд**) переводит исходный язык в IR, другая (**бэкенд**) — IR в код целевой машины; для `N` языков и `M` машин нужны `N + M` частей, а не `N × M`. Популярная форма IR — **трёхадресный код**: в каждой инструкции не более трёх адресов (`a = b + c`), а сложные выражения разложены на временные переменные. **Базовый блок** (basic block) — последовательность инструкций без переходов внутрь и наружу, кроме начала и конца; блоки, соединённые переходами, образуют **граф потока управления** (CFG).

```mermaid
flowchart LR
  A["Python"] --> IR["IR"]
  B["C"] --> IR
  C["Rust"] --> IR
  IR --> X["x86-64"]
  IR --> Y["ARM"]
  IR --> W["WebAssembly"]
```

## Зачем IR

Дерево разбора привязано к исходному языку: `for`, `switch`, лямбды и другие конструкции — это узлы разных видов. Оптимизациям и кодогенерации нужна простая форма: несколько видов инструкций и явные переходы. Поэтому компилятор **понижает** (lowering) дерево до IR: сложные конструкции раскладываются на простые.

В этом модуле входная программа записана кортежами, чтобы не повторять лексер и парсер из предыдущих модулей (дерево из [парсера](../03-parsing/basics.ru.md) преобразуется в такую форму тривиально):

- выражения: `("num", n)`, `("var", имя)`, `(операция, левое, правое)`;
- инструкции: `("assign", имя, выражение)`, `("print", выражение)`, `("if", условие, then, else)`, `("while", условие, тело)`.

## Трёхадресный код

В **трёхадресном коде** (three-address code, TAC) у инструкции не более трёх адресов: приёмник и два операнда. Вложенные выражения разбираются на временные переменные.

| Инструкция | Смысл |
|---|---|
| `("op", dst, операция, a, b)` | `dst = a операция b` |
| `("copy", dst, src)` | `dst = src` |
| `("print", a)` | вывод значения |
| `("label", L)` | метка — цель перехода |
| `("jump", L)` | безусловный переход |
| `("branch", c, L1, L2)` | если `c` истинно, перейти к `L1`, иначе к `L2` |

`if` и `while` исчезают: остаются метки и переходы, как в [байт-коде](../06-bytecode-and-vm/basics.ru.md), но с именованными целями и без стека.

## Понижение дерева до IR

```python
# Source statements (tuples): ("assign", name, expr) ("print", expr) ("if", cond, then, else) ("while", cond, body)
# Expressions: ("num", n) ("var", name) (operator, left, right)
# IR instructions:
#   ("label", L) ("jump", L) ("branch", cond, L_true, L_false) ("copy", dst, src) ("op", dst, operator, a, b) ("print", a)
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
        """Returns an operand: an int constant or a variable/temporary name."""
        if node[0] == "num":
            return node[1]
        if node[0] == "var":
            return node[1]
        left, right = self.expression(node[1]), self.expression(node[2])
        target = self.temp()
        self.code.append(("op", target, node[0], left, right))     # one operator per instruction
        return target

    def statements(self, nodes):
        for node in nodes:
            self.statement(node)

    def statement(self, node):
        kind = node[0]
        if kind == "assign":
            value = self.expression(node[2])
            if self.code and self.code[-1][0] == "op" and self.code[-1][1] == value:
                self.code[-1] = ("op", node[1], *self.code[-1][2:])   # compute straight into the variable
                self.temps -= 1                                       # the temporary is no longer needed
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

def fmt(instruction):
    kind = instruction[0]
    if kind == "label":
        return f"{instruction[1]}:"
    if kind == "jump":
        return f"    jump {instruction[1]}"
    if kind == "branch":
        return f"    if {instruction[1]} goto {instruction[2]} else {instruction[3]}"
    if kind == "copy":
        return f"    {instruction[1]} = {instruction[2]}"
    if kind == "op":
        return f"    {instruction[1]} = {instruction[3]} {instruction[2]} {instruction[4]}"
    return f"    print {instruction[1]}"

def listing(code):
    return "\n".join(fmt(instruction) for instruction in code)
```

Что здесь важно:

- `expression` возвращает **операнд** — константу, имя или временную переменную — и по пути добавляет инструкции `op`.
- В `assign` результат вычисляется прямо в переменную, если последняя инструкция записала в временную: лишнее `copy` не нужно.
- `if` порождает `branch` и метки `then`, `else`, `end`; ветка `then` заканчивается `jump` на `end`.
- `while` порождает метку цикла, проверку условия с `branch` и `jump` обратно к началу.
- `fmt` и `listing` печатают IR читаемо.

## Выражения

```python
program = [("assign", "x", ("*", ("+", ("var", "a"), ("var", "b")), ("-", ("var", "a"), ("num", 1)))),
           ("print", ("+", ("var", "x"), ("num", 2)))]
print(listing(lower(program)))
```

```text
    t0 = a + b
    t1 = a - 1
    x = t0 * t1
    t2 = x + 2
    print t2
```

Вложенное выражение разобрано в три инструкции: `t0` и `t1` — временные, результат записан прямо в `x`. Дальше `x + 2` попадает в `t2` для вывода.

## Условия и циклы

```python
program = [("assign", "i", ("num", 0)),
           ("while", ("<", ("var", "i"), ("num", 3)),
            [("if", ("==", ("%", ("var", "i"), ("num", 2)), ("num", 0)),
              [("print", ("var", "i"))], []),
             ("assign", "i", ("+", ("var", "i"), ("num", 1)))])]
print(listing(lower(program)))
```

```text
    i = 0
loop0:
    t0 = i < 3
    if t0 goto body1 else end2
body1:
    t1 = i % 2
    t2 = t1 == 0
    if t2 goto then3 else else4
then3:
    print i
    jump end5
else4:
end5:
    i = i + 1
    jump loop0
end2:
```

Цикл — это метка `loop0`, проверка `t0 = i < 3` с `branch` и `jump loop0` в конце тела. Внутренний `if` без `else` создал пустую метку `else4`, сразу за которой идёт `end5`.

## Базовые блоки

**Базовый блок** — максимальная последовательность инструкций, в которую управление входит только в начало и выходит только из конца. Начало блока (**лидер**) — первая инструкция, любая метка и любая инструкция сразу после перехода.

## Граф потока управления

**CFG** — граф, где вершины — базовые блоки, а рёбра показывают, куда может передаваться управление: `jump` даёт одно ребро, `branch` — два, а блок без перехода «проваливается» в следующий.

```python
def basic_blocks(code):
    """Split the instruction list into basic blocks: straight-line runs with one entry and one exit."""
    leaders = {0}
    for i, instruction in enumerate(code):
        if instruction[0] == "label":
            leaders.add(i)                                   # a jump target starts a block
        if instruction[0] in ("jump", "branch") and i + 1 < len(code):
            leaders.add(i + 1)                               # the instruction after a jump starts a block
    starts = sorted(leaders)
    return [code[a:b] for a, b in zip(starts, starts[1:] + [len(code)])]

def control_flow_graph(code):
    blocks = basic_blocks(code)
    block_of = {b[0][1]: i for i, b in enumerate(blocks) if b[0][0] == "label"}
    edges = []
    for i, block in enumerate(blocks):
        last = block[-1]
        if last[0] == "jump":
            edges.append((i, block_of[last[1]]))
        elif last[0] == "branch":
            edges += [(i, block_of[last[2]]), (i, block_of[last[3]])]
        elif i + 1 < len(blocks):
            edges.append((i, i + 1))                         # falls through into the next block
    return blocks, edges
```

```python
program = [("assign", "i", ("num", 0)),
           ("while", ("<", ("var", "i"), ("num", 3)),
            [("if", ("==", ("%", ("var", "i"), ("num", 2)), ("num", 0)),
              [("print", ("var", "i"))], []),
             ("assign", "i", ("+", ("var", "i"), ("num", 1)))])]
blocks, edges = control_flow_graph(lower(program))
for i, block in enumerate(blocks):
    print(f"B{i}: size {len(block)}, first instruction: {block[0][0]} {block[0][1]}")
print(", ".join(f"B{a}->B{b}" for a, b in edges))
```

```text
B0: size 1, first instruction: copy i
B1: size 3, first instruction: label loop0
B2: size 4, first instruction: label body1
B3: size 3, first instruction: label then3
B4: size 1, first instruction: label else4
B5: size 3, first instruction: label end5
B6: size 1, first instruction: label end2
B0->B1, B1->B2, B1->B6, B2->B3, B2->B4, B3->B5, B4->B5, B5->B1
```

Семь блоков: блок `B1` (проверка цикла) имеет два выхода — в тело `B2` и в конец `B6`; `B5` возвращается к `B1`, образуя цикл. Видна структура программы, которую в линейном списке приходилось бы угадывать.

## Типичные ошибки новичков

- ❌ Забыть метку перед целью перехода → ✅ каждая цель — `label`.
- ❌ Лишние копии и временные → ✅ вычислять сразу в приёмник.
- ❌ Считать, что блок может иметь вход в середину → ✅ любая метка начинает новый блок.
- ❌ Не добавить ребро «проваливания» → ✅ блок без `jump` и `branch` продолжается в следующий.

## Подготовка к сценарию

Нужен Python 3.12 или новее; пример запускается командой `python app.py` и не требует библиотек.

## Сценарий: оптимизации на трёхадресном коде

Один базовый блок в виде трёхадресного кода обрабатывают три классических прохода. Исключение общих подвыражений заменяет повторное `n * 2` копией готового результата. Удаление мёртвого кода просматривает блок с конца и выбрасывает инструкции, чей результат не нужен после блока (в `OUT` только `result`). Свёртка констант и распространение значений вычисляют всё, что известно при компиляции. Каждый проход печатает блок до и после.

`app.py`:

```python
# Three-address code for one basic block: ("op", dst, operator, a, b) and ("copy", dst, src)
BLOCK = [
    ("copy", "n", 10),
    ("op", "a", "*", "n", 2),        # a = n * 2
    ("op", "b", "+", "a", 5),        # b = a + 5
    ("op", "c", "*", "n", 2),        # c = n * 2   (same as a)
    ("op", "d", "+", "b", "c"),      # d = b + c
    ("op", "unused", "*", "d", 100), # never read
    ("op", "result", "+", "d", 0),   # d + 0
]
OUT = {"result"}                     # variables that are needed after the block

def show(title, code):
    print(f"-- {title}")
    for ins in code:
        if ins[0] == "copy":
            print(f"   {ins[1]} = {ins[2]}")
        else:
            print(f"   {ins[1]} = {ins[3]} {ins[2]} {ins[4]}")

def fold(code):
    """Constant propagation and folding: compute at compile time what is already known."""
    known, out = {}, []
    for ins in code:
        if ins[0] == "copy":
            value = known.get(ins[2], ins[2])
            if isinstance(value, int):
                known[ins[1]] = value
            out.append(("copy", ins[1], value))
        else:
            _, dst, op, a, b = ins
            a, b = known.get(a, a), known.get(b, b)
            if isinstance(a, int) and isinstance(b, int):
                value = {"+": a + b, "*": a * b}[op]
                known[dst] = value
                out.append(("copy", dst, value))
            elif op == "+" and b == 0:
                out.append(("copy", dst, a))                 # x + 0 = x
            else:
                out.append(("op", dst, op, a, b))
    return out

def common_subexpressions(code):
    """If the same operation on the same operands was already computed, reuse it."""
    seen, out = {}, []
    for ins in code:
        if ins[0] == "op":
            key = ins[2:]
            if key in seen:
                out.append(("copy", ins[1], seen[key]))
                continue
            seen[key] = ins[1]
        out.append(ins)
    return out

def operands(ins):
    return [ins[2]] if ins[0] == "copy" else [ins[3], ins[4]]

def dead_code(code, live):
    """Walk backwards: an instruction whose result is never read can be removed."""
    live, out = set(live), []
    for ins in reversed(code):
        if ins[1] in live:
            live.discard(ins[1])
            live.update(x for x in operands(ins) if isinstance(x, str))
            out.append(ins)
    return list(reversed(out))

show("source", BLOCK)
cse = common_subexpressions(BLOCK)
show("after common subexpression elimination", cse)
dce = dead_code(cse, OUT)
show("after dead code elimination", dce)

# Folding on the original block computes everything because n is a known constant
folded = dead_code(fold(BLOCK), OUT)
show("constant folding + dead code elimination", folded)
```

```text
-- source
   n = 10
   a = n * 2
   b = a + 5
   c = n * 2
   d = b + c
   unused = d * 100
   result = d + 0
-- after common subexpression elimination
   n = 10
   a = n * 2
   b = a + 5
   c = a
   d = b + c
   unused = d * 100
   result = d + 0
-- after dead code elimination
   n = 10
   a = n * 2
   b = a + 5
   c = a
   d = b + c
   result = d + 0
-- constant folding + dead code elimination
   result = 45
```

### Разбор

- Исходный блок: 7 инструкций, вычисляющих `result = (n·2 + 5) + n·2 + 0` при `n = 10`. В нём два лишних места: `c = n * 2` повторяет `a`, а `unused` никто не читает.
- Исключение общих подвыражений заменило `c = n * 2` на `c = a`: операция с теми же операндами уже была вычислена. Умножение стало копией, которая дешевле.
- Удаление мёртвого кода пошло с конца: `result` нужен, значит нужны `d`, затем `b` и `c`, затем `a` и `n`; `unused` не читается нигде, и инструкция исчезла. Порядок «с конца» нужен, чтобы заметить цепочки: удаление одной инструкции может сделать мёртвой предыдущую.
- Свёртка констант с распространением значений пошла от начала: `n = 10` известно, поэтому `a = 20`, `b = 25`, `c = 20`, `d = 45`, `result = 45`. После удаления мёртвого кода остаётся единственная инструкция `result = 45`: из семи инструкций осталась одна. Все вычисления выполнены на этапе компиляции.
- Это базовый блок: линейная последовательность без переходов. Внутри него проходы просты, а между блоками нужен [граф потока управления](#граф-потока-управления) и анализ живых переменных.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| несколько языков или целевых платформ | общий IR (LLVM IR) | отдельный компилятор на каждую пару |
| оптимизации (свёртка, исключение дублей) | IR с явными операциями и переходами | оптимизация на дереве исходного языка |
| язык с интерпретатором, без оптимизаций | сразу байт-код или обход дерева | отдельный IR: избыточно |
| анализ потока данных, поиск ошибок | граф потока управления | анализ текста |
| отладка компилятора | читаемый текстовый дамп IR | двоичный байт-код |
| JIT-компиляция | компактный IR с профилем выполнения | полная перекомпиляция дерева |

Сравнение с аналогами: Промышленные компиляторы строят цепочку IR: LLVM (используется [Rust](../../../rust/overview.ru.md) и многими другими языками), `Go SSA`, IL в [C#](../../../csharp/overview.ru.md), байт-код JVM. Вариант IR в форме SSA (static single assignment: каждая переменная присваивается один раз) упрощает оптимизации и применяется почти везде. Байт-код [модуля 06](../06-bytecode-and-vm/overview.ru.md) — тоже IR, но стековый и без имён; трёхадресный код с именами удобнее для оптимизаций, а стековый — для интерпретации. Оптимизации здесь основаны на понятиях логики из [теории вычислений](../../../theory-of-computation/modules/01-logic-and-proofs/overview.ru.md): замена равносильных выражений. Дальше IR превращается в машинный код в [генерации кода](../08-code-generation/overview.ru.md).

## Попробуйте сами

1. Поставьте `OUT = {"d"}`. Какие инструкции останутся после удаления мёртвого кода?
2. Замените первую инструкцию на `("copy", "n", "k")` (значение `k` неизвестно). Что сделает свёртка констант?
3. Примените `dead_code` к исходному блоку с `OUT = {"unused"}`. Что останется?

<details>
<summary>Ответы</summary>

1. Останутся `n`, `a`, `b`, `c`, `d`: инструкция `result` больше не нужна, и `unused` по-прежнему не читается. Результат зависит от того, какие значения нужны после блока (живые переменные).
2. Ничего не свернётся, кроме `result = d + 0` → `result = d`: значение `n` неизвестно, поэтому `a`, `b`, `c`, `d` остаются операциями. Свёртка работает только с константами; алгебраическое упрощение `x + 0` не требует знания `x`.
3. Останутся `n`, `a`, `b`, `c`, `d` и `unused`, а `result` исчезнет: теперь нужен `unused`, а он читает `d`. Мёртвость определяется относительно того, что нужно после блока.

</details>

## Итоги

- IR отделяет фронтенд от бэкенда: `N` языков и `M` машин требуют `N + M` частей.
- Трёхадресный код раскладывает выражения на простые инструкции с временными переменными; `if` и `while` превращаются в метки и переходы.
- Базовые блоки соединяются в граф потока управления; внутри блока оптимизации проще всего.
- Свёртка констант, исключение общих подвыражений и удаление мёртвого кода уменьшают программу без смены результата.
- Результат оптимизации зависит от того, какие значения нужны после блока.

**Дальше:** как IR превращается в команды настоящего процессора — в [модуле 08](../08-code-generation/basics.ru.md).

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Байт-код и VM](../06-bytecode-and-vm/basics.ru.md), [парсинг](../03-parsing/basics.ru.md)

## Источники

- [Wikipedia: Three-address code](https://en.wikipedia.org/wiki/Three-address_code)
- [Wikipedia: Basic block](https://en.wikipedia.org/wiki/Basic_block)
- [Wikipedia: Control-flow graph](https://en.wikipedia.org/wiki/Control-flow_graph)
- [LLVM Language Reference Manual](https://llvm.org/docs/LangRef.html)
