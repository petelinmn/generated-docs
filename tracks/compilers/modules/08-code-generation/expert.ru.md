---
title: "Генерация кода: экспертная теория"
lang: ru
track: compilers
kind: module
doc: expert
slug: 08-code-generation
part: 3
tags: [code-generation, instruction-selection, register-allocation, liveness-analysis, linear-scan, graph-coloring, calling-convention, llvm]
versions: "Python 3.12+ (examples run on 3.14); llvmlite 0.50 (LLVM 22.1)"
status: draft
updated: 2026-12-10
---

# Генерация кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подготовка

Примеры этой страницы работают с настоящим LLVM через [llvmlite](https://llvmlite.readthedocs.io/) — Python-обёртку, на которой построен JIT-компилятор Numba. Установите её: `pip install llvmlite` (здесь версия 0.50.0 со встроенным LLVM 22.1). Компилятор C не нужен.

## Справочник: задачи back end

| Задача | Классические алгоритмы | Где встречается |
|---|---|---|
| Выбор инструкций | макрорасширение; покрытие дерева шаблонами (maximal munch); динамическое программирование по дереву (BURS); покрытие DAG | SelectionDAG и GlobalISel в LLVM, `.md`-описания машин в GCC |
| Легализация | разбиение неподдерживаемых типов и операций: `i128` → две `i64`, `sdiv` → вызов библиотеки | LLVM: `LegalizeTypes`, `LegalizeDAG`; GlobalISel `Legalizer` |
| Планирование команд | списочное планирование (list scheduling) по графу зависимостей; программная конвейеризация циклов | LLVM `MachineScheduler`, GCC `sched1`/`sched2` |
| Распределение регистров | см. следующую таблицу | — |
| Пролог и эпилог | сохранение callee-saved регистров, выделение кадра, выравнивание стека | LLVM `PrologEpilogInserter` |
| Выдача кода | текст ассемблера, объектный файл, байты в память (для JIT) | LLVM MC layer |

## Справочник: распределители регистров

| Алгоритм | Идея | Качество | Скорость | Где применяется |
|---|---|---|---|---|
| Локальный (по блоку) | регистры раздаются внутри базового блока, на границах всё сохраняется в память | низкое | очень высокая | LLVM `-regalloc=fast` (по умолчанию при `-O0`) |
| Линейное сканирование | интервалы жизни в порядке начала, вытесняется самый длинный | среднее | высокая | HotSpot C1, .NET RyuJIT (LSRA), V8 |
| Раскраска графа (Chaitin–Briggs) | граф интерференции, упрощение, оптимистичная раскраска, объединение копий | высокое | средняя | классические AOT-компиляторы, GCC (IRA) |
| Жадный (greedy) | очередь интервалов по приоритету, вытеснение и **расщепление** (splitting) интервалов | высокое | средняя | LLVM `-regalloc=greedy` (по умолчанию с оптимизациями) |
| PBQP | распределение как квадратичная задача о назначениях; учитывает неоднородные регистры | высокое | низкая | LLVM `-regalloc=pbqp` |
| На SSA-форме | у SSA граф интерференции хордальный: раскраска оптимальна за полиномиальное время | высокое | средняя | libFirm и исследовательские компиляторы |
| Перебор с возвратом (backtracking) | интервалы по приоритету, при конфликте вытесняется или расщепляется более дешёвый | высокое | высокая | IonMonkey в Firefox, Cranelift (regalloc2) |

**Расщепление интервала** (live range splitting): интервал делят на части, и одна часть живёт в регистре, другая — в памяти или в другом регистре. Так значение остаётся в регистре внутри горячего цикла и уходит в память только вокруг редкого вызова.

## Справочник: соглашения о вызовах x86-64

| | System V AMD64 (Linux, macOS, BSD) | Microsoft x64 (Windows) |
|---|---|---|
| Целые аргументы | `rdi`, `rsi`, `rdx`, `rcx`, `r8`, `r9` | `rcx`, `rdx`, `r8`, `r9` |
| Аргументы с плавающей точкой | `xmm0`–`xmm7` | `xmm0`–`xmm3` (позиция общая с целыми) |
| Результат | `rax` (и `rdx` для 128 бит), `xmm0` | `rax`, `xmm0` |
| Callee-saved | `rbx`, `rbp`, `r12`–`r15` | `rbx`, `rbp`, `rdi`, `rsi`, `r12`–`r15`, `xmm6`–`xmm15` |
| Место от вызывающего | — | 32 байта «теневого пространства» (shadow space) под 4 аргумента |
| Красная зона (red zone) | 128 байт ниже `rsp`, которые листовая функция может использовать без сдвига `rsp` | нет |
| Выравнивание стека | 16 байт в точке вызова | 16 байт в точке вызова |

На AArch64 (AAPCS64) аргументы передаются в `x0`–`x7`, результат возвращается в `x0`, callee-saved регистры — `x19`–`x28`.

## Внутреннее устройство: back end LLVM

```mermaid
flowchart LR
    IR[LLVM IR] --> ISel{выбор инструкций}
    ISel -->|"-O1 и выше"| DAG[SelectionDAG: построение, легализация, combine, выбор]
    ISel -->|"-O0"| Fast[FastISel]
    ISel -->|"GlobalISel"| GI[IRTranslator → Legalizer → RegBankSelect → InstructionSelect]
    DAG --> MI[MachineInstr в SSA]
    Fast --> MI
    GI --> MI
    MI --> Opt[машинные оптимизации и планирование]
    Opt --> RA[распределение регистров]
    RA --> PE[пролог и эпилог]
    PE --> MC[MC: ассемблер или объектный файл]
```

- **SelectionDAG** строит граф зависимостей для каждого базового блока. Это основной выбор инструкций: шаблоны описаны в TableGen-файлах `.td` каждой архитектуры.
- **FastISel** выбирает команды быстро и без оптимизаций, его используют при `-O0`.
- **GlobalISel** работает сразу на всей функции, а не по блокам. На AArch64 он используется по умолчанию при `-O0`.
- До распределения регистров машинный код остаётся в SSA с **виртуальными регистрами** (virtual registers) без ограничения числа. Распределитель отображает их на физические и вставляет вытеснения.
- Пролог и эпилог вставляются в конце, когда известны размер кадра и использованные callee-saved регистры.

## LLVM из Python

Соберём функцию `(a + b) * (a - 1)` через `llvmlite.ir` и попросим LLVM выдать ассемблер для двух платформ:

```python
import llvmlite.binding as llvm
from llvmlite import ir

llvm.initialize_all_targets()
llvm.initialize_all_asmprinters()

i64 = ir.IntType(64)
module = ir.Module(name="demo")
f = ir.Function(module, ir.FunctionType(i64, [i64, i64]), name="f")
a, b = f.args
a.name, b.name = "a", "b"
builder = ir.IRBuilder(f.append_basic_block("entry"))
t0 = builder.add(a, b, name="t0")
t1 = builder.sub(a, ir.Constant(i64, 1), name="t1")
builder.ret(builder.mul(t0, t1, name="x"))
print(module)


def assembly(text, triple, opt=2):
    target = llvm.Target.from_triple(triple)
    machine = target.create_target_machine(opt=opt)
    parsed = llvm.parse_assembly(text)
    parsed.triple = triple
    parsed.verify()
    return machine.emit_assembly(parsed)


for triple in ("x86_64-pc-linux-gnu", "x86_64-pc-windows-msvc"):
    print("=====", triple)
    asm = assembly(str(module), triple)
    print("\n".join(l for l in asm.splitlines() if l.startswith("\t") and not l.startswith("\t.")))
```

```text
; ModuleID = "demo"
target triple = "unknown-unknown-unknown"
target datalayout = ""

define i64 @"f"(i64 %"a", i64 %"b")
{
entry:
  %"t0" = add i64 %"a", %"b"
  %"t1" = sub i64 %"a", 1
  %"x" = mul i64 %"t0", %"t1"
  ret i64 %"x"
}

===== x86_64-pc-linux-gnu
	leaq	(%rsi,%rdi), %rax
	leaq	-1(%rdi), %rcx
	imulq	%rcx, %rax
	retq
===== x86_64-pc-windows-msvc
	leaq	(%rdx,%rcx), %rax
	decq	%rcx
	imulq	%rcx, %rax
	retq
```

- IR один, а регистры аргументов разные: `rdi`/`rsi` на Linux, `rcx`/`rdx` на Windows. Соглашение о вызовах — часть цели (target triple), а не IR.
- Сложение выбрано как `lea` (load effective address). Эта команда считает адрес `base + index*scale + disp`, но годится и для арифметики. В отличие от `add`, она пишет результат в третий регистр и не трогает флаги.
- На Windows `a` после вычитания больше не нужно, поэтому LLVM уменьшил его прямо в `rcx` (`decq`). На Linux `rdi` тоже можно было бы испортить, но там удобнее оказался `lea` в свободный `rcx`.
- Ассемблер в синтаксисе AT&T: приёмник справа, суффикс `q` — 64 бита.

## Оптимизации, которые видно в ассемблере

```python
import llvmlite.binding as llvm

llvm.initialize_all_targets()
llvm.initialize_all_asmprinters()

LOOP = r"""
define i64 @sum_squares(i64 %n) {
entry:
  br label %loop
loop:
  %i = phi i64 [ 0, %entry ], [ %i.next, %body ]
  %s = phi i64 [ 0, %entry ], [ %s.next, %body ]
  %cond = icmp slt i64 %i, %n
  br i1 %cond, label %body, label %done
body:
  %sq = mul i64 %i, %i
  %s.next = add i64 %s, %sq
  %i.next = add i64 %i, 1
  br label %loop
done:
  ret i64 %s
}

define i64 @times8(i64 %x) {
  %r = mul i64 %x, 8
  ret i64 %r
}

define i64 @div7(i64 %x) {
  %r = sdiv i64 %x, 7
  ret i64 %r
}

define i64 @divy(i64 %x, i64 %y) {
  %r = sdiv i64 %x, %y
  ret i64 %r
}
"""

TRIPLE = "x86_64-pc-linux-gnu"


def optimize(text, level):
    target = llvm.Target.from_triple(TRIPLE)
    machine = target.create_target_machine(opt=level)
    module = llvm.parse_assembly(text)
    module.triple = TRIPLE
    options = llvm.create_pipeline_tuning_options(speed_level=level)
    builder = llvm.create_pass_builder(machine, options)
    builder.getModulePassManager().run(module, builder)
    return module, machine


def listing(asm):
    """Keep labels and instructions, drop assembler directives and comments."""
    keep = []
    for line in asm.splitlines():
        if line.startswith("\t") and not line.startswith("\t."):
            keep.append("    " + line.strip().replace("\t", " "))
        elif line.endswith(":") and not line.startswith((".Lfunc", ".Ltmp")):
            keep.append(line)
    return "\n".join(keep)


module, machine = optimize(LOOP, 2)
print(listing(machine.emit_assembly(module)))
```

```text
sum_squares:
    testq %rdi, %rdi
    jle .LBB0_1
    leaq -1(%rdi), %rax
    leaq -2(%rdi), %rcx
    mulq %rcx
    leaq -3(%rdi), %rcx
    imulq %rax, %rcx
    shrq %rcx
    movabsq $6148914691236517206, %rsi
    imulq %rcx, %rsi
    addq %rdi, %rsi
    shldq $63, %rax, %rdx
    leaq (%rdx,%rdx,2), %rax
    leaq -1(%rsi,%rax), %rax
    retq
.LBB0_1:
    xorl %eax, %eax
    retq
times8:
    leaq (,%rdi,8), %rax
    retq
div7:
    movq %rdi, %rax
    movabsq $5270498306774157605, %rcx
    imulq %rcx
    movq %rdx, %rax
    shrq $63, %rax
    sarq %rdx
    addq %rdx, %rax
    retq
divy:
    movq %rdi, %rax
    cqto
    idivq %rsi
    retq
```

- **`sum_squares`: цикла больше нет.** Анализ скалярной эволюции (scalar evolution) распознал, что сумма `i*i` — многочлен от `n`, и заменил цикл формулой. Ветка `jle` обрабатывает `n <= 0`. Это работа IR-оптимизатора ([модуль 07](../07-intermediate-representation/expert.ru.md)), а не back end, но увидеть её можно только в ассемблере.
- **`times8`:** умножение на 8 выбрано как `lea` с масштабом 8, без `imul`.
- **`div7`:** деление на константу заменено умножением на «магическое» число и сдвигами. Команда `idiv` медленная: десятки тактов против нескольких у `imul`.
- **`divy`:** делитель неизвестен, поэтому остаётся `idivq`. Перед ней `cqto` расширяет знак `rax` в `rdx`: `idiv` делит 128-битное `rdx:rax`.

## Подвохи

### Деление на x86 занимает два регистра

`idiv r` делит `rdx:rax` на `r`, частное кладёт в `rax`, остаток — в `rdx`. Значит, перед делением генератор обязан освободить **оба** этих регистра, даже если в программе нет 128-битных чисел. Ещё он должен расширить знак (`cqto`) или обнулить `rdx` для беззнакового деления. Если забыть про расширение, при отрицательном делимом результат будет мусором, а если частное не помещается в 64 бита — процессор выбросит исключение `#DE`. Это пример **фиксированных регистров** (precolored registers): распределитель должен учитывать, что некоторые команды работают только с определёнными регистрами.

### Код `-O0` хранит всё в памяти, и это не ошибка

```python
target = llvm.Target.from_triple(TRIPLE)
machine = target.create_target_machine(opt=0)
module = llvm.parse_assembly(LOOP)
module.triple = TRIPLE
print(listing(machine.emit_assembly(module)).split("times8:")[0])
```

```text
sum_squares:
    movq %rdi, -24(%rsp)
    xorl %eax, %eax
    movq %rax, %rcx
    movq %rcx, -16(%rsp)
    movq %rax, -8(%rsp)
    jmp .LBB0_1
.LBB0_1:
    movq -24(%rsp), %rcx
    movq -16(%rsp), %rax
    movq -8(%rsp), %rdx
    movq %rdx, -40(%rsp)
    movq %rax, -32(%rsp)
    cmpq %rcx, %rax
    jge .LBB0_3
    movq -32(%rsp), %rcx
    movq -40(%rsp), %rax
    movq %rcx, %rdx
    imulq %rdx, %rdx
    addq %rdx, %rax
    addq $1, %rcx
    movq %rcx, -16(%rsp)
    movq %rax, -8(%rsp)
    jmp .LBB0_1
.LBB0_3:
    movq -40(%rsp), %rax
    retq
```

Это быстрый локальный распределитель (`-regalloc=fast`): внутри блока значения в регистрах, на границах блоков всё уходит в стек. Это та же модель «всё в памяти», что в [основах](basics.ru.md), только на уровне блоков. Так отладчику проще показывать переменные. Заметьте, что `rsp` не сдвигается, а данные пишутся по отрицательным смещениям: это **красная зона** System V. На Windows её нет, и такой код там был бы ошибкой: область ниже `rsp` может перезаписать ядро или обработчик исключений.

### Бенчмарк, который ничего не измеряет

Как видно выше, оптимизатор может заменить цикл формулой или удалить его целиком, если результат не используется. Измерение «время цикла» тогда измеряет пустоту. Результат бенчмарка нужно потреблять: возвращать, печатать или передавать в `black_box`/`DoNotOptimize`. Проверяйте ассемблер горячего кода.

### Двухадресные команды

Большинство арифметических команд x86 двухадресные: `imulq %rcx, %rax` значит `rax = rax * rcx`, и старое значение `rax` теряется. Если оно ещё живо, генератор вставляет `mov` перед командой. Поэтому `lea`, которая пишет в третий регистр, так популярна. Учебная машина из [основ](basics.ru.md) трёхадресная, как RISC-V и AArch64, и этой проблемы не имеет.

### Чужое соглашение о вызовах

Функция, скомпилированная под Windows, ждёт аргументы в `rcx`/`rdx`, а вызов в стиле Linux кладёт их в `rdi`/`rsi`. Ошибки компиляции не будет: функция просто прочитает мусор. Такое случается в FFI, JIT-заглушках и ассемблерных вставках. Соглашение задаётся триплетом цели и атрибутом `cc` функции в LLVM (`ccc`, `fastcc`, `win64cc`, …).

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| Свой back end | полный контроль, быстрая компиляция | годы работы на каждую архитектуру |
| LLVM | десятки архитектур, сильные оптимизации, отладочная информация | большой размер, медленная компиляция, API меняется между версиями |
| Cranelift | быстрая компиляция, удобен для JIT и WebAssembly (Wasmtime) | оптимизирует слабее LLVM |
| GCC (libgccjit) | зрелые оптимизации, много целей | неудобен как библиотека |
| Трансляция в C | переносимость почти даром | медленная сборка, неудобная отладка, UB языка C |
| Виртуальная машина (.NET, JVM, WebAssembly) | генерацию кода и GC делает среда | зависимость от среды, меньше контроля |

## Вопросы с собеседований

1. **Какие задачи решает back end компилятора?** <details><summary>Ответ</summary>Выбор инструкций, распределение регистров, планирование команд и выдача кода с прологом и эпилогом функций.</details>
2. **Что такое выбор инструкций и почему это задача покрытия?** <details><summary>Ответ</summary>Нужно покрыть операции IR (дерево или DAG) шаблонами машинных команд с наименьшей стоимостью. Одна команда может покрыть несколько операций: `lea` покрывает сложение и умножение на масштаб.</details>
3. **Что такое живость переменной и как её вычисляют?** <details><summary>Ответ</summary>Переменная жива в точке, если её текущее значение может быть прочитано дальше. Анализ обратный: `in = use ∪ (out − def)`, `out = ∪ in` преемников; итерации до неподвижной точки.</details>
4. **Чем линейное сканирование отличается от раскраски графа?** <details><summary>Ответ</summary>Линейное сканирование работает с грубыми интервалами за один проход и быстрее. Раскраска использует точный граф интерференции и умеет объединять копии, поэтому даёт лучший код, но медленнее. JIT обычно выбирает первое, AOT — второе или его развитие.</details>
5. **Что такое вытеснение (spill) и как выбирают жертву?** <details><summary>Ответ</summary>Перенос значения из регистра в память, когда регистров не хватает. Жертву выбирают по стоимости: учитывают число использований и глубину циклов, а в линейном сканировании — интервал, который заканчивается позже всех.</details>
6. **Почему распределение регистров NP-полное, а на практике решается быстро?** <details><summary>Ответ</summary>Сводится к раскраске произвольного графа. На практике используют эвристики (упрощение Chaitin, жадные алгоритмы), а для SSA-формы граф хордальный, и оптимальная раскраска находится за полиномиальное время.</details>
7. **Что такое caller-saved и callee-saved регистры?** <details><summary>Ответ</summary>Caller-saved может испортить вызванная функция, поэтому их сохраняет вызывающий. Callee-saved функция обязана вернуть в прежнем виде: если использует, сохраняет в прологе и восстанавливает в эпилоге.</details>
8. **В каких регистрах передаются первые аргументы на x86-64 Linux и Windows?** <details><summary>Ответ</summary>System V: `rdi`, `rsi`, `rdx`, `rcx`, `r8`, `r9`. Windows x64: `rcx`, `rdx`, `r8`, `r9` плюс 32 байта теневого пространства на стеке.</details>
9. **Почему компилятор заменяет деление на константу умножением?** <details><summary>Ответ</summary>`idiv` стоит десятки тактов, а умножение на заранее вычисленное «магическое» число со сдвигами — единицы. Результат тот же для всех входов.</details>
10. **Что такое красная зона и почему её нет в ядре и на Windows?** <details><summary>Ответ</summary>128 байт ниже `rsp`, которые по ABI System V не портят обработчики сигналов: листовая функция может использовать их без сдвига `rsp`. В ядре прерывания пишут на текущий стек, поэтому ядро Linux собирают с `-mno-red-zone`. В ABI Windows красной зоны нет.</details>
11. **Зачем нужен пролог и почему его вставляют последним?** <details><summary>Ответ</summary>Пролог выделяет кадр стека и сохраняет callee-saved регистры. Их список и размер кадра известны только после распределения регистров и вытеснений.</details>
12. **Что такое расщепление интервала?** <details><summary>Ответ</summary>Интервал жизни делят на части, которые могут жить в разных местах: в регистре в горячем цикле и в памяти вокруг редкого вызова. Это дешевле, чем вытеснять значение целиком.</details>
13. **Ловушка: почему бенчмарк пустого цикла на `-O2` показывает ноль?** <details><summary>Ответ</summary>Оптимизатор удалил цикл, результат которого не используется, или заменил его формулой. Нужно потреблять результат и смотреть на ассемблер.</details>
14. **Почему при `-O0` переменные лежат в стеке?** <details><summary>Ответ</summary>Используется быстрый локальный распределитель: на границах блоков всё сохраняется в память. Компиляция быстрее, и отладчик всегда находит значение переменной в её ячейке.</details>

## Шпаргалка

- Back end: выбор инструкций → планирование → распределение регистров → пролог и эпилог → выдача.
- Живость: обратный анализ, повтор до неподвижной точки; максимум живых одновременно — нижняя граница числа регистров.
- Линейное сканирование — быстро (JIT), раскраска или жадный — качественно (AOT).
- x86-64: Linux `rdi rsi rdx rcx r8 r9`, Windows `rcx rdx r8 r9` + 32 байта теневого пространства.
- `idiv` занимает `rdx:rax`; деление на константу превращается в умножение.
- Смотрите в ассемблер: `llvmlite`, `clang -S`, `objdump -d`, Compiler Explorer.

## Связанные материалы

- [Обзор модуля](overview.ru.md), [продвинутая теория](advanced.ru.md)
- [Промежуточное представление: экспертная теория](../07-intermediate-representation/expert.ru.md)
- [JIT-компиляция](../10-jit/overview.ru.md) — тот же back end, но во время выполнения
- [Архитектура компьютера: ассемблер и вызовы функций](../../../computer-architecture/modules/04-assembly-and-calls/overview.ru.md)
- [C#: платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md) — RyuJIT и Native AOT

## Источники

- [LLVM: The LLVM Target-Independent Code Generator](https://llvm.org/docs/CodeGenerator.html)
- [LLVM: Global Instruction Selection](https://llvm.org/docs/GlobalISel/index.html)
- [llvmlite: User guide](https://llvmlite.readthedocs.io/en/latest/user-guide/index.html)
- [Microsoft: x64 calling convention](https://learn.microsoft.com/en-us/cpp/build/x64-calling-convention)
- [System V Application Binary Interface: AMD64 Architecture Processor Supplement](https://gitlab.com/x86-psABIs/x86-64-ABI)
- [Arm: Procedure Call Standard for the Arm 64-bit Architecture](https://github.com/ARM-software/abi-aa/blob/main/aapcs64/aapcs64.rst)
