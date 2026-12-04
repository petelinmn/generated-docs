---
title: "Квиз: Производительность"
lang: ru
track: python
kind: module
doc: quiz
slug: 18-performance
part: 3
tags: [performance,profiling,benchmarking,tracemalloc,numpy,jit]
versions: "Python 3.15 (sampling profiler, JIT); most of it 3.11+"
status: draft
updated: 2026-12-04
---

# Квиз: Производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 С чего начать, если программа медленная?

- A) Заменить циклы на comprehensions
- B) Профилировать
- C) Переписать на C
- D) Добавить потоки

<details><summary>Ответ</summary>

**B.** Без профиля оптимизация — гадание.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какое значение брать из `timeit.repeat`?

- A) Сумму
- B) Первое
- C) Минимум
- D) Максимум

<details><summary>Ответ</summary>

**C.** Минимум меньше всего искажён шумом.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что значит `tottime` в отчёте `cProfile`?

- A) Время с вложенными вызовами
- B) Время на один вызов
- C) Время всей программы
- D) Время в самой функции без вложенных вызовов

<details><summary>Ответ</summary>

**D.** С вложенными — `cumtime`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Какая проверка принадлежности быстрее для 10 000 элементов?

- A) `x in set`
- B) `x in list`
- C) `x in tuple`
- D) Одинаково

<details><summary>Ответ</summary>

**A.** Хеш-таблица — O(1).
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что требует `functools.cache` от аргументов?

- A) Ничего
- B) Хешируемость
- C) Неизменяемость результата
- D) Числовой тип

<details><summary>Ответ</summary>

**B.** Аргументы — ключ словаря.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Чем сэмплирующий профилировщик лучше `cProfile` для production-сервиса?

- A) Измеряет память
- B) Работает только в 3.15
- C) Почти не замедляет и подключается к работающему процессу
- D) Даёт точное число вызовов

<details><summary>Ответ</summary>

**C.** `profiling.sampling attach`, py-spy.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Чем измерить, какие строки выделили больше всего памяти?

- A) `sys.getsizeof`
- B) `cProfile`
- C) `timeit`
- D) `tracemalloc`

<details><summary>Ответ</summary>

**D.** Снимки с группировкой по строкам.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему `(arr * arr).sum()` в NumPy быстрее `sum(v * v for v in values)`?

- A) Цикл в C над непрерывным типизированным массивом
- B) NumPy использует все ядра всегда
- C) NumPy кэширует результат
- D) Из-за GIL

<details><summary>Ответ</summary>

**A.** Нет объектов Python на элемент.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как найти медленные импорты CLI?

- A) `tracemalloc`
- B) `python -X importtime`
- C) `python -O`
- D) `python -m timeit import`

<details><summary>Ответ</summary>

**B.** Время импорта каждого модуля.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Сколько памяти займёт `sum(x * x for x in range(10**6))`?

- A) Вдвое больше списка
- B) Зависит от GIL
- C) Почти нисколько: элементы по одному
- D) Как список из миллиона чисел

<details><summary>Ответ</summary>

**C.** Генератор не строит список.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что делает специализирующий интерпретатор (PEP 659)?

- A) Компилирует весь модуль в C
- B) Отключает GIL
- C) Кэширует результаты функций
- D) Заменяет прогретые инструкции версиями для встреченных типов

<details><summary>Ответ</summary>

**D.** `BINARY_OP_ADD_INT` и т. п.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Почему `timeit("60 * 60 * 24")` вводит в заблуждение?

- A) Выражение свёрнуто в константу при компиляции
- B) `timeit` не умеет умножение
- C) Из-за прогрева
- D) Он не вводит в заблуждение

<details><summary>Ответ</summary>

**A.** Замеряется загрузка константы.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Как включить JIT в официальной сборке CPython 3.15?

- A) `import jit`
- B) `PYTHON_JIT=1`
- C) `python -O`
- D) Он всегда включён

<details><summary>Ответ</summary>

**B.** По умолчанию выключен.
→ [Экспертная теория](expert.ru.md)

</details>
