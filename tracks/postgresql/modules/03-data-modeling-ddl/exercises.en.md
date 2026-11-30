---
title: "Exercises: schema design"
lang: en
track: postgresql
kind: module
doc: exercises
slug: 03-data-modeling-ddl
part: 1
tags: [ddl, foreign-key, constraints]
status: verified
updated: 2026-11-30
---

# Exercises: schema design

🌐 [Русский](exercises.ru.md) · **English**

## 1. 🟢 Customers and orders

Create both tables with a mandatory relation and a non-negative amount.

<details><summary>Solution</summary>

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

## 2. 🟢 Many to many

Students and courses: a student cannot enrol in a course twice.

<details><summary>Solution</summary>

```sql
CREATE TABLE students (id int PRIMARY KEY);
CREATE TABLE courses (id int PRIMARY KEY);
CREATE TABLE enrollments (
    student_id int NOT NULL REFERENCES students,
    course_id  int NOT NULL REFERENCES courses,
    PRIMARY KEY (student_id, course_id));
```

</details>

## 3. 🟡 One to one

A customer has at most one profile, removed together with the customer.

<details><summary>Hint</summary>

The foreign key can be the primary key.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE profiles (
    customer_id bigint PRIMARY KEY REFERENCES customers(id) ON DELETE CASCADE,
    bio text);
```

</details>

## 4. 🟡 Constraint in two steps

Add the rule `amount < 1000000` to `orders` without a long check under a strict lock.

<details><summary>Solution</summary>

```sql
SET lock_timeout = '2s';
ALTER TABLE orders ADD CONSTRAINT amount_max CHECK (amount < 1000000) NOT VALID;
ALTER TABLE orders VALIDATE CONSTRAINT amount_max;
```

</details>

## 5. 🔴 Bookings without overlaps

Forbid overlapping intervals within one room.

<details><summary>Solution</summary>

```sql
CREATE EXTENSION IF NOT EXISTS btree_gist;
CREATE TABLE booking (
    room int NOT NULL,
    during tsrange NOT NULL,
    EXCLUDE USING gist (room WITH =, during WITH &&));
```

</details>
