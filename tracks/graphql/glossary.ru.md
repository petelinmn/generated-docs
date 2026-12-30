---
title: "Словарь терминов: GraphQL"
lang: ru
track: graphql
kind: track
doc: glossary
slug: graphql
tags: [graphql, glossary]
versions: "graphql-js 17"
status: draft
updated: 2026-12-30
---

# Словарь терминов: GraphQL

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Схема GraphQL

<!-- match: схема, схемы, схему, схеме, схемой -->

Типизированное описание того, что можно запросить и изменить через API. [Подробнее](modules/01-graphql-basics/basics.ru.md)

## Интроспекция

<!-- match: интроспекция, интроспекции, интроспекцию -->

Запрос самой схемы средствами GraphQL. [Подробнее](modules/01-graphql-basics/basics.ru.md)

## Interface

<!-- match: ~interface, interface-тип -->

Набор полей, который обязаны иметь реализующие типы. [Подробнее](modules/02-schema-and-types/basics.ru.md)

## Union

<!-- match: ~union -->

Тип «один из перечисленных», без общих полей. [Подробнее](modules/02-schema-and-types/basics.ru.md)

## Мутация

<!-- match: мутация, мутации, мутацию, мутацией, мутаций -->

Операция GraphQL, изменяющая данные. [Подробнее](modules/03-queries-and-mutations/basics.ru.md)

## Фрагмент

<!-- match: фрагмент, фрагменты, фрагментов -->

Именованный набор полей, подставляемый в запрос. [Подробнее](modules/03-queries-and-mutations/basics.ru.md)

## Резолвер

<!-- match: резолвер, резолвера, резолверы, резолверов, резолвере -->

Функция на сервере, добывающая значение поля. [Подробнее](modules/04-resolvers/basics.ru.md)

## N+1

<!-- match: =N+1 -->

Один запрос за списком и ещё по запросу на каждый элемент. [Подробнее](modules/05-n-plus-one-and-dataloader/basics.ru.md)

## DataLoader

<!-- match: =DataLoader -->

Библиотека, объединяющая загрузки по ключам в пакет и кеширующая их на время запроса. [Подробнее](modules/05-n-plus-one-and-dataloader/basics.ru.md)

## Курсор

<!-- match: курсор, курсора, курсоры, курсором -->

Непрозрачная метка позиции в списке. [Подробнее](modules/06-pagination-and-schema-design/basics.ru.md)

## Persisted query

<!-- match: persisted query, persisted queries -->

Запрос, который сервер знает по хешу. [Подробнее](modules/09-caching-and-performance/basics.ru.md)

## Федерация

<!-- match: федерация, федерации, федерацию -->

Сборка одной схемы из схем нескольких сервисов. [Подробнее](modules/10-federation-and-evolution/basics.ru.md)
