---
title: "Квиз: ошибки и дедлайны"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 05-errors-and-deadlines
part: 1
tags: [grpc, status-codes, deadline, cancellation, error-handling]
status: draft
updated: 2026-12-16
---

# Квиз: ошибки и дедлайны

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что получил клиент на `crash`?

- A) `Unknown`
- B) `Internal` с текстом исключения
- C) `OK`
- D) `NotFound`

<details><summary>Ответ</summary>

**A.** Текст исключения скрыт.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что вернул пустой `name`?

- A) `Unimplemented`
- B) `InvalidArgument`
- C) `Unavailable`
- D) `Cancelled`

<details><summary>Ответ</summary>

**B.** Брошено явно.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Какой код при истёкшем сроке?

- A) `ResourceExhausted`
- B) `Unknown`
- C) `DeadlineExceeded`
- D) `Aborted`

<details><summary>Ответ</summary>

**C.** Отдельный код.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Что узнал сервер при истечении?

- A) Ничего
- B) Перезапустился
- C) Получил `OK`
- D) Получил отмену

<details><summary>Ответ</summary>

**D.** Токен отмены сработал.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что взять для отсутствующего объекта?

- A) `NotFound`
- B) `InvalidArgument`
- C) `Unknown`
- D) `Unimplemented`

<details><summary>Ответ</summary>

**A.** Смысл кода.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Что передать нижестоящему вызову?

- A) Только имя метода
- B) Deadline и токен отмены
- C) Новый больший deadline
- D) Ничего

<details><summary>Ответ</summary>

**B.** Иначе работа продолжается зря.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Как передать список ошибок полей?

- A) Несколько статусов
- B) Только строкой
- C) `google.rpc.Status` с `BadRequest`
- D) HTTP 400

<details><summary>Ответ</summary>

**C.** Расширенная модель.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Можно ли повторять после `DeadlineExceeded`?

- A) Всегда
- B) Никогда
- C) Только чтения больших объёмов
- D) Только идемпотентные операции

<details><summary>Ответ</summary>

**D.** Результат неизвестен.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Что передаётся по сети как срок?

- A) Длительность `grpc-timeout`
- B) Абсолютное локальное время
- C) Номер версии
- D) Ничего

<details><summary>Ответ</summary>

**A.** Часы сторон не сравниваются.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Чем опасен `EnableDetailedErrors`?

- A) Ломает protobuf
- B) Раскрывает внутренности клиенту
- C) Отключает deadline
- D) Меняет коды на `OK`

<details><summary>Ответ</summary>

**B.** Только для разработки.
→ [Экспертная](expert.ru.md)

</details>
