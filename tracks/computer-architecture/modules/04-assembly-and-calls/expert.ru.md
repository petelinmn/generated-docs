---
title: "Ассемблер и вызовы функций: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 04-assembly-and-calls
part: 1
tags: [computer-science, computer-architecture, assembly, call-stack, calling-convention, abi]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Ассемблер и вызовы функций: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Пролог и эпилог.** В начале функция резервирует кадр и сохраняет регистры, в конце восстанавливает. Оптимизатор может убрать указатель кадра или встроить функцию целиком.

**Red zone:** в System V x86-64 листовая функция может пользоваться 128 байтами ниже указателя стека без их резервирования. В Windows x64 её нет, зато вызывающий выделяет 32 байта «теневого пространства».

## Справочник

| ABI | Целочисленные аргументы | Возврат | Сохраняет вызываемый |
|---|---|---|---|
| System V x86-64 | `rdi rsi rdx rcx r8 r9` | `rax` | `rbx rbp r12–r15` |
| Windows x64 | `rcx rdx r8 r9` | `rax` | `rbx rbp rdi rsi r12–r15`, `xmm6–xmm15` |
| AArch64 (AAPCS64) | `x0–x7` | `x0` | `x19–x28`, `x29` |
| RISC-V | `a0–a7` | `a0`, `a1` | `s0–s11` |

Остальные аргументы передаются через стек. Указатель стека во всех случаях сохраняется.

| Конструкция | Во что превращается |
|---|---|
| `if/else` | сравнение и условный переход |
| цикл | переход назад |
| `switch` | цепочка сравнений или таблица переходов |
| виртуальный вызов | загрузка адреса из таблицы и косвенный вызов |

## Подвохи

### Переполнение буфера затирает адрес возврата

```python
memory = bytearray(16)
memory[8:16] = (0x401000).to_bytes(8, "little")       # saved return address

def unsafe_copy(data):
    memory[0:len(data)] = data                         # no length check: buffer is only 8 bytes

unsafe_copy(b"A" * 8 + (0xDEADBEEF).to_bytes(8, "little"))
print(hex(int.from_bytes(memory[8:16], "little")))
```

```text
0xdeadbeef
```

Это модель на `bytearray`. В реальности защищают канарейки стека, запрет исполнения данных, ASLR и теневые стеки.

### Хвостовая рекурсия не бесплатна везде

```python
import sys

def total(n, acc=0):
    return acc if n == 0 else total(n - 1, acc + n)       # tail call

try:
    total(sys.getrecursionlimit() * 10)
except RecursionError:
    print("CPython does not eliminate tail calls into loops")
```

```text
CPython does not eliminate tail calls into loops
```

### Таблица вместо цепочки

```python
def classify(n):
    return {0: "zero", 1: "one", 2: "two", 3: "three"}.get(n, "many")      # a lookup instead of a chain

print(classify(2), classify(9))
```

```text
two many
```

Компиляторы делают то же самое для плотных `switch`.

### Отладочная и релизная сборки

Встраивание и перестановки в оптимизированной сборке меняют трассировку: части функций могут отсутствовать.

## Компромиссы и альтернативы

- **Встраивание или вызов:** встраивание убирает накладные расходы, но раздувает код.
- **Регистры или стек для аргументов:** регистры быстрее, но их мало.
- **Защита или скорость:** проверки стека стоят дёшево и почти всегда оправданы.

## Вопросы с собеседований

**1. Что лежит в кадре стека?**

<details><summary>Ответ</summary>

Адрес возврата, сохранённые регистры, локальные переменные, лишние аргументы.

</details>

**2. Что такое ABI?**

<details><summary>Ответ</summary>

Двоичный контракт: соглашения о вызовах, размеры и выравнивание типов, формат файлов.

</details>

**3. Caller-saved и callee-saved?**

<details><summary>Ответ</summary>

Первые сохраняет вызывающий, если они ему нужны; вторые — вызываемый, если использует.

</details>

**4. Почему переполняется стек?**

<details><summary>Ответ</summary>

Слишком глубокая рекурсия или огромные локальные массивы.

</details>

**5. Что такое канарейка?**

<details><summary>Ответ</summary>

Значение перед адресом возврата, проверяемое перед выходом.

</details>

**6. Что такое хвостовой вызов?**

<details><summary>Ответ</summary>

Вызов последним действием, позволяющий переиспользовать кадр.

</details>

**7. Где хранится адрес возврата на x86-64 и ARM64?**

<details><summary>Ответ</summary>

x86-64 кладёт его на стек, ARM64 — в регистр `x30`.

</details>

**8. Как компилируется `for`?**

<details><summary>Ответ</summary>

Инициализация, проверка, тело, шаг и переход.

</details>

**9. Почему нельзя вызвать функцию с неверной сигнатурой через FFI?**

<details><summary>Ответ</summary>

Аргументы окажутся не там, где их ждут.

</details>

**10. Что такое frame pointer?**

<details><summary>Ответ</summary>

Регистр, указывающий на начало текущего кадра; помогает профайлерам.

</details>

## Шпаргалка

| Действие | Суть |
|---|---|
| call | запомнить возврат и перейти |
| prologue | выделить кадр, сохранить регистры |
| epilogue | восстановить и освободить |
| ret | перейти по адресу возврата |

## Связанные материалы

- [Потоки и их стеки](../../../operating-systems/overview.ru.md)
- [Типичные криптоатаки](../../../cryptography/modules/11-attacks-and-pitfalls/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [System V x86-64 psABI](https://gitlab.com/x86-psABIs/x86-64-ABI)
- [Arm: AAPCS64](https://github.com/ARM-software/abi-aa/blob/main/aapcs64/aapcs64.rst)
- [RISC-V ELF psABI](https://github.com/riscv-non-isa/riscv-elf-psabi-doc)
- [Microsoft: x64 stack usage](https://learn.microsoft.com/en-us/cpp/build/stack-usage)
