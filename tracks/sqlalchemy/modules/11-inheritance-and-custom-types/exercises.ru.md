---
title: "Упражнения: 11 · Наследование и свои типы"
lang: ru
track: sqlalchemy
kind: module
doc: exercises
slug: 11-inheritance-and-custom-types
part: 3
tags: [sqlalchemy, orm, inheritance, custom-types, hybrid-property, json]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-31
---

# Упражнения: 11 · Наследование и свои типы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами.

## 1. Почта в нижнем регистре

**Задача:** тип, который хранит адрес почты в нижнем регистре и так же ищет.

<details>
<summary>Решение</summary>


```python
class Email(TypeDecorator):
    impl = String(254)
    cache_ok = True

    def process_bind_param(self, value, dialect):
        return None if value is None else value.strip().lower()
```

Условие `User.email == "Anna@Tea.Example"` пройдёт через тот же метод.


</details>

## 2. Обязательный вес у чая

**Задача:** в одной таблице запретите чай без веса.

<details>
<summary>Подсказка</summary>


`NOT NULL` не подходит, нужен `CHECK`.


</details>

<details>
<summary>Решение</summary>


```python
class Product(Base):
    __table_args__ = (CheckConstraint("kind <> 'tea' OR grams IS NOT NULL", name="ck_product_tea_grams"),)
```


</details>

## 3. Полное имя

**Задача:** hybrid `full_name` из `first` и `last`, который работает и в запросе, если `last` может быть `NULL`.

<details>
<summary>Решение</summary>


```python
@hybrid_property
def full_name(self) -> str:
    return f"{self.first} {self.last or ''}".strip()


@full_name.inplace.expression
@classmethod
def _full_name_sql(cls):
    return func.trim(cls.first + " " + func.coalesce(cls.last, ""))
```

F-строка в SQL не переводится, а сложение с `NULL` дало бы `NULL`.


</details>
