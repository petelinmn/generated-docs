---
title: "03 · Типы в памяти"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 03-type-system-and-layout
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, clr, memory-layout, boxing, type-system]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 03 · Типы в памяти

🌐 **Русский** · [English](overview.en.md)

> У каждого объекта в куче есть две служебные части и поля. Зная их размер, можно заранее сказать, сколько памяти займёт миллион заказов и почему массив структур обходится быстрее массива объектов.

## Коротко

Модуль о раскладке объектов, структур, строк и массивов в памяти, об упаковке и о том, как посчитать размер без догадок.

## Ключевые идеи

- Объект = заголовок (8 байт) + указатель на тип (8 байт) + поля; на x64 — не меньше 24 байт.
- Структура не имеет служебных частей: она лежит там, где объявлена.
- Поля выравниваются, и между ними появляются пустоты.
- Упаковка — копия структуры в новом объекте кучи.
- Ссылка занимает 8 байт и ведёт в другое место памяти; за каждым переходом процессор ждёт.

## Минимальный пример

`app.cs`:

```csharp
#:property NoWarn=CS0649

Show("warm-up", () => new object());
Show("new object()", () => new object());
Show("class with int", () => new WithInt());
Show("class with int and long", () => new WithIntAndLong());
Show("string \"tea\"", () => new string('t', 3));
Show("byte[0]", () => new byte[0]);
Show("byte[1]", () => new byte[1]);
Show("int[10]", () => new int[10]);
Show("string[10]", () => new string[10]);
Show("boxed int", () => (object)Environment.TickCount);

static void Show(string title, Func<object> create)
{
    create();                                   // the first call may allocate more
    long before = GC.GetAllocatedBytesForCurrentThread();
    object item = create();
    Console.WriteLine($"{title,-25} {GC.GetAllocatedBytesForCurrentThread() - before} bytes");
    GC.KeepAlive(item);
}

class WithInt { public int A; }
class WithIntAndLong { public int A; public long B; }
```

```text
warm-up                   1488 bytes
new object()              24 bytes
class with int            24 bytes
class with int and long   32 bytes
string "tea"              32 bytes
byte[0]                   24 bytes
byte[1]                   32 bytes
int[10]                   64 bytes
string[10]                104 bytes
boxed int                 24 bytes
```

Пустой объект занимает столько же, сколько объект с одним `int`. Один байт в массиве стоит 32.

## Когда применять и когда нет

| Ситуация | Что даёт знание раскладки |
|---|---|
| миллионы мелких объектов | экономия памяти в разы |
| горячий цикл по массиву | меньше ожиданий памяти |
| обмен с библиотекой на C | обязательное условие |
| обычный класс формы или запроса | ничего: пишите понятно |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | из чего состоит объект, сколько он занимает, упаковка |
| [2. Продвинутая теория](advanced.ru.md) | порядок полей, массивы структур, `InlineArray`, статические поля |
| [3. Экспертная теория](expert.ru.md) | заголовок и указатель на тип, общий код обобщений, справочник, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 03-type-system-and-layout level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 03-type-system-and-layout level 6` |

## Связанные материалы

- [Загрузка сборок](../02-assembly-loading/overview.ru.md)
- [JIT-компиляция](../04-jit/overview.ru.md)
- [Память и сборщик мусора](../../../csharp/modules/12-memory-and-gc/overview.ru.md)
- [Взаимодействие и unsafe](../../../csharp/modules/20a-interop-and-unsafe/overview.ru.md)
- [Архитектура компьютера](../../../computer-architecture/overview.ru.md)
