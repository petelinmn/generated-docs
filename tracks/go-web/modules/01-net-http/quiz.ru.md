---
title: "Квиз: 01 · net/http изнутри"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 01-net-http
part: 1
tags: [golang, net-http, servemux, handler, http-server]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Квиз: 01 · net/http изнутри

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что нужно, чтобы тип был обработчиком?

- A) метод `ServeHTTP`
- B) метод `Handle`
- C) поле `Handler`
- D) регистрация в `DefaultServeMux`

<details>
<summary>Ответ</summary>


**A.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Зарегистрированы `GET /p/{id}` и `GET /p/new`. Запрос `GET /p/new` попадёт в:

- A) тот, что объявлен раньше
- B) `/p/new`
- C) `/p/{id}`
- D) панику

<details>
<summary>Ответ</summary>


**B.** Конкретный шаблон выигрывает. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `POST` на путь, где есть только `GET`:

- A) 404
- B) 405 и заголовок `Allow`
- C) 200
- D) 500

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как прочитать `{id}`?

- A) `r.URL.Query().Get("id")`
- B) `r.PathValue("id")`
- C) `r.Form["id"]`
- D) `mux.Vars(r)`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Что совпадает с шаблоном `/{$}`?

- A) все пути
- B) только `/`
- C) пути с `$`
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 `/items/{id}` и `/{kind}/latest` с одним методом:

- A) выиграет первый
- B) паника при регистрации
- C) выиграет второй
- D) оба выполнятся

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Что вернёт `ListenAndServe` после `Shutdown`?

- A) `nil`
- B) `http.ErrServerClosed`
- C) `context.Canceled`
- D) ничего, блокируется

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `w.Header().Set` после записи тела:

<details>
<summary>Ответ</summary>


Не подействует: заголовки уже отправлены. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Паника внутри обработчика:

- A) процесс завершится
- B) соединение оборвётся, сервер продолжит работу
- C) клиент получит 500 с телом
- D) паника игнорируется

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Паника в горутине, запущенной обработчиком:

<details>
<summary>Ответ</summary>


Уронит весь процесс: восстановление сервера действует только в горутине обработчика. → [Экспертная теория](expert.ru.md)


</details>
