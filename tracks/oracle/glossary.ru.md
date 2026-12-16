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

## Partition pruning

<!-- match: partition pruning, отсечение секций, отсечения секций -->

Чтение только тех секций, которые подходят под условие по ключу секционирования. [Подробнее](modules/08-partitioning/basics.ru.md)

## Redo log

<!-- match: redo log, redo-журнал, redo-журналы, redo-журналов -->

Журнал изменений, который пишется раньше самих данных и нужен для восстановления. [Подробнее](modules/09-redo-and-recovery/basics.ru.md)

## Контрольная точка

<!-- match: контрольная точка, контрольной точки, контрольную точку, ~checkpoint -->

Отметка, до которой изменённые блоки уже записаны на диск. [Подробнее](modules/09-redo-and-recovery/advanced.ru.md)

## Событие ожидания

<!-- match: wait event, событие ожидания, событий ожидания, ожидания сеанса -->

Именованная причина, по которой сеанс не работает на CPU: чтение блока, блокировка, запись redo. [Подробнее](modules/10-performance-diagnostics/basics.ru.md)

## AWR

<!-- match: AWR, ASH -->

Снимки статистики (AWR) и ежесекундные выборки активных сеансов (ASH); требуют лицензии Diagnostics Pack. [Подробнее](modules/10-performance-diagnostics/advanced.ru.md)

## RMAN

<!-- match: =RMAN -->

Recovery Manager — штатное средство физического копирования и восстановления базы. [Подробнее](modules/11-backup-and-rman/basics.ru.md)

## Data Pump

<!-- match: Data Pump, `expdp`, `impdp` -->

Логическая выгрузка и загрузка объектов и данных на стороне сервера. [Подробнее](modules/11-backup-and-rman/expert.ru.md)

## Standby

<!-- match: ~standby, standby-база, standby-базы -->

Резервная база, которая получает и применяет redo основной. [Подробнее](modules/12-data-guard/basics.ru.md)

## RAC

<!-- match: =RAC, Real Application Clusters -->

Несколько экземпляров на разных серверах, работающих с одной базой. [Подробнее](modules/13-rac-and-availability/basics.ru.md)

## VPD

<!-- match: =VPD, Virtual Private Database -->

Политика, с которой база сама добавляет условие доступа к запросу. [Подробнее](modules/14-security/advanced.ru.md)
