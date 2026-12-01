---
title: "SSMS: экспертная теория"
lang: ru
track: mssql
kind: library
doc: expert
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# SSMS: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Подвохи

- Настройки сессии SSMS (например, `ARITHABORT`) отличаются от настроек приложения, поэтому у них могут быть разные кэшированные планы: «в SSMS быстро, в приложении медленно».
- Открытая транзакция в забытом окне держит блокировки.
- Дизайнер таблиц может пересоздавать таблицу ради изменения: проверяйте сгенерированный скрипт.
- Производственные изменения не делают мышью.

## Компромиссы

| | SSMS | [sqlcmd](../sqlcmd/overview.ru.md) | миграции |
|---|---|---|---|
| исследование | удобно | неудобно | не для этого |
| повторяемость | через скрипты | да | да |

## Вопросы с собеседований

**1. Для чего SSMS?**

<details><summary>Ответ</summary>

Администрирование и разработка SQL Server.

</details>

**2. Как увидеть фактический план?**

<details><summary>Ответ</summary>

Включить его перед выполнением.

</details>

**3. Что даёт кнопка Script?**

<details><summary>Ответ</summary>

T-SQL выполняемого действия.

</details>

**4. Подвох: почему в SSMS быстро, а в приложении нет?**

<details><summary>Ответ</summary>

Разные настройки сессии, планы и значения параметров.

</details>

**5. Чем опасен дизайнер таблиц?**

<details><summary>Ответ</summary>

Может пересоздать таблицу.

</details>

**6. Что в `.bacpac`?**

<details><summary>Ответ</summary>

Схема и данные.

</details>

**7. Что в `.dacpac`?**

<details><summary>Ответ</summary>

Схема.

</details>

**8. Где смотреть активные процессы?**

<details><summary>Ответ</summary>

Activity Monitor или DMV.

</details>

**9. Заменяет ли `.bacpac` резервную копию?**

<details><summary>Ответ</summary>

Нет: это экспорт, без цепочки журнала.

</details>

**10. Как делать изменения в production?**

<details><summary>Ответ</summary>

Проверенными версионированными скриптами.

</details>

## Шпаргалка

- Сначала Script.
- Закрывайте транзакции.
- Изменения — через репозиторий.

## Источники

- [SSMS](https://learn.microsoft.com/ssms/sql-server-management-studio-ssms)
- [Slow in the application, fast in SSMS](https://learn.microsoft.com/troubleshoot/sql/database-engine/performance/troubleshoot-application-slow-ssms-fast)

## Связанные материалы

- [Эксплуатация](../../modules/14-operations/overview.ru.md)
