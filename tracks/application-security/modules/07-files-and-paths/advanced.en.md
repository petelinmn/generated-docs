---
title: "Files and paths: advanced"
lang: en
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

# Files and paths: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## File uploads

| Check | How |
|---|---|
| size | a limit before reading into memory |
| type | an allowlist of extensions and a signature (magic bytes) check |
| name | your own |
| location | outside the web root, without execute permission |
| serving | `Content-Disposition: attachment`, `X-Content-Type-Options: nosniff` |
| content | antivirus or re-encoding of images |

```csharp
Console.WriteLine(Path.GetFileName("../../etc/passwd"));
Console.WriteLine(Path.GetExtension("shell.php.jpg") + " " + Path.GetExtension("x.aspx."));
```

```text
passwd
.jpg 
```

`GetExtension` sees only the last extension, and a name ending in a dot has an empty one. Check the final name that you made up, not the received one.

SVG is XML with scripts: serving it as an image from your own domain is dangerous.

## Archives and zip slip

An archive entry may be called `../evil.txt`. Naive extraction writes the file outside the directory (zip slip). `ZipFile.ExtractToDirectory` checks this:

```text
IOException: Extracting Zip entry would have resulted in a file outside the specified destination directory
```

In Python `zipfile.extractall` strips `..`, and `tarfile` with the `data` filter (the default since Python 3.14) rejects it:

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

If you walk the entries yourself (`ZipArchive.Entries`), the names arrive as they are:

```text
../evil.txt size=4
```

## Zip bombs

100 megabytes of zeros compress about a thousand times:

```text
compressed 99 KiB -> 100 MiB
```

Count unpacked bytes while extracting and stop at the limit; limit the number of entries and nesting. Do not trust the size in the header.

## Best practices

- One "path inside the root" helper for the whole project, with tests.
- A process with minimal rights: it does not need write access to its own settings.
- Object storage instead of a local disk removes most of the problems.

## Common mistakes

- ❌ Extracting in a loop without a path check → ✅ the ready-made safe method.
- ❌ A blocklist of extensions → ✅ an allowlist.
- ❌ A temporary file with a predictable name → ✅ `Path.GetTempFileName`, `tempfile.mkstemp`.

## Related materials

- [Object storage in the cloud](../../../cloud/modules/04-storage/overview.en.md)

## Sources

- [OWASP: File Upload Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/File_Upload_Cheat_Sheet.html)
- [Python: tarfile extraction filters](https://docs.python.org/3/library/tarfile.html#extraction-filters)
- [ASP.NET Core: Upload files](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads)
