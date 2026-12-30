---
title: "Словарь терминов: C# / .NET"
lang: ru
track: csharp
kind: track
doc: glossary
slug: csharp
tags: [csharp, glossary]
versions: ".NET 11"
status: draft
updated: 2026-12-20
---

# Словарь терминов: C# / .NET

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## CLR

<!-- match: CLR -->

Common Language Runtime — среда выполнения .NET: загружает сборки, компилирует IL в машинный код, управляет памятью и исключениями. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## IL

<!-- match: =IL, Intermediate Language -->

Промежуточный язык, в который компилируется C#; в машинный код его переводит среда выполнения или AOT-компилятор. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## JIT

<!-- match: JIT, JIT-компиляция, JIT-компилятор -->

Компиляция IL в машинный код во время выполнения, перед первым вызовом метода. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## Tiered compilation

<!-- match: tiered compilation, многоуровневая компиляция, многоуровневой компиляции -->

JIT сначала быстро компилирует метод без оптимизаций, а часто вызываемые методы позже перекомпилирует с оптимизациями. [Подробнее](modules/19-performance/basics.ru.md)

## Native AOT

<!-- match: Native AOT, AOT -->

Компиляция в машинный код заранее: быстрый старт и один файл, но без JIT и с ограничениями на рефлексию. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## Trimming

<!-- match: trimming -->

Удаление неиспользуемого кода при публикации. Код, который находят только рефлексией, может быть удалён по ошибке. [Подробнее](modules/20-reflection-and-source-generators/basics.ru.md)

## Сборка (assembly)

<!-- match: assembly, assemblies, сборки (assembly) -->

Скомпилированный модуль `.dll` или `.exe`: IL, метаданные типов и ресурсы. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## SDK

<!-- match: SDK -->

Набор для разработки: компилятор, CLI `dotnet`, MSBuild и среды выполнения. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## NuGet

<!-- match: NuGet -->

Менеджер пакетов .NET и общий репозиторий библиотек. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## MSBuild

<!-- match: MSBuild -->

Система сборки .NET: читает файлы проектов (`.csproj`) и выполняет цели сборки. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## File-based app

<!-- match: file-based app, file-based apps -->

Программа из одного файла `.cs`, запускаемая через `dotnet run` без файла проекта. [Подробнее](modules/01-dotnet-platform/basics.ru.md)

## Value type

<!-- match: value type, value types, тип значения, типы значений, типа значения, типов значений -->

Тип, переменная которого содержит само значение: `int`, `bool`, `struct`, `enum`. При присваивании копируется. [Подробнее](modules/02-types-and-variables/basics.ru.md)

## Reference type

<!-- match: reference type, reference types, ссылочный тип, ссылочные типы, ссылочного типа, ссылочных типов -->

Тип, переменная которого содержит ссылку на объект: классы, массивы, строки, делегаты. Присваивание копирует ссылку. [Подробнее](modules/02-types-and-variables/basics.ru.md)

## Стек

<!-- match: стек, стека, стеке, стеком -->

Память потока для кадров вызовов и локальных переменных; освобождается при выходе из метода. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Куча

<!-- match: куча, кучи, куче, кучу, кучей, heap, managed heap -->

Область памяти для объектов, которую освобождает сборщик мусора. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Boxing

<!-- match: boxing, упаковка, упаковки, упаковку, unboxing, распаковка -->

Копирование значения в новый объект в куче, когда value type используют как `object` или интерфейс. Unboxing — обратное извлечение. [Подробнее](modules/02-types-and-variables/basics.ru.md)

## Nullable reference types

<!-- match: nullable reference types, NRT -->

Проверка компилятора: `string` не должен быть `null`, `string?` может. На выполнение не влияет. [Подробнее](modules/02-types-and-variables/basics.ru.md)

## Неизменяемость

<!-- match: неизменяемый, неизменяемая, неизменяемые, неизменяемость, immutable -->

Объект нельзя изменить после создания: вместо изменения создают новый. [Подробнее](modules/02-types-and-variables/basics.ru.md)

## ref, out, in

<!-- match: `=ref`, `=out`, `=in` -->

Передача аргумента по ссылке: `ref` — читать и писать, `out` — метод обязан присвоить, `in` — только читать. [Подробнее](modules/03-control-flow-and-methods/basics.ru.md)

## Перегрузка

<!-- match: перегрузка, перегрузки, перегрузок, overload, overloading -->

Несколько методов с одним именем и разными параметрами; нужный выбирает компилятор. [Подробнее](modules/03-control-flow-and-methods/basics.ru.md)

## Замыкание

<!-- match: замыкание, замыкания, замыканий, замыканию, closure, closures -->

Лямбда или локальная функция вместе с захваченными переменными. Захватывается сама переменная, а не копия значения. [Подробнее](modules/09-delegates-events-lambdas/basics.ru.md)

## Pattern matching

<!-- match: pattern matching, сопоставление с шаблоном, сопоставления с шаблоном -->

Проверка формы значения (тип, свойства, диапазоны, элементы списка) с одновременным извлечением частей. [Подробнее](modules/11-modern-csharp/basics.ru.md)

## Switch expression

<!-- match: switch expression, switch-выражение, switch-выражения -->

Форма `switch`, которая возвращает значение: список пар «шаблон => результат». [Подробнее](modules/03-control-flow-and-methods/basics.ru.md)

## Инкапсуляция

<!-- match: инкапсуляция, инкапсуляции, инкапсуляцию -->

Скрытие внутреннего состояния за методами и свойствами, чтобы объект сам следил за своей корректностью. [Подробнее](modules/04-oop-basics/basics.ru.md)

## Наследование

<!-- match: наследование, наследования, наследованию -->

Класс получает члены базового класса и может расширять или переопределять их. [Подробнее](modules/04-oop-basics/basics.ru.md)

## Полиморфизм

<!-- match: полиморфизм, полиморфизма -->

Один вызов выполняет разный код в зависимости от фактического типа объекта. [Подробнее](modules/04-oop-basics/basics.ru.md)

## virtual и override

<!-- match: `virtual`, `override` -->

`virtual` разрешает переопределить метод, `override` переопределяет его так, что вызов идёт по фактическому типу объекта. [Подробнее](modules/04-oop-basics/basics.ru.md)

## Абстрактный класс

<!-- match: абстрактный класс, абстрактного класса, абстрактные классы, abstract class -->

