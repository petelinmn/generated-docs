---
title: "Упражнения: data Guard"
lang: ru
track: oracle
kind: module
doc: exercises
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
status: draft
updated: 2026-12-16
---

# Упражнения: data Guard

🌐 **Русский** · [English](exercises.en.md)

Решения в виде кода — под спойлерами; запускайте их сами.

## 1. Роль

Узнайте роль и режим защиты базы.

<details><summary>Подсказка</summary>

`v$database`.

</details>

<details><summary>Решение</summary>

```sql
SELECT database_role, open_mode, protection_mode, switchover_status FROM v$database;
```

</details>

## 2. Готовность

Проверьте архивирование и принудительное журналирование.

<details><summary>Подсказка</summary>

`v$database`, `v$parameter`.

</details>

<details><summary>Решение</summary>

```sql
SELECT log_mode, force_logging FROM v$database;
SELECT name, value FROM v$parameter
WHERE name IN ('db_unique_name', 'log_archive_config', 'log_archive_dest_2', 'standby_file_management')
ORDER BY name;
```

</details>

## 3. Выбор режима

Система платежей не должна терять транзакции, но обязана работать при потере standby. Какой режим?

<details><summary>Подсказка</summary>

Сравните последний столбец таблицы режимов.

</details>

<details><summary>Решение</summary>

Maximum Availability: синхронно при доступном standby, асинхронно при его недоступности.

</details>
