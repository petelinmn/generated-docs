---
title: "Рефлексия и генераторы кода: экспертная теория"
lang: ru
track: csharp
kind: module
doc: expert
slug: 20-reflection-and-source-generators
part: 3
tags: [reflection, metadata, trimming, native-aot, assembly-load-context, roslyn, source-generators, interceptors, unsafe-accessor, interview-questions]
versions: ".NET 11, C# 15; Microsoft.CodeAnalysis.CSharp 4.14.0"
status: verified
updated: 2026-12-30
---

# Рефлексия и генераторы кода: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md) · [5–6. Код и тесты](code/)

**Пререквизиты:** [базовая](basics.ru.md) и [продвинутая](advanced.ru.md) теория. **Время:** ~1,5 ч.

## Метаданные и объект Type

Каждая сборка .NET содержит рядом с IL **метаданные**: таблицы типов, методов, полей, свойств, атрибутов, ссылок на другие сборки. Рефлексия читает эти таблицы и строит объекты `Type`, `MethodInfo`, `PropertyInfo`, `FieldInfo`. `Type` для одного типа в домене приложения существует в **единственном экземпляре**: `typeof(Foo) == new Foo().GetType()`, и это одна и та же ссылка (проверено: `ReferenceEquals` → `True`). У члена есть `MetadataToken` (проверено: ненулевой), у типа — `Module` и `Assembly`.

- **Поиск по имени.** Имена регистрозависимы: `GetProperty("name")` для свойства `Name` вернул `null`; с `BindingFlags.IgnoreCase` — нашёл (проверено).
- **Флаги по умолчанию.** `GetProperties()` без флагов означает `Public | Instance | Static`: для класса с публичным `A`, закрытым `B` и публичным статическим `Count` он вернул `A, Count`, а `Public | NonPublic | Instance` дал `A, B` (проверено). Если флаги переданы, `Instance`/`Static` и `Public`/`NonPublic` нужно указать самому. Статические члены читают `GetValue(null)` (проверено: `3`).
- **Перегрузки.** `GetMethod("Over")` при двух перегрузках бросает `AmbiguousMatchException`; нужно указать типы параметров (проверено).
- **Создание.** `Activator.CreateInstance(typeof(NoDefault))` без подходящего конструктора — `MissingMethodException` (проверено).
- **Имена типов.** `Type.GetType` принимает имя; типы корневой библиотеки находятся без указания сборки (`System.Collections.Generic.List`1` → `List`1`: проверено), как и типы вызывающей сборки (`Type.GetType("Person")` нашёл тип), а типы других сборок нужно указывать с именем сборки (`"Foo, m20"`). Вложенный тип записывается через `+`: `Type.GetType("Outer+Inner")` (проверено).
- **Nullable.** Упаковка `int?` со значением даёт объект типа `Int32` — `boxed.GetType().Name` равно `Int32`, а `typeof(int?)` — `Nullable`1` (проверено); определить исходный тип поможет `Nullable.GetUnderlyingType`.
- **Nullable-ссылочные типы.** `string` и `string?` — один и тот же `Type`; аннотация хранится в атрибутах и читается `NullabilityInfoContext`: для `string A` и `string? B` `Create(p).ReadState` дал `NotNull` и `Nullable` (проверено).
- **Наследование атрибутов.** `GetCustomAttribute<T>()` у производного класса смотрит и в базовые классы, но только для атрибутов с `AttributeUsage(Inherited = true)` (по умолчанию): атрибут с `Inherited = false` на базовом классе у производного не нашёлся (проверено).

## Как выполняется вызов через рефлексию

`MethodInfo.Invoke` принимает массив `object[]`, упаковывает аргументы значимых типов, проверяет их соответствие и вызывает метод; результат упаковывается обратно. Исключение внутри метода оборачивается в `TargetInvocationException` (проверено). В современных версиях runtime для частых вызовов использует сгенерированный IL-код вместо медленной универсальной ветки, но стоимость остаётся выше прямого вызова. Выделения на вызов `string Greet(string)` (проверено, Release): прямой вызов и делегат — `40 Б` (сама строка результата), `Invoke(person, ["x"])` — `72 Б`, то есть плюс `32 Б` на массив аргументов; `Invoke` с заранее созданным массивом — `40 Б`. Чтение свойства `int` через `GetValue` выделило `24 Б` (упаковка результата), свойства `string` — `0 Б`. См. также [продвинутую теорию](advanced.ru.md#стоимость-рефлексии-и-ускорение).

## Быстрый и прямой доступ: `MethodInvoker` и `UnsafeAccessor`

| Инструмент | С версии | Что даёт |
|---|---|---|
| `MethodInvoker.Create(method)`, `ConstructorInvoker.Create(ctor)` | .NET 8 | многоразовый вызыватель; перегрузки `Invoke(obj, a1, a2, …)` до 4 аргументов не требуют `object[]` (для большего числа — `Span<object?>`) |
| `[UnsafeAccessor(kind, Name = …)] static extern` | .NET 8 | связанный компилятором доступ к закрытому полю, методу или конструктору без рефлексии: совместим с AOT и быстр, как прямой вызов |
| `[UnsafeAccessorType("Type, Assembly")]` на параметре или возвращаемом значении | .NET 10 | то же для типа, который сам недоступен при компиляции |

```csharp
static class Acc
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "_secret")] public static extern ref int Secret(Person p);
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "Hidden")] public static extern string Hidden(Person p);
    [UnsafeAccessor(UnsafeAccessorKind.Constructor)] public static extern Person Make(string name, int age = 0);
    [UnsafeAccessor(UnsafeAccessorKind.StaticField, Name = "_st")] public static extern ref string StaticSecret(Person? p);
}

