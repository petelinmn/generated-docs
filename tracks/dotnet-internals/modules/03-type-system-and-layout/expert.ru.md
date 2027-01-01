---
title: "03 · Типы в памяти: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 03-type-system-and-layout
part: 1
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Типы в памяти: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Заголовок и указатель на тип

Небезопасный код читает служебные части прямо из памяти. Только для изучения: раскладка — деталь реализации CoreCLR.

`app.cs`:

```csharp
#:property PublishAot=false
#:property AllowUnsafeBlocks=true
using System.Runtime.CompilerServices;

var first = new Order { Number = 1001 };
var second = new Order { Number = 1002 };
Dump("new", first);
Console.WriteLine($"the same type pointer: {TypePointer(first) == TypePointer(second)}, " +
                  $"equals TypeHandle: {TypePointer(first) == typeof(Order).TypeHandle.Value}");
RuntimeHelpers.GetHashCode(first);
Dump("after GetHashCode", first);
lock (second) Dump("inside lock", second);
Dump("after lock", second);

static unsafe nint TypePointer(object item) => **(nint**)Unsafe.AsPointer(ref item);

// The reference points at the type pointer; the header lies 4 bytes before it.
static unsafe void Dump(string title, object item)
{
    byte* start = *(byte**)Unsafe.AsPointer(ref item);
    Console.WriteLine($"{title,-18} header {*(uint*)(start - 4):x8}, number {*(int*)(start + 8)}");
}

class Order { public int Number; }
```

```text
new                header 00000000, number 1001
the same type pointer: True, equals TypeHandle: True
after GetHashCode  header 0e360855, number 1001
inside lock        header 00000002, number 1002
after lock         header 00000000, number 1002
```

- Указатель на тип одинаков у всех объектов класса и равен `typeof(Order).TypeHandle.Value`.
- Хеш-код записан в заголовок при первом вызове `RuntimeHelpers.GetHashCode`: поэтому он не меняется, даже когда сборщик передвигает объект.
- `lock` записал туда номер потока: это **тонкая блокировка**, без выделения памяти.
- Если объекту нужны и хеш, и блокировка, или за блокировку спорят, среда заводит отдельную запись — **блок синхронизации** (sync block), а в заголовке остаётся её номер.

## Таблица методов

| Что в ней | Зачем |
|---|---|
| размер объекта и элемента | выделение памяти |
| родитель, интерфейсы | `is`, приведение |
| ячейки виртуальных методов | `callvirt`: чтение адреса из ячейки |
| карта ссылок (GCDesc) | сборщик знает, какие поля — ссылки |
| признаки: есть финализатор, содержит ссылки | |

Вызов через интерфейс сложнее: у класса может быть много интерфейсов, и среда запоминает найденный адрес в месте вызова. Поэтому вызов с одним постоянным типом почти бесплатен, а с десятком разных — медленнее.

## Обобщённые типы

`app.cs`:

```csharp
#:property PublishAot=false
using System.Runtime.CompilerServices;

Console.WriteLine($"List<string> and List<Order> are one type: {typeof(List<string>) == typeof(List<Order>)}");
Console.WriteLine($"Add has one machine code for both: {Code(typeof(List<string>)) == Code(typeof(List<Order>))}");
Console.WriteLine($"List<int> and List<long>: {Code(typeof(List<int>)) == Code(typeof(List<long>))}");

Counter<string>.Value++;
Counter<Order>.Value++;
Counter<string>.Value++;
Console.WriteLine($"static fields: string {Counter<string>.Value}, Order {Counter<Order>.Value}");

static nint Code(Type list)
{
    var method = list.GetMethod("Add")!;
    RuntimeHelpers.PrepareMethod(method.MethodHandle, [list.GenericTypeArguments[0].TypeHandle]);
    return method.MethodHandle.GetFunctionPointer();
}

class Order;
static class Counter<T> { public static int Value; }
```

```text
List<string> and List<Order> are one type: False
Add has one machine code for both: True
List<int> and List<long>: False
static fields: string 2, Order 1
```

