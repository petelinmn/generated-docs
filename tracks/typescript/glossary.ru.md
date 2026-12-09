---
title: "Словарь терминов: TypeScript"
lang: ru
track: typescript
kind: track
doc: glossary
slug: typescript
tags: [typescript, glossary]
versions: "TypeScript 7.0, Node.js 24 LTS"
status: draft
updated: 2026-12-09
---

# Словарь терминов: TypeScript

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## tsc

<!-- match: `tsc`, tsc -->

Компилятор TypeScript: проверяет типы и создаёт JavaScript. [Подробнее](modules/01-environment/basics.ru.md)

## tsconfig.json

<!-- match: tsconfig, tsconfig.json -->

Файл настроек компилятора и состава проекта. [Подробнее](modules/08-modules-and-tsconfig/basics.ru.md)

## strict

<!-- match: `strict` -->

Включает сразу набор строгих проверок, в том числе `strictNullChecks` и `noImplicitAny`. [Подробнее](modules/08-modules-and-tsconfig/basics.ru.md)

## Стирание типов

<!-- match: стирание типов, стирания типов, стираются, type erasure -->

Типы существуют только при проверке: в получившемся JavaScript их нет. [Подробнее](modules/17-type-system-internals/basics.ru.md)

## Структурная типизация

<!-- match: структурная типизация, структурной типизации, структурную типизацию, structural typing -->

Совместимость определяется формой (набором членов), а не именем типа. [Подробнее](modules/17-type-system-internals/basics.ru.md)

## Вывод типов

<!-- match: вывод типов, вывода типов, выводит тип, type inference -->

Компилятор сам определяет тип по значению и контексту. [Подробнее](modules/02-basic-types/basics.ru.md)

## any

<!-- match: `any` -->

Отключает проверку типов для значения. [Подробнее](modules/02-basic-types/basics.ru.md)

## unknown

<!-- match: `unknown` -->

«Тип неизвестен»: перед использованием значение нужно проверить. [Подробнее](modules/02-basic-types/basics.ru.md)

## never

<!-- match: `never` -->

Тип без значений: функция, не возвращающая управление, или невозможная ветка. [Подробнее](modules/05-unions-and-narrowing/basics.ru.md)

## Интерфейс

<!-- match: интерфейс, интерфейса, интерфейсы, интерфейсов, интерфейсом, `interface` -->

Именованное описание формы объекта; повторные объявления объединяются. [Подробнее](modules/03-objects-and-interfaces/basics.ru.md)

## Type alias

<!-- match: type alias, type aliases, псевдоним типа, псевдонимы типов -->

Имя для любого типа: `type Id = string | number`. [Подробнее](modules/03-objects-and-interfaces/basics.ru.md)

## Перегрузка

<!-- match: перегрузка, перегрузки, перегрузок, overload -->

Несколько объявленных сигнатур у одной функции с общей реализацией. [Подробнее](modules/04-functions/basics.ru.md)

## Объединение типов

<!-- match: union, unions, объединение типов, объединения типов -->

Значение одного из нескольких типов: `A | B`. [Подробнее](modules/05-unions-and-narrowing/basics.ru.md)

## Пересечение типов

<!-- match: intersection, пересечение типов, пересечения типов -->

Значение, удовлетворяющее всем типам сразу: `A & B`. [Подробнее](modules/05-unions-and-narrowing/basics.ru.md)

## Сужение типа

<!-- match: сужение, сужения, сужает, narrowing -->

После проверки (`typeof`, `in`, сравнение) компилятор знает более точный тип. [Подробнее](modules/05-unions-and-narrowing/basics.ru.md)

## Дискриминированное объединение

<!-- match: discriminated union, discriminated unions, размеченное объединение, размеченные объединения, дискриминированное объединение -->

Объединение объектов с общим полем-меткой, по которому их различают. [Подробнее](modules/05-unions-and-narrowing/basics.ru.md)

## Type guard

<!-- match: type guard, type guards -->

Функция вида `x is T`, сужающая тип по результату проверки. [Подробнее](modules/05-unions-and-narrowing/basics.ru.md)

## Exhaustiveness

<!-- match: exhaustiveness, exhaustive, проверка полноты, проверку полноты -->

Компилятор убеждается, что разобраны все варианты объединения. [Подробнее](modules/05-unions-and-narrowing/basics.ru.md)

## Обобщения (generics)

<!-- match: generics, generic, обобщения, обобщений, обобщённый, обобщённые -->

