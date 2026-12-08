---
title: "Квиз: 08 · HTTP"
lang: ru
track: angular
kind: module
doc: quiz
slug: 08-http
part: 2
tags: [angular, http, interceptors]
versions: "Angular 22.3; TypeScript 6.0; RxJS 7.8"
status: draft
updated: 2026-12-08
---

# Квиз: 08 · HTTP

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 `http.post(url, body);` без `subscribe`:

- A) Ошибка
- B) Запрос не уйдёт
- C) Уйдёт
- D) Уйдёт позже

<details><summary>Ответ</summary>

**B.** Холодный `Observable`.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Два подписчика на один `http.get`:

- A) Ошибка
- B) Второй получит кэш
- C) Два запроса
- D) Один запрос

<details><summary>Ответ</summary>

**C.** Без разделения.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Сервер ответил 404. Что получит подписчик?

- A) `next` с телом
- B) `complete` без значения
- C) `next` с `null`
- D) `error` с `HttpErrorResponse`

<details><summary>Ответ</summary>

**D.** Не-2xx — ошибка.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как получить код ответа и заголовки?

- A) `observe: 'response'`
- B) `responseType: 'text'`
- C) `observe: 'body'`
- D) `withXhr()`

<details><summary>Ответ</summary>

**A.** Полный ответ.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Interceptors `[A, B]`, ответ проходит:

- A) Параллельно
- B) B, затем A
- C) A, затем B
- D) Только A

<details><summary>Ответ</summary>

**B.** Стек в обратную сторону.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Токен добавляют ко всем URL. Проблема:

- A) Ошибка типов
- B) Нет проблемы
- C) Утечка на чужие серверы
- D) Запрос не уйдёт

<details><summary>Ответ</summary>

**C.** Проверяйте адрес.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какой запрос безопасно повторять?

- A) `POST`, создающий заказ
- B) Списание денег
- C) Любой
- D) `GET`

<details><summary>Ответ</summary>

**D.** Идемпотентный.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Параметр ресурса сменился, пока шёл запрос:

- A) Старый отменяется
- B) Оба доходят
- C) Новый ждёт в очереди
- D) Новый игнорируется

<details><summary>Ответ</summary>

**A.** Как `switchMap`.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Для чего не подходит `httpResource`?

- A) Поиск
- B) Создание заказа
- C) Список по фильтру
- D) Карточка по `id`

<details><summary>Ответ</summary>

**B.** Он для чтения.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что проверяет `backend.verify()`?

- A) Заголовки
- B) Порядок
- C) Что не осталось необработанных запросов
- D) Типы ответов

<details><summary>Ответ</summary>

**C.** Ловит лишние запросы.
→ [Экспертная теория](expert.ru.md)

</details>
