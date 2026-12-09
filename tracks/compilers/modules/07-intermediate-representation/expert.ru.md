---
title: "Промежуточное представление и оптимизации: экспертная теория"
lang: ru
track: compilers
kind: module
doc: expert
slug: 07-intermediate-representation
part: 2
tags: [intermediate-representation, three-address-code, basic-block, control-flow-graph, ssa, optimization, dead-code-elimination, lowering]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Промежуточное представление и оптимизации: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры подвохов используют понижение и оптимизатор из [основ](basics.ru.md) и [продвинутой теории](advanced.ru.md):

<details>
<summary>Понижение дерева в IR</summary>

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

</details>

<details>
<summary>Локальный оптимизатор</summary>

```python
import operator

FOLD = {"+": operator.add, "-": operator.sub, "*": operator.mul, "<": operator.lt, "==": operator.eq}


def uses(instruction):
    kind = instruction[0]
    operands = {"op": instruction[3:5], "copy": instruction[2:3], "print": instruction[1:2],
                "branch": instruction[1:2]}.get(kind, ())
    return {x for x in operands if isinstance(x, str)}


def defines(instruction):
    return instruction[1] if instruction[0] in ("op", "copy") else None


def optimize_block(block, live_out=frozenset()):
    """Local optimizations on one straight-line block: propagation, folding, CSE, dead-code elimination."""
    known, available, result = {}, {}, []                    # variable -> constant/alias; expression -> holder
    for instruction in block:
        kind = instruction[0]
        if kind == "op":
            _, dst, op, a, b = instruction
            a, b = known.get(a, a), known.get(b, b)
            if isinstance(a, int) and isinstance(b, int) and op in FOLD:
                instruction = ("copy", dst, int(FOLD[op](a, b)))                    # constant folding
            elif (op, a, b) in available:
                instruction = ("copy", dst, available[(op, a, b)])                   # common subexpression
            else:
                instruction = ("op", dst, op, a, b)
        elif kind == "copy":
            instruction = ("copy", instruction[1], known.get(instruction[2], instruction[2]))
        elif kind in ("print", "branch"):
            instruction = (kind, known.get(instruction[1], instruction[1]), *instruction[2:])
        dst = defines(instruction)
        if dst is not None:
            known = {k: v for k, v in known.items() if k != dst and v != dst}      # facts about dst are now stale
            available = {e: h for e, h in available.items() if h != dst and dst not in e[1:]}
            if instruction[0] == "copy":
                known[dst] = instruction[2]
            elif dst not in instruction[3:5]:
                available[instruction[2:]] = dst
        result.append(instruction)
    live, kept = set(live_out), []                           # backward pass: drop assignments nobody reads
    for instruction in reversed(result):
        dst = defines(instruction)
        if dst is not None and dst not in live:
            continue
        live.discard(dst)
        live |= uses(instruction)
        kept.append(instruction)
    return kept[::-1]
```

</details>

## Справочник: виды IR

| Вид | Описание | Примеры |
|---|---|---|
| Дерево (AST) | структура исходного языка | выход парсера |
| Высокоуровневый IR | сохраняет циклы, вызовы методов | HIR в компиляторах Rust и Swift |
| Трёхадресный код | линейный список, одна операция на инструкцию | учебные компиляторы |
| Граф потока управления | базовые блоки и рёбра | почти все оптимизирующие компиляторы |
| SSA | каждое имя определено один раз, phi-функции | LLVM IR, GCC GIMPLE, HotSpot C2 |
| Байт-код | компактный формат для VM | JVM, CPython, .NET IL |
| Графовый IR (Sea of Nodes) | узлы-операции и рёбра зависимостей | HotSpot C2, V8 TurboFan |

> ⚠️ Проверить: перечень компиляторов и их IR дан по общим знаниям, без сверки с документацией каждого проекта; названия уровней IR (HIR и т. п.) в разных компиляторах не совпадают.

## Справочник: типичные проходы

| Проход | Область | Идея |
|---|---|---|
| Свёртка констант | блок | вычислить операции над константами |
| Распространение констант и копий | блок или функция | подставить известное значение |
| CSE (общие подвыражения) | блок или функция | не вычислять одно и то же дважды |
| DCE (мёртвый код) | функция | удалить вычисления без читателей |
| Вынос инварианта из цикла (LICM) | цикл | вычислить неизменное вне цикла |
| Инлайнинг | программа | подставить тело функции вместо вызова |
| Упрощение CFG | функция | слить блоки, убрать недостижимые |
| Сокращение силы (strength reduction) | цикл | заменить умножение сложением |

## Внутреннее устройство

- **Построение SSA**: ставят phi-функции на **границах доминирования** (dominance frontier), затем переименовывают переменные обходом дерева доминаторов (алгоритм Cytron и соавторов). Мини-реализация в [продвинутой теории](advanced.ru.md) работает только для структурного кода без циклов.
- **Доминаторы**: блок A доминирует над B, если любой путь от входа до B проходит через A. Доминаторы нужны для SSA и вынесения инварианта.
- **Циклы в SSA**: phi-функции стоят в заголовке цикла и выбирают между значением до цикла и значением с предыдущей итерации.
- **Выход из SSA**: перед генерацией кода phi заменяют копиями в предшествующих блоках; лишние копии убирает распределитель регистров.
- **Анализ потока данных**: решается итерацией до неподвижной точки по CFG, направление — вперёд (достигающие определения) или назад (живость).
- **Верификатор IR**: проверяет метки, определения до использования, типы; запускается между проходами в отладочных сборках.

## Подвохи

### Мёртвый код и побочные эффекты

DCE удаляет только вычисления **без эффектов**. `print`, запись в память и вызовы функций остаются, даже если результат не используется:

