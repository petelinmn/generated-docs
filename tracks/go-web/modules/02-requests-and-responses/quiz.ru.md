---
title: "Квиз: 02 · Запросы и ответы"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 02-requests-and-responses
part: 1
tags: [golang, net-http, json, multipart, validation]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Квиз: 02 · Запросы и ответы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Как прочитать `?limit=5`?

- A) `r.PathValue("limit")`
- B) `r.URL.Query().Get("limit")`
- C) `r.Header.Get("limit")`
- D) `r.Body`

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Декодер получил `{}` для структуры с полем `quantity`. Что будет?

- A) ошибка
- B) поле останется нулевым
- C) паника
- D) ответ 422 сам

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Что читает `PostFormValue`?

- A) строку запроса
- B) только тело формы
- C) заголовки
- D) JSON

<details>
<summary>Ответ</summary>


**B.** → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Код для «создано»:

<details>
<summary>Ответ</summary>


201. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Как ограничить тело запроса?

- A) `ParseMultipartForm`
- B) `http.MaxBytesReader`
- C) `MaxHeaderBytes`
- D) `ReadHeaderTimeout`

<details>
<summary>Ответ</summary>


**B.** → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что делает `DisallowUnknownFields`?

<details>
<summary>Ответ</summary>


Делает лишний ключ в JSON ошибкой. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Зачем `Flush` в потоковом ответе?

<details>
<summary>Ответ</summary>


Отправить накопленные данные клиенту, не дожидаясь конца обработчика. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 `json.Marshal` `nil`-среза даёт:

- A) `[]`
- B) `null`
- C) ошибку
- D) ничего

<details>
<summary>Ответ</summary>


**B.** → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Число `9007199254740993` в `map[string]any`:

<details>
<summary>Ответ</summary>


Станет `float64` и потеряет точность. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Ошибка `Encode` после `WriteHeader(200)`:

<details>
<summary>Ответ</summary>


Клиент уже получил 200; изменить статус нельзя. → [Экспертная теория](expert.ru.md)


</details>
