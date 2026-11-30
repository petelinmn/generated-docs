---
title: "Упражнения: проектирование схемы"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, foreign-key, constraints]
status: verified
updated: 2026-11-30
---

# Упражнения: проектирование схемы

🌐 **Русский** · [English](exercises.en.md)

## 1. 🟢 Клиенты и заказы

Создайте обе таблицы с обязательной связью и неотрицательной суммой.

<details><summary>Решение</summary>

```sql
CREATE TABLE customers (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    email text NOT NULL UNIQUE);
CREATE TABLE orders (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    customer_id bigint NOT NULL REFERENCES customers(id),
    amount numeric(12,2) NOT NULL CHECK (amount >= 0));
CREATE INDEX ON orders (customer_id);
```

</details>

## 2. 🟢 Многие ко многим

Студенты и курсы: студент не может записаться на курс дважды.

<details><summary>Решение</summary>

```sql
CREATE TABLE students (id int PRIMARY KEY);
CREATE TABLE courses (id int PRIMARY KEY);
CREATE TABLE enrollments (
    student_id int NOT NULL REFERENCES students,
    course_id  int NOT NULL REFERENCES courses,
    PRIMARY KEY (student_id, course_id));
```

</details>

## 3. 🟡 Один к одному

У клиента не больше одного профиля, профиль удаляется вместе с клиентом.

<details><summary>Подсказка</summary>

Внешний ключ может быть первичным.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE profiles (
    customer_id bigint PRIMARY KEY REFERENCES customers(id) ON DELETE CASCADE,
    bio text);
```

</details>

## 4. 🟡 Ограничение в два шага

Добавьте в `orders` правило `amount < 1000000` без долгой проверки под строгой блокировкой.

<details><summary>Решение</summary>

```sql
SET lock_timeout = '2s';
ALTER TABLE orders ADD CONSTRAINT amount_max CHECK (amount < 1000000) NOT VALID;
ALTER TABLE orders VALIDATE CONSTRAINT amount_max;
```

</details>

## 5. 🔴 Бронирования без пересечений

Запретите пересечение интервалов в одной комнате.

<details><summary>Решение</summary>

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;
CREATE TABLE booking (
    room int NOT NULL,
    during tsrange NOT NULL,
    EXCLUDE USING gist (room WITH =, during WITH &&));
```

</details>
