---
title: "Exercises: virtualization and containers"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 10-virtualization
part: 3
tags: [computer-science, operating-systems, virtualization, hypervisor, containers, namespaces, cgroups]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: virtualization and containers

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 VM placement

**Task:** place VMs on hosts without exceeding memory.

**Expected result:**

```text
{'b': 'h1', 'a': 'h2', 'c': 'h1'}
```

<details><summary>Hint</summary>

Largest first.

</details>

<details><summary>Solution</summary>

```python
def place(vms, hosts):
    free, placement = dict(hosts), {}
    for name, size in sorted(vms.items(), key=lambda kv: -kv[1]):
        host = next((h for h, left in free.items() if left >= size), None)
        if host is None:
            return None
        free[host] -= size
        placement[name] = host
    return placement

print(place({"a": 8, "b": 12, "c": 4}, {"h1": 16, "h2": 8}))
```

```text
{'b': 'h1', 'a': 'h2', 'c': 'h1'}
```

This is a heuristic for bin packing.

</details>

## 2. 🟡 Layer lookup

**Task:** find a file in a layered system with deletion marks.

**Expected result:**

```text
None 2 None
```

<details><summary>Hint</summary>

Search top down.

</details>

<details><summary>Solution</summary>

```python
def resolve(layers, path):
    for layer in reversed(layers):              # top layer wins
        if path in layer:
            return layer[path]

layers = [{"a": "1", "b": "1"}, {"b": "2"}, {"a": None}]
print(resolve(layers, "a"), resolve(layers, "b"), resolve(layers, "c"))
```

```text
None 2 None
```

`None` in an upper layer hides the file below.

</details>

## 3. 🔴 CPU limit

**Task:** parse the cgroup v2 `cpu.max` format.

**Expected result:**

```text
None 1.5
```

<details><summary>Hint</summary>

Two parts: quota and period.

</details>

<details><summary>Solution</summary>

```python
def cpu_limit(text):
    quota, period = text.split()
    return None if quota == "max" else int(quota) / int(period)

print(cpu_limit("max 100000"), cpu_limit("150000 100000"))
```

```text
None 1.5
```

`max` means no limit.

</details>
