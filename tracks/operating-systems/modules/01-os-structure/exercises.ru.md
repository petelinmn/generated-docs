---
title: "Упражнения: что делает операционная система"
lang: ru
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

# Упражнения: что делает операционная система

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Копирование вызовами

**Задача:** скопируй файл через `os.read` и `os.write` и посчитай вызовы.

**Ожидаемый результат:**

```text
6 b'0123456789'
```

<details><summary>Подсказка</summary>

Пустой результат чтения — конец файла.

</details>

<details><summary>Решение</summary>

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

Увеличение блока сокращает число вызовов.

</details>

## 2. 🟡 Таблица вызовов

**Задача:** реализуй диспетчер по номеру вызова.

**Ожидаемый результат:**

```text
3 5 ENOSYS
```

<details><summary>Подсказка</summary>

Неизвестный номер — `ENOSYS`.

</details>

<details><summary>Решение</summary>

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

Так ядро выбирает обработчик по номеру в регистре.

</details>

## 3. 🔴 Конвейер процессов

**Задача:** передай вывод одного процесса на вход другому.

**Ожидаемый результат:**

```text
('ONE TWO THREE', 3)
```

<details><summary>Подсказка</summary>

`subprocess.run` с `input`.

</details>

<details><summary>Решение</summary>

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

Оболочка делает это каналами, соединяя процессы, работающие одновременно.

</details>
