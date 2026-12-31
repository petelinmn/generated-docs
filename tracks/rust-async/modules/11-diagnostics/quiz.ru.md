---
title: "Квиз: 11 · Диагностика и производительность"
lang: ru
track: rust-async
kind: module
doc: quiz
slug: 11-diagnostics
part: 3
tags: [rust, tokio, tracing, debugging, performance]
versions: "Rust 1.101, Tokio 1.55, tracing 0.1"
status: draft
updated: 2026-12-31
---

# Квиз: 11 · Диагностика и производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Все запросы разом замедлились, процессор почти свободен. Что вероятнее?

- A) утечка памяти
- B) блокирующий вызов в асинхронном коде
- C) мало оперативной памяти
- D) забытый `await`

<details>
<summary>Ответ</summary>


**B.** Поток стоит в системном вызове, и остальные задачи не опрашиваются. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что связывает записи одного заказа?

<details>
<summary>Ответ</summary>


Спан с полем `id`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Зачем `skip(card)`?

<details>
<summary>Ответ</summary>


Чтобы номер карты не попал в журнал. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как сторожевая задача замечает блокировку?

<details>
<summary>Ответ</summary>


Её таймер срабатывает с опозданием. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему блокировка на восьми потоках видна редко?

<details>
<summary>Ответ</summary>


Остальные потоки продолжают работу, пока не заняты все. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Две задачи берут замки A и B в разном порядке. Чем это грозит?

<details>
<summary>Ответ</summary>


Взаимной блокировкой. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Какой показатель выдаёт утечку задач?

<details>
<summary>Ответ</summary>


`num_alive_tasks`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Что нужно для `tokio-console`, кроме крейта?

<details>
<summary>Ответ</summary>


Сборка с `--cfg tokio_unstable`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 Поможет ли бюджет Tokio при долгом вычислении?

<details>
<summary>Ответ</summary>


Нет: он учитывает операции Tokio, а не вычисления. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Покажет ли профилировщик процессора ожидание сети?

<details>
<summary>Ответ</summary>


Нет. → [Экспертная теория](expert.ru.md)


</details>
