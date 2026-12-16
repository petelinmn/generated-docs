---
title: "Квиз: стриминг"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 04-streaming
part: 1
tags: [grpc, streaming, async-streams, backpressure, cancellation]
status: draft
updated: 2026-12-16
---

# Квиз: стриминг

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Как объявить серверный поток?

- A) `async returns`
- B) `returns (stream T)`
- C) `stream rpc`
- D) `returns (repeated T)`

<details><summary>Ответ</summary>

**B.** Ключевое слово перед типом ответа.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что напечатала сумма 1+2+3+4?

- A) Четыре ответа
- B) Ничего
- C) `sum = 10`
- D) `1 2 3 4`

<details><summary>Ответ</summary>

**C.** Клиентский поток даёт один ответ.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Что сообщает серверу конец запросов?

- A) Закрытие канала
- B) Пустое сообщение
- C) Deadline
- D) `CompleteAsync`

<details><summary>Ответ</summary>

**D.** Половинное закрытие.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Чем реализован серверный поток в Python?

- A) Генератором
- B) Списком в ответе
- C) Колбэком
- D) Потоком ОС на сообщение

<details><summary>Ответ</summary>

**A.** `yield`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Сколько записей одновременно можно в один поток .NET?

- A) По числу ядер
- B) Одну
- C) Сколько угодно
- D) Две

<details><summary>Ответ</summary>

**B.** Иначе исключение.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что ограничивает deadline в потоке?

- A) Только первое сообщение
- B) Только подключение
- C) Весь вызов
- D) Одно сообщение

<details><summary>Ответ</summary>

**C.** Он один на вызов.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как сообщить об ошибке одного элемента, не обрывая поток?

- A) Статус вызова
- B) Закрыть канал
- C) Новый `.proto`
- D) Поле в сообщении ответа

<details><summary>Ответ</summary>

**D.** Статус завершает всё.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Сохраняется ли порядок сообщений?

- A) Да, в пределах направления
- B) Нет
- C) Только в unary
- D) Только с TLS

<details><summary>Ответ</summary>

**A.** Свойство stream HTTP/2.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что происходит, если получатель не читает?

- A) Сервер перезапускается
- B) Отправитель приостанавливается flow control
- C) Сообщения молча теряются
- D) Окно растёт бесконечно

<details><summary>Ответ</summary>

**B.** Обратное давление.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Что с балансировкой долгого потока?

- A) Балансируется по полю
- B) Прокси делит поток пополам
- C) Он остаётся на одном сервере
- D) Каждое сообщение идёт на новый

<details><summary>Ответ</summary>

**C.** Выбор делается в начале.
→ [Экспертная](expert.ru.md)

</details>
