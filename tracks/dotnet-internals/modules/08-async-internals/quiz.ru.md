---
title: "Квиз: 08 · Устройство async"
lang: ru
track: dotnet-internals
kind: module
doc: quiz
slug: 08-async-internals
part: 2
tags: [dotnet, clr, async-await, task, value-task, execution-context]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Квиз: 08 · Устройство async

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В каком потоке выполняются строки `async`-метода до первого `await`?

- A) в новом
- B) в потоке вызвавшего
- C) в потоке пула
- D) в главном

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что делает `await`, если задача уже готова?

- A) останавливает метод
- B) идёт дальше без остановки
- C) создаёт поток
- D) бросает исключение

<details>
<summary>Ответ</summary>


**B.** Для этого проверяется `IsCompleted`. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Где переменные метода, пока он ждёт?

<details>
<summary>Ответ</summary>


В полях автомата, который при остановке перенесён в кучу. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 `Task t = SaveAsync();` — и больше ничего. Сохранение упало. Что увидит программа?

<details>
<summary>Ответ</summary>


Ничего: исключение осталось в задаче. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему `return LoadAsync();` внутри `using` — ошибка?

<details>
<summary>Ответ</summary>


Метод вернётся сразу, и ресурс закроется до окончания загрузки. Нужно `return await`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Когда автомат попадает в кучу?

- A) при вызове
- B) при первой настоящей остановке
- C) при завершении
- D) никогда

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что нельзя делать с `ValueTask`?

- A) ждать через `await`
- B) ждать дважды
- C) возвращать из метода
- D) превращать в `Task`

<details>
<summary>Ответ</summary>


**B.** Источник мог уже обслуживать другую операцию. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Дочерний метод изменил `AsyncLocal`. Что увидит родитель после `await`?

- A) новое значение
- B) прежнее
- C) `null`
- D) исключение

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Кнопка окна вызывает `LoadAsync().Result`, программа зависла. Почему?

<details>
<summary>Ответ</summary>


Продолжению нужен поток окна, а он ждёт результата. → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Что изменится в вашем C#-коде при runtime async?

- A) вместо `Task` — другой тип
- B) ничего
- C) пропадёт `await`
- D) нельзя `try/catch`

<details>
<summary>Ответ</summary>


**B.** Меняется то, что создаёт компилятор. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 `SetResult` вызван под `lock`, и программа иногда зависает. Почему?

<details>
<summary>Ответ</summary>


Продолжение выполняется внутри `SetResult`, под той же блокировкой. Нужен `RunContinuationsAsynchronously`. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Какие члены нужны типу, чтобы его можно было ждать?

- A) наследование от `Task`
- B) `GetAwaiter()` с `IsCompleted`, `GetResult()` и `OnCompleted`
- C) интерфейс `IAwaitable`
- D) атрибут

<details>
<summary>Ответ</summary>


**B.** `GetAwaiter` может быть методом расширения. → [Экспертная теория](expert.ru.md)


</details>
