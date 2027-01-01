---
title: "Квиз: 02 · gRPC"
lang: ru
track: go-microservices
kind: module
doc: quiz
slug: 02-grpc
part: 1
tags: [go, microservices, grpc, protobuf, deadline]
versions: "Go 1.27"
status: draft
updated: 2027-01-01
---

# Квиз: 02 · gRPC

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что первично в gRPC?

- A) код сервера
- B) файл `.proto`
- C) код клиента
- D) база данных

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 На складе 3 пачки, просят 9. Какой код?

- A) `Internal`
- B) `NotFound`
- C) `FailedPrecondition`
- D) `OK`

<details>
<summary>Ответ</summary>


**C.** Запрос верный, но сейчас выполнить нельзя. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Когда `grpc.NewClient` открывает соединение?

<details>
<summary>Ответ</summary>


При первом вызове, а не при создании. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Сервер вернул `errors.New("sold out")`. Какой код у клиента?

- A) `Unknown`
- B) `Internal`
- C) `NotFound`
- D) `Aborted`

<details>
<summary>Ответ</summary>


**A.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Вызов закончился `DeadlineExceeded`. Можно ли просто повторить `Reserve`?

<details>
<summary>Ответ</summary>


Только если сервер узнаёт повтор по номеру заказа: первый вызов мог выполниться. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 Паника в обработчике gRPC без перехватчика. Что будет?

- A) клиент получит `Internal`
- B) упадёт весь процесс
- C) вызов повторится
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Клиент закрыл подписку `Watch`. Что обязан сделать сервер?

<details>
<summary>Ответ</summary>


Заметить `stream.Context().Done()` и выйти из метода. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Где проверять права для потоковых методов?

<details>
<summary>Ответ</summary>


В `StreamServerInterceptor`: обычный перехватчик на них не срабатывает. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🟡 Заказы вызывают склад с `context.Background()`. Что потеряно?

- A) адрес
- B) оставшееся время покупателя и отмена
- C) тип ошибки
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 10. 🔴 Добавили вторую копию склада, она простаивает. Почему?

<details>
<summary>Ответ</summary>


Клиент держит одно соединение с первой. Нужны `round_robin` с адресами всех копий или прокси, который делит вызовы. → [Экспертная теория](expert.ru.md)


</details>

## 11. 🔴 В журнале `too_many_pings`. Причина?

- A) много запросов
- B) клиент проверяет соединение чаще, чем разрешает сервер
- C) атака
- D) переполнение очереди

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 12. 🔴 Как вызвать тот же сервис из браузера?

<details>
<summary>Ответ</summary>


Через gRPC-Web, шлюз HTTP → gRPC или обработчики Connect. → [Экспертная теория](expert.ru.md)


</details>
