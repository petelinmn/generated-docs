---
title: "Квиз: развёртывание Blazor"
lang: ru
track: blazor
kind: module
doc: quiz
slug: 19-deployment
part: 3
tags: [blazor, deployment, docker, reverse-proxy, websocket, data-protection, health-checks]
versions: ".NET 11, Docker 29, nginx 1.29"
status: draft
updated: 2026-12-14
---

# Квиз: развёртывание Blazor

🌐 **Русский** · [English](quiz.en.md)

> 🟢 [базовая](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md)

## 1. 🟢 Что получается после публикации standalone WebAssembly?

<details><summary>Ответ</summary>

Статические файлы. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какой порт слушает образ `aspnet:11.0`?

<details><summary>Ответ</summary>

8080. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 В каком окружении приложение работает по умолчанию?

<details><summary>Ответ</summary>

`Production`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Где разместить Blazor Web App с серверным режимом? A. CDN B. Там, где работает процесс ASP.NET Core C. Только в браузере

<details><summary>Ответ</summary>

B. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 Страница в контейнере не интерактивна, `blazor.web.js` отвечает 404. Возможная причина?

<details><summary>Ответ</summary>

Restore выполнен без `.razor`; нужен `RequiresAspNetWebAssets`. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Почему `Host $host` в nginx может сломать приложение на нестандартном порту?

<details><summary>Ответ</summary>

Порт теряется в адресах. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Что нужно для двух экземпляров? (несколько) A. Sticky sessions B. Общие ключи C. Разные имена приложений

<details><summary>Ответ</summary>

A и B. Имя приложения для ключей должно совпадать. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🔴 Чем отличается readiness от liveness?

<details><summary>Ответ</summary>

Readiness управляет трафиком, liveness — перезапуском. → [Экспертная теория](expert.ru.md)

</details>

## 9. 🔴 Почему клиент постоянно переподключается за прокси?

<details><summary>Ответ</summary>

Таймаут прокси короче интервала keep-alive. → [Экспертная теория](expert.ru.md)

</details>

## 10. 🔴 Что должен делать статический сервер на `/orders/5`?

<details><summary>Ответ</summary>

Отдать `index.html`. → [Экспертная теория](expert.ru.md)

</details>
