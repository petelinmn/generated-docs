---
title: "Словарь терминов: Roslyn"
lang: ru
track: roslyn
kind: track
doc: glossary
slug: roslyn
tags: [roslyn, glossary]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# Словарь терминов: Roslyn

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Roslyn

<!-- match: Roslyn -->

Компилятор C# и Visual Basic, доступный как библиотека. [Подробнее](modules/01-compiler-pipeline/basics.ru.md)

## Compilation

<!-- match: `Compilation`, `CSharpCompilation` -->

Программа целиком: все файлы, ссылки на сборки и настройки. Неизменяема. [Подробнее](modules/01-compiler-pipeline/basics.ru.md)

## Диагностика

<!-- match: `Diagnostic`, диагностика, диагностики, диагностику, диагностик -->

Сообщение компилятора или анализатора: код, важность, место и текст. [Подробнее](modules/01-compiler-pipeline/basics.ru.md)

## Привязка

<!-- match: привязка имён, привязки имён, привязку имён -->

Этап, на котором имена в коде связываются с типами, методами и переменными. [Подробнее](modules/01-compiler-pipeline/basics.ru.md)

## Emit

<!-- match: `Emit` -->

Выпуск сборки: создание IL и отладочной информации. [Подробнее](modules/01-compiler-pipeline/basics.ru.md)

## Понижение

<!-- match: понижение, понижения, понижении -->

Внутренний этап: сложные конструкции языка переписываются через простые. [Подробнее](modules/01-compiler-pipeline/expert.ru.md)

## Синтаксическое дерево

<!-- match: `SyntaxTree`, синтаксическое дерево, синтаксического дерева, синтаксические деревья -->

Разобранный файл: вложенные конструкции языка вместе с пробелами и комментариями. [Подробнее](modules/02-syntax-trees/basics.ru.md)

## Узел

<!-- match: `SyntaxNode`, узел, узла, узлы, узлов -->

Конструкция языка в дереве: метод, вызов, выражение. [Подробнее](modules/02-syntax-trees/basics.ru.md)

## Токен

<!-- match: `SyntaxToken`, токен, токена, токены, токенов -->

Лист дерева: слово, знак или литерал. [Подробнее](modules/02-syntax-trees/basics.ru.md)

## Trivia

<!-- match: trivia, `SyntaxTrivia` -->

Пробелы, переводы строк, комментарии и директивы, прикреплённые к токенам. [Подробнее](modules/02-syntax-trees/basics.ru.md)

## SyntaxWalker

<!-- match: `CSharpSyntaxWalker`, обходчик, обходчика -->

Класс для обхода дерева: метод `Visit…` на каждый вид узла. [Подробнее](modules/02-syntax-trees/advanced.ru.md)

## Красные и зелёные узлы

<!-- match: зелёные узлы, зелёных узлов, красные узлы -->

Два слоя дерева: зелёный без позиций переиспользуется, красный добавляет родителя и место. [Подробнее](modules/02-syntax-trees/expert.ru.md)

## SyntaxRewriter

<!-- match: `CSharpSyntaxRewriter`, `SyntaxRewriter` -->

Обходчик, методы которого возвращают узел: тот же или замену. [Подробнее](modules/04-rewriting-code/basics.ru.md)

## SyntaxFactory

<!-- match: `SyntaxFactory` -->

Методы для создания узлов: по частям или разбором текста. [Подробнее](modules/04-rewriting-code/basics.ru.md)

## NormalizeWhitespace

<!-- match: `NormalizeWhitespace` -->

Расставляет стандартные пробелы в узле, заменяя прежнее оформление. [Подробнее](modules/04-rewriting-code/advanced.ru.md)

## SyntaxAnnotation

<!-- match: `SyntaxAnnotation` -->

Невидимая метка узла, которая переживает правки дерева. [Подробнее](modules/04-rewriting-code/expert.ru.md)

## Семантическая модель

