---
title: "Словарь терминов: Apache Kafka"
lang: ru
track: kafka
kind: track
doc: glossary
slug: kafka
tags: [kafka, glossary]
versions: "Apache Kafka 4.3; Python confluent-kafka 2.16"
status: draft
updated: 2026-12-23
---

# Словарь терминов: Apache Kafka

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Брокер

<!-- match: брокер, брокера, брокеры, брокеров, брокеру, брокером, брокере -->

Сервер Kafka, который хранит партиции и обслуживает клиентов. [Подробнее](modules/01-kafka-basics/basics.ru.md)

## Топик

<!-- match: топик, топика, топики, топиков, топику, топиком, топике -->

Именованный поток записей, разделённый на партиции. [Подробнее](modules/01-kafka-basics/basics.ru.md)

## Партиция

<!-- match: партиция, партиции, партиций, партицию, партицией, партициям, партициях -->

Упорядоченный журнал записей; порядок гарантирован только внутри партиции. [Подробнее](modules/01-kafka-basics/basics.ru.md)

## Смещение

<!-- match: смещение, смещения, смещений, смещению, offset, offsets, офсет, офсета -->

Порядковый номер записи в партиции. [Подробнее](modules/01-kafka-basics/basics.ru.md)

## Producer

<!-- match: producer, producers, продюсер, продюсера, продюсеры -->

Клиент, отправляющий записи в топики. [Подробнее](modules/02-producers/basics.ru.md)

## Consumer

<!-- match: consumer, consumers, консьюмер, консьюмера, консьюмеры, консьюмеров -->

Клиент, читающий записи из топиков. [Подробнее](modules/03-consumers-and-groups/basics.ru.md)

## Consumer group

<!-- match: consumer group, consumer groups, группа потребителей, группы потребителей, группе потребителей -->

Потребители, делящие партиции между собой: каждую читает только один участник группы. [Подробнее](modules/03-consumers-and-groups/basics.ru.md)

## Ребаланс

<!-- match: ребаланс, ребаланса, ребалансы, перебалансировка, перебалансировки, rebalance -->

Перераспределение партиций между участниками группы. [Подробнее](modules/03-consumers-and-groups/basics.ru.md)

## Commit смещения

<!-- match: commit, коммит, коммита, коммиты, фиксация смещения, фиксации смещения -->

Сохранение позиции, с которой группа продолжит чтение. [Подробнее](modules/03-consumers-and-groups/basics.ru.md)

## Lag

<!-- match: lag, отставание, отставания, consumer lag -->

Сколько записей партиции группа ещё не обработала. [Подробнее](modules/09-monitoring/basics.ru.md)

## Ключ записи

<!-- match: ключ сообщения, ключа сообщения, ключ записи, ключа записи, message key, record key -->

По хешу ключа выбирается партиция, поэтому записи с одним ключом идут по порядку. [Подробнее](modules/02-producers/basics.ru.md)

## acks

<!-- match: `acks`, acks=all -->

Сколько подтверждений ждёт producer: `0`, `1` или `all` (все синхронные реплики). [Подробнее](modules/02-producers/basics.ru.md)

## Идемпотентный producer

<!-- match: идемпотентный producer, идемпотентный продюсер, идемпотентность, enable.idempotence, idempotent producer -->

Повторные отправки не создают дубликатов в партиции. [Подробнее](modules/05-delivery-semantics/basics.ru.md)

## Retention

<!-- match: retention, срок хранения, срока хранения, retention.ms -->

Правило, как долго или сколько данных хранить в топике. [Подробнее](modules/04-topics-and-retention/basics.ru.md)

## Log compaction

<!-- match: compaction, компакция, компакции, уплотнение лога, log compaction -->

Сохранение как минимум последнего значения каждого ключа вместо удаления по времени. [Подробнее](modules/04-topics-and-retention/basics.ru.md)

## Tombstone

<!-- match: tombstone, tombstones -->

Запись с ключом и значением `null`: помечает ключ на удаление при compaction. [Подробнее](modules/04-topics-and-retention/basics.ru.md)

## Сегмент

<!-- match: сегмент, сегмента, сегменты, сегментов, segment -->

Файл, на куски которого разбит журнал партиции; удаляют и сжимают целыми сегментами. [Подробнее](modules/13-internals/basics.ru.md)

## At-least-once

<!-- match: at-least-once -->

Запись не потеряется, но может быть обработана повторно. [Подробнее](modules/05-delivery-semantics/basics.ru.md)

## At-most-once

<!-- match: at-most-once -->

Повторов нет, но запись может потеряться. [Подробнее](modules/05-delivery-semantics/basics.ru.md)

## Exactly-once

<!-- match: exactly-once, EOS -->

Эффект каждой записи учитывается один раз; в Kafka — внутри цепочки «топик → топик» с транзакциями. [Подробнее](modules/05-delivery-semantics/basics.ru.md)

