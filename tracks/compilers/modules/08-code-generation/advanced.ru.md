---
title: "Генерация кода: продвинутая теория"
lang: ru
track: compilers
kind: module
doc: advanced
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Генерация кода: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Код ниже продолжает [основы](basics.ru.md): нужны `lower`, `run`, `show`, `MNEMONIC`, `IMMEDIATE`, `COMMUTATIVE` и программа `loop` (сумма квадратов) оттуда. Выполните блоки основ, затем блоки этой страницы по порядку.

## Анализ живости

Значение можно держать в регистре, пока оно **живо** (live): дальше по какому-то пути исполнения его ещё прочитают. Когда значение мертво, его регистр свободен. Живость вычисляется **обратным** анализом потока данных (data-flow analysis) по графу потока управления. Для каждой инструкции:

- `live_in = use ∪ (live_out − def)`: живо перед инструкцией то, что она читает, и то, что живо после неё, если она это не перезаписала;
- `live_out = ∪ live_in(преемник)`: живо после инструкции то, что живо в начале любого следующего шага.

Цикл передаёт живость от конца тела обратно к его началу, поэтому уравнения решают **итерациями до неподвижной точки** (fixed point).

```python
def uses_defs(ins):
    kind = ins[0]
    names = lambda *xs: {x for x in xs if isinstance(x, str)}
    if kind == "op":
        return names(ins[3], ins[4]), {ins[1]}
    if kind == "copy":
        return names(ins[2]), {ins[1]}
    if kind in ("print", "branch"):
        return names(ins[1]), set()
    return set(), set()


def successors(ir):
    labels = {ins[1]: i for i, ins in enumerate(ir) if ins[0] == "label"}
    result = []
    for i, ins in enumerate(ir):
        if ins[0] == "jump":
            result.append([labels[ins[1]]])
        elif ins[0] == "branch":
            result.append([labels[ins[2]], labels[ins[3]]])
        else:
            result.append([i + 1] if i + 1 < len(ir) else [])
    return result


def liveness(ir):
    """live_in[i]: names whose current value may still be read at or after instruction i."""
    succ = successors(ir)
    live_in = [set() for _ in ir]
    changed = True
    while changed:                                    # iterate to a fixed point: loops feed back
        changed = False
        for i in reversed(range(len(ir))):
            use, define = uses_defs(ir[i])
            live_out = set().union(*(live_in[s] for s in succ[i]))
            new = use | (live_out - define)
            if new != live_in[i]:
                live_in[i], changed = new, True
    return live_in


ir = lower(loop)
live = liveness(ir)
for i, ins in enumerate(ir):
    print(f"{i:2} {str(ins):38} live-in: {sorted(live[i])}")
```

```text
 0 ('copy', 's', 0)                       live-in: ['n']
 1 ('copy', 'i', 0)                       live-in: ['n', 's']
 2 ('label', 'loop0')                     live-in: ['i', 'n', 's']
 3 ('op', 't0', '<', 'i', 'n')            live-in: ['i', 'n', 's']
 4 ('branch', 't0', 'body1', 'end2')      live-in: ['i', 'n', 's', 't0']
 5 ('label', 'body1')                     live-in: ['i', 'n', 's']
 6 ('op', 't1', '*', 'i', 'i')            live-in: ['i', 'n', 's']
 7 ('op', 's', '+', 's', 't1')            live-in: ['i', 'n', 's', 't1']
 8 ('op', 'i', '+', 'i', 1)               live-in: ['i', 'n', 's']
 9 ('jump', 'loop0')                      live-in: ['i', 'n', 's']
10 ('label', 'end2')                      live-in: ['s']
11 ('print', 's')                         live-in: ['s']
```

`n` живо с самого начала: это вход программы. После выхода из цикла (строка 10) живо только `s`: его ещё выведут. Наибольшее число одновременно живых значений — 4 (строки 4 и 7). Это нижняя граница: с меньшим числом регистров без вытеснения не обойтись.

## Интервалы жизни

Для быстрого распределения живость упрощают до **интервала** (live interval): от первой до последней позиции, где имя определено или живо. Интервал грубее точной живости: дыры внутри него, где значение на самом деле мертво, не учитываются.

