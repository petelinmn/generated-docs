---
title: "Квиз: 07 · Потоки и пул потоков"
lang: ru
track: dotnet-internals
kind: module
doc: quiz
slug: 07-threads-and-thread-pool
part: 2
tags: [dotnet, clr, threads, thread-pool, concurrency, locks]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Квиз: 07 · Потоки и пул потоков

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Где выполняется код, переданный в `Task.Run`?

- A) в новом потоке
- B) в потоке пула
- C) в главном потоке
- D) в ядре системы

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Процессор загружен на 5%, ответы по 10 секунд, потоков всё больше. Что это?

- A) утечка памяти
- B) голодание пула
- C) медленный процессор
- D) нормальная работа

<details>
<summary>Ответ</summary>


**B.** Потоки заняты ожиданием. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Сколько потоков пул создаёт сразу, без задержек?

<details>
<summary>Ответ</summary>


До минимума, по умолчанию равного числу ядер. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Почему `count++` из двух потоков теряет прибавления?

<details>
<summary>Ответ</summary>


Это чтение, сложение и запись; потоки могут прочитать одно и то же значение. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Нужно подождать ответ базы. Что взять?

- A) `Task.Run(() => db.Load())`
- B) `db.LoadAsync().Result`
- C) `await db.LoadAsync()`
- D) `new Thread(db.Load)`

<details>
<summary>Ответ</summary>


**C.** Поток на время ожидания свободен. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Один поток берёт A, затем B, другой — B, затем A. Чем исправить?

- A) `volatile`
- B) одинаковым порядком
- C) большим пулом
- D) `Thread.Sleep`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Чем `dotnet-stack` поможет при зависании?

<details>
<summary>Ответ</summary>


Покажет, где стоит каждый поток: два потока в `EnterScope` — взаимная блокировка, десятки в `Wait` — голодание. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Данные покупателя лежат в `[ThreadStatic]`. Что случится после `await`?

- A) ничего
- B) код может продолжить другой поток, и данных там нет
- C) данные удвоятся
- D) исключение

<details>
<summary>Ответ</summary>


**B.** Хуже того, там могут быть данные другого покупателя. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Почему порядок задач в пуле не совпадает с порядком запуска?

<details>
<summary>Ответ</summary>


Своя очередь разбирается с конца, дела крадут, потоков несколько. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 `while (!_stop) {}` не останавливается в Release. Что поможет?

- A) `volatile` или `CancellationToken`
- B) `GC.Collect`
- C) `Task.Run`
- D) больше потоков

<details>
<summary>Ответ</summary>


**A.** → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Может ли `volatile int count; count++` заменить `lock`?

<details>
<summary>Ответ</summary>


Нет. Каждое чтение свежее, но три шага остаются раздельными. Нужен `Interlocked.Increment`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Метод в потоке `LongRunning` сделал `await`. Где он продолжится?

- A) в том же потоке
- B) обычно в пуле
- C) в главном
- D) нигде

<details>
<summary>Ответ</summary>


**B.** Отдельный поток закончился на первом ожидании. → [Экспертная теория](expert.ru.md)


</details>
