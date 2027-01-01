---
title: "11 · Native AOT и обрезка"
lang: ru
track: dotnet-internals
kind: module
doc: overview
slug: 11-native-aot-and-trimming
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, clr, native-aot, trimming, deployment, source-generators]
versions: ".NET 11"
status: draft
updated: 2027-01-01
---

# 11 · Native AOT и обрезка

🌐 **Русский** · [English](overview.en.md)

> Обрезка выбрасывает неиспользуемый код, Native AOT ещё и переводит остаток в машинный код до запуска. Цена — всё, что программа узнаёт о типах только во время работы, должно быть известно заранее.

## Коротко

Модуль о том, когда собирать программу заранее, что при этом ломается и как читать предупреждения `IL…`.

## Ключевые идеи

- Обрезка (trimming) оставляет только код, до которого можно дойти от `Main`.
- Native AOT = обрезка + компиляция до запуска: без JIT, без IL, один файл.
- Рефлексия по имени типа после обрезки находит не всё.
- Предупреждение `IL` — обещание сбоя, а не придирка.
- Замена рефлексии — генераторы кода и явные списки.

## Минимальный пример

`app.cs`:

```csharp
Console.WriteLine("tea");
```

```bash
size() { du -sm --apparent-size $1 | cut -f1; }
dotnet publish app.cs -p:PublishAot=false --no-self-contained -o a > log.txt; echo "needs .NET: $(size a) MB, files $(ls a | wc -l)"
dotnet publish app.cs -p:PublishAot=false --self-contained -o b > log.txt; echo "with .NET inside: $(size b) MB, files $(ls b | wc -l)"
dotnet publish app.cs -p:PublishAot=false -p:PublishTrimmed=true --self-contained -o c > log.txt; echo "trimmed: $(size c) MB, files $(ls c | wc -l)"
dotnet publish app.cs -p:PublishAot=false -p:PublishTrimmed=true -p:PublishSingleFile=true --self-contained -o d > log.txt; echo "trimmed, one file: $(size d) MB, files $(ls d | grep -vc pdb)"
```

```text
needs .NET: 1 MB, files 5
with .NET inside: 84 MB, files 200
trimmed: 21 MB, files 27
trimmed, one file: 14 MB, files 1
```

Одна строка на экране и четыре способа её доставить. Последние два не требуют установленного .NET.

## Когда применять и когда нет

| Ситуация | Что выбрать |
|---|---|
| утилита командной строки, функция в облаке | Native AOT |
| сервис, который работает неделями | обычная сборка с JIT |
| WPF, Windows Forms, подключаемые модули | обычная сборка |
| нужен один файл без установки .NET | self-contained, обрезка — по возможности |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | что такое обрезка и AOT, размер, предупреждения |
| [2. Продвинутая теория](advanced.ru.md) | замена рефлексии, JSON, аннотации |
| [3. Экспертная теория](expert.ru.md) | генерация кода, охранные проверки, библиотека для AOT, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-internals 11-native-aot-and-trimming level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-internals 11-native-aot-and-trimming level 6` |

## Связанные материалы

- [JIT-компиляция](../04-jit/overview.ru.md)
- [Сборки и загрузка](../02-assembly-loading/overview.ru.md)
- [Генераторы кода](../../../roslyn/modules/07-source-generators/overview.ru.md)
- [Docker](../../../docker/overview.ru.md)
