---
title: "Ассемблер и вызовы функций: базовая теория"
lang: ru
track: computer-architecture
kind: module
doc: basics
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-24
---

# Ассемблер и вызовы функций: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [процессор и система команд](../03-cpu-and-instructions/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 03](../03-cpu-and-instructions/basics.ru.md) процессор выполнял линейный список команд. Модуль показывает, как из команд получаются функции: соглашение о вызовах и стек. К концу модуля читатель умеет:

- читать небольшой фрагмент ассемблера и сопоставлять его с кодом на C;
- объяснить, что кладётся в стек при вызове и снимается при возврате;
- понимать трассировку стека и переполнение стека.

## Модель: стопка тарелок для вызовов

**Ассемблер** — текстовая запись машинных команд: `add eax, [rdi+rcx*4]` — «прибавить к `eax` значение из памяти по адресу». Функции в машинном коде — просто адреса. **Стек вызовов** (call stack) — область памяти, где хранятся **кадры** (stack frames): адрес возврата, сохранённые регистры и локальные переменные каждого вызова. Аналогия — стопка тарелок: кладёшь сверху при вызове, снимаешь сверху при возврате; последняя положенная возвращается первой. Команда `call` кладёт адрес следующей команды и переходит к функции, `ret` снимает его и возвращается. **Соглашение о вызовах** (calling convention) договаривается, в каких регистрах передаются аргументы и результат: в System V x86-64 аргументы идут в `rdi`, `rsi`, …, результат в `rax`.

```mermaid
flowchart TB
  F3["frame: factorial(n=1)"] --- F2["frame: factorial(n=2)"]
  F2 --- F1["frame: factorial(n=3)"]
  F1 --- M["frame: main"]
```

## Подготовка

Нужен обычный Python 3.12 или новее; пример запускается командой `python app.py`. Фрагмент на C и ассемблере показан для чтения и не компилируется.

## Зачем это нужно

Трассировка стека, «stack overflow», падение в нативной библиотеке — всё это про то, как функции вызывают друг друга на уровне машины.

## Цикл на C и на ассемблере

```c
int sum(const int *a, long n) {
    int total = 0;
    for (long i = 0; i < n; i++)
        total += a[i];
    return total;
}
```

```asm
; x86-64, System V, Intel syntax (hand-written illustration)
sum:
    xor   eax, eax          ; total = 0
    xor   ecx, ecx          ; i = 0
    jmp   .check
.body:
    add   eax, [rdi+rcx*4]  ; total += a[i]
    inc   rcx
.check:
    cmp   rcx, rsi
    jl    .body             ; while i < n
    ret
```

Тот же порядок действий на Python, где переходы заменены метками:

```python
def sum_like_asm(a):
    eax, rcx, label = 0, 0, "check"
    while True:
        if label == "check":
            label = "body" if rcx < len(a) else "ret"
        elif label == "body":
            eax += a[rcx]
            rcx += 1
            label = "check"
        else:
            return eax

print(sum_like_asm([1, 2, 3, 4]))
```

```text
10
```

## Стек вызовов

Каждый вызов добавляет кадр, возврат его снимает. Последний вызванный возвращается первым.

```python
stack = []

def factorial(n, depth=0):
    stack.append(f"factorial(n={n})")           # a new frame is pushed
    if n == 1:
        print(*stack, sep=" -> ")
        result = 1
    else:
        result = n * factorial(n - 1, depth + 1)
    stack.pop()                                  # the frame is popped on return
    return result

print(factorial(3))
```

```text
factorial(n=3) -> factorial(n=2) -> factorial(n=1)
6
```

## Трассировка

```python
import traceback

def inner():
    return [f.name for f in traceback.extract_stack()[-3:]]

def middle():
    return inner()

def outer():
    return middle()

print(outer())
```

```text
['outer', 'middle', 'inner']
```

```python
def down(n):
    return down(n + 1)

try:
    down(0)
except RecursionError:
    print("RecursionError: the interpreter stops before the real stack overflows")
```

```text
RecursionError: the interpreter stops before the real stack overflows
```

## Ошибки новичка

- ❌ Рекурсия без базового случая → ✅ всегда условие остановки.
- ❌ Читать трассировку сверху вниз как «где упало» → ✅ в Python место ошибки внизу.
- ❌ Возвращать указатель на локальную переменную в C → ✅ кадр после возврата недействителен.

## Сценарий: вызов функции на игрушечном процессоре со стеком

К модели процессора из [модуля 03](../03-cpu-and-instructions/basics.ru.md) добавлены стек и команды `call`, `ret`, `push`, `pop`. Рекурсивный факториал написан на ассемблере: перед рекурсивным вызовом `n` сохраняется в стек, а адрес возврата кладёт сама команда `call`. Стек ограничен, и на большом аргументе происходит переполнение.

`app.py`:

