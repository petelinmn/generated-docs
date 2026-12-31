---
title: "Словарь терминов: SQLAlchemy"
lang: ru
track: sqlalchemy
kind: track
doc: glossary
slug: sqlalchemy
tags: [sqlalchemy, glossary]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Словарь терминов: SQLAlchemy

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Engine SQLAlchemy

<!-- match: Engine, `Engine`, `create_engine` -->

Объект, представляющий базу: адрес, диалект и пул соединений. [Подробнее](modules/01-engine-and-connections/basics.ru.md)

## Пул соединений

<!-- match: пул соединений, пула соединений, пуле соединений -->

Набор открытых соединений, переиспользуемых вместо создания новых. [Подробнее](modules/01-engine-and-connections/basics.ru.md)

## Диалект SQLAlchemy

<!-- match: диалект, диалекта, диалектом -->

Слой, учитывающий особенности конкретной СУБД и драйвера. [Подробнее](modules/01-engine-and-connections/basics.ru.md)

## Savepoint

<!-- match: savepoint, `begin_nested` -->

Точка внутри транзакции, до которой можно откатить часть изменений. [Подробнее](modules/01-engine-and-connections/advanced.ru.md)

## SQLAlchemy Core

<!-- match: SQLAlchemy Core, `MetaData` -->

Нижний слой SQLAlchemy: таблицы и SQL-выражения без объектов предметной области. [Подробнее](modules/02-core-queries/basics.ru.md)

## Связанный параметр

<!-- match: связанный параметр, связанные параметры, связанными параметрами -->

Значение запроса, передаваемое отдельно от текста SQL. [Подробнее](modules/02-core-queries/expert.ru.md)

## ORM SQLAlchemy

<!-- match: `DeclarativeBase`, `Mapped`, `mapped_column` -->

Декларативное отображение классов на таблицы в SQLAlchemy. [Подробнее](modules/03-orm-mapping/basics.ru.md)

## Session

<!-- match: `Session` -->

Объект, отслеживающий изменения объектов и записывающий их в базу одной транзакцией. [Подробнее](modules/03-orm-mapping/basics.ru.md)

## relationship

<!-- match: `relationship`, `back_populates` -->

Объявление связи между объектами моделей. [Подробнее](modules/03-orm-mapping/basics.ru.md)

## Unit of work

<!-- match: unit of work, единица работы, единицы работы -->

Накопление изменений объектов и согласованная запись их в базу. [Подробнее](modules/04-session/basics.ru.md)

## Identity map

<!-- match: identity map -->

Словарь сессии «первичный ключ → объект»: одна строка — один объект. [Подробнее](modules/04-session/basics.ru.md)

## Flush

<!-- match: `flush` -->

Отправка накопленных изменений в базу без фиксации транзакции. [Подробнее](modules/04-session/basics.ru.md)

## Внешний ключ (ORM)

<!-- match: внешний ключ, внешнего ключа, внешние ключи, внешних ключей -->

Столбец со значением первичного ключа другой таблицы. [Подробнее](modules/05-relationships/basics.ru.md)

## Каскад (ORM)

<!-- match: каскад, каскады, каскада, каскадов -->

Правило, что происходит со связанными объектами при действии над родителем. [Подробнее](modules/05-relationships/basics.ru.md)

## N+1 запрос

<!-- match: N+1 -->

Один запрос за списком и ещё по запросу на каждый элемент. [Подробнее](modules/06-loading-strategies/basics.ru.md)

## Ленивая загрузка

<!-- match: ленивая загрузка, ленивой загрузки, ленивую загрузку -->

Чтение связанных объектов только при первом обращении. [Подробнее](modules/06-loading-strategies/basics.ru.md)

## Жадная загрузка

<!-- match: жадная загрузка, жадной загрузки, жадную загрузку -->

Чтение связанных объектов вместе с основными. [Подробнее](modules/06-loading-strategies/basics.ru.md)
