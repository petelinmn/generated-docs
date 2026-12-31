---
title: "Словарь терминов: Веб-сервисы на Go"
lang: ru
track: go-web
kind: track
doc: glossary
slug: go-web
tags: [go-web, glossary]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Веб-сервисы на Go

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## http.Handler

<!-- match: `http.Handler`, `Handler`, `HandlerFunc` -->

Интерфейс с методом `ServeHTTP`: основа всего HTTP в Go. [Подробнее](modules/01-net-http/basics.ru.md)

## ServeMux

<!-- match: `ServeMux` -->

Стандартный маршрутизатор Go: выбирает обработчик по методу, хосту и пути. [Подробнее](modules/01-net-http/basics.ru.md)

## Graceful shutdown

<!-- match: корректная остановка, плавная остановка, `Shutdown` -->

Остановка сервера, при которой текущие запросы доводятся до конца. [Подробнее](modules/01-net-http/advanced.ru.md)

## multipart

<!-- match: multipart, `multipart/form-data` -->

Формат тела запроса из нескольких частей: поля формы и файлы. [Подробнее](modules/02-requests-and-responses/basics.ru.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

Стандартный формат ошибки HTTP API (RFC 9457). [Подробнее](modules/02-requests-and-responses/advanced.ru.md)

## Middleware

<!-- match: middleware -->

Функция, оборачивающая обработчик и выполняющая общую работу до и после него. [Подробнее](modules/03-middleware/basics.ru.md)

## CSRF

<!-- match: CSRF -->

Подделка запроса: чужой сайт отправляет запрос от имени пользователя с его cookie. [Подробнее](modules/03-middleware/advanced.ru.md)

## CORS

<!-- match: CORS -->

Правила браузера, разрешающие странице читать ответы с другого источника. [Подробнее](modules/03-middleware/advanced.ru.md)

## Маршрутизатор

<!-- match: маршрутизатор, маршрутизатора, маршрутизаторы, маршрутизатором -->

Обработчик, выбирающий другой обработчик по методу и пути. [Подробнее](modules/04-routers-and-frameworks/basics.ru.md)

## JWT

<!-- match: JWT -->

Подписанный токен с утверждениями о пользователе в формате JSON. [Подробнее](modules/06-authentication/basics.ru.md)

## bcrypt

<!-- match: bcrypt -->

Намеренно медленная функция хэширования паролей с солью. [Подробнее](modules/06-authentication/basics.ru.md)