var inv = MethodInvoker.Create(typeof(Person).GetMethod("Greet")!);
Console.WriteLine(inv.Invoke(person, "Yo"));   // Yo, A
Acc.Secret(person) = 42;                         // writes the private field through a ref
```

Проверено: `MethodInvoker` выделил только строку результата (`40 Б` — как прямой вызов), `ConstructorInvoker` создал объект; `UnsafeAccessor` прочитал `_secret` (`7`), записал `42` через `ref`, вызвал закрытый метод и конструктор, прочитал статическое поле (первый параметр — объявляющего типа, передаётся `null`), `0 Б` на чтение поля. С `UnsafeAccessorType("Hidden")` создан объект непубличного класса и прочитано его поле (`11`). Имена проверяются только во время выполнения: опечатка даёт `MissingFieldException`/`MissingMethodException` при первом вызове.

## Деревья выражений

`Expression.Lambda(...).Compile()` генерирует IL (динамический метод) во время выполнения и возвращает делегат; `Compile(preferInterpretation: true)` создаёт интерпретируемый вариант без генерации кода (проверено: оба вернули `7`) — запасной путь для сред без динамической компиляции. Дерево неизменяемо; типовые узлы: `Constant`, `Parameter`, `Property`, `Call`, `Add`, `Assign`, `Block`, `Lambda`. `IQueryable<T>` хранит дерево, которое провайдер переводит в другой язык (SQL).

## Trimming и Native AOT

Обрезка (trimming) удаляет код, до которого не дотягивается анализ вызовов. Рефлексия **ломает** анализ: приложение может обратиться по строке к типу, которого обрезка не видит. Поэтому используются аннотации:

| Аннотация | Смысл |
|---|---|
| `[DynamicallyAccessedMembers(...)]` | параметр или поле, к членам которого обратятся рефлексией — сохранить их |
| `[RequiresUnreferencedCode]` | метод небезопасен при обрезке (предупреждение `IL2026` вызывающему) |
| `[RequiresDynamicCode]` | метод требует генерации кода (предупреждение `IL3050`) |
| `[DynamicDependency(...)]` | сохранить член, к которому обращаются только по имени |
| `[UnconditionalSuppressMessage]` | подавить предупреждение, взяв ответственность |

Решение для AOT — **генераторы исходного кода**: они заменяют рефлексию кодом, видимым компилятору (`JsonSerializerContext`, `[GeneratedRegex]`, `[LoggerMessage]`). В Native AOT `RuntimeFeature.IsDynamicCodeSupported == false` ([19 · Производительность](../19-performance/expert.ru.md#native-aot)). Проверено публикацией в образе `mcr.microsoft.com/dotnet/sdk:11.0-aot`: `Reflection.Emit` (`AssemblyBuilder.DefineDynamicAssembly`) бросает `PlatformNotSupportedException: Dynamic code generation is not supported on this platform.`, а `Expression.Compile()` **работает, но через интерпретатор** (вернул `7`; метод делегата — не `DynamicMethod`): верно, но медленно. Анализаторы сообщают о проблемах уже при сборке: `IL2026` — вызов метода с `[RequiresUnreferencedCode]`, `IL3050` — `[RequiresDynamicCode]` (`DefineDynamicAssembly`), `IL2057` — `Type.GetType` с неконстантной строкой (проверено на file-based app, где `PublishAot=true` включает анализаторы).

## Загрузка сборок

`Assembly.Load`, `Assembly.LoadFrom` и `AssemblyLoadContext` загружают сборки во время выполнения; `AssemblyLoadContext` изолирует плагины со своими версиями зависимостей и позволяет выгружать контекст (collectible). `MetadataLoadContext` читает метаданные сборки **без выполнения** её кода — для инструментов анализа.

Идентичность типа включает контекст загрузки. Проверено: тот же файл, загруженный в `new AssemblyLoadContext("plugins", isCollectible: true)`, дал другой объект `Assembly`, тип `Holder` из него не равен `typeof(Holder)`, а `IsAssignableFrom` вернул `False` — поэтому контракт плагинов (интерфейс) загружают один раз, в контексте по умолчанию, и делят между контекстами. После `Unload()` и нескольких `GC.Collect()` `WeakReference` на контекст стала мёртвой (`unloaded: True`): выгрузка кооперативная и завершается, только когда не осталось ссылок на типы и объекты контекста.

## Как работает генератор

Компилятор Roslyn последовательно: разбирает исходники (дерево синтаксиса), строит семантическую модель, запускает генераторы, **добавляет их файлы в компиляцию** и выпускает сборку. Генератор видит синтаксис и символы, но не может изменить существующий код — только добавить новые файлы; поэтому классы должны быть `partial`. Требования: генератор детерминирован, не использует диск и сеть, собирается под `netstandard2.0` (загружается в процесс компилятора и IDE). Инкрементальный конвейер (`IIncrementalGenerator`) описывает преобразования в виде графа; компилятор запоминает промежуточные результаты и пересчитывает только изменившееся, если модели сравнимы по значению (`record`, кортежи, `ImmutableArray`) — поэтому в моделях не держат `ISymbol`/`SyntaxNode`.

Отличия от смежных механизмов: **анализатор** (`DiagnosticAnalyzer`) сообщает диагностики и не создаёт код; **code fix** предлагает правку; генератор добавляет код; **перехватчики** (interceptors) подменяют вызовы на этапе компиляции.

## Перехватчики

Перехватчик — метод, который компилятор вызывает **вместо** конкретного вызова в исходнике, указанного атрибутом `[InterceptsLocation]`. Появились экспериментально в .NET 8, стабильны с SDK .NET 9.0.2xx. Платформа использует их для AOT: Request Delegate Generator в Minimal API, генератор привязки конфигурации и подобные.

- Проект включает их по пространствам имён: `<InterceptorsNamespaces>$(InterceptorsNamespaces);Gen.Interceptors</InterceptorsNamespaces>` (`InterceptorsPreviewNamespaces` — синоним). Без этого — ошибка `CS9137` с подсказкой, какое свойство добавить (проверено).
- Генератор получает место вызова через `SemanticModel.GetInterceptableLocation(invocation)`, а готовый текст атрибута — через `GetInterceptsLocationAttributeSyntax()`; атрибут — `InterceptsLocationAttribute(int version, string data)`, где `data` — непрозрачная base64-строка (контрольная сумма файла и позиция). Атрибута нет в BCL: генератор объявляет его сам как `file`-класс в `System.Runtime.CompilerServices`.
- Перехватываются только обычные методы (не конструкторы, свойства, операторы, локальные функции); перехватчик не может находиться в обобщённом типе, его сигнатура должна совпадать (метод экземпляра перехватывается методом расширения с `this`), два перехватчика одного вызова — ошибка.

```csharp
// part of an IIncrementalGenerator: every call Greeter.Hello(...) becomes Intercepted(...)
var calls = context.SyntaxProvider.CreateSyntaxProvider(
    static (n, _) => n is InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax { Name.Identifier.ValueText: "Hello" } },
    static (ctx, ct) =>
    {
        var inv = (InvocationExpressionSyntax)ctx.Node;
        if (ctx.SemanticModel.GetSymbolInfo(inv, ct).Symbol is not IMethodSymbol { ContainingType.Name: "Greeter" }) return null;
        return ctx.SemanticModel.GetInterceptableLocation(inv, ct)?.GetInterceptsLocationAttributeSyntax();
    }).Where(static a => a is not null).Collect();
