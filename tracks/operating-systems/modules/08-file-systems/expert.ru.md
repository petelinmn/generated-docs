---
title: "Файловые системы: экспертная теория"
lang: ru
track: operating-systems
kind: module
doc: expert
slug: 08-file-systems
part: 2
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-28
---

# Файловые системы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

**Расположение данных.** Классическая схема — прямые и косвенные указатели на блоки; ext4 и XFS используют экстенты — непрерывные диапазоны.

Классическая схема inode: 12 прямых указателей, по одному косвенному, двойному и тройному. При блоке 4096 байт и указателе 4 байта в блок помещается 1024 указателя, и предел размера файла равен `(12 + 1024 + 1024² + 1024³) × 4096` байт — около 4 ТиБ.

```python
def extents(blocks):
    runs = []
    for b in blocks:
        if runs and b == runs[-1][0] + runs[-1][1]:
            runs[-1][1] += 1
        else:
            runs.append([b, 1])                # (start, length) instead of every block number
    return runs

print(extents([100, 101, 102, 103, 500, 501]))
```

```text
[[100, 4], [500, 2]]
```

**Copy-on-write ФС** (Btrfs, ZFS, APFS) не перезаписывают блоки на месте, что даёт дешёвые снимки.

## Справочник

| Что хранит inode | Чего не хранит |
|---|---|
| тип и права | имя файла |
| владельца и группу | путь |
| размер и времена | |
| число ссылок | |
| расположение блоков | |

| | Жёсткая ссылка | Символическая |
|---|---|---|
| что это | имя того же inode | файл с путём |
| между файловыми системами | нет | да |
| на каталоги | обычно нет | да |
| после удаления цели | данные доступны | «висячая» |

| ФС | Где | Особенность |
|---|---|---|
| ext4 | Linux | журнал, экстенты |
| XFS | Linux, серверы | крупные объёмы |
| Btrfs, ZFS | Linux, BSD | COW, контрольные суммы, снимки |
| NTFS | Windows | журнал метаданных, ACL |
| APFS | Apple | COW, снимки |

## Подвохи

### `open(..., "w")` сразу обрезает

```python
import tempfile, os

fd, path = tempfile.mkstemp()
os.write(fd, b"old important data")
os.close(fd)
f = open(path, "w")                      # truncates immediately
print(os.path.getsize(path))             # a crash here loses the old content
f.close()
os.remove(path)
```

```text
0
```

### Разреженный файл

```python
import os, tempfile

fd, path = tempfile.mkstemp()
os.lseek(fd, 1_000_000, os.SEEK_SET)
os.write(fd, b"x")
os.close(fd)
with open(path, "rb") as f:
    head = f.read(4)
print(os.path.getsize(path), head)
os.remove(path)
```

```text
1000001 b'\x00\x00\x00\x00'
```

Размер файла и занятое им место могут сильно различаться.

### Режим добавления

```python
import tempfile, os

fd, path = tempfile.mkstemp()
os.close(fd)
a = open(path, "ab", buffering=0)
b = open(path, "ab", buffering=0)
a.write(b"A")
b.write(b"B")
a.write(b"C")
a.close(); b.close()
print(open(path, "rb").read())            # append mode: every write goes to the current end
os.remove(path)
```

```text
b'ABC'
```

### Регистр имён

Windows и macOS по умолчанию не различают регистр, Linux различает: код, работающий локально, может не найти файл на сервере.

## Компромиссы и альтернативы

- **Надёжность или скорость:** `fsync` дорог; батчи уменьшают цену.
- **Журнал метаданных или данных:** полный журнал надёжнее и медленнее.
- **Много мелких файлов или один большой:** мелкие расходуют inode и замедляют обход.

## Вопросы с собеседований

**1. Где хранится имя файла?**

<details><summary>Ответ</summary>

В каталоге, не в inode.

</details>

**2. Что происходит при удалении открытого файла в Linux?**

<details><summary>Ответ</summary>

Имя исчезает, данные живут до закрытия дескриптора.

</details>

**3. Почему диск «полон», а файлы занимают мало?**

<details><summary>Ответ</summary>

Кончились inode или удалённые файлы ещё открыты.

</details>

**4. Что гарантирует `os.replace`?**

<details><summary>Ответ</summary>

Атомарную замену имени в пределах файловой системы (на POSIX).

</details>

**5. Чем `flush` отличается от `fsync`?**

<details><summary>Ответ</summary>

Первый отдаёт данные ядру, второй — накопителю.

</details>

**6. Что такое журнал?**

<details><summary>Ответ</summary>

Область, куда намерения пишутся до изменения структур.

</details>

**7. Что такое экстент?**

<details><summary>Ответ</summary>

Непрерывный диапазон блоков.

</details>

**8. Что такое VFS?**

<details><summary>Ответ</summary>

Общий интерфейс ядра к разным файловым системам.

</details>

**9. Что такое path traversal?**

<details><summary>Ответ</summary>

Выход за разрешённую папку с помощью `..`.

</details>

**10. Почему переименование между разделами не атомарно?**

<details><summary>Ответ</summary>

Это копирование и удаление.

</details>

## Шпаргалка

| Задача | Приём |
|---|---|
| надёжно сохранить | temp + fsync + replace |
| путь от пользователя | `resolve` + `is_relative_to` |
| кто держит удалённый файл | `lsof` |
| inode | `df -i` |

## Связанные материалы

- [Тома в Docker](../../../docker/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [Linux kernel: ext4 documentation](https://docs.kernel.org/filesystems/ext4/index.html)
- [Linux kernel: Overview of the VFS](https://docs.kernel.org/filesystems/vfs.html)
- [Python: tempfile](https://docs.python.org/3/library/tempfile.html)
