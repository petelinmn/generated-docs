---
title: "Файловые системы"
lang: ru
track: operating-systems
kind: module
doc: overview
slug: 08-file-systems
part: 2
levels: [1, 2, 3, 4]
tags: [computer-science, operating-systems, file-system, inode, journaling, fsync]
versions: "Python 3.15"
status: draft
updated: 2026-12-08
---

# Файловые системы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Файловая система превращает массив блоков накопителя в дерево именованных файлов. Метаданные файла живут в inode, каталог связывает имена с номерами. Чтобы пережить сбой, используют журналирование, а чтобы данные действительно легли на диск — `fsync`.

## Ключевые идеи

- Имя файла — не сам файл.
- Жёсткая ссылка — ещё одно имя того же inode.
- Запись сначала попадает в кеш страниц.
- Журнал позволяет восстановить согласованность.
- Атомарная замена — запись во временный файл и переименование.
- Пути от пользователя нужно проверять.

## Минимальный пример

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

## Когда применять, а когда нет

- ✅ Надёжное сохранение настроек и данных.
- ✅ Диагностика «диск полон» и проблем с правами.
- ❌ Для транзакционных данных берите СУБД, а не файлы.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | файлы, каталоги, inode, ссылки |
| [2. Продвинутая теория](advanced.ru.md) | кеш, fsync, атомарная запись, журнал |
| [3. Экспертная теория](expert.ru.md) | устройство ФС, подвохи, собеседования |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn operating-systems 08-file-systems level 5` |
| 6. Тесты | ещё не создан — `/learn operating-systems 08-file-systems level 6` |

## Связанные материалы

- Пререквизиты: [01 · Что делает ОС](../01-os-structure/overview.ru.md)
- Дальше: [09 · Ввод-вывод и асинхронность](../09-io-and-async/overview.ru.md)
- Практика: [Linux](../../../linux/overview.ru.md)
