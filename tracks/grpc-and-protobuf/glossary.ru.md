---
title: "Словарь: gRPC и Protocol Buffers"
lang: ru
track: grpc-and-protobuf
kind: track
doc: glossary
slug: grpc-and-protobuf
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Словарь: gRPC и Protocol Buffers

🌐 **Русский** · [English](glossary.en.md)

## RPC

<!-- match: =RPC -->

Удалённый вызов процедуры: вызов функции на другой машине, который выглядит как обычный вызов. [Подробнее](modules/01-rpc-and-grpc-intro/basics.ru.md)

## Stub

<!-- match: stub, stubs -->

Сгенерированный клиентский объект, методы которого отправляют вызовы на сервер. [Подробнее](modules/01-rpc-and-grpc-intro/advanced.ru.md)

## Номер поля

<!-- match: номер поля, номера полей, номеров полей, номером поля, field number, field numbers -->

Число, которое идентифицирует поле protobuf в бинарных данных; после публикации не меняется. [Подробнее](modules/02-protobuf-basics/advanced.ru.md)

## Стриминг

<!-- match: стриминг, стриминга, стримингом, потоковый вызов, потоковые вызовы -->

Передача нескольких сообщений в одном вызове: от сервера, от клиента или в обе стороны. [Подробнее](modules/04-streaming/basics.ru.md)

## Deadline

<!-- match: deadline, дедлайн, дедлайна, дедлайны -->

Крайний срок вызова: после него результат не нужен, а вызов завершается с DeadlineExceeded. [Подробнее](modules/05-errors-and-deadlines/basics.ru.md)

## Trailers

<!-- match: trailers -->

Метаданные, которые приходят в конце ответа вместе со статусом вызова. [Подробнее](modules/07-metadata-and-interceptors/basics.ru.md)

## Перехватчик

<!-- match: перехватчик, перехватчика, перехватчики, перехватчиков -->

Обёртка вокруг вызова на клиенте или сервере для журналов, авторизации и метрик. [Подробнее](modules/07-metadata-and-interceptors/basics.ru.md)

## Hedging

<!-- match: hedging -->

Отправка запасной копии запроса, не дожидаясь отказа первой. [Подробнее](modules/09-retries-and-resilience/advanced.ru.md)

## Varint

<!-- match: varint -->

Целое переменной длины: по 7 бит в байте, старший бит означает продолжение. [Подробнее](modules/11-wire-format/basics.ru.md)

## FieldMask

<!-- match: FieldMask -->

Список путей полей, которые нужно изменить при частичном обновлении. [Подробнее](modules/14-api-design/advanced.ru.md)
