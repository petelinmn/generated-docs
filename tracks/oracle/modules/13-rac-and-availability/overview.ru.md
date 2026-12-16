---
title: "RAC и доступность"
lang: ru
track: oracle
kind: module
doc: overview
slug: 13-rac-and-availability
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# RAC и доступность

🌐 **Русский** · [English](overview.en.md)

## Коротко

**RAC** (Real Application Clusters) — несколько экземпляров на разных серверах работают с **одной** базой на общем хранилище. Отказ сервера не останавливает базу, а блоки между кэшами передаются по частной сети (**Cache Fusion**). Приложения подключаются не к серверу, а к **сервису**. RAC не защищает от потери хранилища — для этого нужен Data Guard.

## Ключевые идеи

- Одна база, много экземпляров
- Приложение знает сервис
- Cache Fusion передаёт блоки
- RAC не заменяет Data Guard
- Горячие блоки дорожают
- Отказ репетируют

## Минимальный пример

```sql
BEGIN
  DBMS_SERVICE.CREATE_SERVICE(service_name => 'learn_reports', network_name => 'learn_reports');
  DBMS_SERVICE.START_SERVICE('learn_reports');
END;
/
ALTER SESSION SET CONTAINER = CDB$ROOT;
ALTER SYSTEM REGISTER;
ALTER SESSION SET CONTAINER = FREEPDB1;
EXEC DBMS_SESSION.SLEEP(10)
SELECT name, network_name FROM v$active_services WHERE name = 'learn_reports';
```

```text
PL/SQL procedure successfully completed.

Session altered.

System altered.

Session altered.

PL/SQL procedure successfully completed.

NAME                                          NETWORK_NAME
--------------------------------------------- ----------------
learn_reports                                 learn_reports
```

## Когда это нужно

- **Нужно:** высокая доступность внутри площадки и горизонтальное расширение подходящей нагрузки.
- **Не нужно:** если достаточно перезапуска или standby.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая](basics.ru.md) | устройство кластера, сервисы |
| [2. Продвинутая](advanced.ru.md) | сервисы в работе, отказ узла, приложение |
| [3. Экспертная](expert.ru.md) | Cache Fusion, уровни доступности, обслуживание |
| [4. Квиз](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |

## Связанные материалы

- [Предыдущий модуль: Data Guard](../12-data-guard/overview.ru.md)
- [Следующий модуль: безопасность](../14-security/overview.ru.md)
- [Распределённые системы](../../../distributed-systems/overview.ru.md)
- [Проектирование систем](../../../system-design/overview.ru.md)
- [Словарь трека](../../glossary.ru.md)
