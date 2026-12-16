---
title: "Schema evolution: expert theory"
lang: en
track: grpc-and-protobuf
kind: module
doc: expert
slug: 06-schema-evolution
part: 2
tags: [protobuf, schema-evolution, backward-compatibility, editions]
versions: ".NET 11, Grpc.AspNetCore 2.85, grpcio 1.86, Protocol Buffers 35"
status: draft
updated: 2026-12-16
---

# Schema evolution: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Editions

Editions replace `syntax = "proto2" | "proto3"` with an edition number and feature switches for a file, a message or a field.

`ed.proto`:

```protobuf
edition = "2023";
package ed;

message Settings {
  int32 retries = 1;                                        // explicit presence by default
  int32 version = 2 [features.field_presence = IMPLICIT];   // behaves like plain proto3
}
```

```bash
python -m grpc_tools.protoc -I. --python_out=. --grpc_python_out=. ed.proto
```

`edition.py`:

```python
import ed_pb2

s = ed_pb2.Settings(retries=0, version=0)
print(s.HasField("retries"), s.SerializeToString())
try:
    s.HasField("version")
except ValueError as error:
    print(error)
```

```text
True b'\x08\x00'
Field ed.Settings.version does not have presence.
```

In edition 2023 presence is explicit by default: a zero set explicitly is serialized. The wire format does not change on migration, but the behavior of generated code depends on features.

## Unknown fields

A receiver keeps unknown records and writes them back. They are lost when converting to JSON and back or when copying "by known fields".

## Reference

| Construct | Purpose |
|---|---|
| `reserved 3, 9 to 11;` | forbid numbers |
| `reserved "email";` | forbid a name |
| `[deprecated = true]` | mark a field as obsolete |
| `optional` | explicit presence in proto3 |
| `features.field_presence` | presence in editions |

## Gotchas

### Gotcha 1. A field removed without `reserved`

The next developer takes the number and old data is read as the new field, silently.

### Gotcha 2. A rename is "safe"

The binary format does not notice, while ProtoJSON, `FieldMask` and client code break.

### Gotcha 3. Copying into your own object and back

Unknown fields disappear in the intermediate service.

## Code review checklist

- [ ] New fields get new numbers
- [ ] Removed numbers and names are in `reserved`
- [ ] Types change only to compatible ones
- [ ] Unknown enum values are handled
- [ ] Compatibility is checked in CI (`buf breaking`)
- [ ] A breaking change is a new package

## Interview questions

**1. What is backward compatibility here?**

<details><summary>Answer</summary>

New code reads old data.

</details>

**2. And forward?**

<details><summary>Answer</summary>

Old code reads new data.

</details>

**3. Why `reserved`?**

<details><summary>Answer</summary>

To forbid reuse of a number and a name.

</details>

**4. Can a field be renamed?**

<details><summary>Answer</summary>

On the wire yes, but JSON and code change.

</details>

**5. Trick: what happens on changing `int32` to `sint32`?**

<details><summary>Answer</summary>

Values are silently distorted.

</details>

**6. What about unknown fields?**

<details><summary>Answer</summary>

Kept on serializing again.

</details>

**7. How to make incompatible changes?**

<details><summary>Answer</summary>

A new package version working in parallel.

</details>

**8. What are editions?**

<details><summary>Answer</summary>

Configurable features instead of proto2/proto3.

</details>

**9. Is adding an enum value safe?**

<details><summary>Answer</summary>

Yes, if unknown ones are handled.

</details>

**10. How to check it automatically?**

<details><summary>Answer</summary>

With a tool like `buf breaking`, see [module 13](../13-testing-and-tooling/basics.en.md).

</details>

## Cheat sheet

```text
add with new numbers; never renumber or reuse
removed -> reserved number + name
int32<->sint32 breaks; int32<->int64 compatible (may truncate)
breaking change -> new package (v2)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [Updating a message type](https://protobuf.dev/programming-guides/proto3/#updating)
- [Proto best practices](https://protobuf.dev/best-practices/dos-donts/)
- [Editions overview](https://protobuf.dev/editions/overview/)
- [Versioning gRPC services](https://learn.microsoft.com/en-us/aspnet/core/grpc/versioning)