## Транзакция

<!-- match: транзакция, транзакции, транзакций, транзакцию, transaction -->

Атомарная запись в несколько партиций вместе с фиксацией смещений. [Подробнее](modules/05-delivery-semantics/basics.ru.md)

## Реплика

<!-- match: реплика, реплики, реплик, репликам, replica -->

Копия партиции на другом брокере. [Подробнее](modules/07-replication-and-availability/basics.ru.md)

## Лидер партиции

<!-- match: лидер, лидера, лидеры, лидеров, leader -->

Реплика, принимающая запись; остальные копируют с неё. [Подробнее](modules/07-replication-and-availability/basics.ru.md)

## ISR

<!-- match: ISR, in-sync replicas, синхронные реплики, синхронных реплик -->

Реплики, не отставшие от лидера; из них выбирают нового. [Подробнее](modules/07-replication-and-availability/basics.ru.md)

## min.insync.replicas

<!-- match: min.insync.replicas -->

Сколько синхронных реплик нужно, чтобы запись с `acks=all` была принята. [Подробнее](modules/07-replication-and-availability/basics.ru.md)

## KRaft

<!-- match: KRaft, контроллер кворума, quorum controller -->

Режим, в котором метаданные кластера хранят сами контроллеры Kafka по протоколу Raft, без ZooKeeper. [Подробнее](modules/13-internals/basics.ru.md)

## Сериализация

<!-- match: сериализация, сериализации, сериализатор, десериализация -->

Превращение объекта в байты записи и обратно. [Подробнее](modules/06-schemas-and-serialization/basics.ru.md)

## Schema Registry

<!-- match: Schema Registry, реестр схем, реестра схем -->

Сервис, хранящий версии схем сообщений и проверяющий их совместимость. [Подробнее](modules/06-schemas-and-serialization/basics.ru.md)

## Avro

<!-- match: Avro, Protobuf -->

Компактные двоичные форматы со схемой. [Подробнее](modules/06-schemas-and-serialization/basics.ru.md)

## Kafka Connect

<!-- match: Kafka Connect, Connect -->

Фреймворк переноса данных между Kafka и внешними системами готовыми коннекторами. [Подробнее](modules/08-kafka-connect/basics.ru.md)

## Коннектор

<!-- match: коннектор, коннектора, коннекторы, коннекторов, connector -->

Плагин Connect: source читает из системы в Kafka, sink пишет из Kafka. [Подробнее](modules/08-kafka-connect/basics.ru.md)

## SASL

<!-- match: SASL, SCRAM -->

Механизмы аутентификации клиентов. [Подробнее](modules/11-security/basics.ru.md)

## ACL

<!-- match: ACL -->

Список разрешений: кто и что может делать с топиком или группой. [Подробнее](modules/11-security/basics.ru.md)

## Stream processing

<!-- match: stream processing, потоковая обработка, потоковой обработки, Kafka Streams -->

Непрерывная обработка записей по мере поступления. [Подробнее](modules/12-stream-processing/basics.ru.md)

## Окно

<!-- match: окно, окна, окон, окнам, окне -->
<!-- in: modules/12-stream-processing -->

Отрезок времени, за который агрегируют события. [Подробнее](modules/12-stream-processing/basics.ru.md)

## Backpressure

<!-- match: backpressure, обратное давление -->

Замедление источника, когда получатель не успевает. [Подробнее](modules/10-performance/basics.ru.md)

## DLQ

<!-- match: DLQ, dead letter, dead-letter topic -->

Топик для сообщений, которые не удалось обработать. [Подробнее](recipes/consumer-with-retries/basics.ru.md)

## Outbox

<!-- match: outbox -->

Событие пишут в таблицу вместе с данными в одной транзакции, а в Kafka отправляет отдельный процесс. [Подробнее](recipes/outbox/basics.ru.md)

## Фактор репликации

<!-- match: replication factor, фактор репликации -->

Число копий каждой партиции, хранимых на разных брокерах. [Подробнее](modules/07-replication-and-availability/basics.ru.md)

## Пакетирование (linger.ms)

<!-- match: linger.ms, пакетирование, батчинг -->

Производитель собирает записи в пакеты; `linger.ms` — сколько ждать заполнения пакета: задержка обменивается на пропускную способность. [Подробнее](modules/02-producers/basics.ru.md)

## Партиционер

<!-- match: partitioner, партиционер -->

Логика выбора партиции для записи; по умолчанию — по хешу ключа. [Подробнее](modules/02-producers/basics.ru.md)

## Kafka Streams

<!-- match: Kafka Streams -->

Java-библиотека для обработки топиков как потоков внутри обычного приложения, с хранилищами состояния и окнами. [Подробнее](modules/12-stream-processing/basics.ru.md)
