---
title: "Квиз: Asyncio"
lang: ru
track: python
kind: module
doc: quiz
slug: 14-asyncio
part: 2
tags: [asyncio,async-await,event-loop,coroutine,concurrency,structured-concurrency]
versions: "Python 3.12+ (examples: 3.15)"
status: draft
updated: 2026-12-04
---

# Квиз: Asyncio

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что вернёт вызов `f()` для `async def f(): return 1`?

- A) `None`
- B) Объект корутины
- C) `1`
- D) `Task`

<details><summary>Ответ</summary>

**B.** Тело не выполняется без цикла событий.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Три корутины по 0.3 с запущены через `gather`. Сколько займёт?

- A) ≈ 0.1 с
- B) Зависит от числа ядер
- C) ≈ 0.3 с
- D) ≈ 0.9 с

<details><summary>Ответ</summary>

**C.** Ожидания перекрываются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что сделает `time.sleep(1)` внутри корутины?

- A) Уступит управление другим задачам
- B) Ошибку `SyntaxError`
- C) Ничего
- D) Заблокирует весь цикл событий

<details><summary>Ответ</summary>

**D.** Нужен `await asyncio.sleep`.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 В каком порядке `gather` возвращает результаты?

- A) В порядке аргументов
- B) В порядке завершения
- C) Случайно
- D) Отсортированными

<details><summary>Ответ</summary>

**A.** Для порядка готовности — `as_completed`.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Что ускоряет asyncio?

- A) Всё
- B) Ожидание ввода-вывода
- C) Вычисления на CPU
- D) Импорт модулей

<details><summary>Ответ</summary>

**B.** Для CPU — процессы.
→ [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Что делает `TaskGroup`, если одна из задач упала?

- A) Игнорирует ошибку
- B) Перезапускает задачу
- C) Отменяет остальные и поднимает `ExceptionGroup`
- D) Продолжает остальные

<details><summary>Ответ</summary>

**C.** Структурная конкурентность.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какое исключение получит код при истечении `asyncio.timeout`?

- A) `CancelledError`
- B) `asyncio.TimeoutError` только в 3.8
- C) `RuntimeError`
- D) `TimeoutError`

<details><summary>Ответ</summary>

**D.** Внутри — отмена, снаружи — `TimeoutError`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Как ограничить 10 одновременных запросов из 1000?

- A) `asyncio.Semaphore(10)`
- B) `asyncio.Lock()`
- C) `gather(..., limit=10)`
- D) 10 циклов событий

<details><summary>Ответ</summary>

**A.** `async with sem:` вокруг запроса.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что делать с `CancelledError` в задаче?

- A) Превратить в `ValueError`
- B) Очистить ресурсы и пробросить
- C) Поймать и вернуть значение
- D) Игнорировать

<details><summary>Ответ</summary>

**B.** Иначе отмена потеряется.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🟡 Как вызвать блокирующую функцию из корутины, не останавливая цикл?

- A) `asyncio.run(func)`
- B) `create_task(func)`
- C) `await asyncio.to_thread(func)`
- D) `await func()`

<details><summary>Ответ</summary>

**C.** Функция выполнится в пуле потоков.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 11. 🔴 Две задачи списывают по 80 с баланса 100, между проверкой и списанием `await`. Баланс?

- A) `20`
- B) `100`
- C) `RuntimeError`
- D) `-60`

<details><summary>Ответ</summary>

**D.** Гонка: обе проверки прошли.
→ [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Наследует ли `CancelledError` класс `Exception`?

- A) Нет, `BaseException` (с 3.8)
- B) Да
- C) Только на Windows
- D) Это не исключение

<details><summary>Ответ</summary>

**A.** Чтобы `except Exception` его не глотал.
→ [Экспертная теория](expert.ru.md)

</details>

## 13. 🔴 Почему нужно хранить ссылку на задачу из `create_task`?

- A) Не нужно
- B) Цикл держит только слабые ссылки
- C) Иначе задача не запустится
- D) Для отмены

<details><summary>Ответ</summary>

**B.** Задачу может собрать GC.
→ [Экспертная теория](expert.ru.md)

</details>
