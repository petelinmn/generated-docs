---
title: "Квиз: 08 · Async и Embassy"
lang: ru
track: rust-embedded
kind: module
doc: quiz
slug: 08-embassy
part: 2
tags: [rust, embedded, embassy, async-await, executor]
versions: "Rust 1.101, embassy-executor 0.10, embassy-time 0.5, embassy-sync 0.9, QEMU 9.2"
status: draft
updated: 2027-01-01
---

# Квиз: 08 · Async и Embassy

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что делает исполнитель, когда все задачи ждут?

- A) крутит пустой цикл
- B) усыпляет процессор
- C) завершает программу
- D) перезапускает задачи

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Когда одна задача уступает другой?

- A) каждую миллисекунду
- B) на `.await`, который ещё не готов
- C) при вызове функции
- D) никогда

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `cortex_m::asm::delay` в задаче — ошибка?

<details>
<summary>Ответ</summary>


Процессор занят всё время задержки, и остальные задачи стоят. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Где хранятся переменные задачи?

- A) в куче
- B) в статической памяти
- C) во Flash
- D) в отдельном стеке

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Расчёт на 100 мс мешает импульсу. Что сделать?

- A) увеличить стек
- B) разбить на части с `yield_now().await`
- C) убрать `async`
- D) вызвать `wfi`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Нужно передать состояние двери, важно только последнее. Что взять?

- A) `Channel`
- B) `Signal`
- C) `Mutex`
- D) `static mut`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем `Ticker` лучше `Timer::after` в цикле?

<details>
<summary>Ответ</summary>


Отсчитывает от расписания, а не от конца работы, поэтому ритм не сползает. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Канал полон. Что сделает `send(x).await`?

- A) потеряет `x`
- B) подождёт места
- C) паникует
- D) увеличит канал

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Что происходит с future при тайм-ауте?

- A) продолжает в фоне
- B) удаляется
- C) начинается заново
- D) превращается в задачу

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Зачем драйвер на 16-битном таймере просыпается хотя бы раз в 50 мс?

<details>
<summary>Ответ</summary>


Счётчик проходит круг за 65 мс; реже смотреть нельзя, иначе время будет посчитано неверно. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `pool_size = 2`, запускают третью копию. Что будет?

- A) память возьмут из кучи
- B) ошибка вместо задачи
- C) первая остановится
- D) ошибка сборки

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как задаче прервать другую задачу Embassy, не дожидаясь `.await`?

- A) `select`
- B) запустить её на `InterruptExecutor` с более высоким приоритетом
- C) `yield_now`
- D) `join`

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>
