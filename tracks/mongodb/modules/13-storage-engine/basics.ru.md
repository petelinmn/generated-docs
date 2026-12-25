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
updated: 2026-12-24
---

# Движок хранения: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [Индексы](../05-indexes/overview.ru.md), [Репликация](../09-replication/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

В [модуле 05](../05-indexes/basics.ru.md) индексы ускоряли запросы, а в [модуле 09](../09-replication/basics.ru.md) данные копировались между узлами. Теперь разбирается, как узел хранит данные на диске и в памяти. К концу модуля читатель умеет:

- назвать движок хранения MongoDB и его основные части (кэш, журнал, контрольные точки);
- выбрать алгоритм сжатия коллекции и измерить результат;
- оценить место, которое занимают данные и индексы, и понять, как задан размер кэша.

## Модель: склад с оперативным столом

Данные постоянно лежат на диске, но работать с ними удобнее в оперативной памяти. Движок хранения (storage engine) — это «склад»: он решает, как упаковать данные в файлы, что держать в памяти и как не потерять запись при сбое питания. С MongoDB по умолчанию работает **WiredTiger**: данные хранятся в сжатых страницах, часто используемые страницы лежат в **кэше** (cache) — на «оперативном столе», а изменения сначала записываются в **журнал** (journal), чтобы после сбоя их можно было восстановить, и периодически сбрасываются на диск контрольными точками (checkpoints). По умолчанию кэш занимает половину оперативной памяти за вычетом гигабайта (но не меньше 256 МБ); остальное остаётся файловому кэшу операционной системы.

```mermaid
flowchart LR
  W["write"] --> C["WiredTiger cache"]
  W --> J["journal"]
  C -->|"checkpoint"| D["compressed data files"]
  J -.->|"recovery after a crash"| C
```

## Подготовка

Примеры выполняются в `mongosh` на подключённой к MongoDB 8.3 базе, как в [модуле 01](../01-document-model/basics.ru.md). Разделы создают коллекции `plain`, `snappy` и `zstd`, сценарий — `t_none`, `t_snappy` и `t_zstd`; чтобы выполнить примеры заново, коллекции сбрасывают через `db.<имя>.drop()`. Размер кэша в разделе «Кэш» зависит от оперативной памяти машины.

```javascript
use shop
```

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

## Сценарий: сжатие на реалистичном тексте и цена индекса

Те же три алгоритма сжатия, но документы содержат «похожий на текст» набор слов, который порождает детерминированная функция, а не одну повторяющуюся строку. Затем к сжатой коллекции добавляется индекс по тексту, и сравниваются размеры данных, диска и индекса.

```javascript
const words = ["alpha", "bravo", "charlie", "delta", "echo", "foxtrot", "golf", "hotel", "india", "juliet", "kilo", "lima", "mike", "november", "oscar", "papa"]

const text = n => { let x = n * 2654435761 % 4294967296, out = []; for (let i = 0; i < 40; i++) { x = (x * 1103515245 + 12345) % 2147483648; out.push(words[x % 16]); } return out.join(" "); }

for (const [name, compressor] of [["t_none", "none"], ["t_snappy", "snappy"], ["t_zstd", "zstd"]]) {
  db.createCollection(name, { storageEngine: { wiredTiger: { configString: "block_compressor=" + compressor } } });
  db[name].insertMany(Array.from({ length: 20000 }, (_, i) => ({ _id: i, note: text(i) })));
}
db.adminCommand({ fsync: 1 });
for (const name of ["t_none", "t_snappy", "t_zstd"]) {
  const s = db[name].stats();
  print(name.padEnd(7), "data KB", Math.round(s.size / 1024), "| disk KB", Math.round(s.storageSize / 1024));
}

db.t_snappy.createIndex({ note: 1 })

const st = db.t_snappy.stats(); print("data KB", Math.round(st.size / 1024), "| disk KB", Math.round(st.storageSize / 1024), "| indexes KB", Math.round(st.totalIndexSize / 1024))

db.serverStatus().storageEngine.name

db.serverStatus().wiredTiger.cache["bytes currently in the cache"] <= db.serverStatus().wiredTiger.cache["maximum bytes configured"]
```

