---
title: "Квиз: синхронизация"
lang: ru
track: operating-systems
kind: module
doc: quiz
slug: 04-synchronization
part: 1
tags: [computer-science, operating-systems, mutex, semaphore, condition-variable, producer-consumer]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: синхронизация

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что делает мьютекс?

- A) пускает в секцию один поток
- B) ускоряет потоки
- C) разделяет память между процессами

<details><summary>Ответ</summary>

**A.** Это взаимное исключение. Замок замедляет, а не ускоряет, и не создаёт разделяемую память.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `Semaphore(3)` позволяет…

- A) одному потоку входить трижды
- B) до трёх захватов одновременно
- C) запускать только три потока в программе

<details><summary>Ответ</summary>

**B.** Это счётчик разрешений. Он не привязан к потоку и не ограничивает их создание.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
import threading

s = threading.Semaphore(2)
print([s.acquire(blocking=False) for _ in range(3)])
```

<details><summary>Ответ</summary>

```text
[True, True, False]
```

Разрешений всего два.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Зачем ограничивать размер очереди?

<details><summary>Ответ</summary>

Чтобы производитель не исчерпал память, обгоняя потребителя.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Что делает `Condition.wait`?

<details><summary>Ответ</summary>

Отпускает замок и засыпает; перед возвратом снова захватывает его.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди ошибку: `if not items: cond.wait()`

<details><summary>Ответ</summary>

После пробуждения элементов может не быть. Нужен `while`.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему `Event` не теряет сигнал, а `notify` теряет?

<details><summary>Ответ</summary>

Событие хранит состояние, уведомление действует только на уже ждущих.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Чем рискует простой RW-lock с приоритетом читателей?

<details><summary>Ответ</summary>

Писатель может голодать.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Почему алгоритм Петерсона не работает на реальном железе без барьеров?

<details><summary>Ответ</summary>

Записи и чтения переупорядочиваются.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Как ограничить сервис 100 одновременными запросами к внешнему API?

<details><summary>Ключевые пункты ответа</summary>

- Семафор (или asyncio.Semaphore).
- Тайм-аут ожидания и отказ при переполнении.
- Метрики очереди.
- Несколько экземпляров — общий лимит во внешнем хранилище.
- Отдельно ограничить частоту запросов.

→ [Экспертная теория](expert.ru.md)

</details>
