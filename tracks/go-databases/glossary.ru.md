---
title: "Словарь терминов: Базы данных на Go"
lang: ru
track: go-databases
kind: track
doc: glossary
slug: go-databases
tags: [go-databases, glossary]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Базы данных на Go

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## database/sql

<!-- match: `database/sql`, `sql.DB` -->

Стандартный интерфейс Go к реляционным базам с пулом соединений. [Подробнее](modules/01-database-sql/basics.ru.md)

## Драйвер базы

<!-- match: драйвер, драйвера, драйверы -->

Пакет, реализующий протокол конкретной базы данных. [Подробнее](modules/01-database-sql/basics.ru.md)

## SQL-инъекция

<!-- match: инъекция, инъекции, инъекцию -->

Атака, при которой данные пользователя становятся частью SQL-запроса. [Подробнее](modules/01-database-sql/advanced.ru.md)

## pgx

<!-- match: pgx, `pgx` -->

Драйвер и набор инструментов PostgreSQL для Go. [Подробнее](modules/02-pgx/basics.ru.md)

## COPY

<!-- match: `COPY`, `CopyFrom` -->

Протокол PostgreSQL для массовой загрузки и выгрузки данных. [Подробнее](modules/02-pgx/advanced.ru.md)

## Пул соединений

<!-- match: пул соединений, пула соединений, пул, пула -->

Набор открытых соединений, переиспользуемых разными запросами. [Подробнее](modules/03-pool-and-context/basics.ru.md)

## pgxpool

<!-- match: `pgxpool`, `pgxpool.Pool` -->

Пул соединений из состава pgx. [Подробнее](modules/03-pool-and-context/basics.ru.md)
