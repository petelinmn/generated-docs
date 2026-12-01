---
title: "Exercises: sqlcmd"
lang: en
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

# Exercises: sqlcmd

🌐 [Русский](exercises.ru.md) · **English**

> Inside the container, with the password in `SQLCMDPASSWORD`.

## 1. 🟢 Server version

<details><summary>Hint</summary>

`-Q`.

</details>

<details><summary>Solution</summary>

```bash
sqlcmd -C -S localhost -U sa -Q "SELECT @@VERSION"
```

</details>

## 2. 🟡 CSV without headers

<details><summary>Hint</summary>

`-h -1 -W -s`.

</details>

<details><summary>Solution</summary>

```bash
sqlcmd -C -S localhost -U sa -h -1 -W -s "," -Q "SET NOCOUNT ON; SELECT name, database_id FROM sys.databases"
```

</details>

## 3. 🟡 Fail the build

<details><summary>Hint</summary>

`-b` and checking `$?`.

</details>

<details><summary>Solution</summary>

```bash
sqlcmd -C -S localhost -U sa -b -Q "SELECT * FROM missing" || echo "failed: $?"
```

</details>
