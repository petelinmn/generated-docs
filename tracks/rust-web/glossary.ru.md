---
title: "Словарь терминов: Rust: веб-сервисы"
lang: ru
track: rust-web
kind: track
doc: glossary
slug: rust-web
tags: [rust-web, glossary]
versions: "Rust 1.101, axum 0.8, Tower 0.5"
status: draft
updated: 2026-12-31
---

# Словарь терминов: Rust: веб-сервисы

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## hyper

<!-- match: hyper -->

Библиотека Rust, реализующая протокол HTTP. [Подробнее](modules/01-axum-hyper-tower/basics.ru.md)

## Сервис Tower

<!-- match: сервис Tower, `Service` -->

Трейт «принять запрос и асинхронно вернуть ответ». [Подробнее](modules/01-axum-hyper-tower/basics.ru.md)

## Обработчик

<!-- match: обработчик, обработчика, обработчики, обработчиков, обработчиком -->

Асинхронная функция, отвечающая на запрос маршрута. [Подробнее](modules/01-axum-hyper-tower/basics.ru.md)

## Извлекатель

<!-- match: извлекатель, извлекателя, извлекатели, извлекателей, извлекателем -->

Тип аргумента обработчика, получающий значение из запроса. [Подробнее](modules/02-extractors-and-responses/basics.ru.md)

## Отказ извлекателя

<!-- match: отказ извлекателя, отказы извлекателей, `Rejection` -->

Ответ, который клиент получает, когда извлекатель не смог разобрать запрос. [Подробнее](modules/02-extractors-and-responses/basics.ru.md)

## Десериализация

<!-- match: десериализация, десериализации, десериализацию -->

Превращение текста или байтов в значение типа. [Подробнее](modules/02-extractors-and-responses/basics.ru.md)

## Middleware

<!-- match: middleware -->

Код вокруг обработчика, видящий запрос и ответ. [Подробнее](modules/03-middleware/basics.ru.md)

## Расширения запроса

<!-- match: расширения запроса, расширениях запроса, расширений запроса -->

Хранилище значений, сопровождающих запрос внутри сервера. [Подробнее](modules/03-middleware/basics.ru.md)

## Состояние приложения

<!-- match: состояние приложения, состояния приложения, `State`, `with_state` -->

Значение с общими зависимостями, копию которого получает каждый обработчик axum. [Подробнее](modules/04-state-and-configuration/basics.ru.md)

## FromRef

<!-- match: `FromRef` -->

Трейт axum: позволяет извлечь часть состояния вместо целого. [Подробнее](modules/04-state-and-configuration/advanced.ru.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

Стандартный формат ответа об ошибке в JSON, RFC 9457. [Подробнее](modules/05-errors-and-validation/expert.ru.md)

## Разбирай, а не проверяй

<!-- match: разбирай, а не проверяй -->

Подход: превращать вход в тип, неспособный хранить неверное значение. [Подробнее](modules/05-errors-and-validation/advanced.ru.md)

## Argon2

<!-- match: Argon2, `Argon2` -->

Медленный хеш для паролей, требующий много памяти. [Подробнее](modules/06-authentication/basics.ru.md)

## JWT

<!-- match: JWT -->

Подписанная запись о пользователе с ограниченным сроком, проверяемая без базы. [Подробнее](modules/06-authentication/advanced.ru.md)

## CORS

<!-- match: CORS, `CorsLayer` -->

Правила, по которым браузер разрешает странице читать ответы другого адреса. [Подробнее](modules/06-authentication/advanced.ru.md)
