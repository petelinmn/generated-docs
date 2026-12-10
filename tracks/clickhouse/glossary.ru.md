---
title: "Словарь терминов: ClickHouse"
lang: ru
track: clickhouse
kind: track
doc: glossary
slug: clickhouse
tags: [clickhouse, glossary]
versions: "ClickHouse 26.8 LTS"
status: draft
updated: 2026-12-10
---

# Словарь терминов: ClickHouse

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Колоночное хранение

<!-- match: колоночное хранение, колоночного хранения, колоночная СУБД, колоночные СУБД, колоночной, columnar, column-oriented -->

Данные хранятся по столбцам, а не по строкам: запрос читает только нужные столбцы и хорошо сжимает однотипные значения. [Подробнее](modules/01-clickhouse-basics/basics.ru.md)

## OLAP

<!-- match: =OLAP -->

Аналитическая обработка: редкие тяжёлые запросы по большим объёмам данных, в отличие от частых коротких транзакций (OLTP). [Подробнее](modules/01-clickhouse-basics/basics.ru.md)

## MergeTree

<!-- match: mergetree, `mergetree` -->

Основное семейство движков ClickHouse: данные пишутся неизменяемыми кусками, которые фоном сливаются. [Подробнее](modules/03-mergetree-and-primary-key/basics.ru.md)

## Кусок данных

<!-- match: кусок, куска, куски, кусков, куску, куском, куске, part, parts, data part -->

Неизменяемый набор файлов с данными одной вставки или слияния внутри партиции таблицы. [Подробнее](modules/03-mergetree-and-primary-key/basics.ru.md)

## Слияние

<!-- match: слияние, слияния, слиянию, слиянием, слияний, ~merge, ~merges, ~merged -->

Фоновая операция, объединяющая несколько кусков в один; на ней строятся схлопывание и агрегация в специальных движках. [Подробнее](modules/03-mergetree-and-primary-key/basics.ru.md)

## Первичный ключ

<!-- match: первичный ключ, первичного ключа, первичному ключу, первичным ключом, первичные ключи, primary key -->

В ClickHouse определяет сортировку данных и разреженный индекс; не гарантирует уникальность. [Подробнее](modules/03-mergetree-and-primary-key/basics.ru.md)

## Ключ сортировки

<!-- match: ключ сортировки, ключа сортировки, ключу сортировки, `order by`, sorting key -->

Выражение `ORDER BY` таблицы MergeTree: физический порядок строк в куске. [Подробнее](modules/03-mergetree-and-primary-key/basics.ru.md)

## Разреженный индекс

<!-- match: разреженный индекс, разреженного индекса, разреженному индексу, разреженным индексом, sparse index, sparse primary index -->

Индекс с одной записью на гранулу, а не на строку: помещается в память и быстро отсекает ненужные гранулы. [Подробнее](modules/03-mergetree-and-primary-key/basics.ru.md)

## Гранула

<!-- match: гранула, гранулы, гранул, грануле, гранулу, гранулой, granule, granules -->

Минимальная порция строк (по умолчанию 8192), которую ClickHouse читает с диска. [Подробнее](modules/03-mergetree-and-primary-key/basics.ru.md)

## Партиция

<!-- match: партиция, партиции, партиций, партиции, партицию, партицией, partition, partitions -->

Логическое деление таблицы (обычно по месяцу), которое позволяет быстро удалять и перемещать данные целиком. [Подробнее](modules/09-partitioning-ttl-and-storage/basics.ru.md)

## TTL

<!-- match: =TTL -->

Правило времени жизни: по истечении срока строки или столбцы удаляются, перемещаются или агрегируются. [Подробнее](modules/09-partitioning-ttl-and-storage/basics.ru.md)

## Материализованное представление

<!-- match: материализованное представление, материализованного представления, материализованные представления, материализованных представлений, материализованным представлением, materialized view, materialized views -->

Триггер на вставку: преобразует каждый вставленный блок и записывает результат в целевую таблицу. [Подробнее](modules/06-materialized-views-and-projections/basics.ru.md)

## Проекция

<!-- match: проекция, проекции, проекций, проекцию, проекцией, projection, projections -->

Скрытая копия части таблицы с другой сортировкой или предагрегацией, которую оптимизатор выбирает сам. [Подробнее](modules/06-materialized-views-and-projections/basics.ru.md)

## Словарь

<!-- match: ~словарь, ~словаря, ~словари, ~словарей, ~словарю, ~словарём, ~dictionary, ~dictionaries -->

Хранимая в памяти таблица «ключ → значения» для быстрого поиска вместо JOIN. [Подробнее](modules/07-joins-and-dictionaries/basics.ru.md)

