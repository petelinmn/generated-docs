---
title: "Квиз: 07 · Инкрементальные генераторы"
lang: ru
track: roslyn
kind: module
doc: quiz
slug: 07-source-generators
part: 2
tags: [roslyn, source-generators, incremental-generators, code-generation, csharp]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Квиз: 07 · Инкрементальные генераторы

🌐 **Русский** · [English](quiz.en.md)

> Сначала ответьте сами, потом откройте ответ. 🟢 базовая · 🟡 продвинутая · 🔴 экспертная.

## 1. 🟢 Что генератор может сделать с вашим классом?

- A) переписать метод
- B) удалить поле
- C) дополнить `partial`-класс новым файлом
- D) переименовать

<details>
<summary>Ответ</summary>

**C.** Существующий код неизменяем для генератора. → [Базовая теория](basics.ru.md)

</details>

## 2. 🟢 Когда выполняется генератор?

- A) при запуске программы
- B) при компиляции, в том числе в редакторе
- C) при установке пакета
- D) раз в сутки

<details>
<summary>Ответ</summary>

**B.** → [Базовая теория](basics.ru.md)

</details>

## 3. 🟢 Зачем превращать символ в простую модель?

<details>
<summary>Ответ</summary>

Модель сравнивается по содержимому: если она прежняя, файл не создаётся заново. → [Базовая теория](basics.ru.md)

</details>

## 4. 🟢 Как увидеть созданный файл на диске?

- A) он всегда в `bin`
- B) `EmitCompilerGeneratedFiles`
- C) никак
- D) `dotnet format`

<details>
<summary>Ответ</summary>

**B.** Файл окажется в `obj/…/generated`. → [Базовая теория](basics.ru.md)

</details>

## 5. 🟢 Какая задача для генератора лишняя?

- A) сравнение по значению для `record`
- B) преобразование 40 типов
- C) регистрация обработчиков
- D) сериализация для Native AOT

<details>
<summary>Ответ</summary>

**A.** Это уже делает язык. → [Базовая теория](basics.ru.md)

</details>

## 6. 🟡 Какой источник запускает работу при каждой правке?

- A) `ForAttributeWithMetadataName` с моделью-`record`
- B) `CompilationProvider`
- C) `AdditionalTextsProvider`
- D) `ParseOptionsProvider`

<details>
<summary>Ответ</summary>

**B.** Компиляция новая после любой правки. → [Продвинутая теория](advanced.ru.md)

</details>

## 7. 🟡 В тексте из файла есть кавычка, и созданный код не компилируется. Что забыли?

<details>
<summary>Ответ</summary>

`SymbolDisplay.FormatLiteral(text, quote: true)`. → [Продвинутая теория](advanced.ru.md)

</details>

## 8. 🟡 Зачем `Collect`?

- A) освободить память
- B) получить все значения одним массивом для общего файла
- C) отсортировать
- D) удалить повторы

<details>
<summary>Ответ</summary>

**B.** → [Продвинутая теория](advanced.ru.md)

</details>

## 9. 🟡 Как сообщить пользователю об ошибке в атрибуте?

- A) бросить исключение
- B) `ReportDiagnostic` или отдельный анализатор
- C) записать в консоль
- D) создать пустой файл

<details>
<summary>Ответ</summary>

**B.** Исключение отключит генератор целиком. → [Продвинутая теория](advanced.ru.md)

</details>

## 10. 🔴 После правки генератора десятки ошибок «тип не найден». Что искать первым?

<details>
<summary>Ответ</summary>

Предупреждение `CS8785`: генератор упал и не создал ничего. → [Экспертная теория](expert.ru.md)

</details>

## 11. 🔴 В перечислении `New = 1, Created = 1`. Что будет с `switch` по именам?

- A) обе ветки сработают
- B) ошибка компиляции: вторая недостижима
- C) предупреждение
- D) ничего

<details>
<summary>Ответ</summary>

**B.** Имена обозначают одно значение. → [Экспертная теория](expert.ru.md)

</details>

## 12. 🔴 Ваш генератор создаёт класс с `[JsonSerializable]`. Сработает ли генератор `System.Text.Json`?

<details>
<summary>Ответ</summary>

Нет: генераторы получают исходный код без результатов друг друга. → [Экспертная теория](expert.ru.md)

</details>
