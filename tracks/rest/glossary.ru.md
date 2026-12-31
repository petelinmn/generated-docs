---
title: "Словарь терминов: REST API"
lang: ru
track: rest
kind: track
doc: glossary
slug: rest
tags: [rest, glossary]
versions: "HTTP semantics (RFC 9110)"
status: draft
updated: 2026-12-31
---

# Словарь терминов: REST API

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение.

## Безопасный метод

<!-- match: безопасный метод, безопасные методы, безопасного метода -->

Метод, который по смыслу только читает и не просит менять состояние. [Подробнее](modules/01-http-basics/advanced.ru.md)

## Идемпотентность

<!-- match: идемпотентность, идемпотентности, идемпотентный, идемпотентные, идемпотентен, идемпотентна -->

Свойство операции: повтор даёт тот же эффект на сервере, что и один вызов. [Подробнее](modules/01-http-basics/advanced.ru.md)

## Код статуса

<!-- match: код статуса, кода статуса, коды статуса, кодов статуса -->

Трёхзначное число в ответе HTTP, сообщающее результат запроса. [Подробнее](modules/01-http-basics/basics.ru.md)

## Ресурс

<!-- match: =Ресурс -->

Всё, что API называет адресом: товар, заказ, коллекция, отмена. [Подробнее](modules/03-resource-modeling/basics.ru.md)

## Отсутствие состояния

<!-- match: отсутствие состояния, отсутствия состояния -->

Сервер не хранит состояние сеанса: запрос содержит всё нужное для обработки. [Подробнее](modules/02-rest-constraints/basics.ru.md)

## ETag

<!-- match: `ETag`, ETag -->

Метка версии представления для проверки кэша и защиты от потерянных обновлений. [Подробнее](modules/02-rest-constraints/basics.ru.md)

## Условный запрос

<!-- match: условный запрос, условным запросом, условные запросы, условных запросов -->

Запрос с условием (`If-None-Match`, `If-Match`), который выполняется только при его соблюдении. [Подробнее](modules/02-rest-constraints/expert.ru.md)

## HATEOAS

<!-- match: HATEOAS -->

Клиент узнаёт доступные действия из ссылок в ответах сервера. [Подробнее](modules/02-rest-constraints/basics.ru.md)

## JSON Merge Patch

<!-- match: Merge Patch, JSON Merge Patch -->

Формат `PATCH`, где присланные поля заменяют прежние, а `null` удаляет поле. [Подробнее](modules/04-methods-and-status-codes/basics.ru.md)

## Согласование содержимого

<!-- match: согласование содержимого, согласования содержимого, согласованием содержимого -->

Выбор представления ресурса по заголовкам `Accept-*`. [Подробнее](modules/05-representations/basics.ru.md)

## Problem Details

<!-- match: Problem Details, `application/problem+json` -->

Стандартный формат тела ошибки HTTP API (RFC 9457). [Подробнее](modules/06-errors/basics.ru.md)
