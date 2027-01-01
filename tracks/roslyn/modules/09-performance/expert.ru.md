---
title: "09 · Производительность: экспертная теория"
lang: ru
track: roslyn
kind: module
doc: expert
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Производительность: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Память: что держит модель

```csharp
#:package Microsoft.CodeAnalysis.CSharp@5.13.0
#:property RunAnalyzers=false
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Runtime.CompilerServices;

Console.WriteLine($"symbol in the model: old compilation is alive = {Alive(type => type)}");
Console.WriteLine($"string in the model: old compilation is alive = {Alive(type => type.Name)}");

static bool Alive(Func<INamedTypeSymbol, object> model)
{
    (object kept, WeakReference old) = Create(model);
    for (int i = 0; i < 3; i++) { GC.Collect(); GC.WaitForPendingFinalizers(); }
    bool alive = old.IsAlive;
    GC.KeepAlive(kept);
    return alive;
}

[MethodImpl(MethodImplOptions.NoInlining)]
static (object, WeakReference) Create(Func<INamedTypeSymbol, object> model)
{
    var compilation = CSharpCompilation.Create("Shop", [CSharpSyntaxTree.ParseText("class Cart { }")]);
    return (model(compilation.GetTypeByMetadataName("Cart")!), new WeakReference(compilation));
}
```

```text
symbol in the model: old compilation is alive = True
string in the model: old compilation is alive = False
```

Один символ держит сборку, она — компиляцию, та — все деревья и ссылки. Кэш генератора хранит модель до следующего запуска, то есть в редакторе — постоянно. То же делают `SyntaxNode` (держит дерево файла), `Location`, `SemanticModel` и замыкание, захватившее любой из них.

## Как устроен кэш

Генератор при `Initialize` не работает, а строит граф шагов. У каждого шага есть таблица прошлых результатов со статусом. При новом запуске:

1. Входной шаг сравнивает деревья: неизменённые файлы — те же объекты.
2. Шаг, у которого все входы `Cached`, не выполняется.
3. Иначе функция вызывается, а результат сравнивается со старым: равен — `Unchanged`, и потомки видят «без изменений».
4. Вывод `AddSource` хранится как текст; неизменный файл даёт то же синтаксическое дерево и не разбирается заново.

Драйвер (`GeneratorDriver`) неизменяем: каждый запуск возвращает новый с обновлёнными таблицами. Забыть присвоить результат — значит всегда работать без кэша.

В сборке из командной строки кэша между запусками нет: компилятор начинает с нуля. Сервер компиляции (`VBCSCompiler`) держит загруженными сборки и ссылки, но не результаты шагов. Поэтому инкрементальность важна редактору, а в сборке важна скорость одного прохода.

## Редактор

- Visual Studio умеет запускать генераторы реже: при сохранении или сборке (режим `Balanced`) вместо каждой правки. Код при этом временно устаревший.
- `RegisterImplementationSourceOutput` говорит: этот файл не влияет на подсказки, его можно отложить.
- Анализаторы выполняются в отдельном процессе; отмена через `CancellationToken` происходит на каждую клавишу. Длинный цикл без проверки токена продолжает занимать ядро.
- Действия на тело метода выполняются заново только для изменённого метода; действия на символ типа и на конец компиляции — намного шире.

## Справочник: что где измерять

| Вопрос | Средство |
|---|---|
| какое правило медленное в сборке | `ReportAnalyzer` |
| работает ли кэш | `TrackedSteps`, `TrackedOutputSteps` |
| сколько занял генератор | `GetTimingInfo()` у `GeneratorDriver` |
| время правила в тесте | `AnalyzerTelemetryInfo.ExecutionTime` |
| что выделяет память | BenchmarkDotNet с `MemoryDiagnoser`, `dotnet-trace` |
| кто держит компиляцию | `dotnet-gcdump`, пути до корня |

