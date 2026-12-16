---
title: "RAC и доступность: экспертная теория"
lang: ru
track: oracle
kind: module
doc: expert
slug: 13-rac-and-availability
part: 3
tags: [oracle, rac, cache-fusion, service, high-availability, application-continuity]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# RAC и доступность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Устройство изнутри

## Cache Fusion

У каждого блока есть хозяин-координатор, который знает, в чьём кэше актуальная копия. Если экземпляру нужен блок, изменённый другим, он получает его по interconnect, без записи на диск. За это платят ожиданиями `gc ...` (global cache).

Типичные средства от конкуренции за блоки: хеш-секционирование индекса, `SEQUENCE` с большим `CACHE` и без `ORDER`, разделение нагрузки по сервисам.

## Уровни доступности

| Решение | От чего защищает |
|---|---|
| Restart | падение процесса на одном сервере |
| RAC One Node | отказ узла, один активный экземпляр |
| RAC | отказ узла без простоя базы |
| Data Guard | отказ площадки или хранилища |
| RAC + Data Guard | и то, и другое |

## Обслуживание без простоя

Rolling-патчи обновляют узлы по очереди; перед этим сервисы переносят и соединения плавно закрывают (drain). Онлайн-операции (`ALTER INDEX … REBUILD ONLINE`, `DBMS_REDEFINITION`) меняют объекты без долгих блокировок.

## Справочник

| Компонент | Роль |
|---|---|
| Clusterware (Grid Infrastructure) | членство узлов, перезапуск |
| ASM | общее хранилище |
| SCAN | одно имя кластера для клиентов |
| VIP | быстрый отказ адреса |
| interconnect | частная сеть кэшей |
| voting disk, OCR | кворум и конфигурация |
| FAN, ONS | уведомления клиентов |

| Команда `srvctl` | Действие |
|---|---|
| `status database -db name` | состояние экземпляров |
| `add service`, `start service` | сервисы |
| `relocate service` | перенести сервис |
| `stop instance` | остановить экземпляр |

## Подвохи

### Подвох 1. `ORDER` у последовательности

В RAC заставляет экземпляры согласовывать каждое значение и сильно замедляет вставки.

### Подвох 2. Сервис по умолчанию

Не используйте сервис с именем базы для приложений: им нельзя управлять так же гибко.

### Подвох 3. Значения последовательности не по порядку

У каждого экземпляра свой кэш: номера не отражают порядок вставки.

## Чек-лист code review

- [ ] Приложение подключается к своему сервису
- [ ] Пул получает уведомления FAN
- [ ] Транзакции можно безопасно повторить
- [ ] Нет горячих блоков от монотонных ключей
- [ ] Отказ узла репетировался
- [ ] Есть план на потерю хранилища

## Вопросы с собеседований

**1. Что такое RAC?**

<details><summary>Ответ</summary>

Несколько экземпляров над одной базой.

</details>

**2. Чем отличается от Data Guard?**

<details><summary>Ответ</summary>

Общее хранилище против отдельной копии.

</details>

**3. Что такое Cache Fusion?**

<details><summary>Ответ</summary>

Передача блоков между кэшами по сети.

</details>

**4. Зачем сервисы?**

<details><summary>Ответ</summary>

Управление нагрузкой и переключением.

</details>

**5. Подвох: защищает ли RAC от потери диска с данными?**

<details><summary>Ответ</summary>

Только через избыточность хранилища; копии базы он не создаёт.

</details>

**6. Что такое SCAN?**

<details><summary>Ответ</summary>

Единое имя для подключения к кластеру.

</details>

**7. Что происходит с транзакцией на упавшем узле?**

<details><summary>Ответ</summary>

Откатывается при восстановлении; Application Continuity может повторить.

</details>

**8. Чем опасен монотонный ключ?**

<details><summary>Ответ</summary>

Горячий правый блок индекса.

</details>

**9. Что такое drain?**

<details><summary>Ответ</summary>

Плавный увод соединений перед остановкой.

</details>

**10. Входит ли RAC в Free?**

<details><summary>Ответ</summary>

Нет.

</details>

## Шпаргалка

```text
RAC: many instances, one database
connect to a service via SCAN
gc waits = blocks travelling between caches
RAC != Data Guard
srvctl manages instances and services
```

## Связанные материалы

- [Базовая](basics.ru.md)
- [Продвинутая](advanced.ru.md)

## Источники

- [Real Application Clusters Administration and Deployment Guide](https://docs.oracle.com/en/database/oracle/oracle-database/26/racad/index.html)
- [PL/SQL Packages: DBMS_SERVICE](https://docs.oracle.com/en/database/oracle/oracle-database/26/arpls/DBMS_SERVICE.html)
