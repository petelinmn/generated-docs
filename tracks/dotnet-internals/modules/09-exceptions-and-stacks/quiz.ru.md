---
title: "Квиз: 09 · Исключения и стек"
lang: ru
track: dotnet-internals
kind: module
doc: quiz
slug: 09-exceptions-and-stacks
part: 3
tags: [dotnet, clr, exceptions, stack-trace, crash]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# Квиз: 09 · Исключения и стек

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В каком порядке выполнятся `finally` внутреннего метода, фильтр `when` и `catch` внешнего?

- A) `finally`, `when`, `catch`
- B) `when`, `finally`, `catch`
- C) `catch`, `when`, `finally`
- D) `when`, `catch`, `finally`

<details>
<summary>Ответ</summary>


**B.** Сначала поиск, потом раскрутка. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что теряет `throw error;`?

- A) тип
- B) сообщение
- C) исходное место в трассе
- D) ничего

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Бесконечная рекурсия внутри `try/catch`. Что будет?

<details>
<summary>Ответ</summary>


Процесс завершится: переполнение стека не ловится. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Покупатель ввёл буквы вместо числа. Чем проверить?

- A) `int.Parse` и `catch`
- B) `int.TryParse`
- C) `Convert.ToInt32`
- D) `(int)text`

<details>
<summary>Ответ</summary>


**B.** Неверный ввод — обычный исход. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Почему в трассе нет номеров строк?

<details>
<summary>Ответ</summary>


Рядом нет файла `.pdb`. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Из чего складывается цена исключения?

- A) из размера сообщения
- B) из глубины стека и поиска обработчика
- C) из числа `try` в программе
- D) из размера кучи

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 `await Task.WhenAll(a, b)`: обе упали. Что в `catch`?

<details>
<summary>Ответ</summary>


Первое исключение; оба — в свойстве `Exception` задачи `WhenAll`. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Счётчик исключений показывает 3000 в секунду, ошибок в журнале нет. Что это?

<details>
<summary>Ответ</summary>


Их ловят и прячут. Найти место поможет `FirstChanceException` или трасса. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Как бросить исключение из другого потока с его трассой?

- A) `throw error;`
- B) `ExceptionDispatchInfo.Capture(error).Throw()`
- C) `new Exception(error.Message)`
- D) `Thread.Abort`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Задача упала, её никто не ждал. Что с процессом?

- A) завершится сразу
- B) продолжит работу
- C) завершится при сборке мусора
- D) зависнет

<details>
<summary>Ответ</summary>


**B.** Возможно событие `UnobservedTaskException`. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 Контейнер завершился с кодом 139. Где искать?

<details>
<summary>Ответ</summary>


Ошибка доступа к памяти: родная библиотека, `unsafe`, неверный P/Invoke. Обычное исключение дало бы 134. → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Почему `try` в цикле почти ничего не стоит?

<details>
<summary>Ответ</summary>


Области `try` описаны в таблице рядом с кодом; на обычном пути её не читают. → [Экспертная теория](expert.ru.md)


</details>
