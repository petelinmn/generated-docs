---
title: "Упражнения: 08 · Миграции Alembic"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 08-alembic
part: 2
tags: [sqlalchemy, alembic, migrations, schema-evolution, zero-downtime]
versions: "Alembic 1.20, SQLAlchemy 2.1; Python 3.12+; SQLite, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Упражнения: 08 · Миграции Alembic

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Уникальное название

**Задача:** добавьте уникальность `title` в таблицу, где уже есть повторы.

<details>
<summary>Подсказка</summary>


Повторы нужно убрать до ограничения, в той же ревизии.


</details>

<details>
<summary>Решение</summary>


```python
def upgrade() -> None:
    op.execute("""
        UPDATE tea SET title = title || ' #' || id
        WHERE id NOT IN (SELECT min(id) FROM tea GROUP BY title)
    """)
    op.create_unique_constraint("uq_tea_title", "tea", ["title"])
```

Откат снимет ограничение, но прежние названия не вернёт: это необратимое изменение данных, о чём стоит написать в ревизии.


</details>

## 2. Не трогать чужое

**Задача:** в той же базе живут таблицы `legacy_*`. Исключите их из автогенерации.

<details>
<summary>Решение</summary>


```python
def include_object(obj, name, type_, reflected, compare_to):
    return not (type_ == "table" and name.startswith("legacy_"))


options = {"target_metadata": Base.metadata, "include_object": include_object}
```


</details>

## 3. Ввести Alembic в живой проект

**Задача:** база создана `create_all`, на сервере есть данные. Опишите шаги.

<details>
<summary>Решение</summary>


1. Настройте `env.py`.
2. На **пустой** базе создайте ревизию автогенерацией: она опишет всю текущую схему.
3. Проверьте, что рабочая схема совпадает: `alembic check` на её копии после `stamp`.
4. На рабочей базе выполните `alembic stamp head`: таблицы уже есть.
5. Уберите `create_all` из приложения.


</details>
