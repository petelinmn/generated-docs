---
title: "Словарь терминов: Data engineering"
lang: ru
track: data-engineering
kind: track
doc: glossary
slug: data-engineering
tags: [data-engineering, glossary]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Словарь терминов: Data engineering

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Конвейер данных

<!-- match: конвейер данных, конвейера данных, конвейеры данных -->

Регулярный процесс, который забирает данные из источников, преобразует и складывает для использования. [Подробнее](modules/01-data-pipelines/basics.ru.md)

## ETL и ELT

<!-- match: =ETL, =ELT -->

Преобразование данных до загрузки в хранилище (ETL) или после, внутри него (ELT). [Подробнее](modules/01-data-pipelines/basics.ru.md)

## Идемпотентность

<!-- match: идемпотентность, идемпотентности, идемпотентная, идемпотентной -->

Повторное выполнение операции не меняет результат. [Подробнее](modules/01-data-pipelines/basics.ru.md)

## Parquet

<!-- match: =Parquet -->

Двоичный колоночный формат файлов со схемой и статистикой. [Подробнее](modules/02-file-formats/basics.ru.md)

## Avro

<!-- match: =Avro -->

Двоичный строчный формат со схемой, частый в потоках событий. [Подробнее](modules/02-file-formats/basics.ru.md)

## Таблица фактов

<!-- match: таблица фактов, таблицы фактов, таблицу фактов -->

Таблица событий с числами: продажи, платежи. [Подробнее](modules/03-data-warehouse-modeling/basics.ru.md)

## SCD

<!-- match: =SCD -->

Правило хранения изменений медленно меняющихся измерений. [Подробнее](modules/03-data-warehouse-modeling/basics.ru.md)

## CDC

<!-- match: =CDC -->

Получение всех изменений из журнала базы данных. [Подробнее](modules/04-loading-strategies/basics.ru.md)

## Водяной знак

<!-- match: водяной знак, водяного знака, водяные знаки, водяным знаком -->

Отметка, до какого места данные уже загружены или обработаны. [Подробнее](modules/04-loading-strategies/basics.ru.md)

## Backfill

<!-- match: ~backfill -->

Загрузка или пересчёт прошлых периодов. [Подробнее](modules/04-loading-strategies/basics.ru.md)

## DAG

<!-- match: =DAG -->

Граф задач с зависимостями без циклов. [Подробнее](modules/05-orchestration/basics.ru.md)

## Оркестратор

<!-- match: оркестратор, оркестратора, оркестратору, оркестратором -->

Система, которая запускает задачи по расписанию в порядке зависимостей. [Подробнее](modules/05-orchestration/basics.ru.md)

## Lineage

<!-- match: ~lineage, происхождение данных -->

Из каких данных получена каждая таблица. [Подробнее](modules/06-transformations-with-dbt/basics.ru.md)

## Shuffle

<!-- match: ~shuffle -->

Перераспределение строк между машинами по ключу. [Подробнее](modules/07-distributed-processing/basics.ru.md)

## Перекос данных

<!-- match: перекос данных, перекоса данных, перекос -->

Несколько частей данных намного больше остальных. [Подробнее](modules/07-distributed-processing/basics.ru.md)

## Окно

<!-- match: окна по времени, временное окно, переворачивающееся окно -->

Отрезок времени, по которому считают итог в потоке. [Подробнее](modules/08-stream-processing/basics.ru.md)

## Lakehouse

<!-- match: ~lakehouse -->

Озеро данных с таблицами и транзакциями поверх файлов. [Подробнее](modules/09-data-lake-and-lakehouse/basics.ru.md)

## Компакция

<!-- match: компакция, компакции, компакцию -->

Объединение мелких файлов в крупные. [Подробнее](modules/09-data-lake-and-lakehouse/basics.ru.md)

## Контракт данных

<!-- match: контракт данных, контракта данных -->

Договорённость поставщика и потребителя о схеме и гарантиях. [Подробнее](modules/10-data-quality/basics.ru.md)

## Псевдонимизация

<!-- match: псевдонимизация, псевдонимизации, псевдонимизированные -->

Замена идентификатора устойчивым кодом. [Подробнее](modules/11-governance-and-cost/basics.ru.md)
