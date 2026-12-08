---
title: "Что делает операционная система: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 01-os-structure
part: 1
tags: [computer-science, operating-systems, kernel, system-call, user-space]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Что делает операционная система: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** базовое программирование · **Время:** ~1 ч

## Зачем это нужно

Без ОС каждая программа сама управляла бы диском и сетью, а одна ошибка роняла бы всю машину.

## Системные вызовы

Открыть, прочитать, записать, закрыть — всё это просьбы к ядру. Модуль `os` даёт к ним почти прямой доступ.

```python
import os, tempfile

fd, path = tempfile.mkstemp()              # open
written = os.write(fd, b"hello\n")         # write
os.lseek(fd, 0, os.SEEK_SET)               # seek
data = os.read(fd, 100)                    # read
os.close(fd)                               # close
os.remove(path)                            # unlink
print(written, data)
```

```text
6 b'hello\n'
```

## Ошибки

Ядро возвращает код ошибки, а язык превращает его в исключение.

```python
import errno

try:
    open("no-such-file.txt")
except OSError as e:
    print(type(e).__name__, e.errno == errno.ENOENT)
```

```text
FileNotFoundError True
```

## Процессы и коды завершения

```python
import os, subprocess, sys

child = subprocess.run([sys.executable, "-c", "import os; print(os.getpid())"], capture_output=True, text=True)
print(int(child.stdout) != os.getpid(), child.returncode)
```

```text
True 0
```

```python
import subprocess, sys

result = subprocess.run([sys.executable, "-c", "raise SystemExit(3)"])
print(result.returncode)
```

```text
3
```

## Ошибки новичка

- ❌ Не закрывать дескрипторы → ✅ `with`.
- ❌ Глотать `OSError` → ✅ различать причины.
- ❌ Проверить существование, потом открыть → ✅ открывать и обрабатывать ошибку.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Docker](../../../docker/overview.ru.md)

## Источники

- [Python: os — File Descriptor Operations](https://docs.python.org/3/library/os.html#file-descriptor-operations)
- [OSTEP: Introduction](https://pages.cs.wisc.edu/~remzi/OSTEP/intro.pdf)
