---
title: "11 · Native AOT и обрезка: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT и обрезка: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~40 мин

## Без JIT

`app.cs`:

```csharp
using System.Linq.Expressions;
using System.Runtime.CompilerServices;

Console.WriteLine($"code can be created: {RuntimeFeature.IsDynamicCodeSupported}");
Expression<Func<int, int>> discount = price => price - 100;
Console.WriteLine($"expression: {discount.Compile()(900)}");
try { Console.WriteLine(new System.Reflection.Emit.DynamicMethod("Total", typeof(int), []).Name); }
catch (PlatformNotSupportedException) { Console.WriteLine("Reflection.Emit: PlatformNotSupportedException"); }
```

```bash
dotnet build app.cs -c Release -o out > build.txt; echo "default file-based app:"; dotnet out/app.dll
dotnet build app.cs -c Release -p:PublishAot=false -o out2 > build.txt; echo "PublishAot=false:"; dotnet out2/app.dll
```

```text
default file-based app:
code can be created: False
expression: 800
Reflection.Emit: PlatformNotSupportedException
PublishAot=false:
code can be created: True
expression: 800
Total
```

`PublishAot` в проекте переключает настройки среды уже при обычном запуске: программа ведёт себя как будущий родной файл. Видно разницу:

- **Деревья выражений** работают, но **интерпретируются**: результат тот же, скорость в десятки раз ниже. Ошибки нет — есть медленная библиотека.
- **`Reflection.Emit`** бросает исключение. На нём построены прокси старых библиотек для подмены объектов и ORM.

## Два пути в одном методе

`app.cs`:

```csharp
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

Console.WriteLine(Mapper.Copy(5));

static class Mapper
{
    public static string Copy(int value) => RuntimeFeature.IsDynamicCodeSupported ? Fast(value) : Slow(value);

    [RequiresDynamicCode("Builds a method at run time.")]
    private static string Fast(int value) => $"generated code: {value}";
    private static string Slow(int value) => $"reflection: {value}";
}
```

```bash
dotnet build app.cs -c Release -o out | grep -c "warning IL"
dotnet out/app.dll
```

```text
0
reflection: 5
```

Анализатор понимает `RuntimeFeature.IsDynamicCodeSupported`: внутри этой ветки `[RequiresDynamicCode]` разрешён. При сборке AOT ветка станет постоянным `false`, и `Fast` не попадёт в файл. Так библиотека остаётся быстрой с JIT и рабочей без него.

## Что внутри родного файла

Машинный код, сборщик мусора, пул потоков, минимум метаданных. Нет IL, JIT, [ступеней компиляции](../04-jit/overview.ru.md), загрузки сборок.

| Тема | Следствие |
|---|---|
| обобщения | каждое сочетание со структурой должно быть известно при сборке; `MakeGenericType` со структурой может не найти кода |
| профиль выполнения | нет: компилятор не знает, какая ветка горячая |
| процессор | по умолчанию — общий набор команд; `IlcInstructionSet` задаёт новее, но файл не запустится на старом |
| статические поля | часть вычисляется при сборке |
| трассы стека | есть, без номеров строк, если нет символов |
| диагностика | счётчики и трассы включаются свойством `EventSourceSupport`; `dotnet-dump` не читает управляемую кучу — отладчик системы |

> ⚠️ Проверить: таблица составлена по документации .NET, на готовом родном файле не проверялась.

## Размер

Что делает файл больше: `System.Linq.Expressions`, `HttpClient` с TLS, форматирование для всех языков, отражение свойств. Что помогает:

| Свойство | Эффект |
|---|---|
| `OptimizationPreference=Size` | компилятор выбирает короткий код |
| `InvariantGlobalization=true` | без данных о языках и календарях |
| `StackTraceSupport=false` | без имён методов в трассах |
| `UseSystemResourceKeys=true` | без текстов ошибок среды |

Последние два экономят немного и лишают вас диагностики. Обычно не стоят того.

## Библиотека, готовая к AOT

1. `<IsAotCompatible>true</IsAotCompatible>` — анализаторы и пометка в сборке.
2. Ноль предупреждений; что исправить нельзя — `Requires…` на открытом методе.
3. Проверочная программа, которая использует библиотеку и публикуется с `PublishAot` в сборочном конвейере.

Третий пункт важен: анализатор видит только свой код, а упаковщик — все зависимости.

## Подвохи

- **Тип сохранён, а конструктор нет:** `Activator.CreateInstance` бросит `MissingMethodException`.
- **Атрибут на методе без предупреждений** обманывает: вызывающие боятся зря.
- **`typeof(T).Name`** после обрезки работает: имя типа хранится.
- **Запуск в Alpine** требует сборки в Alpine: другая библиотека C.
- **AOT-файл из новой Linux-системы** не запустится на старой: нужна `glibc` не старее сборочной.

## Вопросы с собеседований

<details>
<summary>Чем обрезка отличается от AOT?</summary>


Первая удаляет лишний IL, вторая ещё и компилирует остаток до запуска.


</details>

<details>
<summary>Почему ломается `Type.GetType(name)`?</summary>


Упаковщик не видит, какой тип нужен, и может его удалить.


</details>

<details>
<summary>Чем ReadyToRun отличается от Native AOT?</summary>


Файл содержит и машинный код, и IL; JIT остаётся и перекомпилирует горячее.


</details>

<details>
<summary>Всегда ли AOT быстрее?</summary>


Запуск — да. Долгая работа — не обязательно: нет оптимизации по профилю.


</details>

<details>
<summary>Что делает `[DynamicallyAccessedMembers]`?</summary>


Требует сохранить части типа и переносит требование на вызывающего.


</details>

<details>
<summary>Почему `JsonSerializer` требует контекста?</summary>


Рефлексия выключена; контекст даёт готовый код.


</details>

<details>
<summary>Работают ли деревья выражений?</summary>


Да, через интерпретатор, медленно.


</details>

<details>
<summary>Можно ли загрузить подключаемый модуль?</summary>


Нет: в файле нет JIT. Плагины — отдельным процессом или родной библиотекой.


</details>

<details>
<summary>Чем опасно подавление предупреждения?</summary>


Сбой произойдёт у пользователя, на данных, которых не было в тестах.


</details>

<details>
<summary>Как проверить библиотеку до выбора?</summary>


Опубликовать маленькую программу с ней и посчитать предупреждения.


</details>

## Чек-лист code review

- Предупреждений `IL` нет; каждое подавление доказано в комментарии.
- Типы JSON перечислены в контексте.
- Нет имён типов из текста.
- Тесты запускаются на опубликованном файле.
- Сборка идёт на целевой системе.
- Выбор AOT подтверждён измерением запуска и размера.

## Связанные материалы

- [JIT-компиляция](../04-jit/overview.ru.md)
- [Сборки и загрузка](../02-assembly-loading/overview.ru.md)
- [Генераторы кода](../../../roslyn/modules/07-source-generators/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)

## Источники

- [Optimize AOT deployments](https://learn.microsoft.com/dotnet/core/deploying/native-aot/optimizing)
- [Native AOT deployment](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
- [RuntimeFeature.IsDynamicCodeSupported](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.runtimefeature.isdynamiccodesupported)
