---
title: "Квиз: 07 · Контракт и OpenAPI"
lang: ru
track: go-web
kind: module
doc: quiz
slug: 07-openapi
part: 2
tags: [go, openapi, api-design, code-generation, versioning]
versions: "Go 1.27, oapi-codegen 2.9, OpenAPI 3.0.3"
status: draft
updated: 2026-12-31
---

# Квиз: 07 · Контракт и OpenAPI

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 В контракт добавили операцию, код создали заново, обработчик не написали. Что будет?

- A) сервер ответит 404
- B) сервер ответит 501
- C) программа не соберётся
- D) операция вернёт пустой ответ

<details>
<summary>Ответ</summary>


**C.** Тип не реализует интерфейс сервера. → [Базовая теория](basics.ru.md)


</details>

## 2. 🟢 Что в этом подходе источник правды?

<details>
<summary>Ответ</summary>


Файл спецификации. → [Базовая теория](basics.ru.md)


</details>

## 3. 🟢 Почему `Origin` — указатель?

<details>
<summary>Ответ</summary>


Поле необязательное: `nil` означает, что его не прислали. → [Базовая теория](basics.ru.md)


</details>

## 4. 🟢 Откуда берётся имя метода `ListTeas`?

<details>
<summary>Ответ</summary>


Из `operationId`. → [Базовая теория](basics.ru.md)


</details>

## 5. 🟢 Можно ли исправить опечатку в `api.gen.go`?

<details>
<summary>Ответ</summary>


Нет: следующая генерация её вернёт. Менять YAML. → [Базовая теория](basics.ru.md)


</details>

## 6. 🟡 В YAML стоит `minimum: 1`, а сервер принял `-5`. Почему?

<details>
<summary>Ответ</summary>


Генератор не проверяет ограничения; нужна middleware. → [Продвинутая теория](advanced.ru.md)


</details>

## 7. 🟡 Какое изменение ломает старых клиентов: новое обязательное поле в запросе или в ответе?

<details>
<summary>Ответ</summary>


В запросе: старый клиент его не отправит. → [Продвинутая теория](advanced.ru.md)


</details>

## 8. 🟡 Как поймать забытую генерацию в CI?

<details>
<summary>Ответ</summary>


`go generate` и `git diff --exit-code`. → [Продвинутая теория](advanced.ru.md)


</details>

## 9. 🔴 `Tea` через `allOf` включает `NewTea` с `additionalProperties: false`. Чем это опасно?

<details>
<summary>Ответ</summary>


Строгая проверка отклонит поле `id`: первая схема его не знает. → [Экспертная теория](expert.ru.md)


</details>

## 10. 🔴 Как строгому обработчику узнать пользователя?

<details>
<summary>Ответ</summary>


Из `context`, куда его положила middleware. → [Экспертная теория](expert.ru.md)


</details>
