---
title: "Files and paths: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 07-files-and-paths
part: 2
tags: [security, application-security, path-traversal, file-upload, zip-slip]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Files and paths: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

A path goes through several transformations: URL decoding, normalization by the app, parsing by the file system. Check the form that the file system will get. If the check happens before decoding, `%2e%2e%2f` gets past it.

```mermaid
flowchart LR
    R[Request %2e%2e%2f] --> D[Decode once] --> F[GetFullPath] --> C[Inside root?] --> O[Open]
```

## Reference

### Platform differences

| Feature | Windows | Linux |
|---|---|---|
| separators | `\` and `/` | only `/` |
| name case | usually ignored | significant |
| special names | `CON`, `NUL`, `COM1`, streams `file.txt:stream` | — |
| trailing dots and spaces | dropped | part of the name |
| symbolic links | yes | yes |

## Gotchas

### Separators on another platform

```python
import posixpath

print(repr(posixpath.basename(r"..\..\boot.ini")))
```

```text
'..\\..\\boot.ini'
```

By Linux rules a backslash is an ordinary character. A name checked on one platform is dangerous on another.

### normpath does not check

```python
import posixpath

print(posixpath.normpath("/srv/files/../files-old/x"))
```

```text
/srv/files-old/x
```

Normalization only simplifies the spelling; the membership check has to follow it.

### Symbolic links

A path inside the root may be a link pointing outside, for instance after unpacking a foreign archive. `Path.GetFullPath` does not resolve links; .NET has `File.ResolveLinkTarget`, Python has `resolve()`.

### Race between check and open

Between the check and the open the file may be replaced with a link (TOCTOU). If others can write to the directory, checks are not enough: the directory needs its own permissions.

## Trade-offs and alternatives

- An identifier instead of a name removes path traversal but needs a mapping table.
- A separate domain for user files protects against XSS through HTML and SVG.
- Signed temporary links to object storage take load off the app, but keep their lifetime short.

## Interview questions

**1. What is path traversal?**

<details><summary>Answer</summary>

Access to files outside the allowed directory through `..`, an absolute path or a link.

</details>

**2. Why does `Path.Combine` not protect?**

<details><summary>Answer</summary>

An absolute argument discards the previous ones, and `..` stays.

</details>

**3. What is wrong with a `StartsWith(root)` check?**

<details><summary>Answer</summary>

It lets through a neighbouring directory whose name starts the same way.

</details>

**4. How do you check the type of an uploaded file?**

<details><summary>Answer</summary>

By signature and, for images, by re-encoding; client headers prove nothing.

</details>

**5. What is zip slip?**

<details><summary>Answer</summary>

An archive entry with `..` in its name that writes a file outside the extraction directory.

</details>

**6. How do you defend against a zip bomb?**

<details><summary>Answer</summary>

Limits on unpacked volume, number of entries and nesting, counting actual bytes.

</details>

**7. Why are uploads not kept in the web root?**

<details><summary>Answer</summary>

Otherwise the server may serve or execute them directly, past the checks.

</details>

**8. Why `nosniff`?**

<details><summary>Answer</summary>

So that the browser does not guess the type and run an "image" as HTML or a script.

</details>

**9. What is a double extension?**

<details><summary>Answer</summary>

A name like `shell.php.jpg`, counting on the app and the web server reading it differently.

</details>

**10. Why is SVG dangerous?**

<details><summary>Answer</summary>

It is XML that may contain scripts and external references.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| serve a file | an identifier or a checked full path |
| accept a file | limit, type, own name, outside the web root |
| unpack | path check and limits |
| serving | `attachment`, `nosniff` |

## Related materials

- [Linux](../../../linux/overview.en.md)
- [Object storage in the cloud](../../../cloud/modules/04-storage/overview.en.md)

## Sources

- [Microsoft: Naming files, paths, and namespaces](https://learn.microsoft.com/en-us/windows/win32/fileio/naming-a-file)
- [Microsoft: File.ResolveLinkTarget](https://learn.microsoft.com/en-us/dotnet/api/system.io.file.resolvelinktarget)
- [Python: zipfile](https://docs.python.org/3/library/zipfile.html)
