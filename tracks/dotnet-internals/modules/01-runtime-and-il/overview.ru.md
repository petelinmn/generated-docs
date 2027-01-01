---
title: "01 · Среда выполнения и IL"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 01-runtime-and-il
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, clr, il, metadata, assemblies]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 01 · Среда выполнения и IL

🌐 **Русский** · [English](overview.en.md)

> Компилятор C# не создаёт программу для процессора. Он пишет промежуточный код и подробную опись типов, а машинный код появляется уже во время работы.

## Коротко

Модуль о том, что лежит внутри `.dll`, кто это исполняет и как прочитать IL, чтобы понять, что на самом деле делает строка на C#.

## Ключевые идеи

- **CLR** — среда выполнения: загружает сборки, компилирует методы, убирает память, ловит ошибки.
- **Сборка** — файл с кодом на IL и метаданными.
- **IL** — команды для воображаемой машины со стеком, одинаковые для всех процессоров.
- **Метаданные** — опись типов и методов; на них стоят рефлексия, отладчик и сборщик мусора.
- IL отвечает на вопросы «есть ли здесь упаковка» и «что скрыто за этим синтаксисом», но не говорит о скорости: её определяет JIT.

## Минимальный пример

`app.cs`:

```csharp
#:property PublishAot=false
using System.Reflection.Emit;

var method = new DynamicMethod("Total", typeof(int), [typeof(int), typeof(int)]);
ILGenerator il = method.GetILGenerator();
il.Emit(OpCodes.Ldarg_0);      // stack: price
il.Emit(OpCodes.Ldarg_1);      // stack: price, count
il.Emit(OpCodes.Mul);          // stack: product
il.Emit(OpCodes.Ret);
var total = method.CreateDelegate<Func<int, int, int>>();
Console.WriteLine(total(120, 2));

var broken = new DynamicMethod("Broken", typeof(int), []);
broken.GetILGenerator().Emit(OpCodes.Add);      // the stack is empty: nothing to add
broken.GetILGenerator().Emit(OpCodes.Ret);
try { broken.CreateDelegate<Func<int>>()(); }
catch (Exception error) { Console.WriteLine($"{error.GetType().Name}: {error.Message}"); }
```

```text
240
InvalidProgramException: Common Language Runtime detected an invalid program.
```

Первый метод собран из четырёх инструкций во время работы. Второй складывает то, чего нет на стеке, и среда отказывается его запускать.

## Когда применять и когда нет

| Вопрос | Куда смотреть |
|---|---|
| что компилятор сделал из `foreach`, `await`, интерполяции | IL или [понижение в C#](../../../roslyn/modules/01-compiler-pipeline/overview.ru.md) |
| есть ли лишнее выделение памяти | IL: `box`, `newobj`, `newarr` |
| почему медленно | не IL, а измерение и [JIT](../04-jit/overview.ru.md) |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | путь от C# до процессора, сборка, чтение IL |
| [2. Продвинутая теория](advanced.ru.md) | вызовы в IL, упаковка, свой метод из инструкций |
| [3. Экспертная теория](expert.ru.md) | таблицы метаданных, токены, `callvirt` и `null`, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 01-runtime-and-il level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 01-runtime-and-il level 6` |

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Компилятор как библиотека](../../../roslyn/modules/01-compiler-pipeline/overview.ru.md)
- [Компиляторы](../../../compilers/overview.ru.md)
- [Платформа .NET](../../../csharp/modules/01-dotnet-platform/overview.ru.md)
