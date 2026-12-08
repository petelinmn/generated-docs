---
title: "Квиз: 12 · HTTP-сервисы"
lang: ru
track: golang
kind: module
doc: quiz
slug: 12-http-services
part: 2
tags: [golang, http, rest-api, middleware, graceful-shutdown]
versions: "Go 1.27; net/http"
status: draft
updated: 2026-12-08
---

# Квиз: 12 · HTTP-сервисы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Шаблон `"GET /users/{id}"`, запрос `DELETE /users/1`:

- A) 500
- B) 405
- C) 404
- D) 200

<details><summary>Ответ</summary>

**B.** Путь есть, метод не тот.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Получить параметр `{id}`:

- A) `r.Param["id"]`
- B) `mux.Vars(r)`
- C) `r.PathValue("id")`
- D) `r.Query("id")`

<details><summary>Ответ</summary>

**C.** Это стандартный метод.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `w.WriteHeader(201)` после `w.Write(...)`:

- A) Изменит на 201
- B) Паникует
- C) Отправит второй ответ
- D) Не изменит статус

<details><summary>Ответ</summary>

**D.** Статус 200 уже отправлен.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 `http.DefaultClient` и таймаут:

- A) Не задан
- B) 30 секунд
- C) 1 минута
- D) Зависит от ОС и всегда мал

<details><summary>Ответ</summary>

**A.** Задавайте свой.
→ [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 `chain(mux, A, B)`: запрос проходит:

- A) Только A
- B) A, затем B, затем mux
- C) B, A, mux
- D) mux, A, B

<details><summary>Ответ</summary>

**B.** Первый — внешний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Во время `Shutdown` активный запрос:

- A) Получает 503
- B) Перезапускается
- C) Дорабатывает
- D) Обрывается сразу

<details><summary>Ответ</summary>

**C.** Ожидание ограничено контекстом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 `Serve` после `Shutdown` возвращает:

- A) `nil`
- B) `io.EOF`
- C) `context.Canceled`
- D) `http.ErrServerClosed`

<details><summary>Ответ</summary>

**D.** Это ожидаемая «ошибка».
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Клиент отключился. Обработчик:

- A) Узнает по `r.Context().Done()`
- B) Убивается принудительно
- C) Получит панику
- D) Не может узнать

<details><summary>Ответ</summary>

**A.** Отмена кооперативна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🔴 Ограничить размер тела запроса:

- A) `io.ReadAll`
- B) `http.MaxBytesReader`
- C) `Server.WriteTimeout`
- D) `r.ContentLength = 100`

<details><summary>Ответ</summary>

**B.** Заголовку длины доверять нельзя.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Два обработчика обращаются к общему `map`:

- A) Безопасно при `GET` и `POST`
- B) `ServeMux` защищает
- C) Нужна синхронизация
- D) Сервер сериализует запросы

<details><summary>Ответ</summary>

**C.** Запросы идут параллельно.
→ [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Импорт `net/http/pprof` и `DefaultServeMux` в публичном сервере:

- A) Ничего не делает
- B) Ускоряет сервер
- C) Не компилируется
- D) Открывает отладочные адреса наружу

<details><summary>Ответ</summary>

**D.** Пакет регистрирует маршруты сам.
→ [Экспертная теория](expert.ru.md)

</details>
