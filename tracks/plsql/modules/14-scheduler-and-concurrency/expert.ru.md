---
title: "Планировщик и параллельная работа: экспертная теория"
lang: ru
track: plsql
kind: module
doc: expert
slug: 14-scheduler-and-concurrency
part: 3
tags: [plsql, dbms-scheduler, job, dbms-lock, queue, skip-locked, concurrency]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Планировщик и параллельная работа: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Очередь на таблице

```sql
CREATE TABLE queue (id NUMBER PRIMARY KEY, status VARCHAR2(10) DEFAULT 'NEW' NOT NULL);
INSERT INTO queue (id) SELECT level FROM dual CONNECT BY level <= 5;
COMMIT;
```

```sql
CREATE OR REPLACE FUNCTION take_task RETURN NUMBER IS
  CURSOR c IS SELECT id FROM queue WHERE status = 'NEW' ORDER BY id FOR UPDATE SKIP LOCKED;
  v_id queue.id%TYPE;
BEGIN
  OPEN c;
  FETCH c INTO v_id;
  IF c%FOUND THEN
    UPDATE queue SET status = 'DONE' WHERE CURRENT OF c;
  END IF;
  CLOSE c;
  RETURN v_id;
END;
/
UPDATE queue SET status = status WHERE id = 1;
DECLARE
  PROCEDURE worker IS
    PRAGMA AUTONOMOUS_TRANSACTION;
  BEGIN
    DBMS_OUTPUT.PUT_LINE('the second worker got task ' || take_task);
    COMMIT;
  END;
BEGIN
  worker;
END;
/
ROLLBACK;
SELECT id, status FROM queue ORDER BY id;
```

```text
Function created.

1 row updated.

the second worker got task 2

PL/SQL procedure successfully completed.

Rollback complete.

        ID STATUS
---------- ----------
         1 NEW
         2 DONE
         3 NEW
         4 NEW
         5 NEW
```

Задачу 1 держит первый сеанс, второй взял следующую. Если обработчик упадёт, откат вернёт задачу в очередь. `FETCH` по одной строке важен: `FOR UPDATE` блокирует строки по мере выборки при `SKIP LOCKED`.

## Как устроен планировщик

Координатор (`CJQ0`) запускает рабочие процессы `Jnnn`; предел задаёт `JOB_QUEUE_PROCESSES`. Задание можно разбить на программу, расписание и класс; цепочки (`CHAIN`) связывают шаги по результату. `DBMS_JOB` — старый интерфейс.

## Очереди сообщений

Transactional Event Queues (и прежний Advanced Queuing) дают постановку и выборку сообщений внутри транзакции, подписчиков и задержки, а также доступ через JMS и Kafka-совместимый API.

> ⚠️ Проверить: примеры с очередями сообщений здесь не запускались.

## Справочник

| `DBMS_SCHEDULER` | Назначение |
|---|---|
| `CREATE_JOB` | создать |
| `ENABLE`, `DISABLE` | включить, выключить |
| `RUN_JOB`, `STOP_JOB` | запустить, остановить |
| `DROP_JOB` | удалить |
| `CREATE_PROGRAM`, `CREATE_SCHEDULE` | переиспользуемые части |
| `EVALUATE_CALENDAR_STRING` | проверить расписание |

| Расписание | Значение |
|---|---|
| `FREQ=MINUTELY; INTERVAL=5` | каждые 5 минут |
| `FREQ=DAILY; BYHOUR=2` | ежедневно в 2 часа |
| `FREQ=WEEKLY; BYDAY=MON,FRI` | понедельник и пятница |
| `FREQ=MONTHLY; BYMONTHDAY=-1` | последний день месяца |

| Согласование | Когда |
|---|---|
| блокировка строки | конкретные данные |
| `SKIP LOCKED` | очередь |
| `DBMS_LOCK` | целый процесс |
| очереди сообщений | передача между системами |

## Подвохи

### Подвох 1. Часовой пояс расписания

Задание с расписанием без явного пояса может сдвигаться при переходе на летнее время; задавайте `start_date` с именем региона.

### Подвох 2. `ROWNUM` с `FOR UPDATE SKIP LOCKED`

Ограничение строк применяется до пропуска занятых: можно не получить ничего. Выбирайте курсором по одной.

### Подвох 3. Блокировка переживает `COMMIT`

Без `release_on_commit` забытый `RELEASE` держит её до конца сеанса, что заметно с пулом соединений.

## Чек-лист code review

- [ ] Результат заданий мониторится
- [ ] Повторный запуск безопасен (идемпотентность)
- [ ] Есть защита от параллельного запуска
- [ ] Блокировки освобождаются и на ошибке
- [ ] Расписание проверено и пояс задан
- [ ] `CREATE_JOB` не фиксирует лишнего

## Вопросы с собеседований

**1. `DBMS_SCHEDULER` против `DBMS_JOB`?**

<details><summary>Ответ</summary>

Новый, с расписаниями, журналом и правами; старый устарел.

</details>

**2. Где смотреть ошибки заданий?**

<details><summary>Ответ</summary>

`*_SCHEDULER_JOB_RUN_DETAILS`.

</details>

**3. Как не запустить процесс дважды?**

<details><summary>Ответ</summary>

Именованная блокировка `DBMS_LOCK`.

</details>

**4. Как разобрать очередь несколькими обработчиками?**

<details><summary>Ответ</summary>

`FOR UPDATE SKIP LOCKED`.

</details>

**5. Подвох: можно ли откатить `CREATE_JOB`?**

<details><summary>Ответ</summary>

Нет, он фиксирует.

</details>

**6. Что вернёт повторный `REQUEST`?**

<details><summary>Ответ</summary>

4: блокировка уже ваша.

</details>

**7. Что такое `auto_drop`?**

<details><summary>Ответ</summary>

Удаление одноразового задания после выполнения.

</details>

**8. Как проверить расписание?**

<details><summary>Ответ</summary>

`EVALUATE_CALENDAR_STRING`.

</details>

**9. Что с задачей, если обработчик упал?**

<details><summary>Ответ</summary>

Откат возвращает её в очередь.

</details>

**10. Когда нужны очереди сообщений вместо таблицы?**

<details><summary>Ответ</summary>

Подписчики, задержки, интеграция систем.

</details>

## Шпаргалка

```text
DBMS_SCHEDULER.CREATE_JOB (commits!)
check user_scheduler_job_run_details
single runner: DBMS_LOCK.ALLOCATE_UNIQUE + REQUEST
queue: FOR UPDATE SKIP LOCKED, fetch one
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [PL/SQL Packages: DBMS_SCHEDULER](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SCHEDULER.html)
- [Administrator's Guide: Scheduling Jobs](https://docs.oracle.com/en/database/oracle/oracle-database/26/admin/scheduling-jobs-with-oracle-scheduler.html)
- [PL/SQL Packages: DBMS_LOCK](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_LOCK.html)
- [Transactional Event Queues and Advanced Queuing](https://docs.oracle.com/en/database/oracle/oracle-database/26/adque/index.html)
