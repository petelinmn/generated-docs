---
title: "Файлы и пути: базовая теория"
lang: ru
track: application-security
kind: module
doc: basics
slug: 07-files-and-paths
part: 2
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Файлы и пути: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** файловая система, HTTP · **Время:** ~1,5 ч

## Зачем это нужно

Приложение отдаёт файл по имени: `/download?name=report.pdf`. Атакующий пишет `name=../../appsettings.json`. Это path traversal: выход за пределы каталога.

## Почему объединение путей не защищает

```csharp
foreach (var name in new[] { "a.txt", "../secret.txt", @"C:\Windows\win.ini", "../files-old/x" })
{
    var combined = Path.Combine(root, name);
    var full = Path.GetFullPath(combined);
    var prefix = full.StartsWith(root);
    var inside = full.StartsWith(root + Path.DirectorySeparatorChar);
    Console.WriteLine($"{name,-20} -> {Rel(full)} | prefix={prefix} inside={inside}");
}
```

`root` — это `<tmp>/learn-paths/files`, `Rel` сокращает путь для вывода. Запуск на Windows:

```text
a.txt                -> <tmp>/learn-paths/files/a.txt | prefix=True inside=True
../secret.txt        -> <tmp>/learn-paths/secret.txt | prefix=False inside=False
C:\Windows\win.ini   -> C:/Windows/win.ini | prefix=False inside=False
../files-old/x       -> <tmp>/learn-paths/files-old/x | prefix=True inside=False
```

Две ошибки видны сразу: абсолютное имя отбрасывает корень, а проверка `StartsWith(root)` без разделителя пропускает соседний каталог `files-old`.

## Правильный порядок

1. Объедини корень и имя.
2. Приведи к полному пути (`Path.GetFullPath`, `Path.resolve()`).
3. Проверь, что результат внутри корня, с учётом разделителя.

```python
from pathlib import PurePosixPath

print(PurePosixPath("/srv/files-old/x").is_relative_to("/srv/files"))
print(PurePosixPath("/srv/files/../secret").is_relative_to("/srv/files"))
```

```text
False
True
```

`is_relative_to` сравнивает только части строки и не убирает `..`, поэтому сначала вызови `resolve()`.

## Лучше: своё имя

Сохраняй файл под сгенерированным именем, а присланное держи в базе как обычный текст. Тогда путь от пользователя не зависит вовсе.

## Ошибки новичка

- ❌ `name.Replace("../", "")` → ✅ проверка итогового пути.
- ❌ Доверять `Content-Type` → ✅ проверять содержимое.
- ❌ Класть загрузки в `wwwroot` → ✅ хранить отдельно и отдавать кодом.

## Связанные материалы

- [Загрузка файлов в ASP.NET Core](../../../csharp/recipes/file-upload/overview.ru.md)

## Источники

- [OWASP: Path Traversal](https://owasp.org/www-community/attacks/Path_Traversal)
- [Microsoft: Path.Combine](https://learn.microsoft.com/en-us/dotnet/api/system.io.path.combine)
- [Python: pathlib](https://docs.python.org/3/library/pathlib.html)
