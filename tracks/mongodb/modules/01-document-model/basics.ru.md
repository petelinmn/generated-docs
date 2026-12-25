---
title: "Документная модель: базовая теория"
lang: ru
track: mongodb
kind: module
doc: basics
slug: 01-document-model
part: 1
tags: [mongodb, document-model, bson, nosql]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-24
---

# Документная модель: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [SQL](../../../sql/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Для сравнения с реляционной базой достаточно знаний SQL: таблицы и строки заменяются коллекциями и документами. К концу модуля читатель умеет:

- записывать и читать документ со вложенными объектами и массивами;
- называть типы BSON и понимать, чем они важны;
- сопоставлять понятия SQL и MongoDB и объяснять, что значит «гибкая схема».

## Модель: папка с документами

В реляционной базе данные раскладываются по таблицам, а связи восстанавливаются соединениями. В MongoDB единица хранения — **документ** (document): JSON-подобная запись, внутри которой могут лежать вложенные объекты и массивы. Аналогия — папка с бумагами по одному заказу: счёт, список товаров и адрес лежат вместе, а не в трёх разных шкафах. Документы хранятся в **коллекциях** (collection) — аналоге таблиц. Хранится документ в двоичном формате **BSON** (binary JSON): он похож на JSON, но добавляет типы — дату, `ObjectId`, точное десятичное число `Decimal128`, и поэтому «число» в MongoDB бывает разным.

```mermaid
flowchart LR
  DB["database"] --> C["collection"]
  C --> D1["document"]
  C --> D2["document"]
  D1 --> F["fields: scalars, objects, arrays"]
```

## Подготовка

Примеры запускаются в оболочке `mongosh` против MongoDB 8.3. Сервер удобно поднять в контейнере с набором реплик из одного узла (набор реплик нужен модулям про транзакции и потоки изменений, остальным он не мешает). Контейнер одноразовый: `docker rm -f learn-mongo` удаляет его вместе с данными.

```bash
docker run -d --name learn-mongo -p 27017:27017 mongo:8 --replSet rs0 --bind_ip_all
docker exec learn-mongo mongosh --quiet --eval 'rs.initiate({_id: "rs0", members: [{_id: 0, host: "localhost:27017"}]})'
docker exec -it learn-mongo mongosh
```

В открывшемся приглашении `mongosh` выберите базу и выполняйте примеры подряд (база создаётся при первой записи):

```javascript
use shop
```

Разделы ниже выполняются подряд в пустой коллекции `products`. Выводы `mongosh` показаны так, как их печатает оболочка; идентификаторы `ObjectId` и время на другой машине будут другими.

## Документ

```javascript
db.products.insertOne({
  _id: 1,
  name: "Laptop",
  price: NumberDecimal("999.90"),
  tags: ["computer", "office"],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate("2026-01-15")
});
db.products.findOne({ _id: 1 })
```

```text
{
  _id: 1,
  name: 'Laptop',
  price: Decimal128('999.90'),
  tags: [ 'computer', 'office' ],
  spec: { ramGb: 16, ssdGb: 512 },
  added: ISODate('2026-01-15T00:00:00.000Z')
}
```

Вложенный объект `spec` и массив `tags` — часть документа, соединения не нужны. `_id` уникален в коллекции; если его не задать, драйвер добавит `ObjectId`.

## Соответствие понятий

| SQL | MongoDB |
|---|---|
| база | база |
| таблица | коллекция |
| строка | документ |
| столбец | поле |
| первичный ключ | `_id` |
| join | вложение или `$lookup` |

## Разные поля

```javascript
db.products.insertOne({ _id: 2, name: "Mug", price: NumberDecimal("7.50"), colour: "red" });
db.products.find({}, { _id: 0, name: 1, colour: 1, "spec.ramGb": 1 }).toArray()
```

```text
[
  { name: 'Laptop', spec: { ramGb: 16 } },
  { name: 'Mug', colour: 'red' }
]
```

У `Mug` нет `spec`, и это допустимо.

## Сценарий: типы BSON и свободная схема

Коллекция `items`, в которую цена одного товара попала числом, а другого — строкой. Эксперимент показывает, что база не отвергает такие документы, как тип влияет на запросы и суммы и чем `Decimal128` отличается от обычного числа с плавающей точкой. Результаты печатает функция `print`, поэтому массивы выводятся компактнее, чем в интерактивном `mongosh`; `.acknowledged` скрывает случайный идентификатор вставки.

```javascript
db.items.insertOne({ title: "Pen", price: 1.1 }).acknowledged

db.items.insertOne({ title: "Pad", price: "1.10" }).acknowledged

db.items.find({}, { _id: 0, title: 1, price: 1 }).sort({ title: 1 })

db.items.find({ price: { $type: "string" } }, { _id: 0, title: 1 })

db.items.countDocuments({ _id: { $type: "objectId" } })

db.items.aggregate([{ $group: { _id: null, total: { $sum: "$price" } } }])

0.1 + 0.2

db.items.aggregate([{ $limit: 1 }, { $project: { _id: 0, s: { $add: [NumberDecimal("0.1"), NumberDecimal("0.2")] } } }])

db.items.insertOne({ _id: 7, title: "Cup" }).acknowledged

db.items.insertOne({ _id: 7, title: "Another cup" })
```

