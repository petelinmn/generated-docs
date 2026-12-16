---
title: "Словарь: PL/SQL"
lang: ru
track: plsql
kind: track
doc: glossary
slug: plsql
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Словарь: PL/SQL

🌐 **Русский** · [English](glossary.en.md)

## Анонимный блок

<!-- match: анонимный блок, анонимного блока, анонимном блоке, анонимный, ~anonymous block -->

Блок PL/SQL без имени, не сохраняемый в базе. [Подробнее](modules/01-language-basics/basics.ru.md)

## %TYPE

<!-- match: `%TYPE`, `%ROWTYPE` -->

Объявление переменной по типу столбца (`%TYPE`) или строки таблицы (`%ROWTYPE`). [Подробнее](modules/02-sql-in-plsql/basics.ru.md)

## NO_DATA_FOUND

<!-- match: NO_DATA_FOUND -->

Исключение: `SELECT INTO` не нашёл строк. [Подробнее](modules/02-sql-in-plsql/basics.ru.md)

## Курсор

<!-- match: курсор, курсора, курсоры, курсоров, курсором, курсоре, ~cursor -->

Указатель на результат запроса; неявный создаёт Oracle, явный объявляет код. [Подробнее](modules/03-cursors/basics.ru.md)

## REF CURSOR

<!-- match: REF CURSOR, SYS_REFCURSOR -->

Переменная-ссылка на открытый курсор, позволяет вернуть результат вызывающему. [Подробнее](modules/03-cursors/advanced.ru.md)

## Переключение контекста

<!-- match: переключение контекста, переключения контекста, переключений контекста, ~context switch -->

Переход между SQL-движком и PL/SQL-движком; на каждой строке цикла это дорого. [Подробнее](modules/01-language-basics/expert.ru.md)

## Связанная переменная

<!-- match: связанная переменная, связанные переменные, связанными переменными, связанную переменную, ~bind variable -->

Значение, передаваемое в SQL отдельно от текста: план переиспользуется, инъекция невозможна. [Подробнее](modules/02-sql-in-plsql/expert.ru.md)