```python
PROGRAM = [
    ("li", "r0", 5),            # 0  argument
    ("call", "fact"),           # 1
    ("halt",),                  # 2
    ("fact:",),                 # 3  r0 = n; returns n! in r0
    ("li", "r1", 1),            # 4
    ("beq", "r0", "r1", "base"),# 5
    ("push", "r0"),             # 6  save n (it will be needed after the call)
    ("addi", "r0", "r0", -1),   # 7
    ("call", "fact"),           # 8
    ("pop", "r1"),              # 9  restore n
    ("mul", "r0", "r0", "r1"),  # 10
    ("ret",),                   # 11
    ("base:",),                 # 12
    ("ret",),                   # 13 r0 is already 1
]

def run(program, n, stack_limit):
    labels, code = {}, []
    for ins in program:                                 # resolve labels
        if ins[0].endswith(":"):
            labels[ins[0][:-1]] = len(code)
        else:
            code.append(ins)
    reg, stack, pc, deepest, snapshot = {"r0": n, "r1": 0}, [], 0, 0, None
    code[0] = ("li", "r0", n)
    while True:
        op, *a = code[pc]
        pc += 1
        if op == "li":     reg[a[0]] = a[1]
        elif op == "addi": reg[a[0]] = reg[a[1]] + a[2]
        elif op == "mul":  reg[a[0]] = reg[a[1]] * reg[a[2]]
        elif op == "beq" and reg[a[0]] == reg[a[1]]: pc = labels[a[2]]
        elif op == "push": stack.append(reg[a[0]])
        elif op == "pop":  reg[a[0]] = stack.pop()
        elif op == "call": stack.append(("ret", pc)); pc = labels[a[0]]    # the return address goes on the stack
        elif op == "ret":  pc = stack.pop()[1]
        elif op == "halt": return reg["r0"], deepest, snapshot
        if len(stack) > stack_limit:
            raise RuntimeError(f"stack overflow at depth {len(stack)}")
        if len(stack) > deepest:
            deepest, snapshot = len(stack), list(stack)

result, deepest, snapshot = run(PROGRAM, 4, stack_limit=64)
print("4! =", result, "| deepest stack:", deepest)
print("stack at the deepest point (top is last):", snapshot)
try:
    run(PROGRAM, 40, stack_limit=64)
except RuntimeError as error:
    print("40!:", error)
print("20! =", run(PROGRAM, 20, stack_limit=64)[0])
```

```text
4! = 24 | deepest stack: 7
stack at the deepest point (top is last): [('ret', 2), 4, ('ret', 8), 3, ('ret', 8), 2, ('ret', 8)]
40!: stack overflow at depth 65
20! = 2432902008176640000
```

### Разбор

- `call` кладёт в стек адрес следующей команды и переходит к функции, `ret` снимает адрес со стека и возвращается: так функция знает, куда вернуться, сколько бы раз её ни вызывали.
- Снимок стека на самой глубокой точке для `4!` показывает чередование: адреса возврата (`('ret', 2)` — в `main`, `('ret', 8)` — внутрь `fact`) и сохранённые значения `n` (`4`, `3`, `2`); всего 7 слов. Каждый вызов `fact` оставляет на стеке кадр: адрес возврата и сохранённый регистр.
- `fact` пишет и снимает значения симметрично: поэтому `ret` находит именно свой адрес. Если бы `push` не имел пары `pop`, `ret` вернулся бы по случайному числу — так выглядит повреждение стека.
- Для `40!` потребовалось бы 79 слов, и на 65-м лимит 64 слова был превышен, и вместо результата возникла ошибка переполнения стека: рекурсия без нижней границы или слишком глубокая тратит память стека. В настоящем процессоре стек ограничен размером в несколько мегабайт, а исчерпание заканчивается аварийным завершением.
- `20!` вычисляется на глубине в 39 слов, лимит не нарушен.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| разобрать аварию в машинном коде | трассировка стека и дизассемблер | догадки по сообщению |
| глубокая рекурсия | цикл или явный стек | рекурсия без границы глубины |
| оптимизация узкого места | прочитать ассемблер компилятора | микрооптимизации вслепую |
| вызов нативной библиотеки | соблюдать соглашение о вызовах (FFI) | произвольная передача аргументов |
| отладка | кадры стека в отладчике | вывод в консоль в каждой функции |

Сравнение с аналогами: Языки скрывают стек: [Python](../../../python/overview.ru.md) ограничивает глубину рекурсии исключением `RecursionError`, а в [Go](../../../golang/overview.ru.md) стеки горутин растут динамически. Машинные команды получают из исходного кода [компиляторы](../../../compilers/overview.ru.md): модуль о генерации кода показывает, как строятся такие кадры. Атаки на переполнение буфера на стеке разобраны в [безопасности приложений](../../../application-security/overview.ru.md).

> ⚠️ Проверить: фрагмент на ассемблере написан вручную для иллюстрации и не проверялся ассемблером.

## Попробуйте сами

1. Что делает команда `call` с адресом следующей команды?
2. Почему для `40!` в сценарии произошло переполнение стека?
3. Что окажется в стеке, если `push` в функции не имеет парного `pop`?

<details>
<summary>Ответы</summary>

1. Кладёт его в стек и затем переходит к функции; `ret` снимает адрес и возвращается (сценарий).
2. Рекурсия потребовала 79 слов стека при лимите 64 (сценарий).
3. `ret` снимет не тот адрес и вернётся «по случайному числу»: стек повреждён (сценарий).

</details>

## Итоги

- Ассемблер — текстовая запись машинных команд, соответствие с кодом на C прямое.
- `call` кладёт адрес возврата в стек, `ret` снимает его.
- Стек вызовов — стопка кадров: последний вызванный возвращается первым.
- Соглашение о вызовах задаёт регистры для аргументов и результата.
- Стек ограничен: бесконечная или слишком глубокая рекурсия приводит к переполнению.

**Дальше:** как память организована в уровни, из-за которых обращение к ней бывает быстрым и медленным, — в [модуле 05](../05-memory-hierarchy/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Стек как структура данных](../../../algorithms/modules/03-stacks-queues-hash-tables/overview.ru.md)

## Источники

- [Python: traceback](https://docs.python.org/3/library/traceback.html)
- [Python: sys.setrecursionlimit](https://docs.python.org/3/library/sys.html#sys.setrecursionlimit)
