---
title: "Квиз: Потоки и процессы"
lang: ru
track: python
kind: module
doc: quiz
slug: 15-concurrency
part: 2
tags: [threads,multiprocessing,gil,concurrency,parallelism,thread-safety]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Потоки и процессы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 5 задач по 0.3 с ожидания сети в `ThreadPoolExecutor(5)`. Сколько займёт?

- A) Зависит от GIL — всегда 1.5 с
- B) ≈ 0.3 с
- C) ≈ 1.5 с
- D) ≈ 0.06 с

<details><summary>Ответ</summary>

**B.** GIL отпускается при ожидании.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что ускорит подсчёт простых чисел на чистом Python?

- A) asyncio
- B) `threading.Lock`
- C) `ProcessPoolExecutor`
- D) `ThreadPoolExecutor`

<details><summary>Ответ</summary>

**C.** У каждого процесса свой GIL.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `if __name__ == "__main__":` при `ProcessPoolExecutor` на Windows?

- A) Для скорости
- B) Этого требует GIL
- C) Без него не работают потоки
- D) Дочерний процесс импортирует модуль заново

<details><summary>Ответ</summary>

**D.** Метод `spawn`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Когда поднимается исключение из задачи, отправленной `submit`?

- A) При вызове `future.result()`
- B) Сразу в `submit`
- C) Никогда
- D) При выходе из программы

<details><summary>Ответ</summary>

**A.** `Future` хранит исключение.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что верно про память потоков и процессов?

- A) Процессы делят, потоки — нет
- B) Потоки делят память, процессы — нет
- C) Оба делят память
- D) Ни те, ни другие

<details><summary>Ответ</summary>

**B.** Процессам нужна сериализация.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Четыре потока делают `counter += 1` по 1000 раз без блокировки. Результат?

- A) Всегда больше 4000
- B) `RuntimeError`
- C) Может быть меньше 4000
- D) Всегда 4000 благодаря GIL

<details><summary>Ответ</summary>

**C.** Чтение-изменение-запись не атомарны.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как корректно остановить фоновый поток?

- A) `thread.kill()`
- B) `thread.stop()`
- C) Поднять исключение в потоке извне
- D) Флаг `Event`, который поток проверяет

<details><summary>Ответ</summary>

**D.** Принудительной остановки нет.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Почему `pool.map(lambda x: x * 2, data)` падает в пуле процессов?

- A) `lambda` не сериализуется `pickle`
- B) `lambda` медленная
- C) Нужен `chunksize`
- D) Нужен `Lock`

<details><summary>Ответ</summary>

**A.** Функции — на уровне модуля.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Зачем `chunksize` в `ProcessPoolExecutor.map`?

- A) Обойти GIL
- B) Уменьшить накладные расходы на передачу
- C) Ограничить память
- D) Сохранить порядок

<details><summary>Ответ</summary>

**B.** Элементы отправляются пачками.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Что отменит `future.cancel()` у уже выполняющейся задачи?

- A) Поднимет исключение в задаче
- B) Перезапустит задачу
- C) Ничего: вернёт `False`
- D) Остановит поток

<details><summary>Ответ</summary>

**C.** Отменяются только не начатые.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Что произойдёт, если поток дважды захватит обычный `Lock`?

- A) Счётчик увеличится
- B) `RuntimeError`
- C) Ничего
- D) Заблокирует сам себя

<details><summary>Ответ</summary>

**D.** Для повторного захвата — `RLock`.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Какой метод запуска процессов по умолчанию на Linux в Python 3.14+?

- A) `forkserver`
- B) `fork`
- C) `spawn`
- D) `vfork`

<details><summary>Ответ</summary>

**A.** `fork` опасен с потоками.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Что даёт `InterpreterPoolExecutor`?

- A) Удалённые процессы
- B) Параллелизм в одном процессе: у каждого интерпретатора свой GIL
- C) Потоки без GIL
- D) Асинхронный цикл

<details><summary>Ответ</summary>

**B.** Python 3.14+, PEP 734.
→ [Экспертная теория](expert.ru.md)

</details>
