---
title: "Упражнения: SSMS"
lang: ru
track: mssql
kind: library
doc: exercises
slug: ssms
part: 1
tags: [mssql,ssms,administration,execution-plan]
versions: "SSMS 22"
status: draft
updated: 2026-12-01
---

# Упражнения: SSMS

🌐 **Русский** · [English](exercises.en.md)

> Упражнения в графическом интерфейсе; для проверки есть T-SQL.

## 1. 🟢 Список баз

<details><summary>Подсказка</summary>

Object Explorer, затем тот же список запросом.

</details>

<details><summary>Решение</summary>

```sql
SELECT name FROM sys.databases ORDER BY name;
```

</details>

## 2. 🟡 План запроса

**Задача:** включите фактический план и найдите оператор чтения.

<details><summary>Подсказка</summary>

Выполните запрос к системному представлению.

</details>

<details><summary>Решение</summary>

```sql
SELECT name, create_date FROM sys.objects WHERE type = 'U';
```

</details>

## 3. 🟡 Скрипт действия

**Задача:** в диалоге создания базы нажмите Script и сравните с ручным вариантом.

<details><summary>Подсказка</summary>

Не нажимайте OK.

</details>

<details><summary>Решение</summary>

```sql
CREATE DATABASE ssms_demo;
GO
DROP DATABASE ssms_demo;
```

</details>
