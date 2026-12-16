---
title: "Движок хранения: продвинутая теория"
lang: ru
track: mongodb
kind: module
doc: advanced
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Движок хранения: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Индексы

```javascript
db.plain.createIndex({ city: 1 });
const s = db.plain.stats();
print("indexes:", Object.keys(s.indexSizes).join(", "));
print("index smaller than data:", s.totalIndexSize < s.size)
```

```text
indexes: _id_, city_1
index smaller than data: true
```

Индексы хранятся отдельно и используют префиксное сжатие.

## Удаление не возвращает место сразу

```javascript
const info = () => {
  for (let i = 0; i < 2; i++) { db.adminCommand({ fsync: 1 }); sleep(1000); }   // wait for checkpoints
  const s = db.plain.stats();
  return "file KB " + s.storageSize / 1024 + " | reusable KB " + s.wiredTiger["block-manager"]["file bytes available for reuse"] / 1024;
};
print("before:      ", info());
db.plain.deleteMany({ _id: { $gte: 5000 } });
print("after delete:", info());
```

```text
before:       file KB 5192 | reusable KB 0
after delete: file KB 10488 | reusable KB 5188
```

Файл не уменьшился (в этом запуске даже вырос: контрольная точка записала новые версии страниц рядом со старыми), но значительная часть внутри него помечена как свободная и будет занята новыми данными. Вернуть место ОС может команда `compact`; на маленьком файле из этого примера она ничего не освободила.

## Что происходит при записи

1. Изменение в кэше (страница становится «грязной»).
2. Запись в journal (сбрасывается на диск периодически, при `j: true` — сразу).
3. Раз в 60 секунд — контрольная точка записывает согласованное состояние в файлы данных.

## Связанные материалы

- [Базовая](basics.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
