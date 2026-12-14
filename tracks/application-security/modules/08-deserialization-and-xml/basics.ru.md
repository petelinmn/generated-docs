---
title: "Десериализация и XML: базовая теория"
lang: ru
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

# Десериализация и XML: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** JSON и XML · **Время:** ~1,5 ч

## Зачем это нужно

Сессии, кэш, очереди и файлы настроек хранят объекты в виде байтов. Если эти байты может изменить посторонний, а формат умеет создавать любые типы, загрузка данных выполняет чужой код.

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

`__reduce__` указывает, какую функцию вызвать при загрузке. Вместо `print` может быть запуск процесса. Класс `Payload` получателю не нужен: в байтах записаны имя функции и аргументы.

## Что выбирать

| Формат | Для чужих данных |
|---|---|
| JSON в заданный тип | да |
| Protocol Buffers, MessagePack без типов | да |
| YAML с `safe_load` | да |
| `pickle`, `marshal`, `shelve` | нет |
| `BinaryFormatter` | нет: удалён из .NET 9 |
| YAML с `load` и небезопасным загрузчиком | нет |

## Тип задаёт программа

```csharp
var dog = JsonSerializer.Deserialize<Dog>("""{"Name":"a","Name":"b"}""");
```

Программа говорит «это `Dog`», и никакое содержимое не заставит сериализатор создать процесс или читатель файлов. Но значения всё равно нужно проверять.

## Ошибки новичка

- ❌ `pickle.loads` данных из куки, запроса или чужой очереди → ✅ JSON.
- ❌ «Это внутренний сервис» → ✅ считать, что в очередь мог писать кто-то ещё.
- ❌ Доверять объекту после разбора → ✅ проверять диапазоны и обязательные поля.

## Связанные материалы

- [Основы и модель угроз: проверка ввода](../01-security-basics/basics.ru.md)

## Источники

- [OWASP: Deserialization Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Deserialization_Cheat_Sheet.html)
- [Python: pickle](https://docs.python.org/3/library/pickle.html)
- [Microsoft: BinaryFormatter removal](https://learn.microsoft.com/en-us/dotnet/standard/serialization/binaryformatter-migration-guide/)
