---
title: "Квиз: процессы и потоки"
lang: ru
track: operating-systems
kind: module
doc: quiz
slug: 02-processes-and-threads
part: 1
tags: [computer-science, operating-systems, process, thread, context-switch, coroutine]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: процессы и потоки

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что потоки одного процесса НЕ разделяют?

- A) кучу
- B) стек
- C) открытые файлы

<details><summary>Ответ</summary>

**B.** У каждого потока свой стек и регистры. Куча и файлы общие.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Куда переходит выполняющийся процесс при ожидании диска?

- A) ready
- B) blocked
- C) terminated

<details><summary>Ответ</summary>

**B.** Он не может выполняться до события. ready означает готовность получить процессор.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
def gen():
    yield 1
    yield 2

g = gen()
print(next(g), next(g))
```

<details><summary>Ответ</summary>

```text
1 2
```

Генератор продолжает с места остановки.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что делает `exec`?

<details><summary>Ответ</summary>

Заменяет программу в текущем процессе, PID сохраняется.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Почему переключение потоков дешевле?

<details><summary>Ответ</summary>

Не меняется адресное пространство.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку: `time.sleep(5)` внутри `async def`

<details><summary>Ответ</summary>

Блокирует цикл событий; нужно `await asyncio.sleep(5)`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Как узнать об исключении в задаче пула?

<details><summary>Ответ</summary>

Запросить `future.result()` — исключение поднимется там.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что такое модель M:N?

<details><summary>Ответ</summary>

M лёгких задач выполняются на N потоках ОС.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему `fork` опасен в многопоточной программе?

<details><summary>Ответ</summary>

Копируется только вызвавший поток, а замки других остаются захваченными.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Как устроить сервис, обрабатывающий много запросов с вычислениями и обращениями к БД?

<details><summary>Ключевые пункты ответа</summary>

- Асинхронный ввод-вывод для БД.
- Вычисления — в пул процессов.
- Ограниченные очереди и тайм-ауты.
- Несколько экземпляров по числу ядер.
- Метрики насыщения.

→ [Экспертная теория](expert.ru.md)

</details>
