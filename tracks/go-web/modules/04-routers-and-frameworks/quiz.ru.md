---
title: "Квиз: 04 · chi, Gin и Echo"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 04-routers-and-frameworks
part: 1
tags: [golang, chi, gin, echo, routing]
versions: "Go 1.27; chi 5.5; Gin 1.13; Echo 5.5"
status: draft
updated: 2026-12-31
---

# Квиз: 04 · chi, Gin и Echo

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой интерфейс реализуют все четыре варианта?

<details>
<summary>Ответ</summary>


`http.Handler`. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Где сигнатура обработчика стандартная?

- A) Gin
- B) Echo
- C) chi
- D) нигде

<details>
<summary>Ответ</summary>


**C.** → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 `DELETE` на маршрут `GET` в `ServeMux`:

<details>
<summary>Ответ</summary>


405. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Как в Echo вернуть ошибку клиенту?

<details>
<summary>Ответ</summary>


Вернуть `error` из обработчика. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟡 Как подключить готовый `http.Handler` в Gin?

<details>
<summary>Ответ</summary>


`gin.WrapH`. → [Продвинутая теория](advanced.ru.md)


</details>

## 6. 🟡 Что включает `HandleMethodNotAllowed`?

<details>
<summary>Ответ</summary>


Ответ 405. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Как проверить, что переезд не изменил поведение?

<details>
<summary>Ответ</summary>


Табличный тест метод-путь-статус. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🔴 Почему нельзя использовать `gin.Context` в горутине после ответа?

<details>
<summary>Ответ</summary>


Объект из пула переиспользуется. → [Экспертная теория](expert.ru.md)


</details>

## 9. 🔴 Чем опасен `ClientIP` по умолчанию?

<details>
<summary>Ответ</summary>


Доверяет всем прокси. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Что делает `ServeMux` при конфликте шаблонов?

<details>
<summary>Ответ</summary>


Паникует при регистрации. → [Экспертная теория](expert.ru.md)


</details>
