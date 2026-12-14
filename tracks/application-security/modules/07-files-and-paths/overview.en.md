---
title: "Files and paths"
lang: en
track: application-security
kind: module
doc: overview
slug: 07-files-and-paths
part: 2
levels: [1, 2, 3, 4]
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Files and paths

🌐 [Русский](overview.ru.md) · **English**

## In short

If a file name comes from the user, they can step outside the intended directory: `../` or an absolute path. An uploaded file may not be what it claims, and an archive may unpack anywhere or fill the disk. The best defence is your own file name and a check of the final path.

## Key ideas

- Do not use the user's name as the file name on disk.
- Get the full path and check that it is inside the intended directory.
- An absolute second argument cancels the first when paths are joined.
- Neither the extension nor `Content-Type` can be trusted.
- Keep uploads outside the web root and never execute them.
- Limit size, number of files and unpacked volume.

## Minimal example

```python
import posixpath

print(posixpath.join("/srv/files", "/etc/passwd"))
```

```text
/etc/passwd
```

## When to apply it and when not

- ✅ Whenever a path, name or file content depends on external data.
- ❌ Do not try to "clean" a name by cutting out `..`: replacement can be bypassed.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | path traversal, checking that a path is inside a directory |
| [2. Advanced theory](advanced.en.md) | file uploads, archives, zip bombs |
| [3. Expert theory](expert.en.md) | platform differences, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn application-security 07-files-and-paths level 5` |
| 6. Tests | not created yet — `/learn application-security 07-files-and-paths level 6` |

## Related materials

- Prerequisites: [02 · Injection](../02-injection/overview.en.md), [06 · SSRF](../06-ssrf/overview.en.md)
- Practice: [file upload in ASP.NET Core](../../../csharp/recipes/file-upload/overview.en.md)
- File permissions: [Linux](../../../linux/overview.en.md)
- Next step: [08 · Deserialization and XML](../08-deserialization-and-xml/overview.en.md)
