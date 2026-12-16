---
title: "Упражнения: движок хранения"
lang: ru
track: mongodb
kind: module
doc: exercises
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
status: draft
updated: 2026-12-16
---

# Упражнения: движок хранения

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Сравнение

Сравните размер коллекции с `zstd` и `zlib`.

<details><summary>Подсказка</summary>

`block_compressor`.

</details>

<details><summary>Решение</summary>

```javascript
db.createCollection("zlib", { storageEngine: { wiredTiger: { configString: "block_compressor=zlib" } } })
```

</details>

## 2. Кэш

Задайте кэш 1 ГБ в контейнере.

<details><summary>Подсказка</summary>

Флаг mongod.

</details>

<details><summary>Решение</summary>

```bash
docker run -d mongo:8 --wiredTigerCacheSizeGB 1
```

</details>

## 3. Мониторинг

Какие метрики смотреть при росте задержек?

<details><summary>Подсказка</summary>

Кэш.

</details>

<details><summary>Решение</summary>

«bytes currently in the cache», «tracked dirty bytes», вытеснение потоками приложения, очереди в `serverStatus().globalLock`.

</details>
