---
title: "Словарь: Oracle Database"
lang: ru
track: oracle
kind: track
doc: glossary
slug: oracle
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Словарь: Oracle Database

🌐 **Русский** · [English](glossary.en.md)

## Экземпляр

<!-- match: экземпляр, экземпляра, экземпляре, экземпляром, ~instance -->

Память SGA и фоновые процессы, работающие с файлами базы. [Подробнее](modules/01-architecture/basics.ru.md)

## PDB

<!-- match: PDB, pluggable database -->

Подключаемая база внутри контейнерной (CDB): свои пользователи, объекты и словарь. [Подробнее](modules/01-architecture/basics.ru.md)

## SGA

<!-- match: SGA, system global area -->

Общая память экземпляра: кэш блоков, Shared Pool, буфер redo. [Подробнее](modules/01-architecture/advanced.ru.md)

## PGA

<!-- match: PGA, program global area -->

Личная память серверного процесса: сортировки, хеш-таблицы, состояние сеанса. [Подробнее](modules/01-architecture/advanced.ru.md)

## Shared Pool

<!-- match: Shared Pool -->

Часть SGA с разобранными запросами, планами и кэшем словаря. [Подробнее](modules/01-architecture/expert.ru.md)

## High water mark

<!-- match: high water mark -->

Граница, до которой сегмент когда-либо заполнялся; полное сканирование читает до неё. [Подробнее](modules/01-architecture/expert.ru.md)

## Табличное пространство

<!-- match: табличное пространство, табличного пространства, табличном пространстве, ~tablespace -->

Логическое хранилище из файлов данных, в котором лежат сегменты. [Подробнее](modules/01-architecture/basics.ru.md)

## ROWID

<!-- match: ROWID -->

Физический адрес строки: файл, блок, позиция в блоке. [Подробнее](modules/01-architecture/basics.ru.md)

## Последовательность

<!-- match: последовательность, последовательности, ~sequence -->

Объект, выдающий уникальные номера; не откатывается и допускает пропуски. [Подробнее](modules/02-tables-and-data-types/advanced.ru.md)

## Undo

<!-- match: undo -->

Прежние значения изменённых данных: для отката и согласованного чтения. [Подробнее](modules/03-transactions-and-undo/expert.ru.md)

## SCN

<!-- match: SCN, system change number -->

Монотонный номер, упорядочивающий изменения и задающий снимок запроса. [Подробнее](modules/03-transactions-and-undo/expert.ru.md)

## Write skew

<!-- match: write skew -->

Две транзакции читают общие данные и меняют разные строки, вместе нарушая правило. [Подробнее](modules/03-transactions-and-undo/expert.ru.md)
