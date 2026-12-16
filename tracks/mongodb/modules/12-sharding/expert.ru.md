---
title: "Шардирование: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 12-sharding
part: 3
tags: [mongodb, sharding, shard-key, mongos, balancer]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Шардирование: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Диапазоны и балансировщик

Пространство ключа делится на диапазоны (chunks, по умолчанию 128 МиБ). Балансировщик переносит диапазоны, когда разница объёма данных между шардами превышает порог. Миграция идёт в фоне и создаёт нагрузку; для неё задают окно.

## Изменение ключа

`reshardCollection` перестраивает коллекцию по новому ключу (с 5.0); `refineCollectionShardKey` добавляет суффикс. Ключ дорого менять, поэтому его выбирают заранее.

## Когда шардировать

Когда одна replica set не справляется по объёму, памяти рабочего набора или записи. До этого — индексы, модель, вертикальное масштабирование.

## Справочник

| Команда | Действие |
|---|---|
| `sh.addShard` | добавить шард |
| `sh.shardCollection` | выбрать ключ (`1` — диапазон, `"hashed"`) |
| `sh.status()` | состояние кластера |
| `db.coll.getShardDistribution()` | распределение |
| `sh.startBalancer`, `sh.stopBalancer` | балансировщик |
| `reshardCollection` | новый ключ |
| зоны (`sh.addShardToZone`) | привязка данных к регионам |

## Подвохи

### Подвох 1. Низкая кардинальность ключа

Диапазоны нельзя разделить, появляются jumbo chunks.

### Подвох 2. Запросы без ключа

Каждый уходит на все шарды: кластер не масштабирует такое чтение.

### Подвох 3. Подключение к шарду напрямую

Обходит `mongos` и метаданные; можно увидеть «сиротские» документы.

## Чек-лист code review

- [ ] Ключ есть в частых запросах
- [ ] Не монотонный и с высокой кардинальностью
- [ ] Уникальные индексы начинаются с ключа
- [ ] Приложение ходит через `mongos`
- [ ] Окно балансировщика продумано
- [ ] Шардирование действительно нужно

## Вопросы с собеседований

**1. Что делает `mongos`?**

<details><summary>Ответ</summary>

Маршрутизирует запросы по метаданным.

</details>

**2. Что такое shard key?**

<details><summary>Ответ</summary>

Поле(я), по которым делят данные.

</details>

**3. Hashed против range?**

<details><summary>Ответ</summary>

Равномерность против эффективных диапазонных запросов.

</details>

**4. Что такое scatter-gather?**

<details><summary>Ответ</summary>

Запрос на все шарды.

</details>

**5. Чем плох монотонный ключ?**

<details><summary>Ответ</summary>

Все записи в один диапазон.

</details>

**6. Подвох: можно ли поменять ключ?**

<details><summary>Ответ</summary>

Да, resharding, но это дорого.

</details>

**7. Что такое jumbo chunk?**

<details><summary>Ответ</summary>

Диапазон, который не разделить и не перенести обычным образом.

</details>

**8. Где метаданные?**

<details><summary>Ответ</summary>

На config серверах.

</details>

**9. Ограничение уникальности?**

<details><summary>Ответ</summary>

Ключ должен быть префиксом уникального индекса.

</details>

**10. Когда не нужно шардировать?**

<details><summary>Ответ</summary>

Пока хватает одной replica set.

</details>

## Шпаргалка

```text
mongos -> shards (replica sets) + config servers
key: high cardinality, even, not monotonic, used in queries
hashed = spread writes; range = targeted range scans
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Sharding](https://www.mongodb.com/docs/manual/sharding/)
- [MongoDB Manual: Shard keys](https://www.mongodb.com/docs/manual/core/sharding-shard-key/)
- [MongoDB Manual: Choose a shard key](https://www.mongodb.com/docs/manual/core/sharding-choose-a-shard-key/)
- [MongoDB Manual: Balancer](https://www.mongodb.com/docs/manual/core/sharding-balancer-administration/)
- [MongoDB Manual: Resharding](https://www.mongodb.com/docs/manual/core/sharding-reshard-a-collection/)
