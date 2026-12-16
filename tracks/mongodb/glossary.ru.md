---
title: "Словарь: MongoDB"
lang: ru
track: mongodb
kind: track
doc: glossary
slug: mongodb
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Словарь: MongoDB

🌐 **Русский** · [English](glossary.en.md)

## BSON

<!-- match: =BSON -->

Двоичный формат документов MongoDB: JSON с дополнительными типами, такими как дата, ObjectId и Decimal128. [Подробнее](modules/01-document-model/basics.ru.md)

## ObjectId

<!-- match: =ObjectId -->

12-байтовый идентификатор документа по умолчанию; начинается с времени создания. [Подробнее](modules/01-document-model/basics.ru.md)

## Встраивание и ссылки

<!-- match: embedding, встраивание, встраивания, встраиванием -->

Два способа моделировать связь: вложить данные в документ или хранить идентификатор другого документа. [Подробнее](modules/04-data-modeling/basics.ru.md)

## Правило ESR

<!-- match: =ESR -->

Порядок полей составного индекса: равенство, сортировка, диапазон (Equality, Sort, Range). [Подробнее](modules/05-indexes/advanced.ru.md)

## Multikey-индекс

<!-- match: multikey -->

Индекс по полю-массиву: на каждый элемент приходится своя запись. [Подробнее](modules/05-indexes/basics.ru.md)

## Aggregation pipeline

<!-- match: aggregation pipeline, конвейер агрегации, конвейеры агрегации, конвейера агрегации -->

Цепочка стадий обработки документов на сервере: фильтрация, группировка, соединение. [Подробнее](modules/06-aggregation/basics.ru.md)

## Write concern

<!-- match: write concern -->

Сколько узлов должны подтвердить запись, прежде чем она считается успешной. [Подробнее](modules/08-transactions-and-consistency/basics.ru.md)

## Read concern

<!-- match: read concern -->

Насколько подтверждёнными должны быть данные, которые возвращает чтение. [Подробнее](modules/08-transactions-and-consistency/advanced.ru.md)

## Replica set

<!-- match: replica set, replica sets -->

Группа серверов MongoDB с одними данными: primary принимает записи, secondary повторяют их. [Подробнее](modules/09-replication/basics.ru.md)

## Oplog

<!-- match: oplog -->

Журнал операций replica set, по которому secondary повторяют изменения primary. [Подробнее](modules/09-replication/basics.ru.md)

## Change stream

<!-- match: change stream, change streams -->

Подписка на изменения коллекции, базы или кластера. [Подробнее](modules/11-change-streams/basics.ru.md)

## Resume token

<!-- match: resume token -->

Метка позиции в change stream, с которой можно продолжить после перерыва. [Подробнее](modules/11-change-streams/advanced.ru.md)

## Ключ шардирования

<!-- match: ключ шардирования, ключа шардирования, ключом шардирования, ключу шардирования, shard key -->

Поле или поля, по значениям которых документы распределяются между шардами. [Подробнее](modules/12-sharding/basics.ru.md)

## mongos

<!-- match: mongos -->

Маршрутизатор шардированного кластера, через который работает приложение. [Подробнее](modules/12-sharding/basics.ru.md)

## WiredTiger

<!-- match: WiredTiger -->

Движок хранения MongoDB по умолчанию: кэш, журнал, сжатие, MVCC. [Подробнее](modules/13-storage-engine/basics.ru.md)
