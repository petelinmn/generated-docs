---
title: "Квиз: метаданные и перехватчики"
lang: ru
track: grpc-and-protobuf
kind: module
doc: quiz
slug: 07-metadata-and-interceptors
part: 2
tags: [grpc, metadata, interceptors, logging, tracing]
status: draft
updated: 2026-12-16
---

# Квиз: метаданные и перехватчики

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, затем откройте ответ. Значок показывает уровень: 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Когда приходят trailers?

- A) Вместо ответа
- B) Только при ошибке
- C) После сообщений, со статусом
- D) До запроса

<details><summary>Ответ</summary>

**C.** Конец вызова.
→ [Базовая](basics.ru.md)

</details>

## 2. 🟢 Что напечатал сервер на втором вызове?

- A) `req-2 ... OK`
- B) Ничего
- C) `req-1`
- D) `req-2 ... InvalidArgument`

<details><summary>Ответ</summary>

**D.** Перехватчик видит ошибку.
→ [Базовая](basics.ru.md)

</details>

## 3. 🟢 Где добавлен `x-request-id`?

- A) В клиентском перехватчике
- B) В методе сервиса
- C) В `.proto`
- D) В Kestrel

<details><summary>Ответ</summary>

**A.** Код вызова не меняется.
→ [Базовая](basics.ru.md)

</details>

## 4. 🟢 Как читать метаданные на сервере C#?

- A) `context.Body`
- B) `context.RequestHeaders`
- C) `request.Headers`
- D) `HttpRequest.Form`

<details><summary>Ответ</summary>

**B.** Свойство `ServerCallContext`.
→ [Базовая](basics.ru.md)

</details>

## 5. 🟡 Что с стримами при переопределении только unary?

- A) Ошибка компиляции
- B) Отключаются
- C) Не перехватываются
- D) Перехватываются так же

<details><summary>Ответ</summary>

**C.** Отдельные методы.
→ [Продвинутая](advanced.ru.md)

</details>

## 6. 🟡 Суффикс бинарного ключа?

- A) `-raw`
- B) `-b64`
- C) `-bytes`
- D) `-bin`

<details><summary>Ответ</summary>

**D.** Правило протокола.
→ [Продвинутая](advanced.ru.md)

</details>

## 7. 🟡 Какой префикс нельзя использовать?

- A) `grpc-`
- B) `x-`
- C) `app-`
- D) `my-`

<details><summary>Ответ</summary>

**A.** Зарезервирован.
→ [Продвинутая](advanced.ru.md)

</details>

## 8. 🟡 Что возвращает `with_call` в Python?

- A) Новый stub
- B) Ответ и объект вызова
- C) Только статус
- D) Канал

<details><summary>Ответ</summary>

**B.** Чтобы прочитать метаданные.
→ [Продвинутая](advanced.ru.md)

</details>

## 9. 🔴 Первый зарегистрированный перехватчик…

- A) Выполняется последним на входе
- B) Заменяет остальные
- C) Внешний
- D) Внутренний

<details><summary>Ответ</summary>

**C.** Порядок регистрации.
→ [Экспертная](expert.ru.md)

</details>

## 10. 🔴 Почему нельзя дописать заголовок после отправки сообщения?

- A) Запрещён TLS
- B) Нет места в enum
- C) Так требует JSON
- D) Заголовки уже ушли

<details><summary>Ответ</summary>

**D.** Они идут первыми.
→ [Экспертная](expert.ru.md)

</details>
