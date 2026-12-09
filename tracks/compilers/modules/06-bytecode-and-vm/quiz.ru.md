---
title: "Байт-код и виртуальная машина: квиз"
lang: ru
track: compilers
kind: module
doc: quiz
slug: 06-bytecode-and-vm
part: 4
tags: [bytecode, virtual-machine, stack-machine, register-machine, disassembler, jump, opcode, compiler]
versions: "Python 3.12+ (examples run on 3.10)"
status: draft
updated: 2026-12-09
---

# Байт-код и виртуальная машина: квиз

🌐 **Русский** · [English](quiz.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · **4. Квиз** · [упражнения](exercises.ru.md)

## Вопросы

### 1. 🟢 Что такое байт-код?

- A. Исходный текст программы
- B. Линейная запись программы из простых инструкций для VM
- C. Дерево разбора
- D. Машинный код процессора

<details>
<summary>Ответ</summary>

**B.** Исходный текст — это вход лексера (A), дерево — результат парсера (C), машинный код — результат кодогенерации (D). См. [обзор](overview.ru.md).

</details>

### 2. 🟢 Что выведет стековая машина? Подумайте и проверьте

```python
def run(code):
    """A stack machine in a dozen lines: each instruction is (opcode, argument)."""
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "ADD":
            right, left = stack.pop(), stack.pop()
            stack.append(left + right)
        elif op == "MUL":
            right, left = stack.pop(), stack.pop()
            stack.append(left * right)
        elif op == "PRINT":
            print(stack.pop())


# 2 + 3 * 4 in postfix order: operands first, operator after them
run([("PUSH", 2), ("PUSH", 3), ("PUSH", 4), ("MUL", None), ("ADD", None), ("PRINT", None)])
```

- A. `20`
- B. `14`
- C. `24`
- D. `9`

<details>
<summary>Ответ</summary>

**B.**

```text
14
```

`3 * 4 = 12`, затем `2 + 12 = 14`. Порядок «операнды, потом операция» — постфиксный.

</details>

### 3. 🟢 Что делает `JUMP_IF_FALSE a`?

- A. Всегда переходит к `a`
- B. Снимает значение и при ложном переходит к `a`
- C. Кладёт `false` на стек
- D. Останавливает VM

<details>
<summary>Ответ</summary>

**B.** Это основа условий и циклов: при истинном значении выполнение продолжается дальше. См. [основы](basics.ru.md).

</details>

### 4. 🟢 Зачем переменным слоты?

- A. Чтобы не искать имя во время выполнения
- B. Чтобы увеличить размер кода
- C. Чтобы хранить строки
- D. Они не нужны

<details>
<summary>Ответ</summary>

**A.** Имя превращается в номер на этапе компиляции, и обращение становится индексом.

</details>

### 5. 🟡 Что такое back-patching?

- A. Откат программы
- B. Подстановка адреса перехода после того, как он стал известен
- C. Удаление мёртвого кода
- D. Копирование стека

<details>
<summary>Ответ</summary>

**B.** Адрес перехода вперёд неизвестен при генерации `JUMP_IF_FALSE`; его заполняют после компиляции тела.

</details>

### 6. 🟡 Сколько инструкций выполнят стековая и регистровая версии `a * b + c`?

```python
def run_stack(code, env):
    stack, count = [], 0
    for op, arg in code:
        count += 1
        if op == "PUSH":
            stack.append(arg)
        elif op == "LOAD":
            stack.append(env[arg])
        else:
            right, left = stack.pop(), stack.pop()
            stack.append(left * right if op == "MUL" else left + right)
    return stack.pop(), count


def run_registers(code, env):
    """Three-address instructions: (op, destination, source1, source2); sources are names or numbers."""
    regs, count = dict(env), 0
    for op, dst, a, b in code:
        count += 1
        left, right = regs.get(a, a), regs.get(b, b)
        regs[dst] = left * right if op == "MUL" else left + right
    return regs["r0"], count


env = {"a": 2, "b": 3, "c": 4}
stack_code = [("LOAD", "a"), ("LOAD", "b"), ("MUL", None), ("LOAD", "c"), ("ADD", None)]
register_code = [("MUL", "r0", "a", "b"), ("ADD", "r0", "r0", "c")]
print("stack:    ", run_stack(stack_code, env))
print("registers:", run_registers(register_code, env))
```

- A. 5 и 2
- B. 2 и 5
- C. 5 и 5
- D. 2 и 2

<details>
<summary>Ответ</summary>

**A.**

```text
stack:     (10, 5)
registers: (10, 2)
```

Регистровая версия делает меньше диспетчеризаций, но каждая инструкция длиннее. См. [продвинутую теорию](advanced.ru.md).

</details>

### 7. 🟡 Что остаётся на стеке?

```python
def run(code):
    stack = []
    for op, arg in code:
        if op == "PUSH":
            stack.append(arg)
        elif op == "POP":
            stack.pop()
        elif op == "ADD":
            right, left = stack.pop(), stack.pop()
            stack.append(left + right)
    return stack


statement = [("PUSH", 1), ("PUSH", 2), ("ADD", None)]                 # the expression statement `1 + 2;`
print("without POP:", run(statement * 3))
print("with POP:   ", run((statement + [("POP", None)]) * 3))        # discard the unused value of each statement
```

- A. `[3, 3, 3]` и `[]`
- B. `[]` и `[]`
- C. `[3]` и `[]`
- D. `[3, 3, 3]` и `[3, 3, 3]`

<details>
<summary>Ответ</summary>

**A.**

```text
without POP: [3, 3, 3]
with POP:    []
```

Без `POP` значение каждой выражения-инструкции остаётся на стеке.

</details>

### 8. 🟡 Какую инструкцию снимает `SUB` первой?

- A. Левый операнд
- B. Правый операнд
- C. Любой
- D. Константу

<details>
<summary>Ответ</summary>

**B.** Правый операнд лежит выше. Если снять в другом порядке, `5 - 3` даст `-2`.

</details>

### 9. 🔴 Что выведет код после удаления инструкций?

```python
def run(code):
    stack, output, ip = [], [], 0
    while code[ip][0] != "HALT":
        op, arg = code[ip]
        ip += 1
        if op == "PUSH":
            stack.append(arg)
        elif op == "ADD":
            right, left = stack.pop(), stack.pop()
            stack.append(left + right)
        elif op == "PRINT":
            output.append(stack.pop())
        elif op == "JUMP":
            ip = arg
    return output


def peephole(code, fix_jumps):
    """Delete `PUSH 0; ADD` pairs. Absolute jump targets must move with the instructions."""
    keep, new_index = [], {}
    i = 0
    while i < len(code):
        new_index[i] = len(keep)
        if code[i] == ("PUSH", 0) and i + 1 < len(code) and code[i + 1][0] == "ADD":
            new_index[i + 1] = len(keep)
            i += 2
            continue
        keep.append(code[i])
        i += 1
    new_index[len(code)] = len(keep)
    if fix_jumps:
        keep = [(op, new_index[arg]) if op == "JUMP" else (op, arg) for op, arg in keep]
    return keep


code = [("PUSH", 7), ("PUSH", 0), ("ADD", None), ("JUMP", 6), ("PUSH", "skipped"), ("PRINT", None),
        ("PRINT", None), ("PUSH", "tail"), ("PRINT", None), ("HALT", None)]
print("original:      ", run(code))
print("naive removal: ", run(peephole(code, fix_jumps=False)))
print("with new jumps:", run(peephole(code, fix_jumps=True)))
```

- A. Три одинаковых вывода `[7, 'tail']`
- B. `[7, 'tail']`, `[7]` и `[7, 'tail']`
- C. Ошибку `IndexError`
- D. `[7]` во всех трёх случаях

<details>
<summary>Ответ</summary>

**B.**

```text
original:       [7, 'tail']
naive removal:  [7]
with new jumps: [7, 'tail']
```

Наивное удаление не пересчитало цель `JUMP 6`, и программа молча изменила поведение.

</details>

### 10. 🔴 Чем опасна оптимизация, удаляющая инструкции?

- A. Она замедляет VM
- B. Сдвигает адреса, поэтому цели переходов нужно пересчитать
- C. Она меняет язык программы
- D. Ничем не опасна

<details>
<summary>Ответ</summary>

**B.** Абсолютные адреса ломаются; относительные смещения устойчивее, но их тоже нужно корректировать при вставке между источником и целью. См. [экспертную теорию](expert.ru.md).

</details>

## Связанные материалы

- [Основы](basics.ru.md), [продвинутая теория](advanced.ru.md), [экспертная теория](expert.ru.md), [упражнения](exercises.ru.md)