```python
def intervals(ir, live):
    """A name occupies [first, last] position where it is defined or live."""
    span = {}
    for i, ins in enumerate(ir):
        for name in live[i] | uses_defs(ins)[1]:
            first, last = span.get(name, (i, i))
            span[name] = (min(first, i), max(last, i))
    return span


spans = intervals(ir, live)
for name, (a, b) in sorted(spans.items(), key=lambda kv: kv[1]):
    print(f"{name:3} [{a:2}, {b:2}] " + " " * a + "#" * (b - a + 1))
```

```text
n   [ 0,  9] ##########
s   [ 0, 11] ############
i   [ 1,  9]  #########
t0  [ 3,  4]    ##
t1  [ 6,  7]       ##
```

Интервалы `t0` и `t1` не пересекаются, значит им хватит одного регистра на двоих.

## Линейное сканирование

**Линейное сканирование** (linear scan, Poletto и Sarkar, 1999) проходит интервалы в порядке начала:

1. освобождает регистры интервалов, которые закончились до начала текущего;
2. если свободный регистр есть, отдаёт его;
3. если нет, **вытесняет** (spill) в память интервал, который заканчивается позже всех. Это может быть и сам текущий интервал.

Алгоритм работает за один проход, примерно за `O(n log n)`. Поэтому его используют JIT-компиляторы, которым важна скорость самой компиляции (C1 в HotSpot, RyuJIT в .NET).

```python
def linear_scan(spans, k):
    """Poletto-Sarkar linear scan: name -> register, or 'mem' for a spilled name."""
    where, active = {}, []
    free = [f"r{i}" for i in range(k)]
    for name, (start, end) in sorted(spans.items(), key=lambda kv: kv[1]):
        for other in sorted(active, key=lambda n: spans[n][1]):
            if spans[other][1] >= start:
                break
            active.remove(other)                      # its interval is over: free the register
            free.append(where[other])
        free.sort()
        if free:
            where[name] = free.pop(0)
            active.append(name)
            continue
        victim = max(active, key=lambda n: spans[n][1])
        if spans[victim][1] > end:                    # spill whoever lives longest
            where[name], where[victim] = where[victim], "mem"
            active.remove(victim)
            active.append(name)
        else:
            where[name] = "mem"
    return where


for k in (4, 2):
    print(k, linear_scan(spans, k))
```

```text
4 {'n': 'r0', 's': 'r1', 'i': 'r2', 't0': 'r3', 't1': 'r3'}
2 {'n': 'mem', 's': 'mem', 'i': 'r1', 't0': 'r0', 't1': 'r0'}
```

С четырьмя регистрами всё помещается, а `t0` и `t1` делят `r3`. С двумя регистрами вытеснены `s` и `n`: их интервалы длиннее всех, поэтому их значения выгоднее всего держать в памяти.

## Код с регистрами

Теперь генератор берёт операнд прямо из его регистра. Вытесненные имена читаются и пишутся через два зарезервированных рабочих регистра `s0` и `s1`. Копию между одинаковыми регистрами можно не выдавать.

```python
def select_allocated(ir, where, inputs=()):
    """Names in registers are used directly; spilled names go through scratch registers s0/s1."""
    asm = [("ld", where[name], name) for name in inputs if where.get(name, "mem") != "mem"]

    def read(operand, scratch):
        if isinstance(operand, int):
            asm.append(("li", scratch, operand))
            return scratch
        if where[operand] == "mem":
            asm.append(("ld", scratch, operand))
            return scratch
        return where[operand]

    def write(name):
        return "s0" if where[name] == "mem" else where[name]

    def flush(name):
        if where[name] == "mem":
            asm.append(("st", "s0", name))

    for ins in ir:
        kind = ins[0]
        if kind == "op":
            _, dst, op, a, b = ins
            if isinstance(a, int) and not isinstance(b, int) and op in COMMUTATIVE:
                a, b = b, a
            ra = read(a, "s0")
            if isinstance(b, int) and op in IMMEDIATE:
                asm.append((IMMEDIATE[op], write(dst), ra, b))
            else:
                asm.append((MNEMONIC[op], write(dst), ra, read(b, "s1")))
            flush(dst)
        elif kind == "copy":
            if isinstance(ins[2], int):
                asm.append(("li", write(ins[1]), ins[2]))
            elif read(ins[2], "s0") != write(ins[1]):
                asm.append(("mov", write(ins[1]), read(ins[2], "s0")))
            flush(ins[1])
        elif kind == "print":
            asm.append(("out", read(ins[1], "s0")))
        elif kind == "branch":
            asm += [("bnez", read(ins[1], "s0"), ins[2]), ("j", ins[3])]
        elif kind == "jump":
            asm.append(("j", ins[1]))
        else:
            asm.append(ins)
    return asm


for k in (4, 2):
    where = linear_scan(spans, k)
    asm = select_allocated(ir, where, inputs=("n",))
    out, cost = run(asm, {"n": 10})
    print(f"k={k} output={out} {cost}")
print(show(select_allocated(ir, linear_scan(spans, 4), inputs=("n",))))
```

