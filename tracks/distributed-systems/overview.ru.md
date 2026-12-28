---
title: "Распределённые системы"
lang: ru
track: distributed-systems
kind: track
doc: overview
slug: distributed-systems
tags: [distributed-systems, consensus, raft, consistency, replication]
versions: ""
default_level: 4
status: draft
updated: 2026-12-28
---

# Распределённые системы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Распределённая система — это набор машин, которые общаются по сети и работают как одно целое. Сеть теряет сообщения, машины падают, часы расходятся, поэтому простые вещи (порядок событий, согласованное значение, транзакция) становятся трудными. Трек даёт теорию, на которой стоят [Kafka](../kafka/overview.ru.md), базы данных и [system design](../system-design/overview.ru.md): модели сбоев, согласованность, консенсус, репликацию и способы тестирования.

**Пререквизиты:** [Сети](../networks/overview.ru.md), [Архитектура и system design](../system-design/overview.ru.md) (модули 01–08), [Алгоритмы](../algorithms/overview.ru.md).

## Окружение

Трек теоретический: устанавливать и запускать нечего.

| Что | Как разбирается |
|---|---|
| Алгоритмы и протоколы | диаграммы, трассы по шагам, таблицы и расчёты; псевдокод — только там, где без него мысль не передать |
| Реальные системы | по статьям и документации, такие места помечены ⚠️ |
| Упражнения | задачи на проектирование и разбор, ответы под спойлерами |

## Дорожная карта

Уровень детализации модулей по умолчанию — **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Основы распределённых систем](modules/01-fundamentals/overview.ru.md) — почему это трудно, модели сбоев, заблуждения о сетях
- [02 · Время и порядок событий](modules/02-time-and-ordering/overview.ru.md) — физические часы, часы Лэмпорта, векторные и гибридные часы
- [03 · Коммуникация](modules/03-communication/overview.ru.md) — RPC, семантика доставки, идемпотентность, таймауты и повторы
- [04 · Обнаружение сбоев](modules/04-failure-detection/overview.ru.md) — heartbeat, phi accrual, gossip
- [05 · Основы репликации](modules/05-replication-basics/overview.ru.md) — primary-backup, цепочечная репликация, кворумы

### Часть 2. Продвинутые темы

- [06 · Модели согласованности](modules/06-consistency-models/overview.ru.md) — линеаризуемость, последовательная, причинная, итоговая
- [07 · CAP и PACELC](modules/07-cap-and-pacelc/overview.ru.md) — что теоремы утверждают на самом деле
- [08 · Консенсус и Raft](modules/08-consensus-and-raft/overview.ru.md) — невозможность FLP, выборы лидера, репликация журнала
- [09 · Paxos и родственные протоколы](modules/09-paxos-and-relatives/overview.ru.md) — Multi-Paxos, Viewstamped Replication, Zab
- [10 · Распределённые транзакции](modules/10-distributed-transactions/overview.ru.md) — 2PC, 3PC, саги, outbox
- [11 · CRDT и разрешение конфликтов](modules/11-crdt/overview.ru.md) — G-Counter, OR-Set, last-write-wins, операционные преобразования

### Часть 3. Темы для опытных

- [12 · Секционирование и хеширование](modules/12-partitioning-and-hashing/overview.ru.md) — consistent hashing, rendezvous hashing, ребалансировка
- [13 · Системы без лидера](modules/13-dynamo-and-leaderless/overview.ru.md) — sloppy quorum, hinted handoff, read repair, anti-entropy
- [14 · Spanner и NewSQL](modules/14-spanner-and-newsql/overview.ru.md) — TrueTime, распределённый SQL
- [15 · Византийские сбои](modules/15-byzantine-faults/overview.ru.md) — PBFT, консенсус в блокчейнах (обзор)
- [16 · Тестирование распределённых систем](modules/16-testing-distributed-systems/overview.ru.md) — Jepsen, детерминированная симуляция, инъекция сбоев, TLA+

## Связанные треки

- [Микросервисная архитектура](../microservices/overview.ru.md) — применение теории к сервисам
- [Архитектура и system design](../system-design/overview.ru.md) — практика масштабирования
- [Сети](../networks/overview.ru.md) — ненадёжная сеть как исходная модель
- [Устройство баз данных](../databases-internals/overview.ru.md) — репликация и транзакции
- [Kafka](../kafka/overview.ru.md) — реплицируемый журнал
- [Kubernetes](../kubernetes/overview.ru.md) — etcd и Raft под капотом
- [Redis](../redis/overview.ru.md) — репликация и кластер
- [Observability](../observability/overview.ru.md) — трассировка распределённых запросов
- [Тестирование](../testing/overview.ru.md) — детерминированные тесты
- [Словарь](glossary.ru.md) — краткие объяснения понятий трека
- [MongoDB](../mongodb/overview.ru.md)
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)
- [Unity](../unity/overview.ru.md)

## Источники

- [In Search of an Understandable Consensus Algorithm (Raft)](https://raft.github.io/raft.pdf)
- [Lamport. Time, Clocks, and the Ordering of Events in a Distributed System](https://lamport.azurewebsites.net/pubs/time-clocks.pdf)
- Martin Kleppmann. Designing Data-Intensive Applications (O'Reilly)
