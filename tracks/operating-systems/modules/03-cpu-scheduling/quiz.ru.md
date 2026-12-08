---
title: "Квиз: планирование процессора"
lang: ru
track: operating-systems
kind: module
doc: quiz
slug: 03-cpu-scheduling
part: 1
tags: [computer-science, operating-systems, scheduling, round-robin, mlfq, priority-inversion]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Квиз: планирование процессора

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. Отметка показывает, из какого уровня вопрос: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Какой порядок минимизирует среднее ожидание?

- A) FCFS
- B) shortest job first
- C) LIFO

<details><summary>Ответ</summary>

**B.** Короткие задачи задерживают остальных меньше всего. FCFS и LIFO не учитывают длительность.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Что будет с round-robin при огромном кванте?

- A) FCFS
- B) SJF
- C) MLFQ

<details><summary>Ответ</summary>

**A.** Каждая задача успевает закончиться до вытеснения. Ни длительности, ни уровни не учитываются.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Что выведет код?

```python
clock, waits = 0, []
for burst in [5, 2, 1]:
    waits.append(clock)
    clock += burst
print(waits)
```

<details><summary>Ответ</summary>

```text
[0, 5, 7]
```

Каждая ждёт суммарную длительность предыдущих.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что такое голодание?

<details><summary>Ответ</summary>

Задача бесконечно не получает ресурс.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Как предотвращают голодание?

<details><summary>Ответ</summary>

Старением: приоритет ждущей задачи растёт.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Найди проблему: критичный поток с `SCHED_FIFO` крутится в бесконечном цикле

<details><summary>Ответ</summary>

Он не уступает процессор задачам ниже и может заблокировать ядро CPU; нужны ожидание и лимиты реального времени.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Почему перенос задачи на другое ядро стоит времени?

<details><summary>Ответ</summary>

Кеши того ядра не содержат её данных.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Что выбирает EEVDF?

<details><summary>Ответ</summary>

Из имеющих право на время — с самым ранним виртуальным дедлайном.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Как наследование приоритета решает инверсию?

<details><summary>Ответ</summary>

Держатель замка временно поднимается, и средние задачи его не вытесняют.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Открытый вопрос

Сервис в контейнере тормозит при низкой загрузке CPU. Почему?

<details><summary>Ключевые пункты ответа</summary>

- Троттлинг по квоте cgroup на коротких всплесках.
- Слишком много потоков на выделенные ядра.
- Ожидание ввода-вывода или замков.
- Метрики throttled-времени.
- Пересмотреть limits и размер пулов.

→ [Экспертная теория](expert.ru.md)

</details>
