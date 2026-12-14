---
title: "Exercises: deserialization and XML"
lang: en
track: application-security
kind: module
doc: exercises
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: deserialization and XML

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 JSON instead of pickle

**Task:** save and load a cart as JSON; on load check that it is a list of objects with `name` (string) and `qty` (positive integer).

**Expected result:**

```text
[{'name': 'tea', 'qty': 2}]
invalid cart
```

<details><summary>Hint</summary>

`bool` is a subclass of `int`; check the type exactly.

</details>

<details><summary>Solution</summary>

```python
import json

def load_cart(text):
    data = json.loads(text)
    ok = isinstance(data, list) and all(
        isinstance(i, dict) and i.keys() == {"name", "qty"} and isinstance(i["name"], str)
        and type(i["qty"]) is int and i["qty"] > 0 for i in data)
    if not ok:
        raise ValueError("invalid cart")
    return data

print(load_cart(json.dumps([{"name": "tea", "qty": 2}])))
try:
    load_cart('[{"name": "tea", "qty": -1}]')
except ValueError as e:
    print(e)
```

The format is safe, and the values are still checked.

</details>

## 2. 🟡 Forbidding DTD

**Task:** parse XML, rejecting any document with a DTD.

**Expected result:**

```text
hello
DTD is not allowed
```

<details><summary>Hint</summary>

The Expat parser has a handler for the start of a DOCTYPE declaration.

</details>

<details><summary>Solution</summary>

```python
from xml.parsers import expat

def parse_text(xml):
    parts = []
    def forbid(*args):
        raise ValueError("DTD is not allowed")
    p = expat.ParserCreate()
    p.StartDoctypeDeclHandler = forbid
    p.CharacterDataHandler = parts.append
    p.Parse(xml, True)
    return "".join(parts)

print(parse_text("<r>hello</r>"))
try:
    parse_text('<!DOCTYPE r [<!ENTITY a "x">]><r>&a;</r>')
except ValueError as e:
    print(e)
```

Rejecting every DTD is simpler and more reliable than catching each kind of entity separately.

</details>

## 3. 🟡 Duplicate keys

**Task:** make `json.loads` reject objects with repeated keys.

**Expected result:**

```text
{'a': 1}
duplicate key: a
```

<details><summary>Hint</summary>

The `object_pairs_hook` parameter.

</details>

<details><summary>Solution</summary>

```python
import json

def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError(f"duplicate key: {key}")
        result[key] = value
    return result

print(json.loads('{"a": 1}', object_pairs_hook=unique))
try:
    json.loads('{"a": 1, "a": 2}', object_pairs_hook=unique)
except ValueError as e:
    print(e)
```

The hook is called for every object, nested ones included.

</details>

## 4. 🔴 Types by list

**Task:** restore a shape by its `kind` field, creating only allowed classes.

**Expected result:**

```text
Circle(r=2)
unknown kind: os.system
```

<details><summary>Hint</summary>

A "name to class" dictionary, not `getattr` or `eval`.

</details>

<details><summary>Solution</summary>

```python
import json
from dataclasses import dataclass

@dataclass
class Circle:
    r: int

@dataclass
class Square:
    side: int

KINDS = {"circle": Circle, "square": Square}

def load(text):
    data = json.loads(text)
    kind = data.pop("kind")
    if kind not in KINDS:
        raise ValueError(f"unknown kind: {kind}")
    return KINDS[kind](**data)

print(load('{"kind": "circle", "r": 2}'))
try:
    load('{"kind": "os.system", "r": 1}')
except ValueError as e:
    print(e)
```

The data chooses only from what the program allowed. A `dataclass` does not check field types by itself.

</details>
