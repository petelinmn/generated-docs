---
title: "Репликация: экспертная теория"
lang: ru
track: mongodb
kind: module
doc: expert
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Репликация: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Выборы

Протокол основан на Raft: узлы обмениваются heartbeat раз в 2 секунды; если primary молчит дольше `electionTimeoutMillis` (10 секунд по умолчанию), secondary начинает выборы. Голосующих участников не больше 7, всего узлов до 50. Чётное число голосов не повышает устойчивость; арбитр голосует, но данных не хранит.

## Rollback

Записи, не подтверждённые большинством, на старом primary после возвращения откатываются. `w: "majority"` защищает от этого.

## Отставание

`rs.printSecondaryReplicationInfo()` показывает отставание. Если secondary отстал больше, чем хранит oplog, ему нужна полная начальная синхронизация.

## Справочник

| Команда | Что делает |
|---|---|
| `rs.initiate`, `rs.add`, `rs.remove` | состав |
| `rs.status()`, `rs.conf()` | состояние и настройки |
| `rs.stepDown()` | добровольно уступить primary |
| `rs.printReplicationInfo()` | окно oplog |

| Параметр узла | Смысл |
|---|---|
| `priority` | шанс стать primary; 0 — никогда |
| `votes` | участие в выборах |
| `hidden`, `secondaryDelaySecs` | скрытый и отложенный узел |

## Подвохи

### Подвох 1. Чтение с secondary ради масштаба

Данные могут быть старыми, а при отказе остальные не выдержат нагрузку.

### Подвох 2. Два узла

Отказ одного оставляет без большинства; минимум три голоса.

### Подвох 3. Арбитр вместо данных

Подтверждение `majority` становится труднее при отказе узла с данными.

## Чек-лист code review

- [ ] Не меньше трёх голосующих
- [ ] Узлы в разных зонах
- [ ] `w: majority` для важных данных
- [ ] Мониторится отставание и окно oplog
- [ ] Приложение переживает смену primary
- [ ] Драйверу указаны несколько узлов и имя набора

## Вопросы с собеседований

**1. Что такое replica set?**

<details><summary>Ответ</summary>

Группа узлов с копиями данных.

</details>

**2. Кто принимает записи?**

<details><summary>Ответ</summary>

Primary.

</details>

**3. Что такое oplog?**

<details><summary>Ответ</summary>

Ограниченный журнал операций для репликации.

</details>

**4. Когда начинаются выборы?**

<details><summary>Ответ</summary>

Primary недоступен дольше таймаута.

</details>

**5. Подвох: два узла из двух — надёжно?**

<details><summary>Ответ</summary>

Нет, отказ одного лишает большинства.

</details>

**6. Что такое rollback?**

<details><summary>Ответ</summary>

Отмена неподтверждённых записей старого primary.

</details>

**7. Зачем read preference?**

<details><summary>Ответ</summary>

Выбирать, откуда читать.

</details>

**8. Что такое арбитр?**

<details><summary>Ответ</summary>

Голосующий узел без данных.

</details>

**9. Можно ли запретить узлу быть primary?**

<details><summary>Ответ</summary>

`priority: 0`.

</details>

**10. Что делает отложенный узел?**

<details><summary>Ответ</summary>

Хранит старое состояние на случай ошибки человека.

</details>

## Шпаргалка

```text
1 primary + secondaries, oplog, majority election
rs.status() rs.conf() rs.stepDown()
heartbeat 2 s, electionTimeoutMillis 10 s
no majority -> no primary -> no writes
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
