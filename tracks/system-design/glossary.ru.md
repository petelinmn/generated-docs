---
title: "Словарь терминов: Архитектура и system design"
lang: ru
track: system-design
kind: track
doc: glossary
slug: system-design
tags: [system-design, glossary]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-23
---

# Словарь терминов: Архитектура и system design

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Функциональные и нефункциональные требования

<!-- match: нефункциональные требования, нефункциональных требований, функциональные требования, non-functional requirements, functional requirements -->

Функциональные — что делает система; нефункциональные — насколько быстро, надёжно и масштабируемо. [Подробнее](modules/01-design-process/basics.ru.md)

## Оценка нагрузки

<!-- match: оценка нагрузки, оценки нагрузки, прикидка, back-of-the-envelope, back-of-envelope, capacity planning -->

Быстрый расчёт порядка величин: запросов в секунду, объёма данных, трафика. [Подробнее](modules/01-design-process/basics.ru.md)

## Масштабируемость

<!-- match: масштабируемость, масштабируемости, масштабируемостью, масштабируемый, scalability, scalable -->

Способность выдерживать рост нагрузки добавлением ресурсов. [Подробнее](modules/02-scalability-and-load-balancing/basics.ru.md)

## Вертикальное и горизонтальное масштабирование

<!-- match: вертикальное масштабирование, горизонтальное масштабирование, горизонтального масштабирования, вертикального масштабирования, scale up, scale out, horizontal scaling, vertical scaling -->

Вертикальное — мощнее сервер; горизонтальное — больше серверов. [Подробнее](modules/02-scalability-and-load-balancing/basics.ru.md)

## Балансировщик нагрузки

<!-- match: балансировщик нагрузки, балансировщика нагрузки, балансировщики нагрузки, балансировщиков нагрузки, load balancer, load balancers, load balancing -->

Распределяет запросы по серверам; бывает L4 (по соединению) и L7 (по содержимому запроса). [Подробнее](modules/02-scalability-and-load-balancing/basics.ru.md)

## Stateless

<!-- match: stateless, stateful -->

Сервер не хранит состояние сессии между запросами, поэтому любой экземпляр может обработать любой запрос. [Подробнее](modules/02-scalability-and-load-balancing/basics.ru.md)

## Кеш

<!-- match: ~кеш, ~кеша, ~кеши, ~кешу, ~кешем, ~кэш, ~кэша, ~cache, ~caches, ~caching -->

Быстрое хранилище копий часто нужных данных. [Подробнее](modules/03-caching/basics.ru.md)

## Инвалидация кеша

<!-- match: инвалидация кеша, инвалидации кеша, инвалидацию кеша, cache invalidation, ttl, =TTL -->

Удаление или обновление устаревших записей; TTL задаёт время жизни записи. [Подробнее](modules/03-caching/basics.ru.md)

## Cache-aside

<!-- match: cache-aside, write-through, write-back, write-behind -->

Стратегии работы с кешем: приложение само читает и заполняет кеш (cache-aside) или запись идёт сквозь кеш. [Подробнее](modules/03-caching/basics.ru.md)

## CDN

<!-- match: =CDN, сеть доставки контента -->

Распределённая сеть серверов, раздающая контент с ближайшей к пользователю точки. [Подробнее](modules/03-caching/basics.ru.md)

## Реляционная база

<!-- match: реляционная база, реляционные базы, реляционных баз, relational database, relational databases, nosql -->

Таблицы со строгой схемой, связями и транзакциями; NoSQL — семейство нереляционных моделей. [Подробнее](modules/04-data-storage/basics.ru.md)

## Индекс

<!-- match: ~индекс, ~индекса, ~индексы, ~индексов, ~индексу, ~индексом, ~индексе, ~index, ~indexes -->

Структура, ускоряющая поиск данных ценой места и скорости записи. [Подробнее](modules/04-data-storage/basics.ru.md)

## LSM-дерево

<!-- match: lsm-дерево, lsm-дерева, lsm tree, lsm-tree, b-дерево, b-tree -->

LSM оптимизирует запись (последовательные записи и слияния), B-дерево — чтение. [Подробнее](modules/04-data-storage/basics.ru.md)