Класс, от которого нельзя создать объект; может содержать и готовый код, и методы без реализации. [Подробнее](modules/05-interfaces-structs-records/basics.ru.md)

## Интерфейс

<!-- match: интерфейс, интерфейса, интерфейсы, интерфейсов, интерфейсу, интерфейсом, интерфейсе -->

Контракт: набор членов, которые реализует класс или структура. Тип может реализовать несколько интерфейсов. [Подробнее](modules/05-interfaces-structs-records/basics.ru.md)

## Структура

<!-- match: структура (struct), структуры, структур, struct, structs -->

Пользовательский value type: копируется при присваивании, подходит для небольших неизменяемых значений. [Подробнее](modules/05-interfaces-structs-records/basics.ru.md)

## Record

<!-- match: record, records, `record struct` -->

Тип, для которого компилятор создаёт сравнение по значению, `ToString` и копирование через `with`. [Подробнее](modules/05-interfaces-structs-records/basics.ru.md)

## with-выражение

<!-- match: `=with`, with-выражение, with-выражения -->

Создаёт копию объекта с изменёнными указанными свойствами; копия поверхностная. [Подробнее](modules/05-interfaces-structs-records/basics.ru.md)

## Равенство по значению

<!-- match: равенство по значению, равенства по значению, сравнение по значению, value equality -->

Объекты равны, если равны их данные, а не только когда это один и тот же объект. [Подробнее](modules/05-interfaces-structs-records/basics.ru.md)

## GetHashCode

<!-- match: GetHashCode, хэш-код, хэш-кода -->

Число для поиска в хэш-таблицах. Равные объекты обязаны давать равные хэши. [Подробнее](modules/05-interfaces-structs-records/basics.ru.md)

## Обобщения (generics)

<!-- match: generics, generic, обобщения, обобщений, обобщённый, обобщённые, обобщённых -->

Типы и методы с параметром-типом (`List<T>`): один код для разных типов без приведения и boxing. [Подробнее](modules/06-collections-and-generics/basics.ru.md)

## Ограничения (where)

<!-- match: ограничения типов, ограничение типа -->

Требования к параметру-типу: базовый класс, интерфейс, `class`, `struct`, `new()` и другие. [Подробнее](modules/06-collections-and-generics/basics.ru.md)

## Ковариантность

<!-- match: ковариантность, ковариантности, контравариантность, covariance, contravariance -->

Возможность присвоить `IEnumerable<string>` переменной `IEnumerable<object>` (ковариантность) или наоборот для входных параметров (контравариантность). [Подробнее](modules/06-collections-and-generics/basics.ru.md)

## IEnumerable

<!-- match: IEnumerable -->

Интерфейс последовательности, по которой можно пройти `foreach`. [Подробнее](modules/06-collections-and-generics/basics.ru.md)

## Collection expression

<!-- match: collection expression, collection expressions, выражение коллекции, выражения коллекций -->

Запись `[1, 2, .. other]` для создания массивов, списков и других коллекций. [Подробнее](modules/11-modern-csharp/basics.ru.md)

## Итератор

<!-- match: итератор, итератора, итераторы, итераторов, iterator, `yield`, `yield return` -->

Метод с `yield return`: элементы выдаются по одному по мере запроса. [Подробнее](modules/07-linq/basics.ru.md)

## LINQ

<!-- match: LINQ -->

Запросы к коллекциям и источникам данных средствами языка: `Where`, `Select`, `GroupBy` и другие. [Подробнее](modules/07-linq/basics.ru.md)

## Отложенное выполнение

<!-- match: отложенное выполнение, отложенного выполнения, отложенное исполнение, deferred execution -->

Запрос выполняется не при объявлении, а при переборе результата — и заново при каждом переборе. [Подробнее](modules/07-linq/basics.ru.md)

## Expression tree

<!-- match: expression tree, expression trees, дерево выражений, деревья выражений -->

Код лямбды, представленный данными: его можно разобрать и, например, перевести в SQL. [Подробнее](modules/07-linq/basics.ru.md)

## IQueryable

<!-- match: IQueryable -->

Запрос в виде дерева выражений, который выполняет провайдер, например в базе данных. [Подробнее](modules/07-linq/basics.ru.md)

## Исключение

<!-- match: исключение, исключения, исключений, исключению -->

Объект с описанием ошибки, который прерывает выполнение и поднимается по стеку, пока его не перехватят. [Подробнее](modules/08-exceptions/basics.ru.md)

## Exception filter

<!-- match: exception filter, exception filters, фильтр исключений, фильтры исключений -->

Условие `catch … when (…)`: блок срабатывает только при его выполнении, стек при этом не разворачивается. [Подробнее](modules/08-exceptions/basics.ru.md)

## Делегат

<!-- match: делегат, делегата, делегаты, делегатов, делегатом, delegate -->

Тип-ссылка на метод с заданной сигнатурой; может хранить несколько методов. [Подробнее](modules/09-delegates-events-lambdas/basics.ru.md)

## Func и Action

<!-- match: `=Func`, `=Action` -->

Готовые делегаты: `Action` ничего не возвращает, `Func` возвращает значение. [Подробнее](modules/09-delegates-events-lambdas/basics.ru.md)

## Лямбда

<!-- match: лямбда, лямбды, лямбду, лямбд, лямбдой, lambda -->

Короткая анонимная функция `x => x + 1`. [Подробнее](modules/09-delegates-events-lambdas/basics.ru.md)

## Событие

<!-- match: `=event` -->

Член класса на основе делегата, на который снаружи можно только подписаться и отписаться. [Подробнее](modules/09-delegates-events-lambdas/basics.ru.md)

## DateTimeOffset

<!-- match: DateTimeOffset -->

Дата и время вместе со смещением от UTC, поэтому обозначают однозначный момент. [Подробнее](modules/09a-date-and-time/basics.ru.md)

## TimeProvider

<!-- match: TimeProvider -->

Абстракция источника времени и таймеров, которую в тестах заменяют управляемой. [Подробнее](modules/09a-date-and-time/basics.ru.md)

## async и await

<!-- match: `async`, `await`, async/await -->

Позволяют писать асинхронный код последовательно: на `await` метод освобождает поток и продолжается, когда операция завершится. [Подробнее](modules/10-async-await/basics.ru.md)

## Task

<!-- match: `Task`, =Task -->