```text
db.items.insertOne({ title: "Pen", price: 1.1 }).acknowledged
true
db.items.insertOne({ title: "Pad", price: "1.10" }).acknowledged
true
db.items.find({}, { _id: 0, title: 1, price: 1 }).sort({ title: 1 })
[ { title: 'Pad', price: '1.10' }, { title: 'Pen', price: 1.1 } ]
db.items.find({ price: { $type: "string" } }, { _id: 0, title: 1 })
[ { title: 'Pad' } ]
db.items.countDocuments({ _id: { $type: "objectId" } })
2
db.items.aggregate([{ $group: { _id: null, total: { $sum: "$price" } } }])
[ { _id: null, total: 1.1 } ]
0.1 + 0.2
0.30000000000000004
db.items.aggregate([{ $limit: 1 }, { $project: { _id: 0, s: { $add: [NumberDecimal("0.1"), NumberDecimal("0.2")] } } }])
[ { s: Decimal128('0.3') } ]
db.items.insertOne({ _id: 7, title: "Cup" }).acknowledged
true
db.items.insertOne({ _id: 7, title: "Another cup" })
Uncaught MongoServerError: E11000 duplicate key error collection: m_01.items index: _id_ dup key: { _id: 7 }
```

### Разбор

- Обе вставки прошли: схема гибкая, коллекция не требует одного типа для поля `price`. У `Pen` цена — число `1.1`, у `Pad` — строка `'1.10'`.
- Запрос по `$type: "string"` находит только `Pad`: типы входят в сравнение, и `'1.10'` не равно `1.1`. Ошибки такого рода база не ловит, её ловит схема валидации (модуль о валидации).
- Идентификатор, не заданный явно, драйвер или сервер создают сам: оба документа получили `ObjectId` (счётчик 2).
- `$sum` игнорирует нечисловые значения: сумма равна `1.1`, а строка `'1.10'` в неё не попала. Молчаливое занижение итога — типичный след смешанных типов.
- `0.1 + 0.2` в JavaScript равно `0.30000000000000004`: числа с плавающей точкой хранятся в двоичном виде. Для денег используют `Decimal128`: `$add` двух `Decimal128` даёт точное `0.3`.
- Явный `_id: 7` принят, а повторная вставка с тем же `_id` отклонена ошибкой `E11000 duplicate key`: `_id` всегда уникален в коллекции.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| данные естественно образуют агрегат (заказ со строками, профиль с адресами) | документ со вложенными данными | раскладывание по пяти таблицам |
| у объектов разные наборы полей (каталог товаров) | гибкая схема | таблица с десятками пустых столбцов |
| сложные связи «многие ко многим», много соединений | реляционная база ([SQL](../../../sql/overview.ru.md)) | документы со ссылками друг на друга |
| строгие транзакции между многими сущностями | реляционная база, хотя транзакции в MongoDB есть | денормализованные документы |
| деньги и точные суммы | `Decimal128` | `double`: накапливает погрешность |
| быстрый прототип с меняющейся структурой | MongoDB | схема, которую приходится часто мигрировать |

Сравнение с аналогами: Реляционная база ([PostgreSQL](../../../postgresql/overview.ru.md), [SQL](../../../sql/overview.ru.md)) хранит данные нормализованно и обеспечивает целостность ограничениями; соединения собирают данные при чтении. Документная база хранит данные так, как их читает приложение, и экономит соединения, но дубликаты и согласованность остаются на совести разработчика. PostgreSQL умеет хранить JSON (`jsonb`), поэтому для небольшой доли «документных» данных отдельная СУБД не нужна. Графовые, колоночные ([ClickHouse](../../../clickhouse/overview.ru.md)) и ключ-значение ([Redis](../../../redis/overview.ru.md)) базы решают другие задачи.

## Попробуйте сами

1. Что произойдёт, если вставить в коллекцию документ без поля `_id`?
2. Почему сумма `$sum` по полю `price` оказалась равна `1.1`, хотя документов с ценой два?
3. Почему для денег выбирают `Decimal128`, а не обычное число?

<details>
<summary>Ответы</summary>

1. Драйвер или сервер добавит `_id` типа `ObjectId`: поле есть у каждого документа и уникально в коллекции (раздел «Документ», сценарий).
2. У второго документа `price` — строка `'1.10'`, а `$sum` игнорирует нечисловые значения (сценарий).
3. Число с плавающей точкой хранится в двоичном виде и даёт погрешности (`0.1 + 0.2`), `Decimal128` хранит десятичную дробь точно (сценарий).

</details>

## Итоги

- Документ — JSON-подобная запись с вложенными объектами и массивами; документы лежат в коллекциях.
- BSON добавляет к JSON типы: `ObjectId`, дату, `Decimal128`; тип значения участвует в запросах и суммах.
- `_id` есть у каждого документа и уникален в коллекции; максимальный размер документа — 16 МиБ.
- Схема гибкая, но не отсутствует: за её единообразие отвечает приложение или валидация.
- Связи между данными либо вкладывают в документ, либо хранят ссылками и собирают через `$lookup`.

**Дальше:** один документ записан и прочитан. Полный набор операций — вставка, поиск, изменение и удаление — в [модуле 02](../02-crud/basics.ru.md).

## Связанные материалы

- [Продвинутая](advanced.ru.md)
- [Экспертная](expert.ru.md)

## Источники

- [MongoDB Manual: Documents](https://www.mongodb.com/docs/manual/core/document/)
- [MongoDB Manual: BSON types](https://www.mongodb.com/docs/manual/reference/bson-types/)
- [MongoDB Manual: Limits and thresholds](https://www.mongodb.com/docs/manual/reference/limits/)
- [MongoDB Manual: ObjectId](https://www.mongodb.com/docs/manual/reference/method/ObjectId/)
