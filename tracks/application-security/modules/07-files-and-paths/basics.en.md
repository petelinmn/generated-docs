---
title: "Files and paths: basics"
lang: en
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

# Files and paths: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** file system, HTTP · **Time:** ~1.5 h

## Why it matters

An app serves a file by name: `/download?name=report.pdf`. The attacker writes `name=../../appsettings.json`. This is path traversal: leaving the directory.

## Why joining paths does not protect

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

`root` is `<tmp>/learn-paths/files`, and `Rel` shortens the path for output. A run on Windows:

```text
a.txt                -> <tmp>/learn-paths/files/a.txt | prefix=True inside=True
../secret.txt        -> <tmp>/learn-paths/secret.txt | prefix=False inside=False
C:\Windows\win.ini   -> C:/Windows/win.ini | prefix=False inside=False
../files-old/x       -> <tmp>/learn-paths/files-old/x | prefix=True inside=False
```

Two mistakes show at once: an absolute name discards the root, and a `StartsWith(root)` check without the separator lets the neighbouring `files-old` directory through.

## The right order

1. Join the root and the name.
2. Turn it into a full path (`Path.GetFullPath`, `Path.resolve()`).
3. Check that the result is inside the root, separator included.

```python
from pathlib import PurePosixPath

print(PurePosixPath("/srv/files-old/x").is_relative_to("/srv/files"))
print(PurePosixPath("/srv/files/../secret").is_relative_to("/srv/files"))
```

```text
False
True
```

`is_relative_to` compares path parts only and does not remove `..`, so call `resolve()` first.

## Better: your own name

Save the file under a generated name and keep the received one in the database as plain text. Then the path does not depend on the user at all.

## Beginner mistakes

- ❌ `name.Replace("../", "")` → ✅ check the final path.
- ❌ Trusting `Content-Type` → ✅ check the content.
- ❌ Putting uploads into `wwwroot` → ✅ store them separately and serve through code.

## Related materials

- [File upload in ASP.NET Core](../../../csharp/recipes/file-upload/overview.en.md)

## Sources

- [OWASP: Path Traversal](https://owasp.org/www-community/attacks/Path_Traversal)
- [Microsoft: Path.Combine](https://learn.microsoft.com/en-us/dotnet/api/system.io.path.combine)
- [Python: pathlib](https://docs.python.org/3/library/pathlib.html)
