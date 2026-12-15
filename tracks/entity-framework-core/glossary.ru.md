---
title: "Словарь терминов: Entity Framework Core"
lang: ru
track: entity-framework-core
kind: track
doc: glossary
slug: entity-framework-core
tags: [ef-core, orm, glossary]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Словарь терминов: Entity Framework Core

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## ORM

<!-- match: ORM, объектно-реляционное отображение, объектно-реляционного отображения -->

Библиотека, которая связывает объекты программы со строками таблиц: строит SQL и собирает объекты из результата. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## DbContext

<!-- match: DbContext, DbContext-а, контекст базы данных -->

Центральный класс EF Core: сеанс работы с базой, единица работы; выполняет запросы, отслеживает изменения и сохраняет их. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## DbSet

<!-- match: DbSet -->

Вход в запросы к одному типу сущности и таблица в модели; имя таблицы по умолчанию берётся из имени свойства. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## Сущность

<!-- match: сущность, сущности, сущностей, сущностью, entity, entities -->

Класс, который EF Core отображает на таблицу; его экземпляр соответствует строке. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## Провайдер

<!-- match: провайдер, провайдера, провайдеры, провайдеров, provider -->

Пакет, который подключает EF Core к конкретной СУБД (SQLite, PostgreSQL, SQL Server) и генерирует её диалект SQL. [Подробнее](modules/01-orm-and-dbcontext/basics.ru.md)

## Единица работы

<!-- match: единица работы, единицу работы, единицы работы, unit of work -->

Набор операций, которые выполняются как одно целое: изменения копятся и сохраняются одной транзакцией. [Подробнее](modules/01-orm-and-dbcontext/advanced.ru.md)

## Пулинг контекстов

<!-- match: пулинг контекстов, пулинг DbContext, пул контекстов, context pooling, DbContext pooling -->

Повторное использование экземпляров `DbContext`: после освобождения состояние сбрасывается, и объект возвращается в пул. [Подробнее](modules/01-orm-and-dbcontext/advanced.ru.md)