Типы и функции с параметрами-типами: `Array<T>`. [Подробнее](modules/06-generics/basics.ru.md)

## keyof

<!-- match: keyof -->

Объединение имён ключей типа. [Подробнее](modules/06-generics/basics.ru.md)

## Utility types

<!-- match: utility type, utility types, служебные типы, `=Partial`, `=Pick`, `=Omit`, `=Record`, `=ReturnType` -->

Встроенные преобразования типов: `Partial`, `Pick`, `Omit`, `Record` и другие. [Подробнее](modules/09-utility-types/basics.ru.md)

## Условный тип

<!-- match: условный тип, условные типы, условных типов, conditional type -->

`T extends U ? X : Y` — выбор типа по условию. [Подробнее](modules/10-conditional-types/basics.ru.md)

## infer

<!-- match: `infer` -->

Вводит в условном типе переменную, которую компилятор выводит из шаблона. [Подробнее](modules/10-conditional-types/basics.ru.md)

## Mapped type

<!-- match: mapped type, mapped types, отображаемый тип, отображаемые типы -->

Новый тип, построенный обходом ключей другого: `{ [K in keyof T]: … }`. [Подробнее](modules/11-mapped-and-template-literal-types/basics.ru.md)

## Template literal type

<!-- match: template literal type, template literal types, шаблонные литеральные типы -->

Строковый тип, собранный по шаблону из других типов. [Подробнее](modules/11-mapped-and-template-literal-types/basics.ru.md)

## Literal type

<!-- match: литеральный тип, литеральные типы, литеральных типов, literal type -->

Тип из одного конкретного значения, например `"get"`. [Подробнее](modules/02-basic-types/basics.ru.md)

## as const

<!-- match: as const -->

Фиксирует литеральные типы и делает свойства `readonly`. [Подробнее](modules/02-basic-types/basics.ru.md)

## satisfies

<!-- match: `satisfies` -->

Проверяет значение на соответствие типу, не расширяя выведенный тип. [Подробнее](modules/09-utility-types/basics.ru.md)

## Вариантность

<!-- match: вариантность, вариантности, ковариантность, контравариантность -->

Как совместимость параметра влияет на совместимость обобщённого типа или функции. [Подробнее](modules/17-type-system-internals/basics.ru.md)

## Branded type

<!-- match: branded type, branded types, брендированный тип, брендированные типы -->

Приём: добавить к типу фиктивную метку, чтобы `UserId` нельзя было спутать с `string`. [Подробнее](modules/18-type-level-programming/basics.ru.md)

## Файл объявлений

<!-- match: файл объявлений, файлы объявлений, файла объявлений, `.d.ts`, .d.ts -->

Описание типов без реализации для JavaScript-кода. [Подробнее](modules/15-declaration-files/basics.ru.md)

## DefinitelyTyped

<!-- match: DefinitelyTyped, `@types` -->

Общий репозиторий типов для библиотек, публикуемых как `@types/…`. [Подробнее](modules/15-declaration-files/basics.ru.md)

## ESM

<!-- match: ESM, ES-модули, ES-модулей -->

Стандартные модули JavaScript с `import` и `export`. [Подробнее](modules/08-modules-and-tsconfig/basics.ru.md)

## Монорепозиторий

<!-- match: монорепозиторий, монорепозитория, монорепо, monorepo -->

Несколько пакетов в одном репозитории. [Подробнее](modules/16-build-and-monorepos/basics.ru.md)

## Project references

<!-- match: project references -->

Деление проекта на части, которые `tsc --build` собирает по зависимостям и кэширует. [Подробнее](modules/16-build-and-monorepos/basics.ru.md)

## Декоратор

<!-- match: декоратор, декоратора, декораторы, декораторов, decorator -->

Функция, применяемая к классу или его члену через `@`. [Подробнее](modules/19-decorators/basics.ru.md)

## Vitest

<!-- match: Vitest, vitest -->

Быстрый тестовый фреймворк для TypeScript и JavaScript. [Подробнее](modules/14-testing-vitest/basics.ru.md)

## Zod

<!-- match: Zod -->

Библиотека схем: проверяет данные во время выполнения и выводит из схемы тип. [Подробнее](modules/13-errors-and-validation/basics.ru.md)

## Промис

<!-- match: промис, промиса, промисы, промисов, `Promise` -->

Объект будущего результата асинхронной операции. [Подробнее](modules/12-async-types/basics.ru.md)

## Замыкание

<!-- match: замыкание, замыкания, closure -->

Функция вместе с переменными окружения, где она создана.
