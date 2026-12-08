---
title: "Файловые системы: базовая теория"
lang: ru
track: operating-systems
kind: module
doc: basics
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Файловые системы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## Зачем это нужно

Накопитель умеет только читать и писать блоки. Имена, каталоги, права и защита от сбоев — работа файловой системы.

## inode и каталоги

Модель: каталог — таблица «имя → номер inode», а путь разбирается по компонентам.

```python
inodes = {1: {"type": "dir", "entries": {"home": 2}},
          2: {"type": "dir", "entries": {"notes.txt": 3}},
          3: {"type": "file", "data": b"hello", "links": 1}}

def resolve(path, root=1):
    inode = root
    for name in path.strip("/").split("/"):
        inode = inodes[inode]["entries"][name]        # a directory maps names to inode numbers
    return inode

number = resolve("/home/notes.txt")
print(number, inodes[number]["data"])
```

```text
3 b'hello'
```

## Работа из кода

```python
import tempfile
from pathlib import Path

with tempfile.TemporaryDirectory() as d:
    root = Path(d)
    (root / "data").mkdir()
    f = root / "data" / "a.txt"
    f.write_text("hi", encoding="utf-8")
    print(f.read_text(encoding="utf-8"), f.stat().st_size, sorted(p.name for p in root.rglob("*")))
```

```text
hi 2 ['a.txt', 'data']
```

## Жёсткие ссылки

Файл живёт, пока на него есть хотя бы одно имя или открытый дескриптор.

```python
import os, tempfile

with tempfile.TemporaryDirectory() as d:
    a, b = os.path.join(d, "a"), os.path.join(d, "b")
    with open(a, "w") as f:
        f.write("data")
    os.link(a, b)                                    # a second name for the same inode
    print(os.stat(a).st_ino == os.stat(b).st_ino, os.stat(a).st_nlink)
    os.remove(a)
    print(open(b).read(), os.stat(b).st_nlink)
```

```text
True 2
data 1
```

## Ошибки новичка

- ❌ Склеивать пути строками → ✅ `pathlib`.
- ❌ Открывать текст без кодировки → ✅ `encoding="utf-8"`.
- ❌ Считать удаление мгновенным освобождением места → ✅ открытый файл всё ещё занимает блоки.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Хеш-таблицы и деревья](../../../algorithms/modules/06-trees/overview.ru.md)

## Источники

- [Python: pathlib](https://docs.python.org/3/library/pathlib.html)
- [OSTEP: Files and Directories](https://pages.cs.wisc.edu/~remzi/OSTEP/file-intro.pdf)
