---
title: "Exercises: 11 · Inheritance and custom types"
lang: en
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

# Exercises: 11 · Inheritance and custom types

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own; hints and solutions are under spoilers.

## 1. E-mail in lower case

**Task:** a type that stores an e-mail address in lower case and searches the same way.

<details>
<summary>Solution</summary>


```python
class Email(TypeDecorator):
    impl = String(254)
    cache_ok = True

    def process_bind_param(self, value, dialect):
        return None if value is None else value.strip().lower()
```

The condition `User.email == "Anna@Tea.Example"` goes through the same method.


</details>

## 2. A mandatory weight of tea

**Task:** in a single table forbid tea without a weight.

<details>
<summary>Hint</summary>


`NOT NULL` does not suit, a `CHECK` is needed.


</details>

<details>
<summary>Solution</summary>


```python
class Product(Base):
    __table_args__ = (CheckConstraint("kind <> 'tea' OR grams IS NOT NULL", name="ck_product_tea_grams"),)
```


</details>

## 3. A full name

**Task:** a hybrid `full_name` from `first` and `last` that works in a query too if `last` may be `NULL`.

<details>
<summary>Solution</summary>


```python
@hybrid_property
def full_name(self) -> str:
    return f"{self.first} {self.last or ''}".strip()


@full_name.inplace.expression
@classmethod
def _full_name_sql(cls):
    return func.trim(cls.first + " " + func.coalesce(cls.last, ""))
```

An f-string is not translated into SQL, and adding a `NULL` would give `NULL`.


</details>
