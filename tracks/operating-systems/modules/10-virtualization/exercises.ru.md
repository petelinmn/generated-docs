---
title: "Упражнения: виртуализация и контейнеры"
lang: ru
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

# Упражнения: виртуализация и контейнеры

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Размещение VM

**Задача:** размести машины по хостам, не превышая память.

**Ожидаемый результат:**

```text
{'b': 'h1', 'a': 'h2', 'c': 'h1'}
```

<details><summary>Подсказка</summary>

Сначала крупные.

</details>

<details><summary>Решение</summary>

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

Это эвристика для задачи об упаковке в контейнеры.

</details>

## 2. 🟡 Поиск по слоям

**Задача:** найди файл в слоистой системе с пометками удаления.

**Ожидаемый результат:**

```text
None 2 None
```

<details><summary>Подсказка</summary>

Идти сверху вниз.

</details>

<details><summary>Решение</summary>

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

`None` в верхнем слое скрывает файл из нижних.

</details>

## 3. 🔴 Лимит CPU

**Задача:** разбери формат файла `cpu.max` из cgroup v2.

**Ожидаемый результат:**

```text
None 1.5
```

<details><summary>Подсказка</summary>

Две части: квота и период.

</details>

<details><summary>Решение</summary>

```python
def cpu_limit(text):
    quota, period = text.split()
    return None if quota == "max" else int(quota) / int(period)

print(cpu_limit("max 100000"), cpu_limit("150000 100000"))
```

```text
None 1.5
```

`max` означает отсутствие ограничения.

</details>
