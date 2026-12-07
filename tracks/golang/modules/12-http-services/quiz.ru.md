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
updated: 2026-12-07
---

# Квиз: 12 · HTTP-сервисы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Получить параметр `{id}`:

- A) `mux.Vars(r)`
- B) `r.PathValue("id")`
- C) `r.Query("id")`
- D) `r.Param["id"]`

<details><summary>Ответ</summary>

**B.** Это стандартный метод.
→ [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `w.WriteHeader(201)` после `w.Write(...)`:

- A) Паникует
- B) Отправит второй ответ
- C) Не изменит статус
- D) Изменит на 201

<details><summary>Ответ</summary>

**C.** Статус 200 уже отправлен.
→ [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `http.DefaultClient` и таймаут:

- A) 30 секунд
- B) 1 минута
- C) Зависит от ОС и всегда мал
- D) Не задан

<details><summary>Ответ</summary>

**D.** Задавайте свой.
→ [Базовая теория](basics.ru.md)

</details>

## 4. 🟡 `chain(mux, A, B)`: запрос проходит:

- A) A, затем B, затем mux
- B) B, A, mux
- C) mux, A, B
- D) Только A

<details><summary>Ответ</summary>

**A.** Первый — внешний.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 5. 🟡 Во время `Shutdown` активный запрос:

- A) Перезапускается
- B) Дорабатывает
- C) Обрывается сразу
- D) Получает 503

<details><summary>Ответ</summary>

**B.** Ожидание ограничено контекстом.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 `Serve` после `Shutdown` возвращает:

- A) `io.EOF`
- B) `context.Canceled`
- C) `http.ErrServerClosed`
- D) `nil`

<details><summary>Ответ</summary>

**C.** Это ожидаемая «ошибка».
→ [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Клиент отключился. Обработчик:

- A) Убивается принудительно
- B) Получит панику
- C) Не может узнать
- D) Узнает по `r.Context().Done()`

<details><summary>Ответ</summary>

**D.** Отмена кооперативна.
→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Ограничить размер тела запроса:

- A) `http.MaxBytesReader`
- B) `Server.WriteTimeout`
- C) `r.ContentLength = 100`
- D) `io.ReadAll`

<details><summary>Ответ</summary>

**A.** Заголовку длины доверять нельзя.
→ [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Два обработчика обращаются к общему `map`:

- A) `ServeMux` защищает
- B) Нужна синхронизация
- C) Сервер сериализует запросы
- D) Безопасно при `GET` и `POST`

<details><summary>Ответ</summary>

**B.** Запросы идут параллельно.
→ [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Импорт `net/http/pprof` и `DefaultServeMux` в публичном сервере:

- A) Ускоряет сервер
- B) Не компилируется
- C) Открывает отладочные адреса наружу
- D) Ничего не делает

<details><summary>Ответ</summary>

**C.** Пакет регистрирует маршруты сам.
→ [Экспертная теория](expert.ru.md)

</details>
