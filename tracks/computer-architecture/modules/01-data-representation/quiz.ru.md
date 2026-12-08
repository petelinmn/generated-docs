---
title: "Квиз: представление данных"
lang: ru
track: computer-architecture
kind: module
doc: quiz
slug: 01-data-representation
part: 1
tags: [computer-science, computer-architecture, binary, ieee-754, unicode, endianness]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: представление данных

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Сколько бит кодирует одна шестнадцатеричная цифра?

- A) 2
- B) 4
- C) 8

<details><summary>Ответ</summary>

**B.** 16 = 2⁴. 8 бит — это две цифры, 2 бита дают лишь четыре значения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Диапазон int8?

- A) −127…127
- B) −128…127
- C) 0…255

<details><summary>Ответ</summary>

**B.** Дополнительный код имеет один ноль и лишнее отрицательное значение. C — беззнаковый байт.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
print(0b1100 & 0b1010, 0b1100 | 0b1010, 0b1100 ^ 0b1010)
```

<details><summary>Ответ</summary>

```text
8 14 6
```

И, ИЛИ и исключающее ИЛИ по разрядам.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что хранится первым в little-endian?

<details><summary>Ответ</summary>

Младший байт.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Найди ошибку: цены хранят во `float` и сравнивают через `==`

<details><summary>Ответ</summary>

Накапливается погрешность. Использовать целые копейки или `Decimal`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Сколько байт в UTF-8 у кириллической буквы?

<details><summary>Ответ</summary>

Два.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему `nan == nan` ложно?

<details><summary>Ответ</summary>

Так определено IEEE 754; проверяют через `math.isnan`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что выведет `round(2.5)` и почему?

<details><summary>Ответ</summary>

2: половины округляются к чётному.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `2.0**53 + 1 == 2.0**53`?

<details><summary>Ответ</summary>

53 бит точности не хватает, чтобы различить соседние целые.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Как спроектировать бинарный заголовок файла, который переживёт новые версии?

<details><summary>Ключевые пункты ответа</summary>

- Магическое число и версия.
- Явный порядок байтов.
- Длины полей и заголовка целиком.
- Резервные флаги и контрольная сумма.
- Проверка длин до выделения памяти.

→ [Экспертная теория](expert.ru.md)

</details>
