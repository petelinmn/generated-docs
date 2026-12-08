---
title: "Внутреннее устройство: экспертная теория"
lang: ru
track: kafka
kind: module
doc: expert
slug: 13-internals
part: 3
tags: [kafka, log-segment, kraft, page-cache, log-compaction]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Внутреннее устройство: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Кворум метаданных

```console
$ kafka-metadata-quorum.sh --bootstrap-server localhost:9092 describe --status
LeaderId:               1
LeaderEpoch:            1
CurrentVoters:          [{"id": 1, "endpoints": ["CONTROLLER://localhost:9093"]}]
CurrentObservers:       []
```

Контроллеры образуют Raft-кворум; активный контроллер — его лидер. Отдельные брокеры — наблюдатели (observers), которые читают журнал метаданных и держат его состояние в памяти; здесь узел совмещает обе роли, поэтому список наблюдателей пуст. Для отказоустойчивости нужно 3 или 5 контроллеров.

## Журнал метаданных

```console
$ kafka-dump-log.sh --cluster-metadata-decoder --files /tmp/kafka-logs/__cluster_metadata-0/00000000000000000000.log
payload: {"type":"TOPIC_RECORD","version":0,"data":{"name":"events","topicId":"syet78A1TjCtAYnEGalzUg"}}
payload: {"type":"PARTITION_RECORD","version":2,"data":{"partitionId":0,"topicId":"syet78A1TjCtAYnEGalzUg","replicas":[1],"isr":[1],"removingReplicas":[],"addingReplicas":[],"leader":1,"lead ...
```

Создание темы, смена лидера, изменение настройки — это записи в `__cluster_metadata`. Новый контроллер не перечитывает всё из внешнего хранилища, а уже имеет журнал; снимки (snapshots) ограничивают его размер.

## Репликация изнутри

```console
$ cat /tmp/kafka-logs/events-0/leader-epoch-checkpoint
0
1
0 2500
```

Строки файла: версия формата, число записей, затем пары «эпоха лидера — смещение, с которого она начинается» (здесь 2500, потому что начало журнала подняли через `delete_records`). По эпохам реплика после сбоя понимает, где её журнал разошёлся с лидером, и обрезает хвост. Потребители видят записи только до high watermark — смещения, до которого данные есть на всех репликах из ISR.

## Почему это быстро

- Последовательная дозапись и чтение: диску не нужно позиционироваться.
- Запись попадает в страничный кэш; сброс на диск делает ОС. Долговечность обеспечивает репликация, а не `fsync` на каждое сообщение.
- Потребитель в конце журнала читает из памяти. Отставший читает с диска и вытесняет горячие страницы.
- Без TLS брокер передаёт данные из кэша в сокет системным вызовом без копирования в кучу (zero-copy); с TLS это невозможно.
- Поэтому куче брокера хватает нескольких гигабайт, а остальная память нужна кэшу.

> ⚠️ Проверить: 

## Путь запроса и многоуровневое хранение

Сетевые потоки (`num.network.threads`) принимают запросы в очередь, потоки ввода-вывода (`num.io.threads`) выполняют их. Запрос с `acks=all` ждёт реплик в «чистилище» (purgatory), не занимая поток; там же ждёт fetch с `fetch.min.bytes`. Tiered storage переносит старые сегменты в объектное хранилище и оставляет на диске брокера только свежие; для него нужен плагин хранилища.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Что означает имя файла сегмента?</summary>

Первое смещение в нём.

→ [основы](basics.ru.md#партиция-на-диске)

</details>

<details><summary>2. Что хранится на диске: сообщения или пакеты?</summary>

Пакеты.

→ [основы](basics.ru.md#пакеты-а-не-сообщения)

</details>

<details><summary>3. Почему индекс разреженный?</summary>

Меньше памяти, а короткое сканирование дёшево.

→ [продвинутая](advanced.ru.md#разреженные-индексы)

</details>

<details><summary>4. Почему данные живут дольше retention?</summary>

Удаляются только целые закрытые сегменты.

→ [продвинутая](advanced.ru.md#удаление)

</details>

<details><summary>5. Идут ли смещения подряд после compaction?</summary>

Нет.

→ [продвинутая](advanced.ru.md#сжатие)

</details>

<details><summary>6. Где хранятся позиции групп?</summary>

В `__consumer_offsets`.

→ [продвинутая](advanced.ru.md#служебная-тема-смещений)

</details>

<details><summary>7. Сколько контроллеров переживут потерю одного?</summary>

Три.

→ [эксперт](expert.ru.md#кворум-метаданных)

</details>

<details><summary>8. Зачем leader epoch?</summary>

Правильно обрезать разошедшийся журнал.

→ [эксперт](expert.ru.md#репликация-изнутри)

</details>

<details><summary>9. Почему большая куча брокеру не помогает?</summary>

Данные в страничном кэше.

→ [эксперт](expert.ru.md#почему-это-быстро)

</details>

<details><summary>10. Что отключает zero-copy?</summary>

TLS.

→ [эксперт](expert.ru.md#почему-это-быстро)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Темы и хранение](../../modules/04-topics-and-retention/overview.ru.md)
- [07 · Репликация и доступность](../../modules/07-replication-and-availability/overview.ru.md)
- [10 · Производительность](../../modules/10-performance/overview.ru.md)
- [Linux: память и производительность](../../../linux/modules/15-performance-troubleshooting/overview.ru.md)
- [PostgreSQL: резервные копии и WAL](../../../postgresql/modules/12-backups-and-recovery/overview.ru.md)

## Источники

- [Log implementation](https://kafka.apache.org/43/documentation/#log)
- [Design: persistence and efficiency](https://kafka.apache.org/43/documentation/#design)
- [KRaft operations](https://kafka.apache.org/43/documentation/#kraft)
- [Topic configs](https://kafka.apache.org/43/documentation/#topicconfigs)