## ReplacingMergeTree

<!-- match: replacingmergetree -->

Движок, который при слиянии оставляет одну строку на ключ сортировки (последнюю версию). [Подробнее](modules/08-updates-deletes-and-engines/basics.ru.md)

## SummingMergeTree

<!-- match: summingmergetree -->

Движок, который при слиянии суммирует числовые столбцы строк с одинаковым ключом. [Подробнее](modules/08-updates-deletes-and-engines/basics.ru.md)

## AggregatingMergeTree

<!-- match: aggregatingmergetree -->

Движок, который при слиянии объединяет состояния агрегатных функций. [Подробнее](modules/08-updates-deletes-and-engines/basics.ru.md)

## Мутация

<!-- match: мутация, мутации, мутаций, мутацию, мутацией, мутациям, mutation, mutations -->

Асинхронный `ALTER … UPDATE/DELETE`, который переписывает затронутые куски целиком. [Подробнее](modules/08-updates-deletes-and-engines/basics.ru.md)

## Легковесное удаление

<!-- match: легковесное удаление, легковесного удаления, lightweight delete, lightweight deletes -->

`DELETE FROM`, который лишь помечает строки удалёнными; физически они исчезают при слиянии. [Подробнее](modules/08-updates-deletes-and-engines/basics.ru.md)

## LowCardinality

<!-- match: lowcardinality -->

Обёртка над типом, которая кодирует значения словарём; выгодна при небольшом числе уникальных значений. [Подробнее](modules/02-data-types-and-schema/basics.ru.md)

## Кодек сжатия

<!-- match: кодек, кодека, кодеки, кодеков, кодеку, кодеком, codec, codecs -->

Способ сжатия столбца (LZ4, ZSTD, Delta, Gorilla…); их можно комбинировать. [Подробнее](modules/02-data-types-and-schema/basics.ru.md)

## Пакетная вставка

<!-- match: пакетная вставка, пакетной вставки, пакетные вставки, batch insert, batch inserts, async_insert, асинхронная вставка -->

Вставка большими блоками: каждая вставка создаёт кусок, поэтому частые мелкие вставки перегружают слияния. [Подробнее](modules/05-inserting-data/basics.ru.md)

## Репликация

<!-- match: репликация, репликации, репликацию, репликацией, replication -->

Хранение копий данных на нескольких узлах; в ClickHouse её координирует Keeper. [Подробнее](modules/11-replication-and-sharding/basics.ru.md)

## ClickHouse Keeper

<!-- match: clickhouse keeper, keeper, zookeeper -->

Служба координации на основе Raft, в которой реплики синхронизируют метаданные и очередь операций. [Подробнее](modules/11-replication-and-sharding/basics.ru.md)

## Шард

<!-- match: шард, шарда, шарды, шардов, шарду, шардом, шарде, shard, shards -->

Часть данных таблицы на отдельной группе узлов; шарды вместе образуют полный набор данных. [Подробнее](modules/11-replication-and-sharding/basics.ru.md)

## Distributed

<!-- match: =Distributed, distributed-таблица, distributed table, distributed tables -->

Виртуальная таблица, которая рассылает запросы и вставки по шардам кластера. [Подробнее](modules/11-replication-and-sharding/basics.ru.md)

## Кластер

<!-- match: ~кластер, ~кластера, ~кластеры, ~кластеров, ~кластеру, ~кластером, ~кластере, ~cluster, ~clusters -->

Набор шардов и реплик, описанный в конфигурации сервера. [Подробнее](modules/11-replication-and-sharding/basics.ru.md)

## Системные таблицы

<!-- match: системные таблицы, системных таблиц, системным таблицам, system tables, system table -->

Таблицы схемы `system`, которые показывают состояние сервера: запросы, куски, слияния, метрики. [Подробнее](modules/12-operations-and-security/basics.ru.md)

## Профиль и квота

<!-- match: профиль настроек, профили настроек, quota, quotas, квота, квоты, settings profile -->

Профиль задаёт ограничения и настройки запросов для пользователей; квота ограничивает потребление за интервал. [Подробнее](modules/12-operations-and-security/basics.ru.md)

## Выборка и пропуск индексов

<!-- match: data skipping index, data skipping indexes, пропускающий индекс, пропускающие индексы, skipping index -->

Вспомогательный индекс, который хранит сводку по нескольким гранулам и позволяет пропускать нерелевантные. [Подробнее](modules/10-query-performance/basics.ru.md)

## Агрегатные состояния

<!-- match: -State, -Merge, aggregate state, aggregate states, aggregatefunction -->

