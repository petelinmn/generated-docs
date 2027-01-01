---
title: "Представление данных"
lang: ru
track: computer-architecture
kind: module
doc: overview
slug: 01-data-representation
part: 1
levels: [1, 2, 3, 4]
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Представление данных

🌐 **Русский** · [English](overview.en.md)

## Коротко

Всё в компьютере — биты. Смысл им придаёт соглашение: целое без знака или со знаком, число с плавающей точкой, символ текста. Зная эти соглашения, можно объяснить переполнения, `0.1 + 0.2 != 0.3`, «кракозябры» и разный порядок байтов в файлах.

## Ключевые идеи

- Шестнадцатеричная запись — компактный вид двоичной: цифра на 4 бита.
- Целые со знаком хранят в дополнительном коде.
- У фиксированной разрядности есть пределы и переполнение.
- Числа IEEE 754 — это знак, порядок и мантисса.
- Порядок байтов нужно оговаривать при обмене данными.
- Unicode задаёт номера символов, UTF-8 — их байты.

## Минимальный пример

```python
n = 202
print(bin(n), oct(n), hex(n))
print(int("11001010", 2), int("ca", 16))
print(f"{n:08b}", f"{n:02X}")
```

```text
0b11001010 0o312 0xca
202 202
11001010 CA
```

## Когда применять, а когда нет

- ✅ Бинарные форматы, сетевые протоколы, отладка дампов.
- ✅ Расчёты, где важна точность: деньги, накопление погрешности.
- ❌ Не нужно вручную кодировать то, что делают библиотеки сериализации.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | системы счисления, дополнительный код, биты |
| [2. Продвинутая теория](advanced.ru.md) | float, порядок байтов, UTF-8 |
| [3. Экспертная теория](expert.ru.md) | особые значения, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn computer-architecture 01-data-representation level 5` |
| 6. Тесты | ещё не создан — `/learn computer-architecture 01-data-representation level 6` |

## Связанные материалы

- Типы в языке: [Python: типы и структуры](../../../python/modules/02-types-and-data-structures/overview.ru.md)
- Дальше: [02 · Цифровая логика](../02-digital-logic/overview.ru.md)
- Те же биты в криптографии: [основы криптографии](../../../cryptography/modules/01-crypto-basics/overview.ru.md)
- Типы и переполнение в аналитической СУБД: [Типы данных и схема](../../../clickhouse/modules/02-data-types-and-schema/overview.ru.md)
- C#: [строки и текст в .NET](../../../csharp/modules/02a-strings-and-text/overview.ru.md)
- Числа: [02b · Справочник чисел и математики .NET](../../../csharp/modules/02b-numeric-types-and-math/overview.ru.md) — переполнение, точность, `decimal`, округление, обобщённая математика
- [06 · Типы данных (NumPy)](../../../numpy/modules/06-dtypes/overview.ru.md)
