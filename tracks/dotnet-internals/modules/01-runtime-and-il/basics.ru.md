---
title: "01 · Среда выполнения и IL: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 01-runtime-and-il
part: 1
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · Среда выполнения и IL: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md), [ООП в C#](../../../csharp/modules/04-oop-basics/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Сервис заказов интернет-магазина собран командой `dotnet build`. Получился файл `app.dll`, который одинаково работает на Windows, Linux и на процессорах x64 и Arm. Как один файл подходит всем? После модуля читатель умеет:

- назвать шаги от строки на C# до команды процессора;
- объяснить, что хранится в сборке;
- открыть IL метода и прочитать его.

## Модель: рецепт и повар

Сборка похожа на рецепт: шаги записаны на общем языке, понятном любому повару. Повар — **среда выполнения** (Common Language Runtime, CLR). Он читает рецепт на своей кухне и готовит на той плите, какая есть. На другой кухне плита другая, а рецепт тот же.

```mermaid
flowchart LR
  A["Price.cs<br/>C#"] -->|"dotnet build<br/>компилятор Roslyn"| B["app.dll<br/>IL + метаданные"]
  B -->|"запуск<br/>загрузка сборки"| C["CLR"]
  C -->|"первый вызов метода<br/>JIT"| D["машинный код<br/>x64 или Arm64"]
```

- **IL** (Intermediate Language, промежуточный язык) — шаги рецепта.
- **Метаданные** — список всего, что в сборке есть: типы, методы, их параметры.
- **JIT** (just-in-time, «точно вовремя») — часть среды, которая переводит метод в машинный код при первом вызове. Ей посвящён [модуль 04](../04-jit/overview.ru.md).

## Что получается при сборке

`app.cs`:

```csharp
Console.WriteLine(Price.Total(120m, 2));

static class Price
{
    public static decimal Total(decimal price, int count) => count > 10 ? price * count * 0.9m : price * count;
    public static int Sum(int first, int second)
    {
        int result = first + second;
        return result;
    }
}
```

```bash
dotnet build app.cs -c Release -o out > build.txt
ls out | grep -v pdb
dotnet out/app.dll
```

```text
app.deps.json
app.dll
app.exe
app.runtimeconfig.json
240
```

| Файл | Зачем |
|---|---|
| `app.dll` | сама сборка: IL и метаданные |
| `app.exe` | маленькая родная программа: находит .NET и запускает `app.dll`; на Linux — `app` |
| `app.runtimeconfig.json` | какая версия .NET нужна |
| `app.deps.json` | какие библиотеки нужны и где они |

О последних двух — [модуль 02](../02-assembly-loading/overview.ru.md).

## Читаем IL

Программа `ilspycmd` показывает содержимое сборки. Она ставится один раз: `dotnet tool install -g ilspycmd`.

```bash
ilspycmd -il -t Price out/app.dll | sed -n '/ Sum (/,/end of method/p'
```

```text
		int32 Sum (
			int32 first,
			int32 second
		) cil managed
	{
		// Method begins at RVA 0x209c
		// Header size: 1
		// Code size: 4 (0x4)
		.maxstack 8

		IL_0000: ldarg.0
		IL_0001: ldarg.1
		IL_0002: add
		IL_0003: ret
	} // end of method Price::Sum
```

IL исполняет воображаемая машина со **стеком** — стопкой значений. Команды кладут на неё и снимают с неё.

| Инструкция | Что делает | Стек после неё (для 2 и 3) |
|---|---|---|
| `ldarg.0` | положить первый аргумент | 2 |
| `ldarg.1` | положить второй | 2, 3 |
| `add` | снять два, положить сумму | 5 |
| `ret` | вернуть верхнее значение | пусто |

- `IL_0000` — смещение инструкции в байтах. Весь метод занял 4 байта.
- Переменной `result` нет: при сборке Release компилятор убрал её. В сборке Debug она осталась бы, чтобы её видел отладчик.
- Настоящего стека для этого нет. JIT по этим командам поймёт, что нужно сложить два регистра.

## Метаданные: опись сборки

`app.cs`:

```csharp
using System.Reflection;
using System.Runtime.InteropServices;

Console.WriteLine($"runtime: {RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"core library: {typeof(object).Assembly.GetName().Name}");
Type type = typeof(Order);
foreach (MemberInfo member in type.GetMembers(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly))
    Console.WriteLine($"{member.MemberType,-11} {member}");

class Order(int number)
{
    public int Number { get; } = number;
    public decimal Total { get; set; }
}
```

```text
runtime: .NET 11.0.1
core library: System.Private.CoreLib
Method      Int32 get_Number()
Method      System.Decimal get_Total()
Method      Void set_Total(System.Decimal)
Constructor Void .ctor(Int32)
Property    Int32 Number
Property    System.Decimal Total
Field       Int32 <Number>k__BackingField
Field       System.Decimal <Total>k__BackingField
```

Программа ничего не знала о классе `Order` заранее: она спросила метаданные. Из них видно, что у C# под капотом:

- свойство — это методы `get_…` и `set_…`, и поле с именем, которое нельзя написать в C#;
- конструктор — метод с именем `.ctor`.

Это чтение называется [рефлексией](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md). Метаданные нужны и самой среде: по ним она решает, сколько памяти дать объекту и где в нём ссылки.

## Когда загружаются библиотеки

`app.cs`:

```csharp
Show("start");
Parse();
Show("after JSON");

static void Parse() => System.Text.Json.JsonDocument.Parse("""{ "order": 1001 }""").Dispose();

static void Show(string title) => Console.WriteLine($"{title}: " +
    string.Join(", ", AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetName().Name).Order()));
```

```text
start: System.Console, System.Linq, System.Private.CoreLib, System.Runtime, app
after JSON: System.Collections, System.Console, System.IO.Pipelines, System.Linq, System.Memory, System.Numerics.Vectors, System.Private.CoreLib, System.Runtime, System.Runtime.InteropServices, System.Text.Encoding.Extensions, System.Text.Json, System.Threading, app
```

Сборка для JSON появилась, только когда понадобилась. `System.Private.CoreLib` есть всегда: в ней `object`, `string`, `int`. Программа при этом ссылается на `System.Runtime` — сборку-указатель, где почти нет кода, а есть пометки «этот тип лежит вон там».

## Когда использовать

IL читают, когда вопрос — **что** делает код, а не **как быстро**.

| Инструмент | Что показывает | Когда брать |
|---|---|---|
| [sharplab.io](https://sharplab.io/) | C# после понижения, IL, ассемблер | быстрый опыт в браузере |
| `ilspycmd`, ILSpy | IL и восстановленный C# готовой сборки | чужая библиотека |
| рефлексия | типы и методы из программы | плагины, привязка по именам |
| `DOTNET_JitDisasm` | машинный код | вопросы скорости |

**Не подходит:** читать IL ради ускорения обычного кода. Сначала измерьте.

## Попробуйте сами

<details>
<summary>Соберите пример без `-c Release` и снова откройте `Sum`. Что изменится?</summary>


Появятся `.locals init`, `stloc.0`, `ldloc.0` и пустые `nop`: они нужны отладчику для точек останова и просмотра переменных.


</details>

<details>
<summary>Добавьте в `Order` поле `readonly`. Как метаданные отличают его от обычного?</summary>


Флагом `initonly`. Запрет записи проверяет компилятор по этому флагу.


</details>

<details>
<summary>Скопируйте `app.dll` с Windows на Linux и запустите `dotnet app.dll`. Заработает ли?</summary>


Да, если установлен нужный .NET. Файл `app.exe` там не запустится: он родной для Windows.


</details>

## Ошибки новичка

- ❌ «.NET исполняет IL построчно» → ✅ метод целиком переводится в машинный код.
- ❌ «`dll` — это библиотека, `exe` — программа» → ✅ код программы тоже в `dll`.
- ❌ «Меньше инструкций IL — быстрее» → ✅ решает JIT.
- ❌ Хранить пароли в коде → ✅ строки из сборки читает кто угодно.

## Итоги

- C# → IL и метаданные → машинный код при первом вызове.
- IL — команды над стеком, одинаковые для всех процессоров.
- Метаданные описывают типы; на них держатся рефлексия и сама среда.
- Библиотеки загружаются по мере надобности.

**Дальше:** откуда берётся сборка, что будет, если её нет, и как загрузить плагин, — [модуль 02](../02-assembly-loading/overview.ru.md).

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Компилятор как библиотека](../../../roslyn/modules/01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)

## Источники

- [What is managed code](https://learn.microsoft.com/dotnet/standard/managed-code)
- [Assemblies in .NET](https://learn.microsoft.com/dotnet/standard/assembly/)
- [Metadata and self-describing components](https://learn.microsoft.com/dotnet/standard/metadata-and-self-describing-components)
