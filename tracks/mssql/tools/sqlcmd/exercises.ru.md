---
title: "Упражнения: sqlcmd"
lang: ru
track: mssql
kind: library
doc: exercises
slug: sqlcmd
part: 1
tags: [mssql,sqlcmd,cli,scripting]
versions: "sqlcmd (ODBC) 18.6, SQL Server 2022"
status: draft
updated: 2026-12-01
---

# Упражнения: sqlcmd

🌐 **Русский** · [English](exercises.en.md)

> Внутри контейнера, пароль в `SQLCMDPASSWORD`.

## 1. 🟢 Версия сервера

<details><summary>Подсказка</summary>

`-Q`.

</details>

<details><summary>Решение</summary>

```bash
sqlcmd -C -S localhost -U sa -Q "SELECT @@VERSION"
```

</details>

## 2. 🟡 CSV без заголовков

<details><summary>Подсказка</summary>

`-h -1 -W -s`.

</details>

<details><summary>Решение</summary>

```bash
sqlcmd -C -S localhost -U sa -h -1 -W -s "," -Q "SET NOCOUNT ON; SELECT name, database_id FROM sys.databases"
```

</details>

## 3. 🟡 Проваливать сборку

<details><summary>Подсказка</summary>

`-b` и проверка `$?`.

</details>

<details><summary>Решение</summary>

```bash
sqlcmd -C -S localhost -U sa -b -Q "SELECT * FROM missing" || echo "failed: $?"
```

</details>