## REST

<!-- match: =REST, restful, grpc, graphql -->

Стили API: REST — ресурсы по HTTP; gRPC — бинарные вызовы; GraphQL — запросы нужных полей. [Подробнее](modules/05-api-design/basics.ru.md)

## Идемпотентность

<!-- match: идемпотентность, идемпотентности, идемпотентный, идемпотентной, идемпотентным, idempotent, idempotency -->

Повтор запроса не меняет результат; нужен для безопасных повторов. [Подробнее](modules/05-api-design/basics.ru.md)

## Пагинация

<!-- match: пагинация, пагинации, пагинацию, пагинацией, pagination, cursor pagination -->

Выдача больших списков частями; курсорная устойчивее к изменениям, чем по смещению. [Подробнее](modules/05-api-design/basics.ru.md)

## Репликация

<!-- match: репликация, репликации, репликацию, репликацией, replication -->

Хранение копий данных на нескольких узлах для отказоустойчивости и скорости чтения. [Подробнее](modules/06-replication-and-partitioning/basics.ru.md)

## Шардирование

<!-- match: шардирование, шардирования, шардированию, шардированием, шард, шарда, шарды, sharding, shard, shards -->

Разделение данных между узлами по ключу. [Подробнее](modules/06-replication-and-partitioning/basics.ru.md)

## Согласованное хеширование

<!-- match: согласованное хеширование, согласованного хеширования, консистентное хеширование, consistent hashing -->

Схема размещения ключей, при которой добавление узла перемещает лишь малую часть данных. [Подробнее](modules/06-replication-and-partitioning/basics.ru.md)

## Теорема CAP

<!-- match: теорема cap, теоремы cap, cap-теорема, cap theorem, =CAP -->

При разделении сети нужно выбирать: согласованность или доступность. [Подробнее](modules/07-consistency-and-cap/basics.ru.md)

## Согласованность в конечном счёте

<!-- match: согласованность в конечном счёте, согласованности в конечном счёте, итоговая согласованность, eventual consistency, eventually consistent -->

Если новых записей нет, все реплики со временем сходятся к одному значению. [Подробнее](modules/07-consistency-and-cap/basics.ru.md)

## Линеаризуемость

<!-- match: линеаризуемость, линеаризуемости, линеаризуемый, linearizability, linearizable, serializability -->

Операции выглядят выполненными мгновенно в одном порядке, согласованном с реальным временем. [Подробнее](modules/07-consistency-and-cap/basics.ru.md)

## Очередь сообщений

<!-- match: очередь сообщений, очереди сообщений, очередью сообщений, message queue, message queues, kafka, rabbitmq, pub/sub -->

Посредник, разделяющий отправителя и получателя во времени и по скорости. [Подробнее](modules/08-messaging-and-events/basics.ru.md)

## Доставка «хотя бы раз»

<!-- match: at-least-once, at-most-once, exactly-once -->

Гарантии доставки: возможны дубликаты (at-least-once), возможны потери (at-most-once) или эффект ровно один раз (exactly-once). [Подробнее](modules/08-messaging-and-events/basics.ru.md)

## Circuit breaker

<!-- match: circuit breaker -->

Прекращает вызовы к сбойной зависимости на время, чтобы не усугублять отказ. [Подробнее](modules/09-reliability-patterns/basics.ru.md)

## Повтор с задержкой

<!-- match: exponential backoff, jitter, backoff, повтор с задержкой -->

Повторы с растущей и случайной паузой, чтобы клиенты не бросались на сервер все сразу. [Подробнее](modules/09-reliability-patterns/basics.ru.md)

## Bulkhead

<!-- match: bulkhead, rate limiting, rate limiter, ограничение частоты -->

Изоляция ресурсов, чтобы сбой одной части не утянул остальные; ограничение частоты защищает от перегрузки. [Подробнее](modules/09-reliability-patterns/basics.ru.md)

## Распределённая транзакция

<!-- match: распределённая транзакция, распределённой транзакции, распределённые транзакции, распределённых транзакций, distributed transaction, distributed transactions, 2pc, two-phase commit -->