Промежуточное значение агрегата (`-State`), которое можно хранить и позже объединить (`-Merge`). [Подробнее](modules/06-materialized-views-and-projections/basics.ru.md)

## FINAL

<!-- match: =FINAL, `final` -->

Модификатор `SELECT … FINAL`: применяет слияние на лету, чтобы увидеть актуальное состояние, ценой скорости. [Подробнее](modules/08-updates-deletes-and-engines/basics.ru.md)

## Табличный движок

<!-- match: табличный движок, табличные движки, табличных движков, движок таблицы, движки таблиц, table engine, table engines -->

Определяет, как и где хранятся данные таблицы, какие запросы и индексы поддерживаются. [Подробнее](modules/01-clickhouse-basics/basics.ru.md)

## clickhouse-local

<!-- match: clickhouse-local, `clickhouse-local`, clickhouse local -->

ClickHouse без сервера: тот же движок запросов в одной команде, чтобы выполнять SQL над локальными файлами CSV, JSON и Parquet. [Подробнее](tools/clickhouse-client/basics.ru.md)

## Родной протокол

<!-- match: родной протокол, родного протокола, родному протоколу, родным протоколом, native protocol -->

Двоичный TCP-протокол ClickHouse (порт 9000, с TLS — 9440), которым пользуются `clickhouse-client` и TCP-клиенты драйверов. [Подробнее](tools/clickhouse-client/basics.ru.md)

## HTTP-интерфейс

<!-- match: HTTP-интерфейс, HTTP-интерфейса, HTTP-интерфейсу, HTTP-интерфейсом, HTTP interface -->

Доступ к ClickHouse по HTTP (порт 8123, с TLS — 8443): запрос в теле или параметре, настройки и параметры — в URL. На нём работают clickhouse-connect и ClickHouse.Driver. [Подробнее](libraries/clickhouse-connect/expert.ru.md)

## Серверные параметры запроса

<!-- match: серверные параметры, серверных параметров, серверный параметр, серверным параметром, query parameters -->

Подстановки `{имя:Тип}` в тексте запроса: значения передаются отдельно от SQL, и сервер подставляет их с указанным типом, поэтому инъекция невозможна. [Подробнее](libraries/clickhouse-connect/basics.ru.md)

## Сессия

<!-- match: `session_id`, `UseSession`, `autogenerate_session_id` -->

Контекст на сервере, связывающий запросы одного клиента: временные таблицы и `SET` живут между запросами, но два запроса одной сессии не могут выполняться одновременно. [Подробнее](libraries/clickhouse-connect/advanced.ru.md)

## Асинхронная вставка

<!-- match: асинхронные вставки, асинхронных вставок, асинхронная вставка, асинхронной вставки, `async_insert`, asynchronous inserts -->

Режим, в котором сервер копит мелкие вставки в буфере и пишет их одной частью; в 26.8 включён по умолчанию. [Подробнее](modules/05-inserting-data/advanced.ru.md)

## Полнотекстовый индекс

<!-- match: полнотекстовый индекс, полнотекстового индекса, полнотекстовым индексом, full-text index, text index -->

Индекс пропуска типа `text`: хранит слова колонки и для каждого слова — гранулы, где оно встречается; ускоряет `hasToken` и поиск слов. [Подробнее](recipes/log-analytics/advanced.ru.md)

## Воронка

<!-- match: воронка, воронки, воронку, воронке, воронкой, воронок, `windowFunnel`, funnel -->
<!-- in: recipes/product-analytics -->

Последовательность шагов (просмотр → корзина → покупка) и число пользователей, прошедших каждый шаг по порядку; в ClickHouse считается функцией `windowFunnel`. [Подробнее](recipes/product-analytics/basics.ru.md)

## Когорта и удержание

<!-- match: когорта, когорты, когорту, когорте, когорт, когортам, `retention`, retention, cohort -->
<!-- in: recipes/product-analytics -->

Когорта — пользователи, начавшие пользоваться продуктом в один период; удержание — доля когорты, вернувшаяся через N дней. [Подробнее](recipes/product-analytics/basics.ru.md)

## DAU, WAU, MAU

<!-- match: =DAU, =WAU, =MAU -->

Число уникальных активных пользователей за день, неделю и месяц. Уникальные не складываются: WAU не равен сумме DAU. [Подробнее](recipes/product-analytics/basics.ru.md)

## Приближённый подсчёт уникальных

<!-- match: `uniq`, `uniqCombined`, `uniqHLL12`, HyperLogLog -->

Функции `uniq`, `uniqCombined` и подобные считают число различных значений в ограниченной памяти с ошибкой в доли процента — вместо точного `uniqExact`. [Подробнее](recipes/product-analytics/advanced.ru.md)
