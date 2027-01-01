---
title: "11 · Native AOT и обрезка: базовая теория"
lang: ru
track: dotnet-internals
kind: module
doc: basics
slug: 11-native-aot-and-trimming
part: 3
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT и обрезка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [JIT-компиляция](../04-jit/overview.ru.md), [загрузка сборок](../02-assembly-loading/overview.ru.md) · **Время:** ~50 мин

## О чём этот модуль

Магазин пишет утилиту для касс: посчитать скидку и напечатать чек. На кассах .NET не установлен, а запускают её на каждый чек. Обычная сборка требует среды и тратит время на [JIT](../04-jit/overview.ru.md). После модуля читатель умеет:

- объяснить, что делают обрезка и Native AOT;
- понять, почему код с рефлексией после них ломается;
- прочитать предупреждение и исправить причину.

## Модель: чемодан в поездку

Обычная программа — дом: в шкафах есть всё. Обрезка собирает чемодан: прочитала план поездки (`Main` и всё, что он вызывает) и взяла только нужное. Если в плане написано «возьму то, что скажут по телефону», упаковщик не знает, что класть. Он предупредит, но чемодан закроет.

```mermaid
flowchart LR
  M["Main"] --> A["Cashier.Print"]
  A --> B["Summer.Apply"]
  T["текст из файла: 'Winter'"] -. "не видно" .-> C["Winter.Apply"]
  C --> X["выброшен"]
```

## Три способа поставки

| | Обычный | Обрезка | Native AOT |
|---|---|---|---|
| что внутри | IL | IL, меньше | машинный код |
| JIT при запуске | да | да | нет |
| нужен установленный .NET | да или с собой | с собой | нет |
| одна сборка для всех систем | да | нет | нет |
| рефлексия | вся | частично | частично |
| создание кода на лету | да | да | нет |

Включается свойством проекта `PublishTrimmed` или `PublishAot`, работает только при `dotnet publish`. Для Native AOT нужен компоновщик системы: C++ Build Tools в Windows, `clang` в Linux.

> ⚠️ Проверить: готовый файл Native AOT в этом модуле не собирался. По документации программа «Hello World» занимает единицы мегабайт и запускается быстрее обычной; свою программу измеряйте сами.

## Что ломается

`app.cs`:

```csharp
#:property PublishAot=false
#:property PublishTrimmed=true
#:property SelfContained=true

string name = args[0];                                   // the name comes from a settings file
Type? type = Type.GetType(name);
Console.WriteLine(type is null ? $"{name}: no such type" : $"{name}: {((IDiscount)Activator.CreateInstance(type)!).Apply(900)}");
Console.WriteLine(new Summer().Apply(900));

interface IDiscount { int Apply(int price); }
class Winter : IDiscount { public int Apply(int price) => price - 100; }
class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```bash
dotnet build app.cs -c Release -o out > build.txt
dotnet out/app.dll Winter
dotnet publish app.cs -o cut > publish.txt
grep -oE "warning IL[0-9]+" publish.txt | sort -u
echo "after trimming:" && ./cut/app Winter
```

```text
Winter: 800
850
warning IL2057
after trimming:
Winter: no such type
850
```

До обрезки скидка `Winter` нашлась. После — «no such type»: ни одна строка кода не создаёт `Winter`, и класс выброшен. `Summer` упомянут явно и остался. Предупреждение IL2057 говорило именно об этом.

Самое неприятное: программа не упала при сборке и работает, пока в настройках не появится другое имя.

## Исправить

Сказать о классах явно:

`app.cs`:

```csharp
IDiscount discount = Discounts.Create("winter");
Console.WriteLine(discount.Apply(900));

static class Discounts
{
    private static readonly Dictionary<string, Func<IDiscount>> Known = new() { ["winter"] = () => new Winter(), ["summer"] = () => new Summer() };
    public static IDiscount Create(string name) =>
        Known.TryGetValue(name, out var create) ? create() : throw new ArgumentException($"unknown discount {name}");
}
interface IDiscount { int Apply(int price); }
class Winter : IDiscount { public int Apply(int price) => price - 100; }
class Summer : IDiscount { public int Apply(int price) => price - 50; }
```

```text
800
```

Список виден упаковщику, рефлексии нет, опечатка в имени даёт понятную ошибку. Добавлять строку в словарь при каждой новой скидке — честная цена.

## Предупреждения

`app.cs`:

```csharp
Console.WriteLine(Table.Header(typeof(Order)));

static class Table
{
    public static string Header(Type type) => string.Join(", ", type.GetProperties().Select(property => property.Name));
}
record Order(int Number, decimal Total);
```

```bash
dotnet build app.cs -c Release -o out | grep -oE "warning IL[0-9]+: .{0,150}" | sort -u
```

```text
warning IL2070: 'this' argument does not satisfy 'DynamicallyAccessedMemberTypes.PublicProperties' in call to 'System.Type.GetProperties()'. The parameter 'type' of m
```

Читаем: `GetProperties` хочет знать, какие свойства есть у типа, а `Type type` этого не обещает. Часть свойств может исчезнуть. Как дать обещание — в [продвинутом файле](advanced.ru.md).

Правило: **ноль предупреждений — программа после обрезки ведёт себя так же**. Одно оставленное — поведение неизвестно.

## Когда использовать

**Подходит:** утилиты, функции с оплатой за время, маленькие контейнеры, устройства.

**Не подходит:** подключаемые модули (`AssemblyLoadContext`), WPF, библиотеки на рефлексии, которые не обновили.

| Другой путь | Когда |
|---|---|
| ReadyToRun | быстрее запуск, но JIT и рефлексия остаются |
| self-contained без обрезки | один каталог, ничего не ломается |
| [Go](../../../golang/overview.ru.md), [Rust](../../../rust/overview.ru.md) | всегда собираются заранее |

## Попробуйте сами

<details>
<summary>Добавьте в пример со скидками строку `_ = new Winter();`. Что изменится?</summary>


После обрезки `Winter` найдётся: класс и его конструктор теперь достижимы. Но предупреждение останется.


</details>

<details>
<summary>Передайте имя `Summer`. Сработает ли после обрезки?</summary>


Да: этот класс создаётся явно. Поэтому проверка на одном имени ничего не доказывает.


</details>

## Ошибки новичка

- ❌ Отключить предупреждения `IL` → ✅ исправить причину.
- ❌ Проверить только `dotnet run` → ✅ проверять то, что опубликовано.
- ❌ Ждать, что AOT ускорит сервис → ✅ он ускоряет запуск; долгий код JIT оптимизирует по ходу работы.
- ❌ Собрать в Windows для Linux → ✅ собирать на той же системе, в контейнере.

## Итоги

- Остаётся только достижимый код.
- Имя типа из текста упаковщику не видно.
- Предупреждения исправляют, а не скрывают.

**Дальше:** собрать знания трека в порядок действий при аварии — [модуль 12](../12-investigations/overview.ru.md).

## Связанные материалы

- [JIT-компиляция](../04-jit/overview.ru.md)
- [Сборки и загрузка](../02-assembly-loading/overview.ru.md)
- [Генераторы кода](../../../roslyn/modules/07-source-generators/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)

## Источники

- [Native AOT deployment](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
- [Trim self-contained applications](https://learn.microsoft.com/dotnet/core/deploying/trimming/trim-self-contained)
- [Introduction to trim warnings](https://learn.microsoft.com/dotnet/core/deploying/trimming/fixing-warnings)
