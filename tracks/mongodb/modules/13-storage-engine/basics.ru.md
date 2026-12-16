---
title: "Движок хранения: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Движок хранения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../05-indexes/overview.ru.md), [Репликация](../09-replication/overview.ru.md) · **Время:** ~2 ч

Модуль о том, как MongoDB хранит данные на диске и в памяти. Вывод скопирован из запуска в `mongosh` на MongoDB 8.3 (Docker, replica set из одного узла); идентификаторы и время у вас будут другими.

## Сжатие

```javascript
for (const [name, compressor] of [["plain", "none"], ["snappy", "snappy"], ["zstd", "zstd"]]) {
  db.createCollection(name, { storageEngine: { wiredTiger: { configString: "block_compressor=" + compressor } } });
  const docs = [];
  for (let i = 0; i < 20000; i++) docs.push({ _id: i, city: "London", note: "the quick brown fox ".repeat(10) });
  db[name].insertMany(docs);
}
db.adminCommand({ fsync: 1 });   // flush to disk before measuring
for (const name of ["plain", "snappy", "zstd"]) {
  const s = db[name].stats();
  print(name.padEnd(7), "data KB", Math.round(s.size / 1024), "| disk KB", Math.round(s.storageSize / 1024));
}
```

```text
plain   data KB 4727 | disk KB 5192
snappy  data KB 4727 | disk KB 548
zstd    data KB 4727 | disk KB 196
```

Одни и те же данные занимают разное место: по умолчанию коллекции сжимаются `snappy`, `zstd` сжимает сильнее за счёт CPU. Повторяющиеся данные теста сжимаются необычно хорошо; реальный коэффициент скромнее.

## Кэш

```javascript
const c = db.serverStatus().wiredTiger.cache;
print("cache limit, MB:", Math.round(c["maximum bytes configured"] / 1024 / 1024));
print("used not above limit:", c["bytes currently in the cache"] <= c["maximum bytes configured"]);
print("engine:", db.serverStatus().storageEngine.name)
```

```text
cache limit, MB: 15472
used not above limit: true
engine: wiredTiger
```

По умолчанию кэш WiredTiger — 50% от (RAM − 1 ГБ), но не меньше 256 МБ.

## Что запомнить

- WiredTiger
- Сжатие экономит диск
- Кэш важнее всего
- Journal + checkpoint
- Место переиспользуется

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
