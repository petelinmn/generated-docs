---
title: "Движок хранения"
lang: ru
track: mongodb
kind: module
doc: overview
slug: 13-storage-engine
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Движок хранения

🌐 **Русский** · [English](overview.en.md)

## Коротко

Основной движок — **WiredTiger**: B-деревья, сжатие блоков, собственный кэш, MVCC, **journal** и контрольные точки. Понимание кэша и сжатия объясняет большинство вопросов о памяти и диске.

## Ключевые идеи

- WiredTiger
- Сжатие экономит диск
- Кэш важнее всего
- Journal + checkpoint
- Место переиспользуется

## Минимальный пример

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

## Когда это нужно

- **Нужно:** планирование диска и памяти, разбор задержек.
- **Не нужно:** тюнинг по умолчанию без измерений.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | сжатие и кэш |
| [2. Продвинутая](advanced.ru.md) | индексы, удаление, путь записи |
| [3. Экспертная](expert.ru.md) | MVCC, вытеснение, восстановление |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [Практикум](practice.ru.md) | все команды подряд: от пустого терминала до очистки |

## Связанные материалы

- [Следующий модуль: безопасность и эксплуатация](../14-security-and-operations/overview.ru.md)
- [Устройство баз данных](../../../databases-internals/overview.ru.md)
- [Linux: память и диски](../../../linux/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