```python
block = [("op", "t0", "+", "a", "b"), ("print", "t0"), ("copy", "dead", 5), ("op", "t1", "*", "a", "a")]
print(listing(optimize_block(block)))                    # print has an effect and stays; unused values go
```

```text
    t0 = a + b
    print t0
```

`print t0` сохранён вместе с `t0`, который он читает; присваивание `dead` и вычисление `t1` никто не читает, поэтому они удалены. Если бы `t1 = a * a` могло вызвать исключение (переполнение, деление), удаление изменило бы поведение; поэтому компиляторы различают «чистые» операции.

### Общее подвыражение после изменения операнда

`a + b` нельзя считать общим подвыражением, если `a` изменилось между двумя вычислениями:

```python
block = [("op", "t0", "+", "a", "b"), ("copy", "a", 7), ("op", "t1", "+", "a", "b"), ("print", "t0"), ("print", "t1")]
print(listing(optimize_block(block)))                    # a changed in between: a + b is NOT a common subexpression
```

```text
    t0 = a + b
    t1 = 7 + b
    print t0
    print t1
```

После `a = 7` второе вычисление использует новое `a`, поэтому оптимизатор не заменил его копией `t0`, а распространил константу: `t1 = 7 + b`. Если бы факт «`a + b` уже вычислено» не сбрасывался при переопределении `a`, результат оказался бы неверным.

### Фаза порядка и циклы

Оптимизации, которые хорошо работают внутри одного блока, не видят через границы блоков. Распространение значений между блоками требует анализа потока данных по CFG, иначе цикл вроде `while` не оптимизируется.

### Числа с плавающей запятой

Алгебраические преобразования (`a + b + c` → `a + (b + c)`) не сохраняют результат для чисел с плавающей запятой из-за округления; компиляторы делают их только с явным разрешением (например, флаг быстрой математики).

### Неопределённое поведение

В C и C++ компилятор вправе предполагать, что неопределённого поведения нет (знаковое переполнение, разыменование `null`), и удалять код, который его проверял. Для IR это означает, что «безобидная» проверка может исчезнуть.

> ⚠️ Проверить: утверждения о флагах быстрой математики и неопределённом поведении в C/C++ даны по общим знаниям и не проверялись запуском: компиляторов C в песочнице нет.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| Оптимизации на AST | просто | зависят от языка, трудно переиспользовать |
| Линейный TAC + CFG | проще для базовых проходов | сложнее анализы значений |
| SSA | простые и мощные анализы | построение и выход из SSA |
| Графовый IR | гибкий порядок инструкций | сложнее отладка и печать |

## Вопросы с собеседований

1. **Что такое промежуточное представление и зачем оно?** <details><summary>Ответ</summary>Форма программы между исходным языком и целью; позволяет делать оптимизации, независимые от языка и платформы.</details>
2. **Что такое трёхадресный код?** <details><summary>Ответ</summary>Линейный код, где у инструкции приёмник и не более двух операндов.</details>
3. **Что такое базовый блок?** <details><summary>Ответ</summary>Последовательность инструкций с единственным входом в начале и единственным выходом в конце.</details>
4. **Как находят базовые блоки?** <details><summary>Ответ</summary>Находят лидеров: первая инструкция, цели переходов и инструкции после переходов; блок идёт от лидера до следующего.</details>
5. **Что такое граф потока управления?** <details><summary>Ответ</summary>Граф блоков с рёбрами возможных переходов управления.</details>
6. **Что такое SSA и зачем она?** <details><summary>Ответ</summary>Форма, где каждая переменная определена один раз; упрощает анализы и оптимизации.</details>
7. **Что делает phi-функция?** <details><summary>Ответ</summary>В точке слияния выбирает значение в зависимости от того, из какого блока пришло управление.</details>
8. **Что такое доминатор?** <details><summary>Ответ</summary>Блок A доминирует над B, если все пути от входа до B проходят через A.</details>
9. **Что такое анализ живости?** <details><summary>Ответ</summary>Анализ того, какие переменные будут прочитаны позже; по нему удаляют мёртвый код и распределяют регистры.</details>
10. **Какие инструкции нельзя удалять в DCE?** <details><summary>Ответ</summary>С побочными эффектами: вывод, запись в память, вызовы функций, потенциальные исключения.</details>
11. **Когда нельзя считать выражение общим подвыражением?** <details><summary>Ответ</summary>Когда операнд или место хранения результата изменились между вычислениями.</details>
12. **Что такое LICM?** <details><summary>Ответ</summary>Вынос из цикла вычислений, не зависящих от итерации.</details>
13. **Почему алгебраические преобразования опасны для чисел с плавающей запятой?** <details><summary>Ответ</summary>Округление не ассоциативно: изменённый порядок операций может дать другой результат.</details>

## Шпаргалка

- AST → IR → оптимизации → код: IR не зависит ни от языка, ни от процессора.
- Лидеры блоков: начало, метки, инструкции после переходов.
- SSA: одно определение на имя, phi на слияниях.
- Прямой проход: константы, копии, CSE; обратный: живость и DCE.
- Не трогайте побочные эффекты; сбрасывайте факты при переопределении.

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [квиз](quiz.ru.md)
- [Байт-код и VM: экспертная теория](../06-bytecode-and-vm/expert.ru.md)

## Источники

- [LLVM Language Reference Manual](https://llvm.org/docs/LangRef.html)
- [LLVM: Writing an LLVM Pass](https://llvm.org/docs/WritingAnLLVMPass.html)
- [Wikipedia: Dominator (graph theory)](https://en.wikipedia.org/wiki/Dominator_(graph_theory))
- [Wikipedia: Dead-code elimination](https://en.wikipedia.org/wiki/Dead-code_elimination)
