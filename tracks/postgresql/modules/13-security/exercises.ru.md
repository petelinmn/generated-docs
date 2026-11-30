---
title: "Упражнения: безопасность"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: безопасность

🌐 **Русский** · [English](exercises.en.md)

> Создайте новую базу `lab` и подключитесь к ней суперпользователем.

## 1. 🟢 Роль только для чтения

**Задача:** таблица `items`; роль `viewer` может читать, но не писать.

<details><summary>Подсказка</summary>

`GRANT SELECT`; проверяйте через `SET ROLE`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE items (id int, owner_name text);
INSERT INTO items VALUES (1, 'ann'), (2, 'ben');
CREATE ROLE viewer NOLOGIN;
GRANT SELECT ON items TO viewer;
SET ROLE viewer;
SELECT count(*) FROM items;
INSERT INTO items VALUES (3, 'x');
RESET ROLE;
```

Чтение даёт `2`, вставка — `permission denied`.

</details>

## 2. 🟡 Только свои строки

**Задача:** роли `ann` и `ben` видят лишь строки со своим именем.

<details><summary>Подсказка</summary>

Политика на `current_user`.

</details>

<details><summary>Решение</summary>

```sql
CREATE ROLE ann NOLOGIN;
CREATE ROLE ben NOLOGIN;
GRANT viewer TO ann, ben;
ALTER TABLE items ENABLE ROW LEVEL SECURITY;
CREATE POLICY own_rows ON items USING (owner_name = current_user);
SET ROLE ann; SELECT * FROM items; RESET ROLE;
```

`current_user` клиент подделать не может, в отличие от пользовательского параметра.

</details>

## 3. 🟡 Права на столбец

**Задача:** роль `counter` может читать только столбец `id`.

<details><summary>Подсказка</summary>

`GRANT SELECT (id)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE ROLE counter NOLOGIN;
GRANT SELECT (id) ON items TO counter;
CREATE POLICY counter_all ON items FOR SELECT TO counter USING (true);
SET ROLE counter;
SELECT id FROM items ORDER BY id;
SELECT owner_name FROM items;
RESET ROLE;
```

Первый запрос возвращает обе строки (своя политика для `counter`), второй — `permission denied`.

</details>

## 4. 🔴 Аудит прав

**Задача:** выведите, может ли каждая из ролей `viewer`, `ann`, `counter` читать и удалять `items`.

<details><summary>Подсказка</summary>

`has_table_privilege`.

</details>

<details><summary>Решение</summary>

```sql
SELECT r, has_table_privilege(r, 'items', 'SELECT') AS can_select,
       has_table_privilege(r, 'items', 'DELETE') AS can_delete
FROM unnest(ARRAY['viewer', 'ann', 'counter']) AS r;
```

У `counter` `can_select` ложно: функция проверяет право на всю таблицу, а у него — только на столбец (для этого есть `has_column_privilege`).

</details>