- Для ссылочных аргументов машинный код один: ссылка всегда 8 байт. Какой именно `T`, код узнаёт из скрытого параметра.
- Для каждой структуры код свой. Отсюда скорость `List<int>` и рост программы, если типов-структур много.
- Статические поля у каждого закрытого типа свои, даже если код общий.

## Справочник размеров, x64

| Тип | Размер | Выравнивание |
|---|---|---|
| `bool`, `byte` | 1 | 1 |
| `char`, `short` | 2 | 2 |
| `int`, `float` | 4 | 4 |
| `long`, `double`, ссылка, `nint` | 8 | 8 |
| `decimal`, `Guid` | 16 | 8 и 4 |
| `DateTime`, `TimeSpan` | 8 | 8 |
| `DateTimeOffset` | 16 | 8 |
| `int?` | 8 | 4 |
| `long?` | 16 | 8 |
| `Span<T>` | 16 | 8 |

Если в структуре есть ссылка, `Sequential` не действует: среда раскладывает поля сама.

## Подвохи

- **`lock` на упакованном значении** блокирует новую коробку каждый раз. Компилятор такой код не пропустит, но через `object` обойти его легко.
- **`Equals` у структуры по умолчанию** сравнивает побайтово, только если нет ссылок и пустот; иначе — рефлексия.
- **`default(T)` у структуры** обходит конструктор: поля нулевые.
- **Размер класса не увидеть через `Unsafe.SizeOf`**: для ссылочного типа он вернёт 8.
- **`struct` с одним `object`** в обобщённом коде получает общий код, как ссылочный тип.

## Вопросы с собеседований

<details>
<summary>Сколько байт занимает пустой объект на x64?</summary>


24: заголовок, указатель на тип и место минимум под одно поле.


</details>

<details>
<summary>Где лежит структура?</summary>


Внутри того, что её содержит: в объекте, массиве, на стеке или в регистрах.


</details>

<details>
<summary>Почему у класса поля переставлены, а у структуры нет?</summary>


Структуры по умолчанию `Sequential` ради обмена с родным кодом; классы — `Auto`.


</details>

<details>
<summary>Что хранится в заголовке?</summary>


Хеш-код или тонкая блокировка, либо номер блока синхронизации.


</details>

<details>
<summary>Почему у `List<string>` и `List<Order>` общий код, а у `List<int>` свой?</summary>


Размер ссылок одинаков, а структуры копируются по-разному.


</details>

<details>
<summary>Что выведет `object a = 1, b = 1; a == b`?</summary>


`False`: сравниваются ссылки двух коробок. `a.Equals(b)` — `True`.


</details>

<details>
<summary>Чем `static`-поле с инициализатором отличается от статического конструктора?</summary>


Моментом запуска: без конструктора среда вправе выполнить инициализацию раньше.


</details>

<details>
<summary>После ошибки в статическом конструкторе настройку исправили. Заработает ли класс?</summary>


Нет, только после перезапуска процесса.


</details>

<details>
<summary>Как уменьшить память под миллион записей?</summary>


Структуры в массиве, порядок полей, меньшие типы, отдельные массивы для полей, общие строки.


</details>

<details>
<summary>Что такое ложное разделение?</summary>


Записи разных потоков в одну строку кэша; данные разные, а ядра мешают друг другу.


</details>

## Чек-лист code review

- Ключи словарей — типы с `IEquatable<T>`.
- Структуры небольшие и `readonly`.
- Нет упаковки в циклах.
- В статических инициализаторах нет сети и файлов.
- Раскладка для обмена с C задана явно и проверена тестом на размер.
- Оптимизация раскладки подтверждена измерением.

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Память и сборщик мусора](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Взаимодействие и unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)

## Источники

- [Type loader design](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/type-loader.md)
- [Shared generics design](https://github.com/dotnet/runtime/blob/main/docs/design/coreclr/botr/shared-generics.md)
- [StructLayoutAttribute](https://learn.microsoft.com/dotnet/api/system.runtime.interopservices.structlayoutattribute)