```text
const words = ["alpha", "bravo", "charlie", "delta", "echo", "foxtrot", "golf", "hotel", "india", "juliet", "kilo", "lima", "mike", "november", "oscar", "papa"]
const text = n => { let x = n * 2654435761 % 4294967296, out = []; for (let i = 0; i < 40; i++) { x = (x * 1103515245 + 12345) % 2147483648; out.push(words[x % 16]); } return out.join(" "); }
for (const [name, compressor] of [["t_none", "none"], ["t_snappy", "snappy"], ["t_zstd", "zstd"]]) {
  db.createCollection(name, { storageEngine: { wiredTiger: { configString: "block_compressor=" + compressor } } });
  db[name].insertMany(Array.from({ length: 20000 }, (_, i) => ({ _id: i, note: text(i) })));
}
db.adminCommand({ fsync: 1 });
for (const name of ["t_none", "t_snappy", "t_zstd"]) {
  const s = db[name].stats();
  print(name.padEnd(7), "data KB", Math.round(s.size / 1024), "| disk KB", Math.round(s.storageSize / 1024));
}
t_none  data KB 5159 | disk KB 5624
t_snappy data KB 5159 | disk KB 592
t_zstd  data KB 5159 | disk KB 280
db.t_snappy.createIndex({ note: 1 })
note_1
const st = db.t_snappy.stats(); print("data KB", Math.round(st.size / 1024), "| disk KB", Math.round(st.storageSize / 1024), "| indexes KB", Math.round(st.totalIndexSize / 1024))
data KB 5159 | disk KB 592 | indexes KB 1004
db.serverStatus().storageEngine.name
wiredTiger
db.serverStatus().wiredTiger.cache["bytes currently in the cache"] <= db.serverStatus().wiredTiger.cache["maximum bytes configured"]
true
```

### Разбор

- Объём данных (`data KB`) у всех трёх коллекций одинаков: это размер документов в BSON. На диске они отличаются: без сжатия коллекция занимает больше, чем данные (служебные структуры), `snappy` сжимает примерно в 9 раз, `zstd` примерно в 18. Такое сжатие даёт набор из 16 слов; реальный текст сжимается скромнее.
- Индекс по полю `note` занимает около 1 МБ: больше, чем сама сжатая коллекция (592 КБ). Индекс хранит значения полей в отсортированном виде, а сжатие данных на нём сказывается меньше. Поэтому индексы нужно учитывать при расчёте места и памяти.
- Движок хранения — WiredTiger, а его кэш не превышает заданного предела (`true`). Размер предела зависит от оперативной памяти машины.

## Когда что использовать

| Ситуация | Подходит | Не подходит, лучше |
|---|---|---|
| диск дороже процессора, данные текстовые | сжатие `zstd` | без сжатия |
| важна скорость при умеренном сжатии | `snappy` (по умолчанию) | `zstd`, если процессор загружен |
| данные уже сжаты (картинки, архивы) | без сжатия или `snappy` | `zstd`: тратит процессор впустую |
| рабочий набор не помещается в кэш | добавить память | увеличивать кэш до всей памяти: нужна и ОС |
| много индексов | учитывать место и память под индексы | индекс на каждое поле |
| данные должны пережить сбой питания | журнал включён (по умолчанию) | отключать журнал ради скорости |
| выбор `writeConcern` | `j: true` при строгих требованиях к сохранности ([модуль 08](../08-transactions-and-consistency/basics.ru.md)) | `w: 1` без журнала для важных данных |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) аналогичные роли у буферного кэша `shared_buffers`, журнала WAL и контрольных точек; различие в том, что PostgreSQL по умолчанию не сжимает основные данные таблиц, а WiredTiger сжимает. Структура страниц и деревьев внутри хранилищ разобрана в треке [внутреннего устройства баз данных](../../../databases-internals/overview.ru.md). В колоночных базах ([ClickHouse](../../../clickhouse/overview.ru.md)) сжатие работает по столбцам и обычно эффективнее.

## Попробуйте сами

1. Почему `data KB` у трёх коллекций одинаков, а `disk KB` различается?
2. Зачем движку журнал, если есть контрольные точки?
3. Почему размер индекса нужно учитывать отдельно от размера коллекции?

<details>
<summary>Ответы</summary>

1. `data KB` — размер документов в BSON, он не зависит от упаковки; `disk KB` зависит от алгоритма сжатия (сценарий).
2. Контрольная точка делается периодически, а журнал записывает изменения между ними и позволяет восстановить запись после сбоя (раздел «Модель»).
3. Индекс хранится отдельно и сжимается хуже: в сценарии индекс по тексту занял больше, чем сжатая коллекция.

</details>

## Итоги

- Движок хранения по умолчанию — WiredTiger: сжатие страниц, кэш, журнал и контрольные точки.
- Сжатие экономит диск: `snappy` по умолчанию, `zstd` сжимает сильнее ценой процессора.
- Размер данных и занимаемое место на диске — разные величины.
- Кэш по умолчанию занимает около половины памяти за вычетом гигабайта; остальное нужно ОС.
- Индексы занимают место и память, а сжатие на них действует слабее.

**Дальше:** данные лежат на диске и в кэше, а кто имеет право к ним обратиться? Безопасность и эксплуатация — в [модуле 14](../14-security-and-operations/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
