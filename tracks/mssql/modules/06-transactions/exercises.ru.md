---
title: "Упражнения: транзакции"
lang: ru
track: mssql
kind: module
doc: exercises
slug: 06-transactions
part: 2
tags: [mssql,transaction,isolation-level,locking,deadlock,rcsi]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# Упражнения: транзакции

🌐 **Русский** · [English](exercises.en.md)

> Таблица `acc` из [базовой теории](basics.ru.md).

## 1. 🟢 Перевод денег

**Задача:** переведите 30 со счёта 1 на счёт 2 так, чтобы при ошибке не изменилось ничего.

<details><summary>Подсказка</summary>

`XACT_ABORT` и транзакция.

</details>

<details><summary>Решение</summary>

```sql
SET XACT_ABORT ON;
BEGIN TRAN;
UPDATE acc SET bal = bal - 30 WHERE id = 1;
UPDATE acc SET bal = bal + 30 WHERE id = 2;
COMMIT;
SELECT id, bal FROM acc ORDER BY id;
```

</details>

## 2. 🟡 Списание без гонки

**Задача:** спишите сумму, только если хватает денег, одной инструкцией.

<details><summary>Подсказка</summary>

Условие в `WHERE` и `@@ROWCOUNT`.

</details>

<details><summary>Решение</summary>

```sql
DECLARE @sum int = 1000;
UPDATE acc SET bal = bal - @sum WHERE id = 1 AND bal >= @sum;
SELECT @@ROWCOUNT AS debited;
```

</details>

## 3. 🟡 Точка сохранения

**Задача:** внутри транзакции откатите только второе изменение.

<details><summary>Подсказка</summary>

`SAVE TRAN`.

</details>

<details><summary>Решение</summary>

```sql
BEGIN TRAN;
UPDATE acc SET bal = bal - 1 WHERE id = 1;
SAVE TRAN before_second;
UPDATE acc SET bal = bal - 1 WHERE id = 2;
ROLLBACK TRAN before_second;
COMMIT;
SELECT id, bal FROM acc ORDER BY id;
```

</details>

## 4. 🔴 Порядок блокировок

**Задача:** напишите перевод между любыми двумя счетами, не склонный к взаимной блокировке.

<details><summary>Подсказка</summary>

Сначала блокируйте строки в порядке `id`.

</details>

<details><summary>Решение</summary>

```sql
DECLARE @from int = 2, @to int = 1, @sum int = 5;
SET XACT_ABORT ON;
BEGIN TRAN;
DECLARE @locked int =
    (SELECT COUNT(*) FROM acc WITH (UPDLOCK, ROWLOCK) WHERE id IN (@from, @to));
UPDATE acc SET bal = bal + CASE id WHEN @from THEN -@sum ELSE @sum END
WHERE id IN (@from, @to);
COMMIT;
SELECT id, bal FROM acc ORDER BY id;
```

Обе строки берутся одной инструкцией в порядке ключа. Это снижает риск, но повтор после ошибки 1205 всё равно нужен.

</details>
