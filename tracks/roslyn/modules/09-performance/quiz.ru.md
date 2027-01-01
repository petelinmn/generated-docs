---
title: "Квиз: 09 · Производительность"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 09-performance
part: 3
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 09 · Производительность

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Когда запускается генератор в редакторе?

- A) раз в день
- B) при правках кода
- C) только при сборке
- D) при запуске программы

<details>
<summary>Ответ</summary>

**B.** Поэтому важна цена повторного запуска. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Какая модель позволяет пропустить работу?

- A) `ClassDeclarationSyntax`
- B) `INamedTypeSymbol`
- C) `record` из строк
- D) `Compilation`

<details>
<summary>Ответ</summary>

**C.** Она равна прежней по содержимому. → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 `record Model(ImmutableArray<string> Names)` создан дважды из одинаковых имён. Равны ли значения?

<details>
<summary>Ответ</summary>

Нет: массив сравнивается по ссылке. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 С чего начать, если сборка замедлилась после подключения правил?

- A) переписать правила
- B) посмотреть `ReportAnalyzer`
- C) отключить всё
- D) купить процессор

<details>
<summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Генератор подписан на `CompilationProvider`. В чём беда?

<details>
<summary>Ответ</summary>

Компиляция новая после каждой правки, и все файлы пишутся заново. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Для каких узлов повторяется `transform` после правки одного файла?

- A) только из этого файла
- B) для всех отобранных
- C) ни для каких
- D) для всех узлов программы

<details>
<summary>Ответ</summary>

**B.** Смысл мог измениться из-за другого файла. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 Какая проверка должна быть первой?

- A) `GetSymbolInfo`
- B) `ToDisplayString()`
- C) имя метода в узле
- D) `GetTypeByMetadataName`

<details>
<summary>Ответ</summary>

**C.** Она самая дешёвая и отсеивает почти всё. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Нужно имя сборки. Как взять его, не ломая кэш?

<details>
<summary>Ответ</summary>

`CompilationProvider.Select((compilation, _) => compilation.AssemblyName)`: строка равна прежней, и дальше работа останавливается. → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Почему `Location` не кладут в модель кода?

- A) он большой
- B) меняется при сдвиге строк и держит дерево
- C) не сериализуется
- D) запрещено компилятором

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 В статическом словаре хранятся символы. Что произойдёт в редакторе?

<details>
<summary>Ответ</summary>

Память растёт: каждая запись держит свою компиляцию до закрытия редактора. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 Что мерить в бенчмарке инкрементального генератора?

- A) первый запуск
- B) повторный запуск после правки
- C) `Initialize`
- D) размер сборки

<details>
<summary>Ответ</summary>

**B.** Именно он происходит при наборе. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 `driver.RunGenerators(compilation);` вызывается в цикле без присваивания. Что не так?

<details>
<summary>Ответ</summary>

Драйвер неизменяем: новый, с кэшем, потерян. Каждый проход начинается с прежнего состояния. → [Экспертная теория](expert.ru.md)

</details>
