---
title: "Deserialization and XML: expert"
lang: en
track: application-security
kind: module
doc: expert
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Deserialization and XML: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

Exploiting unsafe deserialization rarely needs the attacker's own class. The attacker assembles a chain from classes already present in the app and its libraries (a gadget chain): their constructors, setters and load callbacks together do what is wanted.

```mermaid
flowchart LR
    B[Bytes] --> T[Type chosen by data] --> C[Callbacks and setters] --> G[Gadget chain] --> E[Code execution]
```

## Reference

| Format or API | Risk | What to do |
|---|---|---|
| Python `pickle` | code execution | your own data only |
| PyYAML `load` with `Loader=yaml.Loader` | code execution | `safe_load` |
| Java native serialization | gadget chains | filters, drop the format |
| Json.NET `TypeNameHandling` | data chooses the type | `None` or your own `SerializationBinder` |
| XML with DTD | XXE, entity expansion | forbid DTD |
| JSON | denial of service by size and depth | limits |

## Gotchas

### A restricted Unpickler

```python
import io, pickle

class Payload:
    def __reduce__(self):
        return (print, ("code ran while loading",))

class Restricted(pickle.Unpickler):
    def find_class(self, module, name):
        raise pickle.UnpicklingError(f"forbidden {module}.{name}")

try: Restricted(io.BytesIO(pickle.dumps(Payload()))).load()
except pickle.UnpicklingError as e: print(e)
```

```text
forbidden builtins.print
```

Overriding `find_class` blocks access to functions. Once you allow a few names, it is easy to let a dangerous one in, so do not treat this as protection against hostile data without careful analysis.

### A signature does not cure everything

HMAC protects against tampering while the key is secret. A leaked key turns a signed `pickle` into code execution.

### Duplicate fields

```python
import json

print(json.loads('{"a": 1, "a": 2}'))
```

```text
{'a': 2}
```

If the gateway checks the first value and the app takes the last, the check is bypassed.

### Depth in Python

```python
import json

try: json.loads("[" * 100000)
except RecursionError: print("RecursionError")
```

```text
RecursionError
```

Catch this exception: otherwise one request brings the handler down.

## Trade-offs and alternatives

- Schemas (Protocol Buffers, JSON Schema) give shape checks and versioning but require discipline.
- Strict parsing breaks old clients that send extra fields: introduce it gradually.
- Dropping XML is often impossible (SAML, office documents); then configure the parser explicitly and test it.

## Interview questions

**1. Why is deserialization dangerous?**

<details><summary>Answer</summary>

The data may choose the types and the code that runs while objects are restored.

</details>

**2. What is a gadget chain?**

<details><summary>Answer</summary>

A chain of classes existing in the app that perform the attacker's action on load.

</details>

**3. Is JSON safe?**

<details><summary>Answer</summary>

The format itself carries only data; the danger comes when the type is chosen from the data, and from volume.

</details>

**4. Why was `BinaryFormatter` removed?**

<details><summary>Answer</summary>

It could not be made safe for untrusted data.

</details>

**5. What is XXE?**

<details><summary>Answer</summary>

An external XML entity that reads a file or an address during parsing.

</details>

**6. How do you defend against XXE?**

<details><summary>Answer</summary>

Forbid DTD and external resource resolution.

</details>

**7. What is billion laughs?**

<details><summary>Answer</summary>

Nested entities that grow into a huge amount of memory.

</details>

**8. Does validation after deserialization help?**

<details><summary>Answer</summary>

Not against code execution: that happens during loading.

</details>

**9. Why are duplicate keys dangerous?**

<details><summary>Answer</summary>

Different components read different values.

</details>

**10. Where does XML hide unexpectedly?**

<details><summary>Answer</summary>

SVG, DOCX and XLSX, SAML, SOAP, settings files.

</details>

## Cheat sheet

| Task | Solution |
|---|---|
| data exchange | JSON or protobuf into a given type |
| YAML | `safe_load` |
| XML | DTD forbidden |
| limits | size, depth, number of elements |

## Related materials

- [06 · SSRF](../06-ssrf/overview.en.md)
- [API design](../../../system-design/modules/05-api-design/overview.en.md)

## Sources

- [Python: restricting globals](https://docs.python.org/3/library/pickle.html#restricting-globals)
- [Microsoft: Deserialization risks](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-security-guide)
- [PyYAML documentation](https://pyyaml.org/wiki/PyYAMLDocumentation)
