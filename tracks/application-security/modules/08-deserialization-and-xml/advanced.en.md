---
title: "Deserialization and XML: advanced"
lang: en
track: application-security
kind: module
doc: advanced
slug: 08-deserialization-and-xml
part: 2
tags: [security, application-security, deserialization, xxe, xml]
versions: ".NET 11, Python 3.14"
status: draft
updated: 2026-12-14
---

# Deserialization and XML: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## XXE

XML allows declaring an entity that inserts the content of a file or an address (XML external entity).

```csharp
var secret = Path.Combine(Path.GetTempPath(), "learn-secret.txt");
File.WriteAllText(secret, "top secret");
var xml = $"<!DOCTYPE r [<!ENTITY x SYSTEM \"{new Uri(secret).AbsoluteUri}\">]><r>&x;</r>";
void Try(string label, Func<string> f)
{
    try { Console.WriteLine($"{label}: [{f()}]"); }
    catch (Exception e) { Console.WriteLine($"{label}: {e.GetType().Name}"); }
}
Try("XDocument", () => XDocument.Parse(xml).Root!.Value);
Try("XmlDocument", () => { var d = new XmlDocument(); d.LoadXml(xml); return d.DocumentElement!.InnerText; });
Try("XmlReader default", () => { using var r = XmlReader.Create(new StringReader(xml)); return XDocument.Load(r).Root!.Value; });
Try("XmlReader unsafe", () =>
{
    var s = new XmlReaderSettings { DtdProcessing = DtdProcessing.Parse, XmlResolver = new XmlUrlResolver() };
    using var r = XmlReader.Create(new StringReader(xml), s);
    return XDocument.Load(r).Root!.Value;
});
```

```text
XDocument: []
XmlDocument: []
XmlReader default: XmlException
XmlReader unsafe: [top secret]
```

In .NET the defaults are safe. Parsing becomes dangerous with the pair `DtdProcessing.Parse` and a set `XmlResolver`. External entities also send requests, which gives [SSRF](../06-ssrf/overview.en.md).

## Entity expansion

Entities can refer to each other and grow (billion laughs). Python on Expat 2.11 limits this:

```python
import xml.etree.ElementTree as ET

internal = '<!DOCTYPE r [<!ENTITY a "lol"><!ENTITY b "&a;&a;&a;">]><r>&b;</r>'
print(ET.fromstring(internal).text)
external = '<!DOCTYPE r [<!ENTITY x SYSTEM "file:///etc/passwd">]><r>&x;</r>'
try: print(repr(ET.fromstring(external).text))
except ET.ParseError as e: print("ParseError:", e)
bomb = '<!DOCTYPE r [<!ENTITY a "' + "x"*1000 + '"><!ENTITY b "' + "&a;"*100 + '"><!ENTITY c "' + "&b;"*100 + '">]><r>&c;</r>'
try: print(len(ET.fromstring(bomb).text))
except ET.ParseError as e: print("ParseError:", e)
```

```text
lollollol
ParseError: undefined entity &x;: line 1, column 57
ParseError: limit on input amplification factor (from DTD and entities) breached: line 1, column 1660
```

Internal entities are expanded; `ElementTree` does not read external ones. The protection depends on the Expat version and the library: other parsers have their own defaults.

## Polymorphic JSON

`System.Text.Json` creates only the listed derived types:

```csharp
[JsonDerivedType(typeof(Dog), "dog")]
class Animal { public string Name { get; set; } = ""; }
class Dog : Animal { }
```

```text
known type: [Dog]
unknown type: JsonException
```

An unknown `$type` is rejected. In Newtonsoft.Json a `TypeNameHandling` setting other than `None` takes the type name from the data; for foreign input this is dangerous.

## Limits

```text
deep: JsonException
duplicate: [b]
duplicate strict: JsonException
```

These are an array 100 levels deep (the default limit is 64) and an object with two `Name` fields: by default the last one wins, `AllowDuplicateProperties = false` rejects it. Different components may pick different values, so strict parsing helps.

## Best practices

- Separate DTOs and validation after parsing.
- Limit the request body size before parsing.
- Sign data you give to the client and take back.
- Keep parsers updated.

## Common mistakes

- ❌ Turning DTD on "so the document parses" → ✅ reject such a document.
- ❌ Your own type lookup by a string from the data → ✅ an allowlist.
- ❌ Forgetting XML inside other formats: DOCX, SVG, SAML.

## Related materials

- [06 · SSRF](../06-ssrf/overview.en.md)

## Sources

- [OWASP: XXE Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/XML_External_Entity_Prevention_Cheat_Sheet.html)
- [Python: XML security](https://docs.python.org/3/library/xml.html#xml-security)
- [System.Text.Json: polymorphism](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/polymorphism)
