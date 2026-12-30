---
title: "Упражнения: Управление данными и стоимость"
lang: ru
track: data-engineering
kind: module
doc: exercises
slug: 11-governance-and-cost
part: 3
tags: [data-engineering, data-governance, data-catalog, pii, access-control, cost-optimization]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Упражнения: Управление данными и стоимость

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Нормализация

**Задача:** сделать код одинаковым для разных регистров и пробелов.

**Ожидаемый результат:** `True`.

<details><summary>Подсказка</summary>

`strip().lower()`.

</details>

<details><summary>Решение</summary>

```python
def stable(email):
    return keyed_hash(email.strip().lower())

print(stable(" Anna@Example.com ") == stable("anna@example.com"))
```

</details>

## 2. 🟡 Маска

**Задача:** функция, оставляющая первую букву и домен.

**Ожидаемый результат:** `a***@example.com`.

<details><summary>Подсказка</summary>

`partition`.

</details>

<details><summary>Решение</summary>

```python
def mask(email):
    name, _, domain = email.partition("@")
    return f"{name[:1]}***@{domain}"

print(mask("anna@example.com"))
```

</details>

## 3. 🔴 Маленькие группы

**Задача:** не показывать города, где меньше пяти покупателей.

**Ожидаемый результат:** редкий город скрыт.

<details><summary>Подсказка</summary>

`HAVING`.

</details>

<details><summary>Решение</summary>

```python
con.execute("CREATE TABLE buyers AS SELECT CASE WHEN i < 2 THEN 'Narva' ELSE 'Riga' END AS city, i AS id FROM range(20) t(i)")
print(con.execute("SELECT city, count(*) FROM buyers GROUP BY city HAVING count(*) >= 5").fetchall())
```

</details>
