---
title: "Файловые системы: продвинутая теория"
lang: ru
track: operating-systems
kind: module
doc: advanced
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Файловые системы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Кеш страниц и fsync

`write` копирует данные в кеш ядра и возвращается; на накопитель они попадут позже. `fsync` ждёт, пока данные файла будут записаны; для надёжности нового имени синхронизируют и каталог.

## Атомарная замена

Читатели видят либо старый, либо новый файл целиком.

```python
import os, tempfile

def atomic_write(path, data):
    directory = os.path.dirname(path) or "."
    fd, tmp = tempfile.mkstemp(dir=directory)       # same file system as the target
    try:
        with os.fdopen(fd, "wb") as f:
            f.write(data)
            f.flush()
            os.fsync(f.fileno())                    # data first
        os.replace(tmp, path)                       # then the atomic switch
    except BaseException:
        os.unlink(tmp)
        raise

with tempfile.TemporaryDirectory() as d:
    target = os.path.join(d, "config")
    atomic_write(target, b"v1")
    atomic_write(target, b"v2")
    print(open(target, "rb").read(), os.listdir(d))
```

```text
b'v2' ['config']
```

## Журналирование

Сначала намерение записывается в журнал и фиксируется, потом изменяются сами блоки. После сбоя незафиксированное отбрасывается, зафиксированное повторяется.

```python
class Disk:
    def __init__(self):
        self.blocks, self.journal = {"a": 100, "b": 0}, []

    def transfer(self, amount, crash_at=None):
        new = {"a": self.blocks["a"] - amount, "b": self.blocks["b"] + amount}
        self.journal.append(("txn", new))
        if crash_at == "before_commit": return
        self.journal.append(("commit",))
        if crash_at == "after_commit": return
        self.blocks.update(new)
        self.journal.clear()

    def recover(self):
        if self.journal and self.journal[-1] == ("commit",):
            self.blocks.update(self.journal[0][1])        # redo
        self.journal.clear()                               # otherwise discard
        return self.blocks

for point in ("before_commit", "after_commit"):
    d = Disk()
    d.transfer(30, crash_at=point)
    print(point, d.recover())
```

```text
before_commit {'a': 100, 'b': 0}
after_commit {'a': 70, 'b': 30}
```

## Лучшие практики

- Писать конфигурацию атомарно.
- Проверять свободное место и inode.
- Нормализовать пути и проверять, что они внутри разрешённой папки.

## Частые ошибки

- ❌ Перезаписывать важный файл на месте → ✅ временный файл и `os.replace`.
- ❌ Временный файл на другой файловой системе → ✅ переименование не будет атомарным.

## Сравнение с другими треками

СУБД используют тот же приём — журнал упреждающей записи (WAL).

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)

## Источники

- [Python: os.replace](https://docs.python.org/3/library/os.html#os.replace)
- [Linux man-pages: fsync(2)](https://man7.org/linux/man-pages/man2/fsync.2.html)
- [OSTEP: Crash Consistency — FSCK and Journaling](https://pages.cs.wisc.edu/~remzi/OSTEP/file-journaling.pdf)
