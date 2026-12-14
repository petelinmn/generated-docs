---
title: "Файлы и пути: продвинутая теория"
lang: ru
track: application-security
kind: module
doc: advanced
slug: 07-files-and-paths
part: 2
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Файлы и пути: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Загрузка файлов

| Проверка | Как |
|---|---|
| размер | лимит до чтения в память |
| тип | список разрешённых расширений и проверка сигнатуры (magic bytes) |
| имя | своё |
| место | вне корня сайта, без права исполнения |
| выдача | `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff` |
| содержимое | антивирус или перекодирование изображений |

```csharp
Console.WriteLine(Path.GetFileName("../../etc/passwd"));
Console.WriteLine(Path.GetExtension("shell.php.jpg") + " " + Path.GetExtension("x.aspx."));
```

```text
passwd
.jpg 
```

`GetExtension` видит только последнее расширение, а у имени с точкой в конце расширение пустое. Проверяй итоговое имя, которое придумал сам, а не присланное.

SVG — это XML со скриптами: отдавать его как картинку со своего домена опасно.

## Архивы и zip slip

Запись в архиве может называться `../evil.txt`. Наивная распаковка запишет файл вне каталога (zip slip). `ZipFile.ExtractToDirectory` это проверяет:

```text
IOException: Extracting Zip entry would have resulted in a file outside the specified destination directory
```

В Python `zipfile.extractall` убирает `..`, а `tarfile` с фильтром `data` (по умолчанию с Python 3.14) отклоняет:

```python
import io, tarfile, tempfile

t = io.BytesIO()
with tarfile.open(fileobj=t, mode="w") as f:
    info = tarfile.TarInfo("../evil.txt"); info.size = 4
    f.addfile(info, io.BytesIO(b"evil"))
t.seek(0)
try:
    with tarfile.open(fileobj=t) as f: f.extractall(tempfile.mkdtemp())
except tarfile.FilterError as e: print(type(e).__name__)
```

```text
OutsideDestinationError
```

Если перебираешь записи сам (`ZipArchive.Entries`), имена приходят как есть:

```text
../evil.txt size=4
```

## Zip-бомбы

100 мегабайт нулей сжимаются примерно в тысячу раз:

```text
compressed 99 KiB -> 100 MiB
```

Считай распакованные байты во время распаковки и прерывай по лимиту; ограничивай число записей и вложенность. Заголовку с размером не доверяй.

## Лучшие практики

- Один вспомогательный метод «путь внутри корня» на весь проект, с тестами.
- Процесс с минимальными правами: ему не нужен доступ к своим же настройкам на запись.
- Объектное хранилище вместо локального диска убирает большую часть проблем.

## Частые ошибки

- ❌ Распаковывать циклом без проверки пути → ✅ готовый безопасный метод.
- ❌ Список запрещённых расширений → ✅ список разрешённых.
- ❌ Временный файл с предсказуемым именем → ✅ `Path.GetTempFileName`, `tempfile.mkstemp`.

## Связанные материалы

- [Хранилище объектов в облаке](../../../cloud/modules/04-storage/overview.ru.md)

## Источники

- [OWASP: File Upload Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html)
- [Python: tarfile extraction filters](https://docs.python.org/3/library/tarfile.html#extraction-filters)
- [ASP.NET Core: Upload files](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads)
