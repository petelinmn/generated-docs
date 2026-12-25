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
updated: 2026-12-24
---

# Файловые системы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [системные вызовы](../01-os-structure/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 01](../01-os-structure/basics.ru.md) файлы были номерами дескрипторов. Модуль объясняет, что стоит за именем файла на диске. К концу модуля читатель умеет:

- объяснить inode, каталог, жёсткую и символическую ссылку;
- понимать, когда данные файла действительно освобождаются;
- обновлять файл безопасно: временный файл, `fsync`, атомарное переименование.

## Модель: каталог как телефонная книга

Устройство умеет только читать и писать блоки. **Файловая система** (file system) превращает блоки в файлы с именами, каталогами, правами и устойчивостью к сбоям. Файл описывает запись **inode**: размер, владелец, права и расположение блоков данных — но не имя. **Каталог** — таблица «имя → номер inode». Аналогия — телефонная книга: имя ведёт к номеру, а номер — к абоненту; у одного абонента может быть несколько записей. Запись в каталоге называется **жёсткой ссылкой** (hard link), а счётчик ссылок в inode показывает, сколько имён у файла. **Символическая ссылка** (symlink) — отдельный файл, хранящий путь. Данные освобождаются, когда счётчик имён упал до нуля и закрыт последний дескриптор.

```mermaid
flowchart LR
  P["path /home/notes.txt"] --> D1["directory / : home → inode 2"]
  D1 --> D2["directory home : notes.txt → inode 3"]
  D2 --> I["inode 3: size, rights, blocks"]
  I --> B["data blocks"]
```

## Подготовка

Сценарий запускается в контейнере Linux: `docker run --rm -v "$PWD:/w" -w /w python:3.13-slim python app.py`. Остальные примеры выполняются обычным Python.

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

## Сценарий: имена, ссылки и безопасная замена файла

Файл получает жёсткую и символическую ссылки, затем удаляется, пока открыт дескриптор. После этого конфигурация заменяется безопасно: запись во временный файл, `fsync` и атомарное переименование. Запуск — в контейнере Linux.

`app.py`:

```python
import os
import tempfile

with tempfile.TemporaryDirectory() as d:
    path = os.path.join(d, "data.txt")
    with open(path, "w") as f:
        f.write("version 1")

    # a symbolic link is a file that stores a path; a hard link is another name for the inode
    sym, hard = os.path.join(d, "sym"), os.path.join(d, "hard")
    os.symlink(path, sym)
    os.link(path, hard)
    print("same inode: symlink", os.lstat(sym).st_ino == os.stat(path).st_ino,
          "| hard link", os.stat(hard).st_ino == os.stat(path).st_ino,
          "| links:", os.stat(path).st_nlink)

    # unlink while a file is open: the name goes, the data stays until the last descriptor closes
    fd = os.open(path, os.O_RDONLY)
    os.remove(path)
    os.remove(hard)
    print("name exists:", os.path.exists(path), "| link count:", os.fstat(fd).st_nlink,
          "| still readable:", os.read(fd, 20))
    print("symlink is now dangling:", os.path.islink(sym) and not os.path.exists(sym))
    os.close(fd)

    # safe update: write a temporary file, flush it to disk and rename (atomic replace)
    target = os.path.join(d, "config.json")
    with open(target, "w") as f:
        f.write("old")
    tmp = target + ".tmp"
    with open(tmp, "w") as f:
        f.write("new")
        f.flush()
        os.fsync(f.fileno())              # data reaches the disk before the rename
    os.replace(tmp, target)                # readers see either the old or the new file, never half
    print("after replace:", open(target).read(), "| tmp left:", os.path.exists(tmp))
```

```text
same inode: symlink False | hard link True | links: 2
name exists: False | link count: 0 | still readable: b'version 1'
symlink is now dangling: True
after replace: new | tmp left: False
```

### Разбор

- У жёсткой ссылки тот же номер inode, что у исходного файла: это второе имя одного и того же файла, счётчик ссылок равен 2. Символическая ссылка — отдельный файл со своим inode, хранящий путь (`lstat` смотрит на саму ссылку, а `stat` следует за ней к цели), поэтому её inode другой (`False`).
- После удаления обоих имён файл остаётся доступным через открытый дескриптор: счётчик ссылок стал 0, но данные освобождаются, когда закрывается последний дескриптор. Поэтому «удалил, а место не освободилось» — признак забытого открытого файла.
- Символическая ссылка осталась «висячей»: она хранит путь, по которому файла уже нет.
- Замена через временный файл и `os.replace` атомарна: читатель увидит либо старое содержимое, либо новое, но не половину. `fsync` нужен, чтобы данные дошли до диска раньше переименования; без него после сбоя питания можно получить пустой файл.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| второе имя для файла | жёсткая ссылка (в пределах одной ФС) | копия |
| ссылка на каталог или другую ФС | символическая ссылка | жёсткая |
| обновить конфигурацию надёжно | временный файл, `fsync`, `os.replace` | запись прямо в файл: сбой оставит половину |
| собрать путь | `pathlib` | склейка строк |
| освободить место | закрыть дескрипторы удалённого файла | перезапуск без поиска владельца |

Сравнение с аналогами: В Linux работа с файловой системой подробно разобрана в треке [Linux](../../../linux/overview.ru.md); устройство хранения на уровне базы данных — в [базах данных](../../../postgresql/overview.ru.md): журнал и `fsync` решают там ту же задачу устойчивости. Иерархия каталогов — дерево, поэтому она близка к [деревьям](../../../algorithms/modules/06-trees/overview.ru.md). Объектные хранилища отказываются от каталогов и работают с плоскими ключами.

## Попробуйте сами

1. Что произойдёт с данными, если удалить все имена файла, пока он открыт?
2. Почему у жёсткой ссылки тот же inode, а у символической — другой?
3. Зачем нужен `os.fsync` перед `os.replace`?

<details>
<summary>Ответы</summary>

1. Данные останутся доступными через дескриптор и освободятся при его закрытии (сценарий).
2. Жёсткая ссылка — ещё одно имя одного inode; символическая — отдельный файл с путём (сценарий).
3. Чтобы данные дошли до диска раньше переименования: иначе после сбоя возможен пустой файл (сценарий).

</details>

## Итоги

- Каталог — таблица «имя → inode»; сам файл описывает inode.
- Жёсткая ссылка — ещё одно имя, символическая — файл с путём.
- Данные освобождаются, когда имён нет и закрыт последний дескриптор.
- Безопасное обновление: временный файл, `fsync`, `os.replace`.
- Пути собирают через `pathlib`, кодировку текста указывают явно.

**Дальше:** как программа ждёт медленные устройства, не блокируясь, — в [модуле 09](../09-io-and-async/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Хеш-таблицы и деревья](../../../algorithms/modules/06-trees/overview.ru.md)

## Источники

- [Python: pathlib](https://docs.python.org/3/library/pathlib.html)
- [OSTEP: Files and Directories](https://pages.cs.wisc.edu/~remzi/OSTEP/file-intro.pdf)
