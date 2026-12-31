---
title: "Квиз: 10 · Redis и кэш"
lang: ru
track: rust-databases
kind: module
doc: quiz
slug: 10-redis-and-caching
part: 3
tags: [rust, redis, caching, cache-invalidation, distributed-lock]
versions: "Rust 1.101, redis 1.8, SQLx 0.9"
status: draft
updated: 2026-12-31
---

# Квиз: 10 · Redis и кэш

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что происходит при промахе в схеме «кэш сбоку»?

- A) возвращается ошибка
- B) данные берут из базы и кладут в кэш
- C) Redis сам идёт в базу
- D) запрос повторяется

<details>
<summary>Ответ</summary>


**B.** Этим занимается программа. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зачем `set_ex` вместо `set`?

<details>
<summary>Ответ</summary>


Чтобы запись исчезла сама. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что сначала: изменить базу или удалить ключ?

<details>
<summary>Ответ</summary>


Изменить и зафиксировать базу. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Для чего версия в имени ключа?

<details>
<summary>Ответ</summary>


Новый формат данных не столкнётся со старыми копиями. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Когда кэш не нужен?

<details>
<summary>Ответ</summary>


Запрос быстрый или данные меняются чаще, чем читаются. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Что экономит `pipe()`?

<details>
<summary>Ответ</summary>


Обмены по сети. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем случайная добавка к сроку жизни?

<details>
<summary>Ответ</summary>


Чтобы ключи не истекали одновременно. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Redis не отвечает. Что показать пользователю?

<details>
<summary>Ответ</summary>


Обычную страницу с данными из базы. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Почему замок в Redis не защищает деньги?

<details>
<summary>Ответ</summary>


Срок может истечь, пока владелец замер, и работу начнёт второй. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Чем опасен `BLPOP` на общем соединении?

<details>
<summary>Ответ</summary>


Остановит команды всех остальных задач. → [Экспертная теория](expert.ru.md)


</details>
