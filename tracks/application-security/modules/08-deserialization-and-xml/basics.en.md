---
title: "Deserialization and XML: basics"
lang: en
track: application-security
kind: module
doc: basics
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Deserialization and XML: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** JSON and XML · **Time:** ~1.5 h

## Why it matters

Sessions, caches, queues and settings files store objects as bytes. If an outsider can change those bytes and the format can create any type, loading the data runs foreign code.

## pickle

```python
import pickle

class Payload:
    def __reduce__(self):
        return (print, ("code ran while loading",))

data = pickle.dumps(Payload())
result = pickle.loads(data)
print(result)
```

```text
code ran while loading
None
```

`__reduce__` states which function to call on load. Instead of `print` it could start a process. The receiver does not need the `Payload` class: the bytes hold the function name and arguments.

## What to choose

| Format | For foreign data |
|---|---|
| JSON into a given type | yes |
| Protocol Buffers, MessagePack without types | yes |
| YAML with `safe_load` | yes |
| `pickle`, `marshal`, `shelve` | no |
| `BinaryFormatter` | no: removed in .NET 9 |
| YAML with `load` and an unsafe loader | no |

## The program sets the type

```csharp
var dog = JsonSerializer.Deserialize<Dog>("""{"Name":"a","Name":"b"}""");
```

The program says "this is a `Dog`", and no content will make the serializer create a process or a file reader. The values still need checking.

## Beginner mistakes

- ❌ `pickle.loads` on data from a cookie, a request or a shared queue → ✅ JSON.
- ❌ "It is an internal service" → ✅ assume someone else could have written to the queue.
- ❌ Trusting the object after parsing → ✅ check ranges and required fields.

## Related materials

- [Basics and threat modelling: input validation](../01-security-basics/basics.en.md)

## Sources

- [OWASP: Deserialization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Deserialization_Cheat_Sheet.html)
- [Python: pickle](https://docs.python.org/3/library/pickle.html)
- [Microsoft: BinaryFormatter removal](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-migration-guide/)