<!-- match: `SemanticModel`, семантическая модель, семантической модели, семантическую модель -->

Ответы компилятора на вопросы о смысле узлов: символ, тип, преобразование. [Подробнее](modules/03-semantic-model/basics.ru.md)

## Символ

<!-- match: `ISymbol`, символ, символа, символы, символов -->

Тип, метод, свойство или переменная как сущность, общая для всех упоминаний. [Подробнее](modules/03-semantic-model/basics.ru.md)

## SymbolEqualityComparer

<!-- match: `SymbolEqualityComparer` -->

Сравнение символов по существу, а не по ссылке. [Подробнее](modules/03-semantic-model/basics.ru.md)

## IOperation

<!-- match: `IOperation`, `IInvocationOperation` -->

Описание смысла кода после привязки, одинаковое для разных записей. [Подробнее](modules/03-semantic-model/advanced.ru.md)

## OriginalDefinition

<!-- match: `OriginalDefinition` -->

Исходное объявление обобщённого типа или метода без подставленных типов. [Подробнее](modules/03-semantic-model/expert.ru.md)

## CodeFixProvider

<!-- match: `CodeFixProvider` -->

Расширение, которое предлагает готовую правку для диагностики. [Подробнее](modules/06-code-fixes/basics.ru.md)

## CodeAction

<!-- match: `CodeAction` -->

Действие в меню редактора: название и функция, создающая изменение. [Подробнее](modules/06-code-fixes/basics.ru.md)

## Workspace

<!-- match: `Workspace`, `AdhocWorkspace`, `MSBuildWorkspace` -->

Хранит решение с проектами и документами и принимает изменения. [Подробнее](modules/06-code-fixes/expert.ru.md)

## Simplifier

<!-- match: `Simplifier` -->

Сокращает полные имена и лишние скобки в помеченных узлах. [Подробнее](modules/06-code-fixes/advanced.ru.md)

## FixAllProvider

<!-- match: `FixAllProvider`, `BatchFixer` -->

Применяет исправление ко всем местам документа, проекта или решения. [Подробнее](modules/06-code-fixes/advanced.ru.md)

## equivalenceKey

<!-- match: `equivalenceKey` -->

Строка, по которой «исправить всё» узнаёт одинаковый вид правки. [Подробнее](modules/06-code-fixes/advanced.ru.md)

## Анализатор

<!-- match: `DiagnosticAnalyzer`, анализатор, анализатора, анализаторы, анализаторов -->

Расширение компилятора, которое проверяет код и сообщает диагностики. [Подробнее](modules/05-analyzers/basics.ru.md)

## DiagnosticDescriptor

<!-- match: `DiagnosticDescriptor` -->

Описание правила: код, название, текст, категория и важность. [Подробнее](modules/05-analyzers/basics.ru.md)

## .editorconfig

<!-- match: `.editorconfig` -->

Файл настроек редактора и правил анализа; действует на папку и вложенные. [Подробнее](modules/05-analyzers/basics.ru.md)

## AD0001

<!-- match: `AD0001` -->

Предупреждение компилятора об исключении внутри анализатора. [Подробнее](modules/05-analyzers/expert.ru.md)

## AdditionalFiles

<!-- match: `AdditionalFiles` -->

Файлы проекта, которые передаются анализаторам и генераторам. [Подробнее](modules/05-analyzers/advanced.ru.md)

## Инкрементальный генератор

<!-- match: `IIncrementalGenerator`, инкрементальный генератор, генератор, генератора, генераторы, генераторов -->

Расширение компилятора, которое добавляет к проекту исходный код и повторяет только изменившуюся работу. [Подробнее](modules/07-source-generators/basics.ru.md)

## ForAttributeWithMetadataName

<!-- match: `ForAttributeWithMetadataName` -->

Быстрый отбор объявлений, помеченных атрибутом с заданным полным именем. [Подробнее](modules/07-source-generators/basics.ru.md)

## CS8785

<!-- match: `CS8785` -->

