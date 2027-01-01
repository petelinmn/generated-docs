---
title: "02 · Загрузка сборок: экспертная теория"
lang: ru
track: dotnet-internals
kind: module
doc: expert
slug: 02-assembly-loading
part: 1
tags: [dotnet, clr, assemblies, assembly-load-context, plugins]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 02 · Загрузка сборок: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Порядок поиска

Когда контексту нужна сборка по имени:

1. Она уже загружена в этот контекст и версия не ниже запрошенной — взять её.
2. Для своего контекста — вызвать `Load`. Вернулся не `null` — готово.
3. Спросить основной контекст: список `TRUSTED_PLATFORM_ASSEMBLIES`, который составил хост.
4. Для переводов — сборки-спутники (`ru/Shop.resources.dll`).
5. Событие `Resolving` контекста, затем `AppDomain.AssemblyResolve`.
6. `FileNotFoundException`.

Версия сравнивается просто: в основном контексте подойдёт та же или новее. Перенаправлений версий (`bindingRedirect`) из .NET Framework больше нет.

## Какой контекст использует вызов

| Вызов | Куда загрузит |
|---|---|
| обычное использование типа | контекст сборки, где написан код |
| `Assembly.Load(имя)` | контекст вызывающей сборки |
| `Type.GetType("Shop.Order, Shop")` | то же |
| `Assembly.LoadFrom(путь)` | основной; зависимости ищет в той же папке |
| `Assembly.LoadFile(путь)` | новый контекст на каждый путь |
| `Assembly.Load(byte[])` | новый контекст |
| `context.LoadFromAssemblyPath` | указанный |

Внутри плагина `Type.GetType` в коде *программы* ищет не там: вызывающая сборка — программа. Это меняют на время через `AssemblyLoadContext.EnterContextualReflection`.

## Что решает хост

До запуска управляемого кода хост выбирает версию среды и складывает список файлов. Его журнал включается переменными `DOTNET_HOST_TRACE` и `DOTNET_HOST_TRACEFILE`.

```bash
export DOTNET_HOST_TRACE=1 DOTNET_HOST_TRACEFILE=host.txt
dotnet Host/bin/Debug/net11.0/Host.dll Winter/bin/Debug/net11.0/Winter.dll > out.txt
grep -oE "lowest requested version='[0-9.]+', found version='[0-9.]+'" host.txt
grep -oE "Executing as a [a-z-]+ app" host.txt
```

```text
lowest requested version='11.0.0', found version='11.0.1'
Executing as a framework-dependent app
```

| Настройка `rollForward` | Что разрешает |
|---|---|
| `LatestPatch` | только исправления: 11.0.x |
| `Minor` (по умолчанию) | 11.1, если нет 11.0 |
| `Major` | 12.0, если нет 11.x |
| `LatestMajor` | самую новую из установленных |
| `Disable` | точное совпадение |

Если один пакет есть и в общей среде, и рядом с программой, хост берёт тот, у которого версия сборки выше.

## Родные библиотеки

`[LibraryImport("shop")]` ищет `shop.dll`, `libshop.so`, `libshop.dylib` по папкам `runtimes/<rid>/native` из `deps.json`. Своё правило задают через `NativeLibrary.SetDllImportResolver` или метод `LoadUnmanagedDll` контекста.

## Подвохи

- **Две копии статических полей.** Библиотека в двух контекстах имеет два кэша и два «одиночки».
- **`AsyncLocal`, `ThreadStatic` и созданные потоки** могут держать выгружаемый контекст.
- **Встраивание** может перенести загрузку в вызывающий метод: для перехвата ошибки ставят `NoInlining`.
- **`Assembly.Location` пуст** у сборок из массива байтов и в однофайловой публикации. Путь программы — `AppContext.BaseDirectory`.
- **ReadyToRun** у сборок в выгружаемом контексте не используется: код компилирует JIT.

> ⚠️ Проверить: поведение ReadyToRun в выгружаемых контекстах описано по документации и может измениться.

## Вопросы с собеседований

<details>
<summary>Когда загружается сборка?</summary>


Когда среда впервые разрешает её тип, обычно при компиляции метода.


</details>

<details>
<summary>Чем отличаются `Load`, `LoadFrom`, `LoadFile`?</summary>


По имени через правила поиска; по пути в основной контекст; по пути в новый контекст.


</details>

<details>
<summary>Почему `[A]Order cannot be cast to [B]Order`?</summary>


Сборка загружена в два контекста, и типы разные.


</details>

<details>
<summary>Можно ли выгрузить сборку?</summary>


Только вместе с собираемым контекстом (`isCollectible: true`) и когда нет ссылок.


</details>

<details>
<summary>Как найти, что держит контекст?</summary>


Снять дамп, найти объект `LoaderAllocator` или типы плагина и вызвать `gcroot`.


</details>

<details>
<summary>Заменил ли `AssemblyLoadContext` домены приложений?</summary>


Изоляцию имён и выгрузку — да, безопасность и принудительную остановку — нет.


</details>

<details>
<summary>Пакет А требует библиотеку 1.0, пакет Б — 2.0. Что произойдёт?</summary>


NuGet выберет одну версию, 2.0, на всю программу. Если в ней убрали нужный А метод, будет `MissingMethodException`.


</details>

<details>
<summary>Зачем `deps.json`, если файлы и так в папке?</summary>


Он знает о версиях, переводах, родных библиотеках по платформам и общей среде.


</details>

<details>
<summary>Почему `catch` не поймал `FileNotFoundException`?</summary>


Ошибка случилась при компиляции этого метода, до входа в `try`.


</details>

<details>
<summary>Подходит ли контекст для запуска чужого кода?</summary>


Нет. Код работает с правами процесса.


</details>

## Чек-лист code review

- `Load` возвращает `null` для общих сборок.
- Контракт не попадает в папку плагина.
- Ссылки на объекты плагина не хранятся в статических полях.
- Есть понятная ошибка, если типов не нашлось.
- Контекст один на плагин, а не на вызов.
- Пути строятся от `AppContext.BaseDirectory`.

## Связанные материалы

- [Среда выполнения и IL](../01-runtime-and-il/overview.ru.md)
- [Типы в памяти](../03-type-system-and-layout/overview.ru.md)
- [Рефлексия и генераторы](../../../csharp/modules/20-reflection-and-source-generators/overview.ru.md)
- [Операционные системы](../../../operating-systems/overview.ru.md)

## Источники

- [Managed assembly loading algorithm](https://learn.microsoft.com/dotnet/core/dependency-loading/loading-managed)
- [Host tracing](https://github.com/dotnet/runtime/blob/main/docs/design/features/host-tracing.md)
- [Native library loading](https://learn.microsoft.com/dotnet/standard/native-interop/native-library-loading)
