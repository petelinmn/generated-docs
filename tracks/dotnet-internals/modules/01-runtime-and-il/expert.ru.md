---
title: "01 · Среда выполнения и IL: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · Среда выполнения и IL: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Сборка изнутри

Файл `.dll` — обычный исполняемый файл формата PE, внутри которого лежат таблицы. Их можно прочитать, не загружая сборку и не запуская её код.

`app.cs`:

```csharp
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

using var file = new PEReader(File.OpenRead(args[0]));
MetadataReader reader = file.GetMetadataReader();
Console.WriteLine($"assembly {reader.GetString(reader.GetAssemblyDefinition().Name)}, machine {file.PEHeaders.CoffHeader.Machine}");
foreach (var handle in reader.AssemblyReferences)
{
    var reference = reader.GetAssemblyReference(handle);
    Console.WriteLine($"needs {reader.GetString(reference.Name)} {reference.Version}");
}
foreach (var handle in reader.MethodDefinitions)
{
    var method = reader.GetMethodDefinition(handle);
    var size = method.RelativeVirtualAddress == 0 ? 0 : file.GetMethodBody(method.RelativeVirtualAddress).GetILBytes()!.Length;
    Console.WriteLine($"{reader.GetString(reader.GetTypeDefinition(method.GetDeclaringType()).Name)}.{reader.GetString(method.Name)}: {size} bytes of IL");
}
```

```bash
mkdir -p lib && cat > lib/Price.cs <<'X'
namespace Shop;
public static class Price
{
    public static int Total(int price, int count) => price * count;
}
X
cat > lib/Price.csproj <<'X'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup><TargetFramework>net11.0</TargetFramework></PropertyGroup>
</Project>
X
dotnet build lib -o lib/out > build.txt
dotnet run app.cs -- lib/out/Price.dll
```

```text
assembly Price, machine I386
needs System.Runtime 11.0.0.0
Price.Total: 4 bytes of IL
```

- `I386` у сборки «для любого процессора» — историческая условность, а не 32-битный код.
- В ссылке записаны имя и версия, но не путь. Где искать файл, решает загрузчик.
- В `Price.Total` четыре байта: два аргумента, `mul`, `ret`.

Таблицы связаны **токенами** — числами из номера таблицы и номера строки:

| Токен | Таблица | Что это |
|---|---|---|
| `0x01…` | TypeRef | тип из другой сборки |
| `0x02…` | TypeDef | свой тип |
| `0x04…` | Field | поле |
| `0x06…` | MethodDef | свой метод |
| `0x0A…` | MemberRef | чужой метод или поле |
| `0x1B…` | TypeSpec | обобщённый тип с аргументами |
| `0x2B…` | MethodSpec | обобщённый метод с аргументами |
| `0x70…` | строки | литерал для `ldstr` |

Строка `0x06000001` в трассе без отладочных символов — первый метод сборки. По токену и смещению IL его находят в файле `.pdb`.

## `call` и `callvirt`

Компилятор C# вызывает методы классов через `callvirt`, даже если они не виртуальные: так вызов на `null` сразу даёт исключение. Если написать `call` самим, метод выполнится с пустым `this`.

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection.Emit;

string? name = null;
try { Console.WriteLine(name!.IsEmpty()); } catch (Exception error) { Console.WriteLine(error.GetType().Name); }
Customer? nobody = null;
try { nobody!.Greet(); } catch (NullReferenceException) { Console.WriteLine("callvirt: NullReferenceException"); }

// The same method through the instruction "call": no check of null.
var method = new DynamicMethod("CallGreet", null, [typeof(Customer)]);
ILGenerator il = method.GetILGenerator();
il.Emit(OpCodes.Ldarg_0);
il.Emit(OpCodes.Call, typeof(Customer).GetMethod("Greet")!);
il.Emit(OpCodes.Ret);
method.CreateDelegate<Action<Customer?>>()(null);

