---
title: "Практикум: Транзакции и согласованность"
lang: ru
track: mongodb
kind: module
doc: practice
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Практикум: Транзакции и согласованность

🌐 **Русский** · [English](practice.en.md)

Перевод денег сначала ломается посередине, затем выполняется транзакцией. Две транзакции сталкиваются, и видно, кто проиграл.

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
db.acc.insertMany([{ _id: "A", sum: 100 }, { _id: "B", sum: 0 }]).acknowledged
EOT
```

```text
true
```

## Часть 1. Сбой без транзакции

```bash
m <<'EOT'
db.acc.updateOne({ _id: "A" }, { $inc: { sum: -30 } }).modifiedCount; throw new Error("crash before the second write")
db.acc.find()
EOT
```

```text
Error: crash before the second write
[ { _id: 'A', sum: 70 }, { _id: 'B', sum: 0 } ]
```

**Проверка:** 30 списаны и никуда не пришли.

## Часть 2. Транзакция

```bash
m <<'EOT'
db.acc.updateOne({ _id: "A" }, { $set: { sum: 100 } }).modifiedCount
s = db.getMongo().startSession(); a = s.getDatabase("shop").acc; s.startTransaction()
a.updateOne({ _id: "A" }, { $inc: { sum: -30 } }).modifiedCount
"outside: " + db.acc.findOne({ _id: "A" }).sum + ", inside: " + a.findOne({ _id: "A" }).sum
s.abortTransaction()
db.acc.find()
s.startTransaction(); a.updateOne({ _id: "A" }, { $inc: { sum: -30 } }); a.updateOne({ _id: "B" }, { $inc: { sum: 30 } }); s.commitTransaction()
db.acc.find()
EOT
```

```text
1
1
outside: 100, inside: 70
[ { _id: 'A', sum: 100 }, { _id: 'B', sum: 0 } ]
[ { _id: 'A', sum: 70 }, { _id: 'B', sum: 30 } ]
```

**Проверка:** до фиксации изменение видно только внутри сеанса; откат вернул 100, фиксация изменила обе записи.

## Часть 3. Конфликт

```bash
m <<'EOT'
s1 = db.getMongo().startSession(); s1.startTransaction(); s1.getDatabase("shop").acc.updateOne({ _id: "A" }, { $inc: { sum: 1 } }).modifiedCount
s2 = db.getMongo().startSession(); s2.startTransaction(); try { s2.getDatabase("shop").acc.updateOne({ _id: "A" }, { $inc: { sum: 1 } }) } catch (e) { e.codeName + " " + e.errorLabels }
s1.commitTransaction()
EOT
```

```text
1
WriteConflict TransientTransactionError
```

**Проверка:** вторая транзакция не ждёт, а сразу получает `WriteConflict`. Метка `TransientTransactionError` значит, что её можно повторить целиком.

## Часть 4. Повтор

```bash
m <<'EOT'
s = db.getMongo().startSession(); tries = 0
s.withTransaction(() => { tries++; const a = s.getDatabase("shop").acc; a.findOne({ _id: "A" }); if (tries === 1) { db.acc.updateOne({ _id: "A" }, { $inc: { sum: 5 } }) }; a.updateOne({ _id: "A" }, { $inc: { sum: 1 } }) }); tries
db.acc.findOne({ _id: "A" })
EOT
```

```text
0
2
{ _id: 'A', sum: 77 }
```

**Проверка:** `withTransaction` выполнила функцию дважды, и оба изменения сохранились. Поэтому в ней не должно быть действий вроде отправки письма.

## Часть 5. Снимок

```bash
m <<'EOT'
s = db.getMongo().startSession(); s.startTransaction({ readConcern: { level: "snapshot" } }); s.getDatabase("shop").acc.findOne({ _id: "B" }).sum
db.acc.updateOne({ _id: "B" }, { $set: { sum: 999 } }).modifiedCount
s.getDatabase("shop").acc.findOne({ _id: "B" }).sum
s.commitTransaction(); db.acc.findOne({ _id: "B" }).sum
EOT
```

```text
30
1
30
999
```

**Проверка:** внутри транзакции значение не изменилось, хотя снаружи оно уже другое.

## Часть 6. Подтверждение записи

```bash
m <<'EOT'
try { db.acc.insertOne({ _id: "C" }, { writeConcern: { w: 3, wtimeout: 1000 } }) } catch (e) { e.codeName + ": " + e.message }
db.acc.countDocuments({ _id: "C" })
EOT
```

```text
UnsatisfiableWriteConcern: Not enough data-bearing nodes
1
```

**Проверка:** узел один, а подтверждения ждут от трёх. Сервер сообщил об ошибке, но документ записан: ошибка подтверждения не отменяет запись.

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
