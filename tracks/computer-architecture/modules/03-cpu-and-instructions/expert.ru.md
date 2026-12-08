---
title: "Процессор и система команд: экспертная теория"
lang: ru
track: computer-architecture
kind: module
doc: expert
slug: 03-cpu-and-instructions
part: 1
tags: [computer-science, computer-architecture, cpu, instruction-set, risc-v, x86-64, arm64]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Процессор и система команд: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Микрокоманды.** Современные x86-процессоры разбивают сложные инструкции на внутренние микрооперации и выполняют уже их — снаружи CISC, внутри многое похоже на RISC.

**Суперскалярность:** за такт может завершаться несколько инструкций, поэтому CPI бывает меньше 1.

**Привилегии.** ISA определяет режимы пользователя и ядра, исключения и системные вызовы — на этом стоит [операционная система](../../../operating-systems/overview.ru.md).

## Справочник

| | x86-64 | ARM64 (AArch64) | RISC-V (RV64) |
|---|---|---|---|
| тип | CISC | RISC | RISC |
| длина команды | 1–15 байт | 4 байта | 4 байта, 2 с расширением C |
| регистры общего назначения | 16 | 31 | 32, `x0` всегда 0 |
| операнды в памяти | да | только load/store | только load/store |
| модульность | расширения (SSE, AVX) | расширения | базовый набор и расширения |
| где встречается | ПК, серверы | телефоны, Mac, серверы | встраиваемые, исследования |

Intel APX расширяет число регистров общего назначения x86-64 до 32 на поддерживающих его процессорах.

## Подвохи

### Расширение знака у констант

```python
def sign_extend(value, bits):
    sign = 1 << (bits - 1)
    return (value ^ sign) - sign

imm12 = 0xFFF                       # 12-bit immediate field
print(imm12, sign_extend(imm12, 12))
```

```text
4095 -1
```

### Выравнивание меняет размер

```python
import struct

print(struct.calcsize("=ci"), struct.calcsize("@ci"))      # packed vs naturally aligned
print(struct.calcsize("@ic"), struct.calcsize("@cic"))
```

```text
5 8
5 9
```

Порядок полей влияет на число байт-заполнителей.

### Регистр, в который нельзя записать

```python
registers = [0] * 32

def write(index, value):
    if index != 0:              # x0 is hard-wired to zero in RISC-V
        registers[index] = value

write(0, 42)
write(1, 42)
print(registers[0], registers[1])
```

```text
0 42
```

### Знаковые и беззнаковые переходы

```python
MASK = (1 << 32) - 1
a, b = 0xFFFFFFFF, 1
print((a + b) & MASK, a < b, (a - (1 << 32)) < b)       # unsigned vs signed compare
```

```text
0 False True
```

В наборах команд есть отдельные переходы для знакового и беззнакового сравнения.

## Компромиссы и альтернативы

- **Фиксированная или переменная длина:** первая упрощает декодер, вторая даёт плотный код.
- **Совместимость или чистота:** x86 несёт десятилетия наследия ради старых программ.
- **Мощные команды или простые:** сложные экономят выборку, простые легче конвейеризировать.

## Вопросы с собеседований

**1. Что такое ISA?**

<details><summary>Ответ</summary>

Видимый программе контракт: команды, регистры, адресация.

</details>

**2. Чем отличается микроархитектура?**

<details><summary>Ответ</summary>

Это конкретная реализация ISA: конвейер, кеши.

</details>

**3. RISC против CISC сегодня?**

<details><summary>Ответ</summary>

Граница размыта: x86 декодирует в микрооперации.

</details>

**4. Что делает счётчик команд?**

<details><summary>Ответ</summary>

Хранит адрес следующей инструкции.

</details>

**5. Что такое режим адресации?**

<details><summary>Ответ</summary>

Способ вычислить, где лежит операнд.

</details>

**6. Может ли CPI быть меньше 1?**

<details><summary>Ответ</summary>

Да, у суперскалярных процессоров.

</details>

**7. Что говорит закон Амдала?**

<details><summary>Ответ</summary>

Выигрыш ограничен неускоряемой долей.

</details>

**8. Как программа обращается к ОС?**

<details><summary>Ответ</summary>

Специальной инструкцией системного вызова с переходом в режим ядра.

</details>

**9. Почему один исходник собирают под разные ISA?**

<details><summary>Ответ</summary>

Машинный код не переносим.

</details>

**10. Зачем в RISC-V регистр-ноль?**

<details><summary>Ответ</summary>

Он выражает многие операции без отдельных команд: копирование, сравнение с нулём.

</details>

## Шпаргалка

| Понятие | Суть |
|---|---|
| PC | адрес следующей команды |
| IR | текущая команда |
| CPI / IPC | такты на команду / команды за такт |
| load/store | память только через загрузку и запись |
| ABI | соглашения поверх ISA |

## Связанные материалы

- [Интерпретаторы и байт-код](../../../compilers/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Intel 64 and IA-32 Architectures Software Developer Manuals](https://www.intel.com/content/www/us/en/developer/articles/technical/intel-sdm.html)
- [RISC-V: Ratified specifications](https://riscv.org/specifications/ratified/)
- [Intel: Advanced Performance Extensions](https://www.intel.com/content/www/us/en/developer/articles/technical/advanced-performance-extensions-apx.html)
