---
title: "Квиз: основы PostgreSQL"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 01-postgresql-basics
part: 1
tags: [postgresql, database, schema, table, psql]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: основы PostgreSQL

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответь сам, потом раскрывай ответ. 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 С чем устанавливается соединение?

- A) Со всеми базами кластера сразу
- B) Ровно с одной базой
- C) С одной схемой
- D) С одной таблицей

<details><summary>Ответ</summary>

**B.** Другая база требует другого соединения; схемы и таблицы выбираются внутри базы.

</details>

## 2. 🟢 Что такое схема?

- A) Пространство имён внутри базы
- B) Набор баз
- C) Файл настроек
- D) Пользователь

<details><summary>Ответ</summary>

**A.** База содержит схемы, схема — таблицы и другие объекты.

</details>

## 3. 🟢 Приглашение сменилось на `learn-#`. Что это значит?

- A) Ошибка сервера
- B) Команда не закончена: `psql` ждёт `;`
- C) Соединение потеряно
- D) Режим только чтения

<details><summary>Ответ</summary>

**B.**

</details>

## 4. 🟢 Таблица `app.users` есть, `search_path` по умолчанию. Что даст `SELECT * FROM users;`?

- A) Строки из `app.users`
- B) `ERROR: relation "users" does not exist`
- C) Пустой результат

<details><summary>Ответ</summary>

**B.** `app` не входит в `"$user", public`.

</details>

## 5. 🟡 Какие утверждения верны? (несколько)

- A) `CREATE TABLE` можно откатить
- B) `CREATE DATABASE` можно откатить в блоке транзакции
- C) Откат возвращает номер identity
- D) Имя без кавычек приводится к нижнему регистру

<details><summary>Ответ</summary>

**A, D.** B — команда вообще не выполняется в блоке; C — последовательности не откатываются.

</details>

## 6. 🟡 Что выведет код? Таблица `app.users` только что создана, в ней строки с id 1 и 2.

```sql
BEGIN; INSERT INTO app.users(name) VALUES ('a'); ROLLBACK;
INSERT INTO app.users(name) VALUES ('b') RETURNING id;
```

<details><summary>Ответ</summary>

**4.** Номер 3 израсходован откатившейся вставкой.

</details>

## 7. 🟡 Найдите ошибку

```sql
CREATE TABLE "Orders" (id int);
SELECT * FROM Orders;
```

<details><summary>Ответ</summary>

Имя в запросе приводится к `orders`, а таблица называется `Orders`. Лучше создавать без кавычек.

</details>

## 8. 🟡 Транзакция после ошибки: что сделает `COMMIT`?

- A) Сохранит команды до ошибки
- B) Откатит всё
- C) Повторит ошибочную команду

<details><summary>Ответ</summary>

**B.** Сохранить часть можно только заранее поставленной точкой сохранения и `ROLLBACK TO`.

</details>

## 9. 🟡 Где посмотреть переносимый список таблиц?

- A) `information_schema.tables`
- B) `pg_hba.conf`
- C) `search_path`

<details><summary>Ответ</summary>

**A.**

</details>

## 10. 🔴 Параметр имеет контекст `postmaster`. Как применить изменение?

- A) `SET` в сеансе
- B) `pg_reload_conf()`
- C) Перезапуском сервера

<details><summary>Ответ</summary>

**C.**

</details>

## 11. 🔴 Что гарантирует долговечность зафиксированной транзакции?

- A) Немедленная запись всех страниц таблиц
- B) Запись в WAL при фиксации
- C) `shared_buffers`

<details><summary>Ответ</summary>

**B.** Страницы таблиц пишутся позже; `shared_buffers` — память и сбой не переживает.

</details>

## 12. 🔴 Открытый вопрос: два сервиса на одном PostgreSQL. Разные базы или разные схемы?

<details><summary>Ответ</summary>

Базы — если сервисы не должны видеть данные друг друга и восстанавливаются раздельно. Схемы — если нужны общие запросы и транзакции. Ресурсы сервера в обоих случаях общие.

</details>
