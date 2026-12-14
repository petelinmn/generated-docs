---
title: "Упражнения: контроль доступа"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 05-access-control
part: 1
tags: [security, application-security, authorization, idor, mass-assignment]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: контроль доступа

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Проверка владельца

**Задача:** функция возвращает документ только владельцу; чужой и несуществующий документ дают одинаковый ответ `404`.

**Ожидаемый результат:**

```text
(200, 'plan')
(404, None)
(404, None)
```

<details><summary>Подсказка</summary>

Одно условие на оба случая.

</details>

<details><summary>Решение</summary>

```python
docs = {1: ("alice", "plan"), 2: ("bob", "salary")}

def get_doc(user, doc_id):
    owner, text = docs.get(doc_id, (None, None))
    return (200, text) if owner == user else (404, None)

print(get_doc("alice", 1))
print(get_doc("alice", 2))
print(get_doc("alice", 3))
```

Если у чужого и несуществующего объекта разные ответы, идентификаторы можно перебирать.

</details>

## 2. 🟡 Одно место для правил

**Задача:** напиши `can(user, action, post)`: читать опубликованное могут все, черновик — только автор и админ; редактировать — автор и админ; удалить — только админ; неизвестное действие запрещено.

**Ожидаемый результат:**

```text
True False True True False False
```

<details><summary>Подсказка</summary>

Последняя строка функции — `return False`.

</details>

<details><summary>Решение</summary>

```python
def can(user, action, post):
    admin = user["role"] == "admin"
    owner = user["name"] == post["author"]
    if action == "read":
        return post["published"] or owner or admin
    if action == "edit":
        return owner or admin
    if action == "delete":
        return admin
    return False

draft = {"author": "alice", "published": False}
alice, bob, root = ({"name": n, "role": r} for n, r in [("alice", "user"), ("bob", "user"), ("root", "admin")])
print(can(alice, "read", draft), can(bob, "read", draft), can(root, "read", draft),
      can(alice, "edit", draft), can(alice, "delete", draft), can(root, "publish", draft))
```

Отказ по умолчанию защищает от новых действий, для которых правило забыли написать.

</details>

## 3. 🟡 Разрешённые поля

**Задача:** из присланного словаря обнови профиль только по полям `name` и `city`; если есть другие поля, отклони весь запрос и назови их.

**Ожидаемый результат:**

```text
{'name': 'Eve', 'city': 'Oslo', 'is_admin': False}
rejected: is_admin
```

<details><summary>Подсказка</summary>

Разность множеств даёт лишние поля.

</details>

<details><summary>Решение</summary>

```python
ALLOWED = {"name", "city"}

def update(profile, data):
    extra = data.keys() - ALLOWED
    if extra:
        return "rejected: " + ", ".join(sorted(extra))
    return {**profile, **data}

p = {"name": "eve", "city": "Oslo", "is_admin": False}
print(update(p, {"name": "Eve"}))
print(update(p, {"name": "Eve", "is_admin": True}))
```

Список разрешённого безопаснее списка запрещённого: новое поле модели не станет доступным само.

</details>

## 4. 🔴 Проверка перебора

**Задача:** напиши тест, который для списка операций вызывает каждую от имени чужого пользователя и печатает те, что не отказали.

**Ожидаемый результат:**

```text
holes: ['export']
```

<details><summary>Подсказка</summary>

Операции удобно хранить в словаре «имя — функция».

</details>

<details><summary>Решение</summary>

```python
owners = {1: "alice"}

def read(user, i): return 200 if owners[i] == user else 404
def edit(user, i): return 200 if owners[i] == user else 404
def export(user, i): return 200

operations = {"read": read, "edit": edit, "export": export}
print("holes:", [name for name, op in operations.items() if op("mallory", 1) < 400])
```

Такой тест ловит забытую проверку, если новые операции добавляются в общий список.

</details>