Объект, представляющий асинхронную операцию: её завершение, результат или исключение. [Подробнее](modules/10-async-await/basics.ru.md)

## ValueTask

<!-- match: ValueTask -->

Лёгкая альтернатива `Task` для операций, часто завершающихся сразу. Ожидать его можно только один раз. [Подробнее](modules/10-async-await/basics.ru.md)

## CancellationToken

<!-- match: CancellationToken -->

Сигнал отмены, который передают в операции; те сами проверяют его и прекращают работу. [Подробнее](modules/10-async-await/basics.ru.md)

## ConfigureAwait

<!-- match: ConfigureAwait, ConfigureAwait(false) -->

С `false` продолжение после `await` не обязано возвращаться в исходный контекст синхронизации. [Подробнее](modules/10-async-await/basics.ru.md)

## SynchronizationContext

<!-- match: SynchronizationContext, контекст синхронизации, контекста синхронизации -->

Определяет, где выполнится продолжение: например, в UI-потоке. В ASP.NET Core его нет. [Подробнее](modules/10-async-await/basics.ru.md)

## Deadlock

<!-- match: deadlock, deadlocks, взаимная блокировка, взаимной блокировки, взаимную блокировку -->

Участники ждут друг друга и не продвигаются. [Подробнее](modules/18-concurrency/basics.ru.md)

## Async streams

<!-- match: IAsyncEnumerable, `await foreach`, async streams, асинхронные потоки -->

Последовательность, элементы которой приходят асинхронно и читаются через `await foreach`. [Подробнее](modules/10-async-await/basics.ru.md)

## Пул потоков

<!-- match: пул потоков, пула потоков, пуле потоков, thread pool, ThreadPool -->

Общий набор рабочих потоков, на которых выполняются задачи и продолжения. [Подробнее](modules/18-concurrency/basics.ru.md)

## Primary constructor

<!-- match: primary constructor, primary constructors, первичный конструктор, первичные конструкторы -->

Параметры конструктора прямо в объявлении типа: `class Foo(ILogger log)`. [Подробнее](modules/11-modern-csharp/basics.ru.md)

## required

<!-- match: `required` -->

Член, который обязательно задать при создании объекта. [Подробнее](modules/11-modern-csharp/basics.ru.md)

## Extension members

<!-- match: extension method, extension methods, extension members, метод расширения, методы расширения, методов расширения -->

Методы и свойства, объявленные вне типа, но вызываемые так, будто принадлежат ему. [Подробнее](modules/11-modern-csharp/basics.ru.md)

## Union types

<!-- match: union types, union type, `=union` -->

Тип C# 15, значение которого — один из перечисленных типов; компилятор проверяет полноту разбора. [Подробнее](modules/11-modern-csharp/basics.ru.md)

## Закрытые иерархии

<!-- match: закрытая иерархия, закрытые иерархии, закрытой иерархии, closed hierarchy, `=closed` -->

Класс C# 15 с модификатором `closed`: наследники разрешены только в его сборке, поэтому `switch` по потомкам проверяется на полноту. [Подробнее](modules/11-modern-csharp/expert.ru.md#закрытые-иерархии-c-15)

## GC

<!-- match: GC, сборщик мусора, сборщика мусора, сборщику мусора, сборка мусора, сборки мусора, garbage collector -->

Сборщик мусора: находит объекты, на которые больше нет ссылок от корней, и освобождает их память. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Поколения GC

<!-- match: поколения, поколение, поколении, поколений, gen0, gen1, gen2 -->

Объекты делятся на gen0, gen1 и gen2 по числу пережитых сборок; молодые собираются чаще. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## LOH

<!-- match: LOH, Large Object Heap -->

Куча больших объектов (от 85 000 байт); по умолчанию не уплотняется. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Server GC

<!-- match: Server GC, Workstation GC -->

Режимы сборщика: Server использует несколько куч и потоков ради пропускной способности, Workstation экономит ресурсы. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## IDisposable

<!-- match: IDisposable, `Dispose`, IAsyncDisposable -->

Интерфейс для явного освобождения ресурсов (файлов, соединений); вызывается через `using`. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Финализатор

<!-- match: финализатор, финализатора, финализаторы, финализаторов, finalizer -->

Метод, который GC вызывает перед освобождением объекта; когда это произойдёт, не гарантировано. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## SafeHandle

<!-- match: SafeHandle -->

Обёртка над неуправляемым дескриптором, надёжно освобождающая его. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Утечка памяти

<!-- match: утечка памяти, утечки памяти, утечек памяти, memory leak -->

