---
title: "Практикум: Валидация схемы и её эволюция"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 10-schema-validation
part: 2
tags: [mongodb, schema-validation, json-schema, schema-versioning, migration]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Валидация схемы и её эволюция

🌐 **Русский** · [English](practice.en.md)

Правила вводятся в коллекцию, где уже есть плохие документы: сначала нарушители находятся, затем исправляются, затем правила становятся строгими.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужны Docker и терминал bash (в Windows — Git Bash). Сервер — набор реплик из одного узла. Функция `m` передаёт команды в оболочку `mongosh` и убирает её приглашение, чтобы был виден только результат. То же самое можно вводить вручную: `docker exec -it mongo-practice mongosh shop`.

```bash
docker run -d --name mongo-practice mongo:8 --replSet rs0 --bind_ip_all >/dev/null
m() { docker exec -i mongo-practice mongosh --quiet shop | sed -E 's/^(([a-z0-9]+ \[[^]]*\] )?[a-z]+> |\.\.\. ?|\| )+//' | sed '/^$/d'; }
until docker exec mongo-practice mongosh --quiet --eval 'db.version()' 2>/dev/null; do sleep 1; done
docker exec mongo-practice mongosh --quiet --eval 'rs.initiate({_id: "rs0", members: [{_id: 0, host: "localhost:27017"}]}).ok'
until docker exec mongo-practice mongosh --quiet --eval 'db.hello().isWritablePrimary' | grep true; do sleep 1; done
```

```text
8.3.18
1
true
```

```bash
m <<'EOT'
db.users.insertMany([{ _id: 1, email: "ann@example.com", age: 30 }, { _id: 2, email: "bob@example.com", age: "41" }, { _id: 3, age: 25 }]).acknowledged
EOT
```

```text
true
```

## Часть 1. Найти нарушителей

```bash
cat > rules.js <<'EOT'
rules = { $jsonSchema: { bsonType: "object", required: ["email", "age"], properties: { email: { bsonType: "string", pattern: "@", description: "must contain @" }, age: { bsonType: "int", minimum: 0, maximum: 150 } } } }
EOT
docker cp rules.js mongo-practice:/rules.js 2>/dev/null
m <<'EOT'
load("/rules.js")
db.users.find({ $nor: [rules] })
EOT
```

```text
true
[
  { _id: 2, email: 'bob@example.com', age: '41' },
  { _id: 3, age: 25 }
]
```

**Проверка:** найдены документ с возрастом-строкой и документ без почты. Коллекция ещё не изменилась.

## Часть 2. Сначала предупреждать

```bash
m <<'EOT'
load("/rules.js")
db.runCommand({ collMod: "users", validator: rules, validationAction: "warn" }).ok
db.users.insertOne({ _id: 4, email: "no-at", age: 20 }).acknowledged
EOT
sleep 1; docker logs mongo-practice 2>&1 | grep -c 'Document would fail validation'
```

```text
true
1
true
1
```

**Проверка:** документ принят, но в журнале сервера есть запись о нарушении.

## Часть 3. Запретить

```bash
m <<'EOT'
db.runCommand({ collMod: "users", validationAction: "error", validationLevel: "moderate" }).ok
try { db.users.insertOne({ _id: 5, email: "x", age: 200 }) } catch (e) { e.errInfo.details.schemaRulesNotSatisfied[0].propertiesNotSatisfied.map(p => p.propertyName + ": " + p.details.map(d => d.operatorName + ", got " + d.consideredValue)) }
db.users.updateOne({ _id: 3 }, { $set: { age: 26 } }).modifiedCount
try { db.users.updateOne({ _id: 1 }, { $set: { age: "thirty" } }) } catch (e) { e.message }
EOT
```

```text
1
[ 'email: pattern, got x', 'age: maximum, got 200' ]
1
Plan executor error during update :: caused by :: Document failed validation
```

**Проверка:** уровень `moderate` разрешает менять старый плохой документ, но не портить правильный. Ошибка называет поле и нарушенное правило.

## Часть 4. Исправить данные

```bash
m <<'EOT'
load("/rules.js")
db.users.updateMany({ age: { $type: "string" } }, [{ $set: { age: { $toInt: "$age" } } }]).modifiedCount
db.users.updateMany({ email: { $not: /@/ } }, { $set: { email: "unknown@example.com" } }).modifiedCount
db.users.countDocuments({ $nor: [rules] })
db.runCommand({ collMod: "users", validationLevel: "strict" }).ok
db.users.find()
EOT
```

```text
true
1
2
0
1
[
  { _id: 1, email: 'ann@example.com', age: 30 },
  { _id: 2, email: 'bob@example.com', age: 41 },
  { _id: 3, age: 26, email: 'unknown@example.com' },
  { _id: 4, email: 'unknown@example.com', age: 20 }
]
```

**Проверка:** нарушителей не осталось, и правила можно сделать строгими.

## Часть 5. Ловушка целых чисел

```bash
m <<'EOT'
try { db.users.insertOne({ _id: 6, email: "a@b", age: 20.5 }) } catch (e) { e.message }
try { db.users.insertOne({ _id: 7, email: "a@b", age: Long("20") }) } catch (e) { e.message }
db.users.insertOne({ _id: 8, email: "a@b", age: 20 }).acknowledged
EOT
```

```text
Document failed validation
Document failed validation
true
```

**Проверка:** `bsonType: "int"` отклоняет и 64-разрядное целое. Если драйвер отправляет `long`, разрешите оба типа: `["int", "long"]`.

## Убрать за собой

```bash
docker rm -f -v mongo-practice
```

```text
mongo-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
