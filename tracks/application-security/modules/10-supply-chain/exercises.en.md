---
title: "Exercises: dependencies and supply chain"
lang: en
track: application-security
kind: module
doc: exercises
slug: 10-supply-chain
part: 2
tags: [security, application-security, supply-chain, sbom, dependency-scanning]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Exercises: dependencies and supply chain

🌐 [Русский](exercises.ru.md) · **English**

> Solve on your own before opening the hints. Solutions are under spoilers.

## 1. 🟢 Is the version affected

**Task:** the advisory says versions from `12.0.0` up to but not including `13.0.1` are vulnerable. Check a list of versions.

**Expected result:**

```text
[True, True, False, False]
```

<details><summary>Hint</summary>

Compare tuples of numbers, not strings.

</details>

<details><summary>Solution</summary>

```python
def parse(version):
    return tuple(int(part) for part in version.split("."))

def affected(version):
    return parse("12.0.0") <= parse(version) < parse("13.0.1")

print([affected(v) for v in ["12.0.1", "13.0.0", "13.0.1", "9.0.1"]])
```

A string comparison would get `9.0.1` wrong. Real versions are more complex: there are pre-releases.

</details>

## 2. 🟡 Checking hashes

**Task:** given a dictionary "file — expected SHA-256", find files that do not match or are not listed.

**Expected result:**

```text
['b.pkg', 'c.pkg']
```

<details><summary>Hint</summary>

An unknown file is an error too.

</details>

<details><summary>Solution</summary>

```python
import hashlib

def sha(data):
    return hashlib.sha256(data).hexdigest()

LOCK = {"a.pkg": sha(b"alpha"), "b.pkg": sha(b"beta")}

def mismatched(files):
    return sorted(name for name, data in files.items() if LOCK.get(name) != sha(data))

print(mismatched({"a.pkg": b"alpha", "b.pkg": b"beta-evil", "c.pkg": b"new"}))
```

A strict install mode does exactly this: whatever is not in the lock file is rejected.

</details>

## 3. 🟡 Searching an SBOM

**Task:** from the component lists of several apps find those with `log-lib` below version `2.0`.

**Expected result:**

```text
['billing']
```

<details><summary>Hint</summary>

`any` inside a generator.

</details>

<details><summary>Solution</summary>

```python
SBOM = {
    "billing": [("log-lib", "1.4"), ("json", "3.0")],
    "portal": [("log-lib", "2.1")],
    "worker": [("json", "3.0")],
}

def old(version):
    return tuple(map(int, version.split("."))) < (2, 0)

print([app for app, parts in SBOM.items() if any(name == "log-lib" and old(v) for name, v in parts)])
```

Without the list every application would have to be examined by hand.

</details>

## 4. 🔴 Look-alike names

**Task:** warn if a new package name differs from a known one by a single substitution, insertion or deletion.

**Expected result:**

```text
requests
requests
None
None
```

<details><summary>Hint</summary>

For distance 1 it is enough to find the first difference and compare the tails.

</details>

<details><summary>Solution</summary>

```python
KNOWN = ["requests", "numpy"]

def one_edit(a, b):
    if a == b or abs(len(a) - len(b)) > 1:
        return False
    i = next((k for k, (x, y) in enumerate(zip(a, b)) if x != y), min(len(a), len(b)))
    return any((a[i + 1:] == b[i + 1:], a[i:] == b[i + 1:], a[i + 1:] == b[i:]))

def lookalike(name):
    return next((k for k in KNOWN if one_edit(name, k)), None)

for n in ["request", "requezts", "requests", "flask"]:
    print(lookalike(n))
```

Registries and scanners use more elaborate heuristics: transpositions, separators, look-alike characters.

</details>