Изменение данных в нескольких системах, которое должно быть либо применено везде, либо нигде. [Подробнее](modules/10-distributed-transactions/basics.ru.md)

## Сага

<!-- match: сага, саги, сагу, сагой, саг, saga, sagas -->

Цепочка локальных транзакций с компенсирующими действиями вместо глобальной блокировки. [Подробнее](modules/10-distributed-transactions/basics.ru.md)

## Микросервисы

<!-- match: микросервис, микросервиса, микросервисы, микросервисов, микросервису, микросервисом, microservice, microservices, монолит, monolith -->

Система из небольших независимо развёртываемых сервисов; монолит — одно приложение. [Подробнее](modules/11-architecture-styles/basics.ru.md)

## Консенсус

<!-- match: консенсус, консенсуса, консенсусу, консенсусом, consensus, raft, paxos -->

Согласование значения между узлами при отказах; решают Raft и Paxos. [Подробнее](modules/12-consensus-and-coordination/basics.ru.md)

## Лидер

<!-- match: выбор лидера, выбора лидера, leader election -->

Узлы выбирают одного, кто принимает решения; аренда с таймаутом защищает от двух лидеров. [Подробнее](modules/12-consensus-and-coordination/basics.ru.md)

## Event sourcing

<!-- match: event sourcing, событийная архитектура -->

Состояние хранится как последовательность событий, из которых его можно восстановить. [Подробнее](modules/13-event-sourcing-and-cqrs/basics.ru.md)

## CQRS

<!-- match: =CQRS -->

Раздельные модели для записи (команды) и чтения (запросы). [Подробнее](modules/13-event-sourcing-and-cqrs/basics.ru.md)

## SLI, SLO, SLA

<!-- match: =SLI, =SLO, =SLA, error budget, бюджет ошибок -->

SLI — измеряемый показатель, SLO — цель по нему, SLA — договорное обязательство; бюджет ошибок — допустимая недоступность. [Подробнее](modules/14-observability-and-slo/basics.ru.md)

## Наблюдаемость

<!-- match: наблюдаемость, наблюдаемости, наблюдаемостью, observability, трассировка, tracing, метрики, metrics -->

Способность понять состояние системы по её метрикам, логам и трассировкам. [Подробнее](modules/14-observability-and-slo/basics.ru.md)

## Нулевое доверие

<!-- match: нулевое доверие, нулевого доверия, zero trust, mtls, oauth, =OAuth -->

Каждый запрос проверяется независимо от сети, откуда он пришёл. [Подробнее](modules/15-security-architecture/basics.ru.md)

## Мультирегион

<!-- match: multi-region, мультирегион, мультирегиональный, active-active, active-passive, =RPO, =RTO -->

Работа в нескольких регионах; RPO — допустимая потеря данных, RTO — допустимое время восстановления. [Подробнее](modules/16-multi-region-and-dr/basics.ru.md)

## Ограничение частоты

<!-- match: rate limit, ограничение частоты, лимит запросов -->

Ограничение числа запросов клиента в единицу времени для защиты сервиса от перегрузки и злоупотреблений. [Подробнее](modules/09-reliability-patterns/basics.ru.md)

## Лавина промахов кеша

<!-- match: cache stampede, лавина промахов, thundering herd -->

Много запросов одновременно промахиваются мимо кеша после истечения записи и вместе обращаются к базе. [Подробнее](modules/03-caching/basics.ru.md)

## Журнал предзаписи (WAL)

<!-- match: write-ahead log, WAL, журнал предзаписи -->

Журнал, в который изменение записывается раньше, чем в файлы данных, чтобы после сбоя можно было восстановиться. [Подробнее](modules/04-data-storage/basics.ru.md)

## Двухфазная фиксация

<!-- match: two-phase commit, 2PC, двухфазная фиксация -->

Протокол, где координатор просит всех участников подготовиться и фиксирует, только если согласились все. [Подробнее](modules/10-distributed-transactions/basics.ru.md)

## Ключ идемпотентности

<!-- match: idempotency key, ключ идемпотентности -->

Уникальный идентификатор запроса, по которому сервер узнаёт повтор и не применяет операцию дважды. [Подробнее](modules/05-api-design/basics.ru.md)