Предупреждение: генератор завершился исключением и ничего не создал. [Подробнее](modules/07-source-generators/expert.ru.md)

## EmitCompilerGeneratedFiles

<!-- match: `EmitCompilerGeneratedFiles` -->

Свойство проекта: сохранять созданные файлы на диск. [Подробнее](modules/07-source-generators/basics.ru.md)

## Разметка теста

<!-- match: разметка, разметки, разметку -->

Скобки `[\|…\|]` в тексте примера, которые отмечают место ожидаемой диагностики. [Подробнее](modules/08-testing/basics.ru.md)

## Снимок

<!-- match: снимок, снимка, снимки, снимков, снимком -->

Ожидаемый результат в файле, который один раз принял человек; тест сравнивает с ним новый. [Подробнее](modules/08-testing/advanced.ru.md)

## ReferenceAssemblies

<!-- match: `ReferenceAssemblies` -->

Сборки и пакеты, с которыми компилируется пример в тесте. [Подробнее](modules/08-testing/basics.ru.md)

## TrackedSteps

<!-- match: `TrackedSteps` -->

Записанные шаги генератора с причиной выполнения каждого. [Подробнее](modules/08-testing/expert.ru.md)

## EquatableArray

<!-- match: `EquatableArray` -->

Обёртка над массивом, которая сравнивает элементы, а не ссылку; её пишут в проекте генератора сами. [Подробнее](modules/09-performance/advanced.ru.md)

## ReportAnalyzer

<!-- match: `ReportAnalyzer` -->

Свойство сборки: показать время каждого анализатора и генератора. [Подробнее](modules/09-performance/basics.ru.md)

## CompilationProvider

<!-- match: `CompilationProvider` -->

Источник данных генератора со всей компиляцией; меняется при каждой правке. [Подробнее](modules/09-performance/advanced.ru.md)

## .globalconfig

<!-- match: `.globalconfig`, `is_global`, `global_level` -->

Файл настроек правил для всего проекта; слабее `.editorconfig`, его удобно поставлять в пакете. [Подробнее](modules/10-packaging/basics.ru.md)

## CS9057

<!-- match: `CS9057` -->

Предупреждение: анализатор собран для более нового компилятора и не загружен. [Подробнее](modules/10-packaging/advanced.ru.md)

## DevelopmentDependency

<!-- match: `DevelopmentDependency` -->

Пометка пакета, который нужен только при разработке и не передаётся дальше. [Подробнее](modules/10-packaging/basics.ru.md)

## Перехватчик

<!-- match: перехватчик, перехватчика, перехватчики, перехватчиков, перехватчиком, `InterceptsLocation` -->

Метод, которым компилятор заменяет один конкретный вызов при сборке. [Подробнее](modules/11-interceptors-and-scripting/basics.ru.md)

## Scripting API

<!-- match: Scripting API, `CSharpScript` -->

Библиотека Roslyn, которая компилирует и выполняет строку C# внутри программы. [Подробнее](modules/11-interceptors-and-scripting/basics.ru.md)

## AssemblyLoadContext

<!-- match: `AssemblyLoadContext` -->

Область загрузки сборок; собираемую можно выгрузить. [Подробнее](modules/11-interceptors-and-scripting/advanced.ru.md)

## SymbolFinder

<!-- match: `SymbolFinder` -->

Поиск ссылок, реализаций и наследников символа во всём решении. [Подробнее](modules/12-tooling/basics.ru.md)

## TryApplyChanges

<!-- match: `TryApplyChanges` -->

Записывает новый снимок решения на диск; `false`, если решение успело измениться. [Подробнее](modules/12-tooling/basics.ru.md)

## Пробная сборка

<!-- match: пробная сборка, пробной сборки, пробную сборку -->

Выполнение целей MSBuild без компиляции, чтобы узнать файлы, ссылки и параметры проекта. [Подробнее](modules/12-tooling/expert.ru.md)