```

Проверено: со сгенерированным файлом `Interceptors.g.cs` (`file`-атрибут, класс `static file class HelloInterceptors` с двумя строками `[InterceptsLocation(1, "…")]` и методом `Intercepted(this Greeter g, string name)`) программа вывела `intercepted Ann` и `intercepted Bob` вместо `hello …`.

## Справочник

| Что | API |
|---|---|
| Тип | `typeof`, `GetType()`, `Type.GetType`, `Assembly.GetTypes()` |
| Члены | `GetProperties/GetMethods/GetFields/GetConstructors`, `BindingFlags` |
| Создание и вызов | `Activator.CreateInstance`, `ConstructorInfo.Invoke`, `MethodInfo.Invoke`, `PropertyInfo.GetValue/SetValue` |
| Обобщения | `MakeGenericType`, `GetGenericArguments`, `IsGenericTypeDefinition` |
| Атрибуты | `GetCustomAttribute<T>`, `AttributeUsage` |
| Быстрый доступ | `Delegate.CreateDelegate`, `Expression…Compile()`, `MethodInvoker`, `ConstructorInvoker` (.NET 8) |
| Закрытые члены без рефлексии | `[UnsafeAccessor]` (.NET 8), `[UnsafeAccessorType]` (.NET 10) |
| Поля и свойства | `FieldInfo.GetValue/SetValue`, `PropertyInfo.CanWrite`, `NullabilityInfoContext` |
| Загрузка | `Assembly.Load*`, `AssemblyLoadContext`, `MetadataLoadContext` |
| AOT-аннотации | `DynamicallyAccessedMembers`, `DynamicDependency`, `RequiresUnreferencedCode`, `RequiresDynamicCode` |
| Проверки во время выполнения | `RuntimeFeature.IsDynamicCodeSupported`, `IsDynamicCodeCompiled` |
| Генераторы | `IIncrementalGenerator`, `ForAttributeWithMetadataName`, `CreateSyntaxProvider`, `RegisterPostInitializationOutput`, `RegisterSourceOutput`, `ReportDiagnostic` |
| Перехватчики | `InterceptsLocationAttribute(int, string)`, `GetInterceptableLocation`, `<InterceptorsNamespaces>` |

## Подвохи

**1. Регистр имён.** `GetProperty("name")` вернул `null` (проверено).

**2. Неоднозначные перегрузки.** `AmbiguousMatchException` (проверено).

**3. `TargetInvocationException`.** Настоящая ошибка — в `InnerException` (проверено).

**4. Закрытые члены без `NonPublic`.** `GetField("_s")` и `GetMethod("H")` для закрытых членов вернули `null`; с `NonPublic | Instance` метод нашёлся (проверено).

**5. Рефлексия и обрезка/AOT.** Динамически найденный тип может быть удалён: аннотируйте или переходите на генератор.

**6. Упаковка и массивы.** `GetValue` свойства `int` выделил `24 Б`, `Invoke` добавляет `32 Б` на массив аргументов (проверено).

**7. Строки вместо `nameof`.** Переименование молча ломает рефлексивный код.

**8. Генераторы: неэкранированные `{`/`}` в генерируемой интерполированной строке** дают ошибки компиляции в сгенерированном файле: с `" { "` вместо `" {{ "` сборка выдала `CS1073` (непредвиденный токен `{`) и `CS1525` для каждого помеченного класса (проверено).

**9. Генератор без `partial`-класса.** Расширить закрытый класс нельзя.

**10. `static readonly` не меняется рефлексией.**

```csharp
public class Ro { public readonly int X = 1; public static readonly int Y = 1; }

typeof(Ro).GetField("X")!.SetValue(ro, 5);      // works: ro.X == 5
typeof(Ro).GetField("Y")!.SetValue(null, 5);    // FieldAccessException
```

Проверено: поле экземпляра `readonly` изменилось, а статическое бросило `FieldAccessException: Cannot set initonly static field 'Y' after type 'Ro' is initialized.` — JIT мог уже встроить его значение как константу.

**11. `init` не защищает от рефлексии.** `SetValue` на `init`-свойстве после создания объекта сработал (`1` → `2`, проверено): `init` — ограничение компилятора (`modreq` на сеттере), а не runtime.

**12. Один тип в двух контекстах загрузки — два типа.** Тип из контекста плагина не приводится к «тому же» интерфейсу контекста по умолчанию (`IsAssignableFrom` → `False`, проверено): приведения падают с `InvalidCastException`.

**13. `Expression.Compile()` в Native AOT** не падает, а интерпретируется (проверено) — ловушка производительности, а не корректности.

## Компромиссы и альтернативы

| Подход | Плюсы | Минусы |
|---|---|---|
| Рефлексия | гибко, просто | медленно, не для AOT, нет проверок компилятора |
| Кэшированные делегаты / `Expression.Compile` | быстро после прогрева | сложнее, генерация кода (не AOT) |
| Source generator | нулевая стоимость во время выполнения, AOT | сложнее писать и отлаживать, `netstandard2.0` |
| Ручной код | просто, прозрачно | много повторов |
| Интерфейсы и полиморфизм | типобезопасно | не заменяют обнаружение по метаданным |

## Чек-лист code review

- Кэшируются ли `Type`/`MethodInfo`/`PropertyInfo` и построенные по ним делегаты, а не ищутся при каждом вызове?
- Берутся ли имена через `nameof`, а не строковыми литералами; полны ли `BindingFlags` (`Instance`/`Static` и `Public`/`NonPublic`)?
- Разворачивается ли `TargetInvocationException` (`InnerException`, `ExceptionDispatchInfo.Capture(...).Throw()`), а не логируется как есть?
- Безопасен ли код для обрезки и AOT: есть аннотации `[DynamicallyAccessedMembers]`/`[RequiresUnreferencedCode]`, нет подавленных без причины `IL2026`/`IL3050`; не убрал бы рефлексию генератор исходного кода?
- Ограничен ли доступ к закрытым членам тестами и инфраструктурой и сделан ли через `[UnsafeAccessor]`, а не `BindingFlags.NonPublic` в горячих путях?
- Генератор: `IIncrementalGenerator`, модели сравнимы по значению (без `ISymbol`/`SyntaxNode`), `netstandard2.0`, ошибки сообщаются через `Diagnostic`, а не исключениями, фигурные скобки в генерируемом тексте экранированы, есть snapshot-тест.
- Плагины: контракты загружены один раз в контексте по умолчанию, `AssemblyLoadContext` выгружаемый, только если выгрузка действительно нужна.

## Вопросы с собеседований

<details><summary>1. Что такое рефлексия и зачем она нужна?</summary>

Чтение метаданных типов и обращение к членам по имени во время выполнения: сериализаторы, ORM, DI, плагины, тестовые фреймворки. Цена — скорость и потеря проверок компилятора.

</details>

<details><summary>2. Как получить объект `Type`?</summary>

`typeof(T)`, `obj.GetType()`, `Type.GetType(string)`, `assembly.GetTypes()`. Для одного типа в приложении `Type` один и тот же (проверено: `ReferenceEquals`).

</details>

<details><summary>3. Что такое `BindingFlags`?</summary>

Перечисление, задающее, какие члены искать: `Public`, `NonPublic`, `Instance`, `Static`, `DeclaredOnly`, `IgnoreCase`. По умолчанию — публичные члены экземпляра и статические.

</details>

<details><summary>4. Как ускорить вызовы через рефлексию?</summary>

Кэшировать `MethodInfo`/`PropertyInfo`, создавать типизированные делегаты (`Delegate.CreateDelegate`) или компилировать выражения; для AOT — генератор.

</details>

<details><summary>5. Что такое дерево выражений?</summary>

Данные, описывающие лямбду (`Expression<Func<…>>`): их можно анализировать (имя свойства, SQL) и компилировать в делегат.

</details>

<details><summary>6. Чем атрибут отличается от обычного класса?</summary>

Метаданные, привязанные к элементу кода; не выполняют ничего сами, читаются рефлексией или компилятором (генератором).

</details>

<details><summary>7. Что такое source generator?</summary>

Компонент компилятора, который при сборке анализирует код и добавляет файлы исходников. Работает на этапе компиляции, поэтому без затрат при выполнении и совместим с AOT.

</details>

<details><summary>8. Почему генератор собирают под `netstandard2.0`?</summary>

Он загружается в процесс компилятора и IDE, которые работают на разных средах выполнения, поэтому берут наименьший общий знаменатель.

</details>

<details><summary>9. Что значит «инкрементальный» генератор?</summary>

Конвейер из преобразований с кэшированием: компилятор повторяет только этапы, у которых изменился вход; модели должны быть сравнимы по значению, без символов и узлов синтаксиса.

</details>

<details><summary>10. Почему генерируемый класс должен быть `partial`?</summary>

Генератор не может изменить существующий код, он только добавляет файлы; `partial` позволяет дополнить тот же тип.

</details>

<details><summary>11. Вопрос с подвохом: `typeof(int?)` и `boxed.GetType()` для `int? n = 5`. Равны ли они?</summary>

Нет: `typeof(int?)` — `Nullable<int>`, а `GetType()` у упакованного значения даёт `Int32`: при упаковке `Nullable<T>` со значением упаковывается само значение (проверено).

</details>

<details><summary>12. Вопрос с подвохом: почему `GetProperty("name")` вернул `null`, хотя свойство `Name` есть?</summary>

Поиск регистрозависим; нужен `BindingFlags.IgnoreCase` или точное имя (лучше `nameof(Person.Name)`).

</details>

<details><summary>13. Вопрос с подвохом: приложение работает в Debug, но после публикации с обрезкой падает на рефлексии. Почему?</summary>

Обрезка удалила код, который виден только по строковым именам. Нужны аннотации (`DynamicallyAccessedMembers`, `[DynamicDependency]`) или замена рефлексии генератором.

</details>

<details><summary>14. Чем `MethodInvoker` и `UnsafeAccessor` отличаются от `MethodInfo.Invoke`?</summary>

`MethodInvoker` (.NET 8) — по-прежнему рефлексия, но многоразовая и без `object[]` до 4 аргументов (проверено: выделена только строка результата). `UnsafeAccessor` — не рефлексия: runtime связывает `extern`-метод напрямую с закрытым членом, поэтому доступ быстр, как прямой вызов, и работает в Native AOT; имена проверяются при первом вызове.

</details>

<details><summary>15. Что такое перехватчики и как их включить?</summary>

Подмена конкретного вызова другим методом на этапе компиляции: генератор выпускает метод с `[InterceptsLocation(version, data)]`, полученным из `GetInterceptableLocation`. Стабильны с SDK .NET 9.0.2xx; проект включает их по пространствам имён свойством `<InterceptorsNamespaces>`, иначе `CS9137` (проверено).

</details>

<details><summary>16. Вопрос с подвохом: бросает ли `Expression.Compile()` исключение в Native AOT?</summary>

Нет: он переходит на интерпретатор и возвращает верный, но более медленный делегат (проверено: `7`). А `Reflection.Emit` бросает `PlatformNotSupportedException` (проверено).

</details>

<details><summary>17. Вопрос с подвохом: тип плагина реализует `IPlugin`, но `typeof(IPlugin).IsAssignableFrom(t)` равно `false`. Почему?</summary>

Контекст плагина загрузил свою копию сборки контракта: идентичность типа включает его `AssemblyLoadContext` (проверено: один файл в двух контекстах даёт неравные типы). Сборку контракта нужно разрешать из контекста по умолчанию.

</details>

## Связанные материалы

- Назад: [продвинутая теория](advanced.ru.md). Проверка: [квиз](quiz.ru.md) и [упражнения](exercises.ru.md).
- [19 · Производительность](../19-performance/overview.ru.md) — Native AOT и стоимость динамического кода.
- [13 · DI, конфигурация, логирование](../13-di-config-logging/overview.ru.md) — DI и `[LoggerMessage]`.
- [07 · LINQ](../07-linq/overview.ru.md) — `IQueryable<T>` и деревья выражений.
- [11 · Современный C#](../11-modern-csharp/overview.ru.md) — `partial`-типы.
- [Python](../../../python/overview.ru.md) — динамическая интроспекция по умолчанию.

## Источники

- [Метаданные и рефлексия](https://learn.microsoft.com/dotnet/fundamentals/reflection/overview)
- [Подготовка библиотек к обрезке](https://learn.microsoft.com/dotnet/core/deploying/trimming/prepare-libraries-for-trimming)
- [`AssemblyLoadContext`](https://learn.microsoft.com/dotnet/core/dependency-loading/understanding-assemblyloadcontext)
- [Cookbook инкрементальных генераторов](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md)
- [Перехватчики (документ дизайна Roslyn)](https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md)
- [`UnsafeAccessorAttribute`](https://learn.microsoft.com/dotnet/api/system.runtime.compilerservices.unsafeaccessorattribute)
- [`MethodInvoker`](https://learn.microsoft.com/dotnet/api/system.reflection.methodinvoker)
- [Ограничения Native AOT](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#limitations-of-native-aot-deployment)