```text
k=4 output=[285] {'instructions': 67, 'memory': 1}
k=2 output=[285] {'instructions': 99, 'memory': 33}
    ld    r0, [n]
    li    r1, 0
    li    r2, 0
loop0:
    slt   r3, r2, r0
    bnez  r3, body1
    j     end2
body1:
    mul   r3, r2, r2
    add   r1, r1, r3
    addi  r2, r2, 1
    j     loop0
end2:
    out   r1
```

| Вариант | Команд | Обращений к памяти |
|---|---|---|
| всё в памяти ([основы](basics.ru.md)) | 193 | 127 |
| линейное сканирование, 2 регистра | 99 | 33 |
| линейное сканирование, 4 регистра | 67 | 1 |

С четырьмя регистрами осталось одно обращение к памяти: загрузка входа `n`. Тело цикла стало четырьмя командами, похожими на то, что написал бы человек.

## Раскраска графа

Классический подход (Chaitin, 1981) строит **граф интерференции** (interference graph): вершины — имена, ребро — «живы одновременно, поэтому не могут делить регистр». Распределение на `k` регистров — это раскраска графа в `k` цветов, где соседние вершины получают разные цвета. В общем случае задача NP-полна, поэтому используют эвристику Chaitin:

1. **упрощение** (simplify): вершину, у которой меньше `k` соседей, всегда можно раскрасить. Её убирают в стек;
2. если таких вершин нет, нужно вытеснение: одну вершину выбирают по стоимости и отправляют в память;
3. **выбор** (select): вершины достают из стека и дают каждой свободный от соседей цвет.

```python
def interference(ir, live):
    """Two names interfere if one is defined while the other is live after that point."""
    succ = successors(ir)
    graph = {}
    for i, ins in enumerate(ir):
        for name in uses_defs(ins)[0] | uses_defs(ins)[1]:
            graph.setdefault(name, set())
        live_out = set().union(*(live[s] for s in succ[i]))
        for d in uses_defs(ins)[1]:
            for other in live_out - {d}:
                graph[d].add(other)
                graph.setdefault(other, set()).add(d)
    return graph


def color(graph, k):
    """Chaitin-style: remove nodes with < k neighbours, then colour in reverse order."""
    graph = {n: set(e) for n, e in graph.items()}
    stack, work = [], dict(graph)
    while work:
        easy = [n for n in sorted(work) if len(work[n] & work.keys()) < k]
        if not easy:
            return None                                # would need a spill
        stack.append(easy[0])
        del work[easy[0]]
    colors = {}
    for node in reversed(stack):
        taken = {colors[n] for n in graph[node] if n in colors}
        colors[node] = min(c for c in range(k) if c not in taken)
    return colors


graph = interference(ir, live)
for name in sorted(graph):
    print(f"{name}: {sorted(graph[name])}")
print("k=4", color(graph, 4))
print("k=3", color(graph, 3))
```

```text
i: ['n', 's', 't0', 't1']
n: ['i', 's', 't0', 't1']
s: ['i', 'n', 't0', 't1']
t0: ['i', 'n', 's']
t1: ['i', 'n', 's']
k=4 {'t1': 0, 's': 1, 'n': 2, 'i': 3, 't0': 0}
k=3 None
```