Бенчмарк генератора должен мерить **второй** запуск с правкой, а не первый: именно он происходит в редакторе.

## Отключить лишнее в сборке

| Свойство | Действие |
|---|---|
| `RunAnalyzersDuringBuild=false` | правила только в редакторе |
| `RunAnalyzers=false` | нигде |
| `EnforceCodeStyleInBuild` | включает правила стиля в сборку |
| `severity = none` для всех правил сборки | анализатор не запускается вовсе |

Обычная схема: локально сборка без анализаторов, в CI — со всеми. ⚠️ Генераторы этими свойствами не отключаются.

## Подвохи

- **`record struct` с полем-массивом** ничем не лучше `record`.
- **Плохой `GetHashCode`** не сломает кэш, но `Distinct` и словари замедлит.
- **Сравнение дороже работы:** модель на мегабайт текста сравнивается целиком при каждой правке.
- **`Collect`** даёт `ImmutableArray`, но драйвер сравнивает его поэлементно сам: ломается он, лишь когда вы преобразуете его в свой тип.
- **Статический кэш символов** — утечка на всё время жизни редактора.

## Вопросы с собеседований

<details>
<summary>Почему `ImmutableArray<T>` не подходит для модели?</summary>

`Equals` сравнивает ссылку на внутренний массив, а он каждый раз новый.

</details>

<details>
<summary>Что выполняется после правки постороннего файла?</summary>

`predicate` для этого файла, `transform` для всех отобранных узлов, сравнение моделей. Дальше — ничего.

</details>

<details>
<summary>Чем опасен `ISymbol` в модели, кроме сравнения?</summary>

Удерживает старую компиляцию, то есть сотни мегабайт в большом решении.

</details>

<details>
<summary>Как ускорить анализатор, ничего не зная о нём?</summary>

Посмотреть подписку: сузить вид, поставить проверку имени первой, вынести поиск типов в начало компиляции.

</details>

<details>
<summary>Помогает ли инкрементальность в CI?</summary>

Нет: каждый запуск компилятора начинает с пустого кэша.

</details>

<details>
<summary>Почему диагностику лучше выпускать отдельно от кода?</summary>

Её место меняется при любом сдвиге строк, и общий шаг переписывал бы файл.

</details>

<details>
<summary>Как узнать, что кэш сломан, если тесты текста зелёные?</summary>

Тест двух запусков с посторонней правкой и причинами шагов.

</details>

<details>
<summary>Что делает `WithComparer`?</summary>

Задаёт сравнение результата шага, не меняя типа модели.

</details>

<details>
<summary>Зачем `GC.KeepAlive` в опыте с памятью?</summary>

Чтобы сборщик не убрал модель раньше проверки: иначе опыт показал бы, что не держит никто.

</details>

<details>
<summary>Можно ли хранить `Compilation` в `ConditionalWeakTable`?</summary>

Да, это допустимый способ связать данные с компиляцией: запись исчезнет вместе с ней.

</details>

## Чек-лист code review

- Каждое поле модели сравнивается по содержимому.
- Нет `CompilationProvider` без `Select`.
- Отбор по атрибуту; `predicate` проверяет только форму.
- Диагностики и код — разные выводы.
- В анализаторе нет `ToDisplayString()` на горячем пути.
- Длинные циклы проверяют `CancellationToken`.
- Кэш закреплён тестом.

## Связанные материалы

- [05 · Анализаторы](../05-analyzers/overview.ru.md)
- [07 · Инкрементальные генераторы](../07-source-generators/overview.ru.md)
- [08 · Тестирование](../08-testing/overview.ru.md)

## Источники

- [Incremental generators](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.md)
- [GeneratorDriver.GetTimingInfo](https://learn.microsoft.com/dotnet/api/microsoft.codeanalysis.generatordriver.gettiminginfo)
- [Code analysis properties](https://learn.microsoft.com/dotnet/core/project-sdk/msbuild-props#code-analysis-properties)
