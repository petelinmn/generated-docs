---
title: "02 · Склейка дублей пользователей"
lang: ru
track: sql
kind: code-review
doc: task
slug: 02-merge-duplicate-users
part: 2
tags: [code-review]
versions: "SQLite 3.53 (Python sqlite3); the ideas apply to PostgreSQL 17"
status: draft
updated: 2026-12-16
---


# 02 · Склейка дублей пользователей 🟡

🌐 **Русский** · [English](02-merge-duplicate-users.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Одноразовый скрипт чистки базы. Таблицы:

```sql
users(id, email, created_at)          -- email может быть NULL (регистрация по телефону)
orders(id, user_id REFERENCES users(id))
```

Требования:

- Пользователи с одинаковым email — дубли, **без учёта регистра** (`Ann@x.com` и `ann@x.com`). Остаётся самый **старый** по `created_at`.
- Пользователи без email (`NULL`) дублями не считаются и не удаляются.
- Заказы удаляемых дублей переходят к оставленному пользователю; внешние ключи включены.

## Код

`merge_duplicate_users.sql`:

```sql
DELETE FROM users
WHERE id NOT IN (SELECT MIN(id) FROM users GROUP BY email);
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**3 проблемы:** 2 блокера и 1 важная. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 1 · блокер · заказы удаляемых пользователей не переносятся**

При включённых внешних ключах `DELETE` падает с нарушением ограничения, при выключенных оставляет заказы без владельца. Сначала заказы переводят на оставляемого пользователя (`UPDATE orders ...`), затем удаляют дубли — всё в одной транзакции, чтобы остановка посередине не оставила базу наполовину очищенной.

**Комментарий к PR:** «Блокер: сначала перенеси заказы, всё в транзакции»

</details>

<details><summary>Проблема 2</summary>

**Строка 2 · блокер · `NULL`-адреса считаются дублями**

`GROUP BY` собирает все `NULL` в одну группу, и из пользователей без email остаётся только один с наименьшим `id`. Остальных скрипт удаляет, хотя они не дубли: потеря данных. Строки без email нужно исключить из сравнения (`WHERE email IS NOT NULL`) и не удалять.

**Комментарий к PR:** «Блокер: удаляются пользователи без email»

</details>

<details><summary>Проблема 3</summary>

**Строка 2 · важно · регистр не учитывается, а остаётся не самый старый**

`Ann@x.com` и `ann@x.com` для `GROUP BY` разные строки, поэтому они остаются оба. А `MIN(id)` — это не «самый старый»: по требованию выбирают наименьший `created_at`, при равенстве — `id`. Нужны `lower(email)` и `ROW_NUMBER() OVER (PARTITION BY lower(email) ORDER BY created_at, id)`.

**Комментарий к PR:** «`lower(email)` и самый старый по `created_at`»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 2.** Сам `NOT IN` с подзапросом здесь безопасен: `MIN(id)` — это `id` строки, который не бывает `NULL`. С `NULL` в подзапросе `NOT IN` ломается, но не в этом случае.

</details>

<details><summary>Замечания вне счёта</summary>

Перед удалением данных такой скрипт сначала прогоняют как `SELECT` и делают резервную копию. После чистки нужен уникальный индекс по `lower(email)`, чтобы дубли не появились снова.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/merge_duplicate_users.sql](code/fixed/merge_duplicate_users.sql), [code/tests/test_merge_duplicate_users.py](code/tests/test_merge_duplicate_users.py).

```bash
cd tracks/sql/code-review/code
python -m pytest tests/test_merge_duplicate_users.py
```

</details>

<details><summary>Связанные материалы</summary>

- [Изменение данных](../modules/05-data-modification/overview.ru.md)
- [Транзакции и изоляция](../modules/12-transactions-and-isolation/overview.ru.md)
- [Оконные функции](../modules/08-window-functions/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [PostgreSQL: Window functions](https://www.postgresql.org/docs/17/tutorial-window.html)
- [PostgreSQL: NULL comparisons](https://www.postgresql.org/docs/17/functions-comparison.html)
- [SQLite: Foreign key support](https://www.sqlite.org/foreignkeys.html)

</details>
