---
title: "02 · Загрузка сборок"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 02-assembly-loading
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Загрузка сборок

🌐 **Русский** · [English](overview.en.md)

> Сборка загружается в тот момент, когда среде понадобился тип из неё. Где её искать, решает список рядом с программой, а для плагинов — ваш собственный контекст загрузки.

## Коротко

Модуль о том, как программа находит свои библиотеки, что означает `FileNotFoundException` при запуске и как подключать и отключать плагины.

## Ключевые идеи

- Список библиотек лежит в `app.deps.json`, нужная версия .NET — в `app.runtimeconfig.json`.
- Загрузка ленивая: сборка появляется, когда компилируется метод, которому она нужна.
- **Контекст загрузки** (`AssemblyLoadContext`) — отдельный мир имён: в двух контекстах могут жить две версии одной библиотеки.
- Тип — это «имя + сборка + контекст». Один файл, загруженный дважды, даёт два разных типа.
- Контекст можно выгрузить, если на него никто не ссылается.

## Минимальный пример

`app.cs`:

```csharp
AppDomain.CurrentDomain.AssemblyLoad += (_, e) => Console.WriteLine($"  loaded {e.LoadedAssembly.GetName().Name}");
Console.WriteLine("before the call");
Report();
Console.WriteLine("after the call");

static void Report()
{
    Console.WriteLine("inside");
    Console.WriteLine(new System.Xml.Linq.XElement("order", 1001));
}
```

```text
  loaded System.Runtime.InteropServices
  loaded System.Text.Encoding.Extensions
  loaded System.Threading
before the call
  loaded System.Xml.XDocument
  loaded System.Private.Xml.Linq
  loaded System.Private.Xml
inside
  loaded System.Memory
  loaded System.Threading.Thread
  loaded System.Collections
<order>1001</order>
after the call
```

Библиотека для XML загрузилась не при запуске и не на строке с `XElement`, а при входе в `Report`: чтобы скомпилировать метод, нужно знать его типы.

## Когда применять и когда нет

| Ситуация | Решение |
|---|---|
| обычное приложение | ничего делать не нужно |
| плагины от других команд | свой `AssemblyLoadContext` на каждый |
| недоверенный код | отдельный процесс или контейнер: контекст не защищает |
| одна программа, две версии библиотеки | контекст или, лучше, обновление |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что лежит рядом с программой, когда и откуда загружается сборка |
| [2. Продвинутая теория](advanced.ru.md) | плагины, `AssemblyLoadContext`, общий контракт, выгрузка |
| [3. Экспертная теория](expert.ru.md) | порядок поиска, почему контекст не выгружается, журнал хоста, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 02-assembly-loading level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 02-assembly-loading level 6` |

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)