`t0` и `t1` не соединены ребром и получили один цвет, как и при линейном сканировании. С тремя цветами упрощение застревает: у каждой вершины не меньше трёх соседей. Нужно вытеснение, и `color` честно возвращает `None`.

Раскраска видит точную живость, а не грубые интервалы. Ещё она умеет **объединять** (coalescing) имена, связанные копией `x = y`, чтобы копия исчезла. Поэтому код получается лучше, но строить граф дороже. Поэтому оптимизирующие компиляторы, которые компилируют заранее, обычно используют раскраску или её развитие (жадный распределитель LLVM, PBQP), а JIT-компиляторы — линейное сканирование.

## Соглашения о вызовах и кадр стека

Функции компилируются по отдельности, поэтому вызывающий и вызываемый должны заранее договориться о регистрах. Эту договорённость фиксирует **соглашение о вызовах** (calling convention) из ABI платформы:

- в каких регистрах передаются первые аргументы и куда кладётся результат;
- **caller-saved** (volatile) регистры: вызываемая функция может их испортить, поэтому вызывающая сохраняет их сама, если значение нужно после вызова;
- **callee-saved** (non-volatile) регистры: функция, которая их использует, обязана сохранить старые значения в прологе и восстановить в эпилоге;
- выравнивание стека и кто его очищает.

Для распределителя это ещё одно ограничение. Значение, которое живо через вызов, выгоднее положить в callee-saved регистр: тогда его не придётся сохранять вокруг каждого вызова. Конкретные регистры x86-64 для Linux и Windows приведены в [экспертной теории](expert.ru.md#справочник-соглашения-о-вызовах-x86-64).

Локальные переменные, вытесненные значения и сохранённые регистры лежат в **кадре стека** (stack frame) функции. **Пролог** (prologue) выделяет кадр, **эпилог** (epilogue) освобождает. Генератор знает размер кадра только после распределения регистров, поэтому пролог и эпилог вставляют последними.

## Лучшие практики

- Сначала распределяйте регистры в горячих циклах: вытеснение внутри цикла стоит дороже, чем снаружи.
- Сравнивайте число одновременно живых значений с числом регистров: если первое больше, вытеснение неизбежно.
- Не выдавайте `mov r, r`: объединение копий бесплатно убирает команды.
- Для JIT выбирайте быстрый распределитель (линейное сканирование), для AOT — качественный (раскраска, жадный).
- Проверяйте результат по дизассемблеру, а не по исходнику: оптимизатор мог сделать не то, что вы ожидали.

## Частые ошибки

- ❌ Считать живость только по прямому проходу → ✅ анализ обратный, а в циклах нужен повтор до неподвижной точки.
- ❌ Давать регистр на всю функцию → ✅ регистр занят только на время жизни значения, потом его можно отдать другому.
- ❌ Вытеснять самый короткий интервал → ✅ вытесняют тот, что дольше всех занимает регистр, или самый дешёвый по стоимости вытеснения.
- ❌ Забыть про caller-saved регистры при вызове → ✅ значение, живое через вызов, сохраняют или держат в callee-saved регистре.
- ❌ Резервировать рабочие регистры и не учитывать их в `k` → ✅ регистры для подгрузки вытесненных значений вычитаются из доступных.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [основы](basics.ru.md), [экспертная теория](expert.ru.md)
- [Промежуточное представление: анализ потока данных](../07-intermediate-representation/advanced.ru.md)
- [Теория вычислений: графы](../../../theory-of-computation/modules/04-graph-theory/overview.ru.md) — раскраска графов
- [Архитектура компьютера: ассемблер и вызовы функций](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)

## Источники

- [Poletto, Sarkar. Linear Scan Register Allocation (ACM TOPLAS, 1999)](https://dl.acm.org/doi/10.1145/330249.330250)
- [Chaitin. Register allocation and spilling via graph coloring (1982)](https://dl.acm.org/doi/10.1145/872726.806984)
- [LLVM: Register Allocation (The LLVM Target-Independent Code Generator)](https://llvm.org/docs/CodeGenerator.html#register-allocator)
- [Wikipedia: Register allocation](https://en.wikipedia.org/wiki/Register_allocation)
