---
title: "Высокая доступность: экспертная теория"
lang: ru
track: mssql
kind: module
doc: expert
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Высокая доступность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Лимиты и редакции

| Что | Значение |
|---|---|
| реплик в группе | до 9 (1 первичная и 8 вторичных) |
| синхронных реплик, включая первичную | до 5 |
| Basic availability group (Standard) | 2 реплики, одна база, без чтения и копий на вторичной |

## Как это работает

Первичная реплика передаёт записи журнала; вторичная сначала сохраняет их на диск (это ждёт синхронный режим), затем применяет (redo). Поэтому синхронность защищает от потери, но не гарантирует, что вторичная уже **видит** изменения для чтения. Чтение на вторичной использует версионирование строк.

## FCI и AG вместе

FCI защищает экземпляр, но хранилище одно — это единая точка отказа данных. AG добавляет отдельные копии, в том числе в другом регионе. Их можно сочетать, но автоматическое переключение группы с участием FCI не поддерживается.

## Что не переносится вместе с базой

Объекты уровня экземпляра — логины, задания Agent, связанные серверы, настройки — AG не синхронизирует (кроме contained availability group в 2022 для части из них). Проверяйте их на каждой реплике.

## Подвохи

- Остановившаяся вторичная не даёт усечь журнал первичной: он растёт.
- После переключения приложению нужны повторы подключения.
- Резервные копии и `DBCC CHECKDB` на репликах имеют ограничения и особенности лицензирования — проверяйте.
- Асинхронная реплика в другом регионе — это ненулевой RPO.

## Компромиссы

| Требование | Вариант |
|---|---|
| нулевая потеря в пределах площадки | синхронная AG |
| катастрофа региона | асинхронная реплика и копии |
| простота и низкая цена | log shipping |
| защита экземпляра на Windows | FCI |

## Вопросы с собеседований

**1. RPO и RTO?**

<details><summary>Ответ</summary>

Допустимая потеря данных и время восстановления.

</details>

**2. Чем AG отличается от FCI?**

<details><summary>Ответ</summary>

AG копирует базы на отдельное хранилище; FCI переносит экземпляр на другой узел с общим хранилищем.

</details>

**3. Когда возможен автоматический failover в AG?**

<details><summary>Ответ</summary>

При синхронном режиме и `AUTOMATIC` на обеих репликах и менеджере кластера.

</details>

**4. Защищает ли AG от ошибочного удаления?**

<details><summary>Ответ</summary>

Нет.

</details>

**5. Зачем listener?**

<details><summary>Ответ</summary>

Единое имя для подключения независимо от того, кто первичный.

</details>

**6. Есть ли автопереключение у log shipping?**

<details><summary>Ответ</summary>

Нет.

</details>

**7. Что показывает `redo_queue_size`?**

<details><summary>Ответ</summary>

Объём журнала, ещё не применённого на вторичной.

</details>

**8. Подвох: синхронная реплика значит, что чтение на ней актуально?**

<details><summary>Ответ</summary>

Не обязательно: применение может отставать.

</details>

**9. Что остаётся настроить на репликах вручную?**

<details><summary>Ответ</summary>

Объекты уровня экземпляра.

</details>

**10. Почему растёт журнал первичной?**

<details><summary>Ответ</summary>

Вторичная отстаёт или недоступна.

</details>

## Шпаргалка

- Сначала RPO/RTO.
- HA не бэкап.
- Тренируйте переключение.

## Источники

- [Basic availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/basic-availability-groups-always-on-availability-groups?view=sql-server-ver16)
- [Contained availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/contained-availability-groups-overview?view=sql-server-ver16)
- [Always On availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/overview-of-always-on-availability-groups-sql-server?view=sql-server-ver16)

## Связанные материалы

- [Консенсус и координация](../../../system-design/modules/12-consensus-and-coordination/overview.ru.md)
