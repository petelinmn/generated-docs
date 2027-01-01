---
title: "Квиз: 01 · Компилятор как библиотека"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 01-compiler-pipeline
part: 1
tags: [roslyn, compiler, compilation, diagnostics, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 01 · Компилятор как библиотека

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Какой этап найдёт пропущенную точку с запятой?

- A) разбор
- B) привязка
- C) выпуск
- D) запуск программы

<details>
<summary>Ответ</summary>

**A.** Это грамматика, знать типы не нужно. До остальных этапов дело не доходит. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 `int count = "two";` Что вернёт `tree.GetDiagnostics()`?

- A) `CS0029`
- B) ничего
- C) исключение
- D) предупреждение

<details>
<summary>Ответ</summary>

**B.** Грамматика соблюдена, а типы дерево не проверяет. `CS0029` даст компиляция. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем `Compilation` нужны ссылки на сборки?

- A) для скорости
- B) там описаны типы, даже `int`
- C) чтобы запустить программу
- D) для форматирования

<details>
<summary>Ответ</summary>

**B.** Без них появится `CS0518`. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Что проверить перед загрузкой сборки из потока?

- A) размер файла
- B) `result.Success`
- C) версию .NET
- D) имя класса

<details>
<summary>Ответ</summary>

**B.** При ошибке сборки поток пуст. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Какая задача не требует Roslyn?

- A) запретить `double` для цен
- B) найти файлы со словом `TODO`
- C) заменить один из перегруженных методов
- D) создать DTO по атрибуту

<details>
<summary>Ответ</summary>

**B.** Хватит поиска по тексту. Остальным нужны типы. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 `compilation.AddSyntaxTrees(tree);` — и файл не виден. Почему?

<details>
<summary>Ответ</summary>

Метод вернул новую компиляцию, а прежняя не изменилась. Нужно `compilation = compilation.AddSyntaxTrees(tree)`. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Где задаются символы для `#if`?

- A) `CSharpCompilationOptions`
- B) `CSharpParseOptions`
- C) `EmitOptions`
- D) в ссылках

<details>
<summary>Ответ</summary>

**B.** От них зависит сам разбор текста. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Инструмент показывает `CS8632` там, где `dotnet build` молчит. Причина?

- A) старый SDK
- B) не включена проверка `null` в настройках компиляции
- C) нет ссылок
- D) ошибка Roslyn

<details>
<summary>Ответ</summary>

**B.** Настройки проекта не перенесены: `nullableContextOptions` по умолчанию выключен. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему в тесте сравнивают `Id` диагностики, а не текст?

<details>
<summary>Ответ</summary>

Текст зависит от языка системы и версии пакета, `Id` постоянен. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 Две компиляции одного текста дали разные байты. Что включить?

- A) `metadataOnly`
- B) `deterministic`
- C) `Release`
- D) `checked`

<details>
<summary>Ответ</summary>

**B.** Иначе в файл попадают случайный идентификатор и время. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Откуда в сборке класс `<Prices>d__0`?

<details>
<summary>Ответ</summary>

Это конечный автомат, в который на этапе понижения превращён метод с `yield return`. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Сервис часами компилирует правила, память растёт. Что проверить?

<details>
<summary>Ответ</summary>

Куда загружаются сборки: контекст по умолчанию их не выгружает, нужен `AssemblyLoadContext` с `isCollectible: true` и `Unload()`. И не создаются ли ссылки заново на каждую компиляцию. → [Экспертная теория](expert.ru.md)

</details>
