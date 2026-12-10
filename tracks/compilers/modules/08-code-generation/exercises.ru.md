---
title: "Генерация кода: упражнения"
lang: ru
track: compilers
kind: module
doc: exercises
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Генерация кода: упражнения

🌐 **Русский** · [English](exercises.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [квиз](quiz.ru.md) · **4. Упражнения**

Решения опираются на код [основ](basics.ru.md) и [продвинутой теории](advanced.ru.md): выполните сначала его.

## Упражнение 1 🟢. Умножение на степень двойки

Добавьте в выбор инструкций шаблон: `x * 2**k` (в любом порядке операндов) выдаётся как сдвиг `slli r, r, k`. Проверьте на `y = 8 * x` при `x = 5`.

<details>
<summary>Подсказка</summary>

Степень двойки: `b > 0 and b & (b - 1) == 0`, показатель — `b.bit_length() - 1`. Симулятор уже знает `sll`, а значит и `slli`.

</details>

<details>
<summary>Решение</summary>

```python
def select_shifts(ir):
    """select() plus: x * 2**k becomes a shift."""
    asm = []
    for ins in ir:
        if ins[0] == "op" and ins[2] == "*":
            _, dst, _, a, b = ins
            if isinstance(a, int) and not isinstance(b, int):
                a, b = b, a
            if isinstance(b, int) and b > 0 and b & (b - 1) == 0 and not isinstance(a, int):
                asm += [("ld", "r0", a), ("slli", "r0", "r0", b.bit_length() - 1), ("st", "r0", dst)]
                continue
        asm += select([ins])
    return asm


ir1 = lower([("assign", "y", ("*", ("num", 8), ("var", "x"))), ("print", ("var", "y"))])
asm = select_shifts(ir1)
print(show(asm))
print(run(asm, {"x": 5}))
```

```text
    ld    r0, [x]
    slli  r0, r0, 3
    st    r0, [y]
    ld    r0, [y]
    out   r0
([40], {'instructions': 5, 'memory': 3})
```

</details>

## Упражнение 2 🟢. Сколько регистров нужно

Напишите `max_live(ir)`: наибольшее число одновременно живых имён в любой точке. Сравните с минимальным `k`, при котором линейное сканирование обходится без вытеснений.

<details>
<summary>Подсказка</summary>

Смотрите и `live_in[i]`, и `live_out[i]` — объединение `live_in` преемников.

</details>

<details>
<summary>Решение</summary>

```python
def max_live(ir):
    live = liveness(ir)
    succ = successors(ir)
    best = 0
    for i in range(len(ir)):
        live_out = set().union(*(live[s] for s in succ[i]))
        best = max(best, len(live[i]), len(live_out))
    return best


print("max live:", max_live(lower(loop)))
```

```text
max live: 4
```

Совпадает с результатом из [продвинутой теории](advanced.ru.md#линейное-сканирование): при `k=4` вытеснений нет. Для линейного сканирования это не всегда так: грубые интервалы иногда требуют больше регистров, чем максимум точной живости.

</details>

## Упражнение 3 🟡. Глазковая оптимизация целевого кода

Напишите `peephole(asm)`: удаляет `ld r, [x]`, если предыдущая команда — `st r, [x]` с тем же регистром и ячейкой. Сколько команд и обращений к памяти сэкономит цикл суммы квадратов после `select`?

<details>
<summary>Подсказка</summary>

Метка между ними должна мешать удалению: на `ld` можно прийти и по переходу. В решении это выполняется само: `label` — тоже команда, и она окажется «предыдущей».

</details>

<details>
<summary>Решение</summary>

```python
def peephole(asm):
    """Drop `ld r, [x]` right after `st r, [x]`: the register already holds the value."""
    result = []
    for ins in asm:
        if (ins[0] == "ld" and result and result[-1][0] == "st"
                and result[-1][1:] == ins[1:]):
            continue
        result.append(ins)
    return result


ir = lower(loop)
before, after = select(ir), peephole(select(ir))
print(len(before), "->", len(after), run(before, {"n": 10})[1], run(after, {"n": 10})[1])
print(run(after, {"n": 10})[0])
```

```text
28 -> 27 {'instructions': 193, 'memory': 127} {'instructions': 182, 'memory': 116}
[285]
```

Удалена одна команда в коде: пара `st r0, [t0]` / `ld r0, [t0]` перед `bnez`. Она выполняется на каждой из 11 проверок условия, поэтому выполнено на 11 команд и 11 обращений к памяти меньше. Глазковая оптимизация дёшева, но не заменяет распределение регистров.

</details>

## Упражнение 4 🟡. Цена каждого регистра

Запустите линейное сканирование для `k = 1…4` на цикле суммы квадратов. Для каждого `k` выведите результат, счётчики и список вытесненных имён.

<details>
<summary>Решение</summary>

```python
spans = intervals(ir, liveness(ir))
for k in range(1, 5):
    where = linear_scan(spans, k)
    out, cost = run(select_allocated(ir, where, inputs=("n",)), {"n": 10})
    spilled = sorted(n for n, r in where.items() if r == "mem")
    print(f"k={k} {out} {cost} spilled={spilled}")
```

```text
k=1 [285] {'instructions': 151, 'memory': 85} spilled=['i', 'n', 's']
k=2 [285] {'instructions': 99, 'memory': 33} spilled=['n', 's']
k=3 [285] {'instructions': 89, 'memory': 23} spilled=['s']
k=4 [285] {'instructions': 67, 'memory': 1} spilled=[]
```

Каждый регистр уменьшает число обращений к памяти, но не поровну: второй регистр убирает 52 обращения, третий — только 10. Первыми вытесняются длинные интервалы `s` и `n`. Это алгоритм «вытесняй того, кто дольше живёт», а не «вытесняй самое дешёвое». Учёт стоимости по числу использований в цикле дал бы другое решение: `n` используется раз за итерацию, а `s` — дважды: чтение и запись.

</details>

## Упражнение 5 🔴. Где LLVM выбирает `cmov`

Напишите на LLVM IR функцию `max(a, b)` через `icmp` и `select` и получите ассемблер для Linux и Windows x86-64. Какая команда выбрана для `select` и чем отличаются листинги?

<details>
<summary>Подсказка</summary>

Используйте `llvm.parse_assembly`, `module.triple` и `emit_assembly` из [экспертной теории](expert.ru.md#llvm-из-python).

</details>

<details>
<summary>Решение</summary>

```python
import llvmlite.binding as llvm

llvm.initialize_all_targets()
llvm.initialize_all_asmprinters()

IR = r"""
define i64 @max(i64 %a, i64 %b) {
  %gt = icmp sgt i64 %a, %b
  %r = select i1 %gt, i64 %a, i64 %b
  ret i64 %r
}
"""
for triple in ("x86_64-pc-linux-gnu", "x86_64-pc-windows-msvc"):
    machine = llvm.Target.from_triple(triple).create_target_machine(opt=2)
    module = llvm.parse_assembly(IR)
    module.triple = triple
    asm = machine.emit_assembly(module)
    print(triple, [l.strip().replace("\t", " ") for l in asm.splitlines() if l.startswith("\t") and not l.startswith("\t.")])
```

```text
x86_64-pc-linux-gnu ['movq %rsi, %rax', 'cmpq %rsi, %rdi', 'cmovgq %rdi, %rax', 'retq']
x86_64-pc-windows-msvc ['movq %rdx, %rax', 'cmpq %rdx, %rcx', 'cmovgq %rcx, %rax', 'retq']
```

`select` стал условной пересылкой `cmovg`: перехода нет, и неверно предсказать нечего. Листинги отличаются только регистрами аргументов: `rdi`/`rsi` против `rcx`/`rdx`. Предсказуемое ветвление иногда быстрее `cmov`, поэтому LLVM выбирает между ними по своей модели стоимости.

</details>
