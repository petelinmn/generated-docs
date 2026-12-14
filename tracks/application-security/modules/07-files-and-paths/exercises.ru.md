---
title: "Упражнения: файлы и пути"
lang: ru
track: application-security
kind: module
doc: exercises
slug: 07-files-and-paths
part: 2
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Упражнения: файлы и пути

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Путь внутри корня

**Задача:** напиши `safe_path(name)` для корня `/srv/files`; выход наружу даёт `None`. Работай с путями как со строками через `posixpath`.

**Ожидаемый результат:**

```text
/srv/files/a.txt
None
None
None
```

<details><summary>Подсказка</summary>

`normpath` после `join`, затем сравнение с корнем и разделителем.

</details>

<details><summary>Решение</summary>

```python
import posixpath

ROOT = "/srv/files"

def safe_path(name):
    full = posixpath.normpath(posixpath.join(ROOT, name))
    return full if full.startswith(ROOT + "/") else None

for name in ["a.txt", "../secret", "/etc/passwd", "../files-old/x"]:
    print(safe_path(name))
```

Для настоящей файловой системы используй `Path.resolve()`, чтобы раскрыть и ссылки.

</details>

## 2. 🟡 Тип по сигнатуре

**Задача:** определи `png`, `jpg` или `pdf` по первым байтам, иначе `None`.

**Ожидаемый результат:**

```text
png jpg pdf None
```

<details><summary>Подсказка</summary>

`bytes.startswith`.

</details>

<details><summary>Решение</summary>

```python
SIGNATURES = {b"\x89PNG\r\n\x1a\n": "png", b"\xff\xd8\xff": "jpg", b"%PDF-": "pdf"}

def detect(data):
    return next((kind for magic, kind in SIGNATURES.items() if data.startswith(magic)), None)

print(detect(b"\x89PNG\r\n\x1a\n..."), detect(b"\xff\xd8\xff\xe0"), detect(b"%PDF-1.7"), detect(b"<?php"))
```

Сигнатура отсекает грубый обман, но файл может быть одновременно корректной картинкой и чем-то ещё.

</details>

## 3. 🟡 Проверка архива

**Задача:** перед распаковкой ZIP отклони записи с выходом наружу и суммарный объём больше 1000 байт.

**Ожидаемый результат:**

```text
ok
bad path: ../x
too big
```

<details><summary>Подсказка</summary>

`ZipInfo.filename` и `ZipInfo.file_size`.

</details>

<details><summary>Решение</summary>

```python
import io, posixpath, zipfile

def check(data, limit=1000):
    total = 0
    with zipfile.ZipFile(io.BytesIO(data)) as z:
        for info in z.infolist():
            name = posixpath.normpath(info.filename)
            if name.startswith(("..", "/")):
                return f"bad path: {info.filename}"
            total += info.file_size
    return "ok" if total <= limit else "too big"

def make(name, size):
    b = io.BytesIO()
    with zipfile.ZipFile(b, "w") as z:
        z.writestr(name, "x" * size)
    return b.getvalue()

print(check(make("a.txt", 10)))
print(check(make("../x", 1)))
print(check(make("big", 5000)))
```

`file_size` взят из заголовка; при самой распаковке всё равно считай настоящие байты.

</details>

## 4. 🔴 Распаковка с подсчётом

**Задача:** читай поток блоками и прерывай, когда прочитано больше лимита.

**Ожидаемый результат:**

```text
800
limit exceeded
```

<details><summary>Подсказка</summary>

`iter(lambda: stream.read(n), b"")`.

</details>

<details><summary>Решение</summary>

```python
import io

def copy_limited(src, limit, block=64):
    total = 0
    for chunk in iter(lambda: src.read(block), b""):
        total += len(chunk)
        if total > limit:
            raise ValueError("limit exceeded")
    return total

print(copy_limited(io.BytesIO(b"x" * 800), 1000))
try:
    copy_limited(io.BytesIO(b"x" * 5000), 1000)
except ValueError as e:
    print(e)
```

Проверка внутри цикла останавливает работу сразу, не дожидаясь конца потока.

</details>
