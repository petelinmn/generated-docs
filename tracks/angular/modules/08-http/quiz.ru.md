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
updated: 2026-12-07
---

# Квиз: 08 · HTTP

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Два подписчика на один `http.get`:

- A) Второй получит кэш
- B) Два запроса
- C) Один запрос
- D) Ошибка

<details><summary>Ответ</summary>

**B.** Без разделения.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Сервер ответил 404. Что получит подписчик?

- A) `complete` без значения
- B) `next` с `null`
- C) `error` с `HttpErrorResponse`
- D) `next` с телом

<details><summary>Ответ</summary>

**C.** Не-2xx — ошибка.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Как получить код ответа и заголовки?

- A) `responseType: 'text'`
- B) `observe: 'body'`
- C) `withXhr()`
- D) `observe: 'response'`

<details><summary>Ответ</summary>

**D.** Полный ответ.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 Interceptors `[A, B]`, ответ проходит:

- A) B, затем A
- B) A, затем B
- C) Только A
- D) Параллельно

<details><summary>Ответ</summary>

**A.** Стек в обратную сторону.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Токен добавляют ко всем URL. Проблема:

- A) Нет проблемы
- B) Утечка на чужие серверы
- C) Запрос не уйдёт
- D) Ошибка типов

<details><summary>Ответ</summary>

**B.** Проверяйте адрес.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Какой запрос безопасно повторять?

- A) Списание денег
- B) Любой
- C) `GET`
- D) `POST`, создающий заказ

<details><summary>Ответ</summary>

**C.** Идемпотентный.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🔴 Параметр ресурса сменился, пока шёл запрос:

- A) Оба доходят
- B) Новый ждёт в очереди
- C) Новый игнорируется
- D) Старый отменяется

<details><summary>Ответ</summary>

**D.** Как `switchMap`.
→ [Экспертная теория](expert.ru.md)

</details>

## 8. 🔴 Для чего не подходит `httpResource`?

- A) Создание заказа
- B) Список по фильтру
- C) Карточка по `id`
- D) Поиск

<details><summary>Ответ</summary>

**A.** Он для чтения.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Что проверяет `backend.verify()`?

- A) Порядок
- B) Что не осталось необработанных запросов
- C) Типы ответов
- D) Заголовки

<details><summary>Ответ</summary>

**B.** Ловит лишние запросы.
→ [Экспертная теория](expert.ru.md)

</details>
