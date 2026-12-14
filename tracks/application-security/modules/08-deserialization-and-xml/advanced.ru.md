---
title: "Десериализация и XML: продвинутая теория"
lang: ru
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

# Десериализация и XML: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## XXE

XML позволяет объявить сущность, которая подставляет содержимое файла или адреса (XML external entity).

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

В .NET значения по умолчанию безопасны. Опасным разбор делает пара `DtdProcessing.Parse` и заданный `XmlResolver`. Внешние сущности ещё и отправляют запросы, то есть дают [SSRF](../06-ssrf/overview.ru.md).

## Расширение сущностей

Сущности могут ссылаться друг на друга и разрастаться (billion laughs). Python на Expat 2.11 ограничивает это:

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

Внутренние сущности раскрываются, внешние `ElementTree` не читает. Защита зависит от версии Expat и от библиотеки: у других парсеров значения по умолчанию свои.

## Полиморфный JSON

`System.Text.Json` создаёт только перечисленные наследники:

```csharp
[JsonDerivedType(typeof(Dog), "dog")]
class Animal { public string Name { get; set; } = ""; }
class Dog : Animal { }
```

```text
known type: [Dog]
unknown type: JsonException
```

Неизвестный `$type` отклоняется. В Newtonsoft.Json настройка `TypeNameHandling`, отличная от `None`, берёт имя типа из данных; для чужого ввода это опасно.

## Лимиты

```text
deep: JsonException
duplicate: [b]
duplicate strict: JsonException
```

Это массив глубиной 100 (предел по умолчанию 64) и объект с двумя полями `Name`: по умолчанию берётся последнее, `AllowDuplicateProperties = false` отклоняет. Разные компоненты могут выбрать разные значения, поэтому строгий разбор полезен.

## Лучшие практики

- Отдельные DTO и проверка после разбора.
- Ограничение размера тела запроса до разбора.
- Подписывай данные, которые отдаёшь клиенту и принимаешь назад.
- Обновляй парсеры.

## Частые ошибки

- ❌ Включить DTD «чтобы документ разобрался» → ✅ отклонить такой документ.
- ❌ Свой разбор типов по строке из данных → ✅ список разрешённых.
- ❌ Забыть про XML внутри других форматов: DOCX, SVG, SAML.

## Связанные материалы

- [06 · SSRF](../06-ssrf/overview.ru.md)

## Источники

- [OWASP: XXE Prevention Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/XML_External_Entity_Prevention_Cheat_Sheet.html)
- [Python: XML security](https://docs.python.org/3/library/xml.html#xml-security)
- [System.Text.Json: polymorphism](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/polymorphism)
