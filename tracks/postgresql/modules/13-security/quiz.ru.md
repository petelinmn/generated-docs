---
title: "Квиз: безопасность"
lang: ru
track: postgresql
kind: module
doc: quiz
slug: 13-security
part: 3
tags: [security,roles,privileges,row-level-security,tls,sql-injection]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Квиз: безопасность

🌐 **Русский** · [English](quiz.en.md)

> Отметка показывает уровень: 🟢 [базовая теория](basics.ru.md) · 🟡 [продвинутая](advanced.ru.md) · 🔴 [экспертная](expert.ru.md).

## 1. 🟢 Что такое группа в PostgreSQL?

- A) Отдельный тип объекта
- B) Роль, членами которой делают другие роли
- C) Схема
- D) База

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Есть `SELECT` на таблицу, но нет `USAGE` на схему. Результат?

- A) Строки читаются
- B) `permission denied for schema`
- C) Пустой результат
- D) Таблица создастся

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Действует ли `GRANT ... ON ALL TABLES` на будущие таблицы?

- A) Да
- B) Нет
- C) Только на временные
- D) Только для владельца

<details><summary>Ответ</summary>

**B.** Нужны default privileges. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как защититься от инъекции значения?

- A) Экранировать вручную
- B) Параметры запроса
- C) Проверить длину
- D) Использовать `trust`

<details><summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 5. 🟡 RLS включён, политик нет. Обычная роль видит

- A) Всё
- B) Ничего
- C) Половину
- D) Ошибку всегда

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 6. 🟡 Отметь всех, кто обходит RLS без `FORCE`

- [ ] A) Суперпользователь
- [ ] B) Роль с `BYPASSRLS`
- [ ] C) Владелец таблицы
- [ ] D) Любая роль с `SELECT`

<details><summary>Ответ</summary>

**A, B, C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Найди ошибку

```sql
CREATE FUNCTION f() RETURNS text LANGUAGE sql SECURITY DEFINER AS 'SELECT v FROM secret';
```

<details><summary>Ответ</summary>

Не зафиксирован `search_path`, а `EXECUTE` есть у `PUBLIC`. Добавить `SET search_path = ..., pg_temp` и `REVOKE`.

→ [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Какой `sslmode` проверяет имя сервера?

- A) `require`
- B) `prefer`
- C) `verify-full`
- D) `verify-ca`

<details><summary>Ответ</summary>

**C.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Что сделает представление суперпользователя над таблицей с RLS?

- A) Применит политики читателя
- B) Обойдёт политики, если нет `security_invoker`
- C) Всегда ошибка
- D) Вернёт пусто

<details><summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 `SET row_security = off` для обычной роли

- A) Отключает политики
- B) Даёт ошибку на запросе, который был бы отфильтрован
- C) Ничего не меняет
- D) Удаляет политики

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Как объединяются restrictive-политики?

- A) `OR`
- B) `AND`
- C) Последняя побеждает
- D) По имени

<details><summary>Ответ</summary>

**B.** → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Открытый вопрос: спроектируйте роли для веб-приложения с миграциями и аналитиками.

<details><summary>Ключевые пункты ответа</summary>

- Владелец объектов без `LOGIN` приложения, роль миграций.
- Роль приложения: только DML на нужное.
- Роль чтения для аналитики, лучше на реплике.
- Default privileges от роли миграций; никаких суперпользователей.

→ [Экспертная теория](expert.ru.md)

</details>