В .NET — объекты, которые уже не нужны, но всё ещё достижимы по ссылкам (кэш, подписка на событие). [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Pinning

<!-- match: pinning, pinned -->

Закрепление объекта, чтобы GC не перемещал его, пока адрес использует неуправляемый код. [Подробнее](modules/12-memory-and-gc/basics.ru.md)

## Аллокация

<!-- match: аллокация, аллокации, аллокаций, аллокацию, allocation, allocations -->

Выделение памяти в куче. Много аллокаций — больше работы сборщику мусора. [Подробнее](modules/19-performance/basics.ru.md)

## Span

<!-- match: =Span, `Span`, `ReadOnlySpan`, =ReadOnlySpan -->

`Span<T>` — окно в непрерывный участок памяти без копирования; может жить только на стеке. [Подробнее](modules/12a-span-and-memory/basics.ru.md)

## Memory

<!-- match: `Memory`, `ReadOnlyMemory` -->

`Memory<T>` — как `Span<T>`, но может храниться в куче и переживать `await`. [Подробнее](modules/12a-span-and-memory/basics.ru.md)

## ref struct

<!-- match: ref struct -->

Структура, которая не может оказаться в куче: нельзя упаковать или сделать полем класса. [Подробнее](modules/12a-span-and-memory/basics.ru.md)

## stackalloc

<!-- match: stackalloc -->

Выделяет массив на стеке без участия GC; только для небольших размеров. [Подробнее](modules/12a-span-and-memory/basics.ru.md)

## ArrayPool

<!-- match: ArrayPool -->

Пул массивов: берёте на время и возвращаете, чтобы не выделять новые. [Подробнее](modules/12a-span-and-memory/basics.ru.md)

## System.IO.Pipelines

<!-- match: Pipelines, PipeReader, PipeWriter -->

Буферизованная передача байтов между чтением и разбором с минимумом копирований. [Подробнее](modules/12a-span-and-memory/basics.ru.md)

## Поток (Stream)

<!-- match: `Stream`, FileStream, MemoryStream -->

Абстракция последовательности байтов: файл, сеть, память. Читается и пишется порциями. [Подробнее](modules/12b-files-and-streams/basics.ru.md)

## Сериализация

<!-- match: сериализация, сериализации, сериализацию, десериализация, десериализации -->

Превращение объекта в текст или байты (например, JSON); десериализация — обратно. [Подробнее](modules/12c-system-text-json/basics.ru.md)

## Source generator

<!-- match: source generator, source generators, генератор исходного кода, генераторы кода -->

Часть компиляции, которая создаёт дополнительный C#-код; заменяет рефлексию во время выполнения. [Подробнее](modules/20-reflection-and-source-generators/basics.ru.md)

## Перехватчик

<!-- match: перехватчик, перехватчики, перехватчика, перехватчиков, interceptors, `InterceptsLocation` -->

Метод, который компилятор вызывает вместо конкретного вызова в исходнике; его выпускает генератор исходного кода, а включает свойство `<InterceptorsNamespaces>`. [Подробнее](modules/20-reflection-and-source-generators/expert.ru.md#перехватчики)

## UnsafeAccessor

<!-- match: `UnsafeAccessor`, ~UnsafeAccessor -->

Атрибут (.NET 8), который связывает `extern`-метод напрямую с закрытым полем, методом или конструктором: доступ без рефлексии, совместимый с Native AOT. [Подробнее](modules/20-reflection-and-source-generators/expert.ru.md#быстрый-и-прямой-доступ-methodinvoker-и-unsafeaccessor)

## Рефлексия

<!-- match: рефлексия, рефлексии, рефлексию, рефлексией, reflection -->

Изучение типов и вызов их членов во время выполнения по метаданным. [Подробнее](modules/20-reflection-and-source-generators/basics.ru.md)

## Атрибут

<!-- match: атрибут, атрибута, атрибуты, атрибутов, атрибутом -->

Метаданные в квадратных скобках, которые читают компилятор, фреймворки или ваш код. [Подробнее](modules/20-reflection-and-source-generators/basics.ru.md)

## Dependency injection

<!-- match: dependency injection, внедрение зависимостей, внедрения зависимостей, =DI -->

Объект получает зависимости снаружи (обычно через конструктор), а не создаёт сам. [Подробнее](modules/13-di-config-logging/basics.ru.md)

## Время жизни сервиса

<!-- match: singleton, scoped, transient -->

`Singleton` — один на приложение, `Scoped` — один на область (в вебе на запрос), `Transient` — новый при каждом получении. [Подробнее](modules/13-di-config-logging/basics.ru.md)

## Captive dependency

<!-- match: captive dependency -->

Ошибка DI: долгоживущий сервис держит короткоживущую зависимость и продлевает ей жизнь. [Подробнее](modules/13-di-config-logging/basics.ru.md)

## Options pattern

<!-- match: options pattern, IOptions, IOptionsSnapshot, IOptionsMonitor -->

Чтение настроек в типизированные классы и получение их через DI. [Подробнее](modules/13-di-config-logging/basics.ru.md)

## Generic Host

<!-- match: Generic Host -->

Каркас приложения .NET: DI, конфигурация, логирование и управление запуском и остановкой. [Подробнее](modules/13-di-config-logging/basics.ru.md)

## Middleware

<!-- match: middleware -->

Звено конвейера обработки HTTP-запроса: может обработать его до и после следующих звеньев или прервать цепочку. [Подробнее](modules/14-aspnet-core-minimal-api/basics.ru.md)

## Minimal API

<!-- match: Minimal API, Minimal APIs -->

Стиль ASP.NET Core, где эндпоинты объявляют методами `MapGet`, `MapPost` без контроллеров. [Подробнее](modules/14-aspnet-core-minimal-api/basics.ru.md)

## Эндпоинт

<!-- match: эндпоинт, эндпоинта, эндпоинты, эндпоинтов, endpoint -->

Обработчик, привязанный к HTTP-методу и шаблону пути. [Подробнее](modules/14-aspnet-core-minimal-api/basics.ru.md)

## Маршрутизация

<!-- match: маршрутизация, маршрутизации, routing -->

Выбор эндпоинта по пути и методу запроса. [Подробнее](modules/14-aspnet-core-minimal-api/basics.ru.md)

## ProblemDetails

<!-- match: ProblemDetails, Problem Details -->

Стандартный JSON-формат описания ошибки HTTP API (RFC 9457). [Подробнее](modules/14-aspnet-core-minimal-api/basics.ru.md)

## OpenAPI

<!-- match: OpenAPI -->

Машиночитаемое описание HTTP API, из которого строят документацию и клиентов. [Подробнее](modules/14-aspnet-core-minimal-api/basics.ru.md)

## ORM

<!-- match: ORM -->

Библиотека, отображающая таблицы базы данных на объекты. [Подробнее](modules/15-ef-core/basics.ru.md)

## DbContext

<!-- match: DbContext -->

Сеанс работы с базой в EF Core: запросы, отслеживание изменений и сохранение. Не потокобезопасен. [Подробнее](modules/15-ef-core/basics.ru.md)

## Change tracker

<!-- match: change tracker, change tracking, ChangeTracker, отслеживание изменений, отслеживания изменений -->

Часть EF Core, которая помнит загруженные сущности и при `SaveChanges` формирует нужные команды. [Подробнее](modules/15-ef-core/basics.ru.md)

## Миграция

<!-- match: миграция, миграции, миграций, миграцию -->

Версионированное изменение схемы базы, созданное из изменений модели. [Подробнее](modules/15-ef-core/basics.ru.md)

## N+1

<!-- match: N+1 -->

Один запрос за списком и ещё по запросу на каждый элемент вместо одного общего. [Подробнее](modules/15-ef-core/basics.ru.md)

## Оптимистичная конкуренция

<!-- match: optimistic concurrency, оптимистичная конкуренция, оптимистичной конкуренции, concurrency token -->

Без блокировок: при сохранении проверяется, не изменил ли строку кто-то другой. [Подробнее](modules/15-ef-core/basics.ru.md)

## Транзакция

<!-- match: транзакция, транзакции, транзакций, транзакцию, транзакцией -->

Группа изменений, которая применяется целиком или не применяется вовсе. [Подробнее](modules/15-ef-core/basics.ru.md)

## Модульный тест

<!-- match: unit-тест, unit-тесты, unit-тестов, unit test, unit tests, модульный тест, модульные тесты -->

Быстрый тест одной единицы поведения без внешних систем. [Подробнее](modules/16-testing-unit/basics.ru.md)

## Mock

<!-- match: mock, mocks, мок, мока, моки, моков, mocking -->

Подменный объект вместо настоящей зависимости; позволяет задать ответы и проверить вызовы. [Подробнее](modules/16-testing-unit/basics.ru.md)

## Fixture

<!-- match: fixture, fixtures, фикстура, фикстуры, фикстур -->

Общая подготовка и освобождение ресурсов для нескольких тестов. [Подробнее](modules/16-testing-unit/basics.ru.md)

## Интеграционный тест

<!-- match: интеграционный тест, интеграционные тесты, интеграционных тестов, integration test, integration tests -->

Проверяет несколько частей вместе с настоящими зависимостями: базой, HTTP-конвейером. [Подробнее](modules/17-testing-integration/basics.ru.md)

## WebApplicationFactory

<!-- match: WebApplicationFactory -->

Запускает ASP.NET Core приложение в памяти для тестов и даёт `HttpClient` к нему. [Подробнее](modules/17-testing-integration/basics.ru.md)

## Testcontainers

<!-- match: Testcontainers -->

Библиотека, поднимающая настоящие базы и брокеры в Docker на время тестов. [Подробнее](libraries/testcontainers/basics.ru.md)

## Race condition

<!-- match: race condition, race conditions, гонка данных, гонки данных, состояние гонки, состояния гонки -->

Результат зависит от того, в каком порядке потоки обращаются к общим данным. [Подробнее](modules/18-concurrency/basics.ru.md)

## lock

<!-- match: `=lock`, `=Monitor` -->

Взаимное исключение: тело блока одновременно выполняет только один поток. [Подробнее](modules/18-concurrency/basics.ru.md)

## Interlocked

<!-- match: Interlocked -->

Атомарные операции над переменной: инкремент, обмен, сравнить-и-заменить. [Подробнее](modules/18-concurrency/basics.ru.md)

## SemaphoreSlim

<!-- match: SemaphoreSlim, семафор, семафора, семафоры -->

Пропускает не больше заданного числа участников одновременно; поддерживает `WaitAsync`. [Подробнее](modules/18a-synchronization-primitives/basics.ru.md)

## Mutex

<!-- match: Mutex, мьютекс, мьютекса -->

Блокировка уровня операционной системы; именованный мьютекс работает между процессами. [Подробнее](modules/18a-synchronization-primitives/basics.ru.md)

## ReaderWriterLockSlim

<!-- match: ReaderWriterLockSlim -->

Блокировка, допускающая много читателей одновременно, но только одного писателя. [Подробнее](modules/18a-synchronization-primitives/basics.ru.md)

## Channel

<!-- match: `Channel`, System.Threading.Channels, Channels -->

Потокобезопасная очередь для схемы «производитель — потребитель» с асинхронным чтением и записью. [Подробнее](modules/18-concurrency/basics.ru.md)

## volatile и модель памяти

<!-- match: `volatile`, модель памяти, модели памяти -->

Правила, в каком порядке потоки видят чужие записи. `volatile` ограничивает перестановки, но не делает операции атомарными. [Подробнее](modules/18-concurrency/basics.ru.md)

## SIMD

<!-- match: SIMD -->

Одна инструкция процессора обрабатывает сразу несколько значений. [Подробнее](modules/19-performance/basics.ru.md)

## Benchmark

<!-- match: бенчмарк, бенчмарка, бенчмарки, бенчмарков, benchmark, benchmarks -->

Измерение скорости и выделений памяти; в .NET обычно делается BenchmarkDotNet. [Подробнее](libraries/benchmarkdotnet/basics.ru.md)

## Clean Architecture

<!-- match: Clean Architecture, чистая архитектура, чистой архитектуры, hexagonal -->

Расположение зависимостей внутрь: бизнес-логика не знает о базе, вебе и фреймворках. [Подробнее](modules/21-architecture/basics.ru.md)

## DDD

<!-- match: DDD, Domain-Driven Design -->

Проектирование вокруг модели предметной области и общего с экспертами языка. [Подробнее](modules/21-architecture/basics.ru.md)

## Агрегат

<!-- match: агрегат, агрегата, агрегаты, агрегатов, ~aggregate -->
<!-- in: modules/21-architecture -->

Группа связанных объектов, изменяемая только через корень, который поддерживает правила. [Подробнее](modules/21-architecture/basics.ru.md)

## CQRS

<!-- match: CQRS -->

Разделение операций изменения (команды) и чтения (запросы) на разные модели. [Подробнее](modules/21-architecture/basics.ru.md)

## Vertical slices

<!-- match: vertical slice, vertical slices, вертикальные срезы, вертикальных срезов -->

Код группируется по сценариям целиком, а не по техническим слоям. [Подробнее](modules/21-architecture/basics.ru.md)

## OpenTelemetry

<!-- match: OpenTelemetry, OTel -->

Открытый стандарт и библиотеки для трасс, метрик и логов. [Подробнее](modules/22-observability/basics.ru.md)

## Трасса и span

<!-- match: трасса, трассы, трассу, трасс, ~=span -->
<!-- in: modules/22-observability -->

Трасса — путь одного запроса через сервисы; span — один его отрезок (в .NET это `Activity`). [Подробнее](modules/22-observability/basics.ru.md)

## Health check

<!-- match: health check, health checks -->

Эндпоинт, по которому внешняя система проверяет, жив ли и готов ли сервис. [Подробнее](modules/22-observability/basics.ru.md)

## Идемпотентность

<!-- match: идемпотентный, идемпотентные, идемпотентность, идемпотентности, idempotent, idempotency -->

Повторное выполнение операции даёт тот же результат, что и однократное. [Подробнее](recipes/http-client-resilience/basics.ru.md)

## Circuit breaker

<!-- match: circuit breaker -->

Временно прекращает вызовы неисправной зависимости, чтобы не нагружать её и быстро отвечать ошибкой. [Подробнее](recipes/http-client-resilience/basics.ru.md)

## JWT

<!-- match: JWT -->

JSON Web Token: подписанный набор утверждений о пользователе. Подпись защищает от подмены, но не скрывает содержимое. [Подробнее](recipes/jwt-auth/basics.ru.md)

## Rate limiting

<!-- match: rate limiting, rate limiter, ограничение частоты запросов -->

Ограничение числа запросов за интервал времени. [Подробнее](recipes/rate-limiting/basics.ru.md)

## gRPC

<!-- match: gRPC -->

RPC поверх HTTP/2 с контрактами в Protocol Buffers. [Подробнее](recipes/grpc-service/basics.ru.md)

## SignalR

<!-- match: SignalR -->

Библиотека ASP.NET Core для обмена сообщениями в реальном времени, чаще всего через WebSocket. [Подробнее](recipes/signalr-realtime/basics.ru.md)

## Cache stampede

<!-- match: cache stampede, stampede -->

Много запросов одновременно не находят запись в кэше и разом идут в источник. [Подробнее](recipes/caching/basics.ru.md)

## PriorityQueue

<!-- match: PriorityQueue, очередь с приоритетом, очереди с приоритетом, очередь с приоритетами -->

`PriorityQueue<TElement, TPriority>` — очередь, из которой первым выходит элемент с наименьшим приоритетом; внутри — 4-арная куча в массиве, порядок равных приоритетов не гарантирован. [Подробнее](modules/06a-collections-catalog/basics.ru.md)

## OrderedDictionary

<!-- match: OrderedDictionary -->

`OrderedDictionary<TKey, TValue>` (.NET 9) — словарь, который помнит порядок вставки и даёт доступ по позиции (`GetAt`); индексатор при этом ищет по ключу. [Подробнее](modules/06a-collections-catalog/basics.ru.md)

## Неизменяемые коллекции

<!-- match: ImmutableArray, ImmutableList, ImmutableDictionary, ImmutableHashSet, неизменяемые коллекции, неизменяемых коллекций, неизменяемая коллекция -->

Коллекции из `System.Collections.Immutable`: «изменение» возвращает новую версию, старая не меняется; версии разделяют общую структуру. [Подробнее](modules/06a-collections-catalog/basics.ru.md)

## Замороженные коллекции

<!-- match: FrozenDictionary, FrozenSet, замороженные коллекции, замороженных коллекций, замороженная коллекция -->

`FrozenDictionary` и `FrozenSet` (.NET 8) — коллекции только для чтения: при создании анализируют ключи и выбирают самую быструю для поиска реализацию. [Подробнее](modules/06a-collections-catalog/basics.ru.md)

## ConcurrentDictionary

<!-- match: ConcurrentDictionary -->

Потокобезопасный словарь: чтение без блокировок, запись под одной из нескольких блокировок; фабрика `GetOrAdd` может вызваться несколько раз. [Подробнее](modules/06a-collections-catalog/advanced.ru.md)

## ObservableCollection

<!-- match: ObservableCollection -->

Список, который сообщает о каждом изменении событием `CollectionChanged`; основа привязки данных в WPF, MAUI, Avalonia. [Подробнее](modules/06a-collections-catalog/basics.ru.md)

## CollectionsMarshal

<!-- match: CollectionsMarshal -->

Класс с небезопасным быстрым доступом к внутренностям коллекций: `Span<T>` над массивом `List<T>`, `ref` на значение в словаре. Пока держите span или `ref`, коллекцию менять нельзя. [Подробнее](modules/06a-collections-catalog/advanced.ru.md)

## Кольцевой буфер

<!-- match: кольцевой буфер, кольцевого буфера, кольцевым буфером, ring buffer -->

Массив, в котором начало и конец очереди движутся по кругу: при достижении конца индекс переходит в начало, элементы не сдвигаются. Так устроена `Queue<T>`. [Подробнее](modules/06a-collections-catalog/expert.ru.md)

## Амортизированная сложность

<!-- match: амортизированная сложность, амортизированно, амортизированная оценка, amortized -->

Средняя стоимость операции на длинной последовательности: отдельный `List<T>.Add` при росте массива стоит O(n), но в среднем — O(1). [Подробнее](modules/06a-collections-catalog/advanced.ru.md)

## System.Threading.Lock

<!-- match: `=Lock`, System.Threading.Lock -->

Отдельный тип блокировки (.NET 9): `lock` по полю типа `Lock` быстрее `lock (object)` и не зависит от заголовка объекта. Приведение к `object` возвращает к `Monitor` — предупреждение CS9216. [Подробнее](modules/18b-synchronization-catalog/basics.ru.md)

## SpinLock

<!-- match: SpinLock, SpinWait -->

Блокировка с активным ожиданием: поток крутится в цикле, а не засыпает. Изменяемая структура — поле не должно быть `readonly`; не реентерабельна. [Подробнее](modules/18b-synchronization-catalog/expert.ru.md)

## События синхронизации

<!-- match: ManualResetEventSlim, ManualResetEvent, AutoResetEvent, EventWaitHandle -->

Флаг, которого ждут потоки: `ManualResetEvent*` — ворота для всех до `Reset`, `AutoResetEvent` — пропускает одного и закрывается. Сигналы не считаются. [Подробнее](modules/18b-synchronization-catalog/basics.ru.md)

## CountdownEvent

<!-- match: CountdownEvent -->

Событие, которое открывается, когда счётчик дошёл до нуля: ждать, пока N работников вызовут `Signal`. [Подробнее](modules/18b-synchronization-catalog/basics.ru.md)

## Barrier

<!-- match: `=Barrier` -->

Точка встречи N участников: каждый вызывает `SignalAndWait` в конце фазы, и все идут дальше, когда пришёл последний. [Подробнее](modules/18b-synchronization-catalog/advanced.ru.md)

## ThreadLocal и AsyncLocal

<!-- match: ThreadLocal, AsyncLocal, ThreadStatic -->

Данные без синхронизации: `ThreadLocal<T>` и `[ThreadStatic]` — своё значение у каждого потока, `AsyncLocal<T>` — у каждого логического потока выполнения, переходит через `await`. [Подробнее](modules/18b-synchronization-catalog/advanced.ru.md)

## TaskCompletionSource

<!-- match: TaskCompletionSource -->

Источник задачи, которую завершают вручную (`SetResult`, `SetException`): превращает обратный вызов или сигнал в `Task`. Создавайте с `RunContinuationsAsynchronously`. [Подробнее](modules/18b-synchronization-catalog/advanced.ru.md)

## Lazy

<!-- match: `=Lazy`, LazyInitializer, ленивая инициализация, ленивой инициализации -->

`Lazy<T>` вычисляет значение при первом обращении к `Value`, по умолчанию ровно один раз и потокобезопасно; исключение фабрики при этом кешируется. [Подробнее](modules/18b-synchronization-catalog/advanced.ru.md)

## CAS

<!-- match: =CAS, compare-and-swap, CompareExchange, CAS-цикл, CAS-цикла, CAS-циклом -->

Сравнение с обменом: записать новое значение, только если в переменной всё ещё ожидаемое. В .NET — `Interlocked.CompareExchange`; цикл вокруг него делает атомарной любую операцию. [Подробнее](modules/18b-synchronization-catalog/advanced.ru.md)

## Объект ядра

<!-- match: объект ядра, объекты ядра, объекта ядра, объектов ядра, kernel object -->

Объект синхронизации операционной системы (`Mutex`, `Semaphore`, `EventWaitHandle`): каждая операция — системный вызов, примерно в 20 раз дороже *Slim*-примитивов, зато с именем виден другим процессам. [Подробнее](modules/18b-synchronization-catalog/expert.ru.md)

## StringBuilder

<!-- match: `StringBuilder` -->

Изменяемый буфер для сборки строки: связный список блоков, `Append` не копирует накопленное, `ToString()` создаёт строку один раз. Замена `+=` в цикле. [Подробнее](modules/02a-strings-and-text/basics.ru.md)

## Порядковое сравнение

<!-- match: порядковое сравнение, порядкового сравнения, порядковое, порядковые, ordinal, `Ordinal`, `OrdinalIgnoreCase` -->

Сравнение строк по числовым кодам `char`, без правил языка: быстрое и одинаковое на всех машинах. Для ключей, идентификаторов, путей и протоколов. [Подробнее](modules/02a-strings-and-text/basics.ru.md)

## Лингвистическое сравнение

<!-- match: лингвистическое сравнение, лингвистического сравнения, лингвистическое, лингвистические, linguistic comparison -->

Сравнение строк по правилам культуры: порядок букв, игнорируемые символы, регистр. Выполняется через ICU, в 10–20 раз дороже порядкового и зависит от ОС. [Подробнее](modules/02a-strings-and-text/advanced.ru.md)

## Интернирование строк

<!-- match: интернирование, интернирования, пул интернирования, интернировать, string interning, `string.Intern` -->

Хранение одинаковых строк одним объектом: литералы попадают в пул автоматически, строки времени выполнения — через `string.Intern`. Пул не очищается до конца процесса. [Подробнее](modules/02a-strings-and-text/expert.ru.md)

## Суррогатная пара

<!-- match: суррогатная пара, суррогатной пары, суррогатную пару, суррогатные пары, суррогат, суррогата, surrogate pair -->

Два `char` UTF-16, которыми записан символ вне базовой плоскости Unicode (эмодзи, редкие иероглифы). Разрезанная пара превращается в U+FFFD. [Подробнее](modules/02a-strings-and-text/advanced.ru.md)

## Rune

<!-- match: `Rune`, =Rune -->

Скалярное значение Unicode — кодовая точка без суррогатов, 1 или 2 `char`. Перебор строки по ним — `EnumerateRunes()`. [Подробнее](modules/02a-strings-and-text/advanced.ru.md)

## Графема

<!-- match: графема, графемы, графем, графему, grapheme, text element -->

То, что человек видит как один символ: буква с диакритикой, эмодзи с оттенком кожи; может состоять из нескольких `Rune`. Считается через `StringInfo`. [Подробнее](modules/02a-strings-and-text/basics.ru.md)

## BOM

<!-- match: =BOM, byte order mark, метка порядка байтов -->

Метка порядка байтов: `EF BB BF` в начале файла UTF-8. Методы `File` без кодировки её не пишут, свойство `Encoding.UTF8` — пишет. [Подробнее](modules/02a-strings-and-text/advanced.ru.md)

## Нормализация Unicode

<!-- match: нормализация Unicode, нормализации Unicode, NFC, NFD, NFKC, `Normalize` -->

Приведение текста к одной записи: `é` может быть одним символом U+00E9 или `e` + U+0301. `Normalize()` по умолчанию даёт форму NFC. [Подробнее](modules/02a-strings-and-text/advanced.ru.md)

## SearchValues

<!-- match: `SearchValues` -->

Заранее подготовленный набор символов или строк для поиска (.NET 8/9): выбирает векторный алгоритм под набор. Создаётся один раз в `static readonly` поле. [Подробнее](modules/02a-strings-and-text/advanced.ru.md)

## ReDoS

<!-- match: =ReDoS, катастрофический перебор, катастрофического перебора -->

Отказ в обслуживании через регулярное выражение: движок с возвратом на шаблоне вроде `(\w+\s?)*` перебирает экспоненциально много вариантов. Защита — таймаут и `RegexOptions.NonBacktracking`. [Подробнее](modules/02a-strings-and-text/advanced.ru.md)

## ICU

<!-- match: =ICU -->

International Components for Unicode — библиотека, через которую .NET выполняет лингвистические операции на Linux, macOS и Windows 10+. Результаты зависят от её версии. [Подробнее](modules/02a-strings-and-text/expert.ru.md)

## PeriodicTimer

<!-- match: PeriodicTimer -->

Таймер для периодической асинхронной работы: `await timer.WaitForNextTickAsync(ct)` в цикле. Тело не перекрывается само с собой, пропущенные тики не копятся. [Подробнее](modules/10a-async-catalog/basics.ru.md)

## FakeTimeProvider

<!-- match: FakeTimeProvider -->

Подменный `TimeProvider` для тестов из пакета `Microsoft.Extensions.TimeProvider.Testing`: `Advance` двигает время вручную и запускает таймеры. [Подробнее](modules/10a-async-catalog/advanced.ru.md)

## Машина состояний async-метода

<!-- match: машина состояний, машины состояний, машину состояний, state machine, IAsyncStateMachine -->
<!-- in: modules/10-async-await, modules/10a-async-catalog -->

Тип, в который компилятор превращает async-метод: поле состояния, builder, awaiter-ы и живые локальные переменные. В Release — структура, на первом настоящем ожидании упаковывается в задачу. [Подробнее](modules/10a-async-catalog/expert.ru.md)

## IValueTaskSource

<!-- match: IValueTaskSource, ManualResetValueTaskSourceCore -->

Интерфейс переиспользуемого источника результата для `ValueTask`: одна операция завершилась — тот же объект обслуживает следующую, без выделений памяти. [Подробнее](modules/10a-async-catalog/expert.ru.md)

## Комбинаторы задач

<!-- match: `WhenAll`, `WhenAny`, `WhenEach`, `WaitAsync` -->

Методы `Task`, которые ждут несколько задач: `WhenAll` — все, `WhenAny` — первую, `WhenEach` — по мере завершения; `WaitAsync` ограничивает ожидание одной задачи. [Подробнее](modules/10a-async-catalog/basics.ru.md)

## Keyed-сервисы

<!-- match: keyed-сервис, keyed-сервисы, keyed-сервисов, ключевые сервисы, `AddKeyedSingleton`, `FromKeyedServices` -->

Несколько реализаций одного интерфейса под ключами: запрашиваются по ключу или атрибутом `[FromKeyedServices]`. [Подробнее](modules/13a-di-options-configuration-catalog/advanced.ru.md)

## Провайдер конфигурации

<!-- match: провайдер конфигурации, провайдера конфигурации, провайдеры конфигурации, провайдеров конфигурации, `ConfigurationProvider` -->

Источник настроек (файл, окружение, командная строка, свой класс), который отдаёт пары «ключ — значение»; более поздний провайдер побеждает. [Подробнее](modules/13a-di-options-configuration-catalog/expert.ru.md)

## IOptionsMonitor

<!-- match: IOptionsMonitor, IOptionsSnapshot -->

Интерфейсы для меняющихся настроек: `IOptionsSnapshot` пересчитывается в каждой области, `IOptionsMonitor` — singleton с уведомлениями об изменениях. [Подробнее](modules/13a-di-options-configuration-catalog/basics.ru.md)

## ValidateOnStart

<!-- match: ValidateOnStart -->

Проверка настроек при запуске хоста: ошибка роняет приложение сразу, а не на первом запросе. [Подробнее](modules/13a-di-options-configuration-catalog/advanced.ru.md)

## IChangeToken

<!-- match: IChangeToken, `ChangeToken` -->

Объект-сигнал «что-то изменилось»: им конфигурация и `IOptionsMonitor` сообщают о перезагрузке. [Подробнее](modules/13a-di-options-configuration-catalog/expert.ru.md)

## Целочисленное переполнение

<!-- match: целочисленное переполнение, целочисленного переполнения, `checked`, `unchecked`, `OverflowException` -->

Результат не помещается в тип. По умолчанию значение переходит через границу, а в `checked` бросается исключение. [Подробнее](modules/02b-numeric-types-and-math/basics.ru.md)

## IEEE 754

<!-- match: IEEE 754 -->

Стандарт двоичных чисел с плавающей точкой: по нему устроены `float` и `double`, включая `NaN` и бесконечности. [Подробнее](modules/02b-numeric-types-and-math/expert.ru.md)

## BigInteger

<!-- match: `BigInteger` -->

Целое произвольной величины: не переполняется, ограничено памятью, неизменяемо. [Подробнее](modules/02b-numeric-types-and-math/advanced.ru.md)

## Обобщённая математика

<!-- match: обобщённая математика, обобщённой математики, обобщённую математику, generic math, `INumber` -->

Интерфейсы вроде `INumber<T>` со статическими абстрактными членами: один алгоритм для всех числовых типов. [Подробнее](modules/02b-numeric-types-and-math/advanced.ru.md)

## Буферизующий оператор

<!-- match: буферизующий оператор, буферизующие операторы, буферизующих операторов, буферизует источник -->

Оператор LINQ, который до первого результата читает всю последовательность: например, `OrderBy` и `GroupBy`. [Подробнее](modules/07a-linq-operators-catalog/expert.ru.md)

## Внешнее соединение

<!-- match: внешнее соединение, внешнего соединения, внешние соединения, `LeftJoin`, `RightJoin`, `FullJoin` -->

Соединение, сохраняющее элементы без пары: отсутствующая сторона равна `null`. [Подробнее](modules/07a-linq-operators-catalog/advanced.ru.md)

## FirstChanceException

<!-- match: FirstChanceException, first-chance, first chance -->

Событие `AppDomain.FirstChanceException`: наступает при каждом броске, ещё до поиска обработчика, в том числе для исключений, которые потом будут перехвачены. [Подробнее](modules/08a-exceptions-catalog/expert.ru.md#первый-шанс-firstchanceexception)

## ExceptionDispatchInfo

<!-- match: ExceptionDispatchInfo -->

Класс, который захватывает исключение вместе со стеком и позволяет бросить его позже или в другом месте без потери стека. [Подробнее](modules/08a-exceptions-catalog/advanced.ru.md#повторный-бросок)

## TypeInitializationException

<!-- match: TypeInitializationException -->

Исключение, которое бросается при каждом обращении к типу, статический конструктор которого завершился с ошибкой; исходная ошибка лежит в `InnerException`. [Подробнее](modules/08a-exceptions-catalog/expert.ru.md#сбой-статического-конструктора)

## Шаблон Try

<!-- match: шаблон Try, шаблон TryXxx, Try-шаблон -->

Метод вида `bool TryXxx(…, out T result)`: ожидаемый сбой возвращается значением, а не исключением. [Подробнее](modules/08a-exceptions-catalog/advanced.ru.md#шаблон-try)

## Инвариантная культура

<!-- match: инвариантная культура, инвариантной культуры, инвариантную культуру, `InvariantCulture` -->

Культура, не зависящая от настроек машины; для данных, которые читают программы. [Подробнее](modules/09b-globalization-and-localization/basics.ru.md)

## P/Invoke

<!-- match: P/Invoke -->

Вызов функции из нативной библиотеки из управляемого кода. [Подробнее](modules/20a-interop-and-unsafe/basics.ru.md)

## Маршалинг

<!-- match: маршалинг, маршалинга, маршалингу, маршалингом -->

Преобразование данных на границе управляемого и нативного кода. [Подробнее](modules/20a-interop-and-unsafe/basics.ru.md)
