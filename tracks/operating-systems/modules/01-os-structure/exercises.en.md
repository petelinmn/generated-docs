---
title: "Exercises: what an operating system does"
lang: en
track: operating-systems
kind: module
doc: exercises
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Exercises: what an operating system does

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 Copy with system calls

**Task:** copy a file with `os.read` and `os.write` and count calls.

**Expected result:**

```text
6 b'0123456789'
```

<details><summary>Hint</summary>

An empty read means end of file.

</details>

<details><summary>Solution</summary>

```python
import os, tempfile

def copy(src, dst, chunk=4):
    calls = 0
    a = os.open(src, os.O_RDONLY | getattr(os, "O_BINARY", 0))
    b = os.open(dst, os.O_WRONLY | os.O_CREAT | os.O_TRUNC | getattr(os, "O_BINARY", 0))
    while data := os.read(a, chunk):
        os.write(b, data)
        calls += 2
    os.close(a)
    os.close(b)
    return calls

with tempfile.TemporaryDirectory() as d:
    src, dst = os.path.join(d, "a"), os.path.join(d, "b")
    with open(src, "wb") as f:
        f.write(b"0123456789")
    print(copy(src, dst), open(dst, "rb").read())
```

```text
6 b'0123456789'
```

A larger block reduces the number of calls.

</details>

## 2. 🟡 A syscall table

**Task:** implement a dispatcher by call number.

**Expected result:**

```text
3 5 ENOSYS
```

<details><summary>Hint</summary>

An unknown number gives `ENOSYS`.

</details>

<details><summary>Solution</summary>

```python
def dispatch(table, number, *args):
    handler = table.get(number)
    return "ENOSYS" if handler is None else handler(*args)

table = {1: lambda text: len(text), 2: lambda a, b: a + b}
print(dispatch(table, 1, "abc"), dispatch(table, 2, 2, 3), dispatch(table, 99))
```

```text
3 5 ENOSYS
```

This is how a kernel picks a handler by the number in a register.

</details>

## 3. 🔴 A process pipeline

**Task:** feed one process's output into another.

**Expected result:**

```text
('ONE TWO THREE', 3)
```

<details><summary>Hint</summary>

`subprocess.run` with `input`.

</details>

<details><summary>Solution</summary>

```python
import subprocess, sys

def pipeline(text):
    upper = subprocess.run([sys.executable, "-c", "import sys; print(sys.stdin.read().upper(), end='')"],
                           input=text, capture_output=True, text=True, check=True)
    count = subprocess.run([sys.executable, "-c", "import sys; print(len(sys.stdin.read().split()))"],
                           input=upper.stdout, capture_output=True, text=True, check=True)
    return upper.stdout, int(count.stdout)

print(pipeline("one two three"))
```

```text
('ONE TWO THREE', 3)
```

A shell does it with pipes connecting processes that run concurrently.

</details>
