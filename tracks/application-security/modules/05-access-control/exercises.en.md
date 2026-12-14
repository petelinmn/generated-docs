---
title: "Exercises: access control"
lang: en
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

# Exercises: access control

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Owner check

**Task:** a function returns a document only to its owner; someone else's and a missing document give the same `404` answer.

**Expected result:**

```text
(200, 'plan')
(404, None)
(404, None)
```

<details><summary>Hint</summary>

One condition covers both cases.

</details>

<details><summary>Solution</summary>

```python
docs = {1: ("alice", "plan"), 2: ("bob", "salary")}

def get_doc(user, doc_id):
    owner, text = docs.get(doc_id, (None, None))
    return (200, text) if owner == user else (404, None)

print(get_doc("alice", 1))
print(get_doc("alice", 2))
print(get_doc("alice", 3))
```

If someone else's and a missing object answer differently, identifiers can be enumerated.

</details>

## 2. 🟡 One place for the rules

**Task:** write `can(user, action, post)`: everyone may read a published post, a draft only the author and an admin; editing is for the author and an admin; deleting only for an admin; an unknown action is forbidden.

**Expected result:**

```text
True False True True False False
```

<details><summary>Hint</summary>

The last line of the function is `return False`.

</details>

<details><summary>Solution</summary>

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

Deny by default protects against new actions for which the rule was forgotten.

</details>

## 3. 🟡 Allowed fields

**Task:** update a profile from the received dictionary using only the `name` and `city` fields; if there are other fields, reject the whole request and name them.

**Expected result:**

```text
{'name': 'Eve', 'city': 'Oslo', 'is_admin': False}
rejected: is_admin
```

<details><summary>Hint</summary>

A set difference gives the extra fields.

</details>

<details><summary>Solution</summary>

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

An allowlist is safer than a blocklist: a new model field does not become writable by itself.

</details>

## 4. 🔴 Sweep check

**Task:** write a test that calls each operation of a list as another user and prints those that did not refuse.

**Expected result:**

```text
holes: ['export']
```

<details><summary>Hint</summary>

Keep the operations in a "name to function" dictionary.

</details>

<details><summary>Solution</summary>

```python
owners = {1: "alice"}

def read(user, i): return 200 if owners[i] == user else 404
def edit(user, i): return 200 if owners[i] == user else 404
def export(user, i): return 200

operations = {"read": read, "edit": edit, "export": export}
print("holes:", [name for name, op in operations.items() if op("mallory", 1) < 400])
```

Such a test catches a forgotten check if new operations are added to the common list.

</details>