class Customer
{
    public void Greet() => Console.WriteLine($"hello, this is null: {this is null}");
}
static class Extensions
{
    public static bool IsEmpty(this string? text) => string.IsNullOrEmpty(text);
}
```

```text
True
callvirt: NullReferenceException
hello, this is null: True
```

Метод расширения — статический, проверки нет, и вызов на `null` законен.

## Справочник: состав среды

| Часть | Что делает |
|---|---|
| хост (`dotnet`, `hostfxr`, `hostpolicy`) | выбирает версию и собирает список библиотек |
| загрузчик типов | строит таблицу методов и раскладку полей |
| JIT (`clrjit`) | IL → машинный код |
| сборщик мусора (`clrgc` или встроенный) | память |
| потоки, исключения, взаимодействие с C | |
| `System.Private.CoreLib` | управляемая часть среды |

| Среда | Где |
|---|---|
| CoreCLR | серверы, настольные приложения |
| Mono | WebAssembly |
| Native AOT | одна программа без JIT |

## Проверка IL

Неверный стек среда ловит при компиляции метода (`InvalidProgramException`). Но небезопасный IL — например, чтение чужого поля — она не проверяет: в .NET нет «недоверенного кода» внутри процесса. Инструмент `dotnet-ilverify` проверяет сборку отдельно; он полезен тем, кто создаёт IL сам.

## Подвохи

- **Имена вида `<Number>k__BackingField`** содержат символы, запрещённые в C#, чтобы не совпасть с вашими. Полагаться на них нельзя: правило может смениться.
- **Значение `const`** копируется в IL вызывающей сборки. Библиотеку обновили, а пользователь видит старое число, пока не пересоберёт свой код.
- **Значение параметра по умолчанию** копируется так же.
- **Порядок в `GetMembers`** не гарантирован.
- **Обфускация** меняет имена, но не прячет логику.

## Вопросы с собеседований

<details>
<summary>Что находится в сборке?</summary>


IL, метаданные, манифест с именем, версией и ссылками, ресурсы.


</details>

<details>
<summary>Чем IL отличается от байт-кода, который исполняет интерпретатор?</summary>


Его компилируют в машинный код целыми методами; обычная среда его не интерпретирует.


</details>

<details>
<summary>Почему C# пишет `callvirt` для невиртуального метода?</summary>


Ради проверки `null` в момент вызова.


</details>

<details>
<summary>Зачем нужна `constrained.`?</summary>


Чтобы вызвать метод интерфейса или `object` у значения обобщённого типа без упаковки.


</details>

<details>
<summary>Изменили `const` в библиотеке и заменили только её файл. Что увидит программа?</summary>


Старое значение. `static readonly` увидела бы новое.


</details>

<details>
<summary>Чем `System.Runtime` отличается от `System.Private.CoreLib`?</summary>


Первая — указатель с пересылкой типов, вторая содержит реализацию.


</details>

<details>
<summary>Можно ли прочитать сборку, не загружая её?</summary>


Да: `MetadataReader` читает таблицы как данные.


</details>

<details>
<summary>Как найти упаковку?</summary>


Поиск `box` в IL Release-сборки; затем проверить выделения, так как JIT часть упаковок убирает.


</details>

<details>
<summary>Что происходит при неверном IL?</summary>


`InvalidProgramException` при первой компиляции метода, а не при загрузке сборки.


</details>

<details>
<summary>Быстрее ли метод, у которого меньше IL?</summary>


Не обязательно. Размер IL влияет на решение о встраивании, скорость — на машинный код.


</details>

## Чек-лист code review

- Скомпилированные выражения и `DynamicMethod` кэшируются.
- В публичных константах только то, что никогда не изменится.
- В горячем коде нет `box` и скрытых `params`.
- Нет обращений к полям по именам, созданным компилятором.
- Есть путь без генерации кода, если нужен Native AOT.

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Компилятор как библиотека](../../../roslyn/modules/01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [ECMA-335: Common Language Infrastructure](https://ecma-international.org/publications-and-standards/standards/ecma-335/)
- [Book of the Runtime: introduction to the CLR](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/intro-to-clr.md)
- [MetadataReader](https://learn.microsoft.com/dotnet/api/system.reflection.metadata.metadatareader)
