---
title: "Data Guard: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Транспорт и применение

`SYNC` — `LGWR` ждёт подтверждения записи в standby redo log; `ASYNC` — отправка следом. Fast Sync (`SYNC NOAFFIRM`) не ждёт записи на диск. Пропущенные журналы standby дозапрашивает сам (gap resolution). Real-time apply применяет redo из standby redo logs, не дожидаясь архивации.

## Наблюдение

```sql
SELECT name, value FROM v$dataguard_stats WHERE name IN ('transport lag', 'apply lag');
SELECT process, status, sequence# FROM v$managed_standby;
```

## После failover

Старую основную базу возвращают как standby: `REINSTATE` (нужен Flashback Database) или пересоздают. Fast-Start Failover с наблюдателем переключает автоматически.

## Что Data Guard не заменяет

Ошибочный `DELETE` реплицируется вместе с остальным redo — нужны копии и Flashback. Для репликации части таблиц или между версиями используют GoldenGate или логический standby.

## Справочник

| Термин | Значение |
|---|---|
| primary | основная база |
| standby | резервная |
| switchover | плановый обмен ролями без потерь |
| failover | аварийное назначение standby основной |
| transport lag | redo ещё не доставлен |
| apply lag | доставлен, но не применён |
| broker (`DGMGRL`) | управление конфигурацией |
| FSFO, observer | автоматический failover |

| Лицензия | Что даёт |
|---|---|
| Data Guard (EE) | standby и переключение |
| Active Data Guard | чтение при применении, дополнительные функции |

## Подвохи

### Подвох 1. Открытый на чтение standby

Открытие physical standby на чтение при работающем apply требует отдельной лицензии Active Data Guard.

### Подвох 2. `NOLOGGING`

Без `FORCE LOGGING` прямые загрузки дадут на standby повреждённые блоки.

### Подвох 3. Maximum Protection и один standby

Потеря standby или сети останавливает основную базу.

## Чек-лист code review

- [ ] Выбран режим защиты по RPO и задержке
- [ ] Включён `FORCE LOGGING`
- [ ] Мониторятся transport и apply lag
- [ ] Переключение репетируется
- [ ] Приложение подключается к сервису роли
- [ ] Есть план возврата старой основной базы

## Вопросы с собеседований

**1. Что такое standby?**

<details><summary>Ответ</summary>

База, применяющая redo основной.

</details>

**2. Switchover против failover?**

<details><summary>Ответ</summary>

Плановый без потерь против аварийного.

</details>

**3. Physical против logical?**

<details><summary>Ответ</summary>

Блочная копия против применения SQL.

</details>

**4. Какие режимы защиты?**

<details><summary>Ответ</summary>

Performance, Availability, Protection.

</details>

**5. Подвох: спасёт ли Data Guard от `DROP TABLE`?**

<details><summary>Ответ</summary>

Нет, удаление реплицируется (не считая delay и Flashback).

</details>

**6. Что такое apply lag?**

<details><summary>Ответ</summary>

Отставание применения.

</details>

**7. Что делает брокер?**

<details><summary>Ответ</summary>

Управляет конфигурацией и переключениями.

</details>

**8. Зачем standby redo logs?**

<details><summary>Ответ</summary>

Синхронная передача и real-time apply.

</details>

**9. Что такое reinstate?**

<details><summary>Ответ</summary>

Возврат бывшей основной базы в роли standby.

</details>

**10. Входит ли в Free?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

```text
primary -> redo -> standby
MaxPerformance (async) / MaxAvailability (sync) / MaxProtection
dgmgrl: SHOW CONFIGURATION; SWITCHOVER; FAILOVER
watch transport lag and apply lag
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Data Guard Concepts and Administration](https://docs.oracle.com/en/database/oracle/oracle-database/26/sbydb/index.html)
- [Data Guard Broker](https://docs.oracle.com/en/database/oracle/oracle-database/26/dgbkr/index.html)
