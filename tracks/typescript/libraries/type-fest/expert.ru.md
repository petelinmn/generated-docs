---
title: "type-fest: экспертная теория"
lang: ru
track: typescript
kind: library
doc: expert
slug: type-fest
part: 2
tags: [type-fest,utility-types,typescript,type-level,jsonify,tagged-types]
versions: "type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# type-fest: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: type-fest 6.0.3, TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Тип | Назначение | Проверено |
|---|---|---|
| `Simplify<T>` | разворачивает пересечение | да |
| `IsEqual<A, B>` | точное равенство типов | да |
| `SetOptional<T, K>`, `SetRequired<T, K>` | сделать поля необязательными или обязательными | да |
| `Except<T, K>` | убрать поля | да |
| `RequireAtLeastOne<T, K>` | хотя бы один ключ | да |
| `ValueOf<T>` | объединение значений | да |
| `PartialDeep<T>`, `ReadonlyDeep<T>` | глубокие версии | да |
| `LiteralUnion<L, B>` | литералы плюс любое значение базового типа | да |
| `Tagged<T, Tag>` | номинальный тип | да |
| `CamelCase`, `KebabCase`, `CamelCasedProperties` | преобразование регистра | да |
| `Paths<T>`, `Get<T, P>` | пути и значения по ним | да |
| `Jsonify<T>` | тип после JSON | да |
| `Merge`, `Writable`, `OverrideProperties`, `TupleToUnion`, `UnionToTuple`, `Promisable` | другие типы пакета | экспортируются; не запускались |

> ⚠️ Проверить: поведение типов, не запускавшихся здесь (`Merge`, `Writable`, `OverrideProperties`, `UnionToTuple` и остальные из 300+ экспортов), — по документации и исходникам type-fest 6.

## Внутреннее устройство

Типы построены на условных, отображаемых и шаблонных литеральных типах ([модуль 10](../../modules/10-conditional-types/overview.ru.md), [модуль 18](../../modules/18-type-level-programming/overview.ru.md)). Пакет содержит только файлы `.d.ts` в `source/`; кода во время выполнения нет.

## Подвохи

- **`import` без `type`** может создать лишнюю зависимость в выполнении; в `verbatimModuleSyntax` нужен `import type`.
- **Тип `Tagged` — это пересечение;** значение приводят `as`, проверки нет.
- **`Jsonify` не знает вашу сериализацию:** для собственного `toJSON` результат определяется его типом.
- **Сложные типы дороги для компилятора:** глубокие `PartialDeep` на больших типах замедляют проверку.
- **Минимальная версия TypeScript** растёт: у type-fest 6 в `devDependencies` собственные проверки на TypeScript 7 и 6.

> ⚠️ Проверить: минимальные поддерживаемые версии TypeScript и Node.js для type-fest 6 — в поле `engines` и README пакета.

## Компромиссы и альтернативы

- **type-fest или собственные типы:** пакет надёжнее проверен; свои типы убирают зависимость и лучше понятны команде.
- **type-fest или `ts-toolbelt`:** обе — сборники типов; сравнение не проверялось.
- **Тип или проверка схемой** (см. [zod](../zod/overview.ru.md)): тип не проверяет данные, схема проверяет и выводит тип.

## Вопросы с собеседований

<details><summary>1. Что такое type-fest и есть ли у него код в выполнении?</summary>

Коллекция служебных типов; только `.d.ts`, кода во время выполнения нет, импортируют через `import type`.

→ [основы](basics.ru.md#точечные-изменения-объектов)

</details>

<details><summary>2. Чем `SetOptional` отличается от `Partial`?</summary>

`Partial` делает необязательными все поля, `SetOptional<T, K>` — только перечисленные.

→ [основы](basics.ru.md#точечные-изменения-объектов)

</details>

<details><summary>3. Как проверить, что тип такой, как задумано?</summary>

`IsEqual<A, B>` и присваивание константы `true` или `false`: при неверном ответе не компилируется.

→ [основы](basics.ru.md#как-проверять-типы)

</details>

<details><summary>4. Что делает `Simplify`?</summary>

Разворачивает пересечение в один объект: подсказки читаются проще.

→ [основы](basics.ru.md#как-проверять-типы)

</details>

<details><summary>5. Как потребовать хотя бы одно из полей?</summary>

`RequireAtLeastOne<T, "id" | "name">`.

→ [основы](basics.ru.md#хотя-бы-одно-поле)

</details>

<details><summary>6. Зачем `LiteralUnion`?</summary>

Даёт подсказки известных литералов и принимает любую строку, чего обычное объединение не умеет.

→ [продвинутая теория](advanced.ru.md#открытые-объединения-literalunion)

</details>

<details><summary>7. Для чего `Tagged`?</summary>

Номинальные типы: идентификаторы разных сущностей несовместимы, хотя оба — строки.

→ [продвинутая теория](advanced.ru.md#номинальные-типы-tagged)

</details>

<details><summary>8. Что делают `Paths` и `Get`?</summary>

`Paths` перечисляет пути вложенного объекта, `Get` — тип значения по пути.

→ [продвинутая теория](advanced.ru.md#пути-и-значения-paths-и-get)

</details>

<details><summary>9. Что описывает `Jsonify`?</summary>

Тип после `JSON.stringify`/`JSON.parse`: `Date` становится строкой, функции исчезают.

→ [продвинутая теория](advanced.ru.md#json-jsonify)

</details>

<details><summary>10. Почему `import` лучше писать как `import type`?</summary>

Чтобы не создавать зависимость в выполнении; при `verbatimModuleSyntax` это обязательно.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>11. Когда не стоит подключать type-fest?</summary>

Когда нужен один простой тип: проще написать его самому.

→ [экспертная теория](expert.ru.md#компромиссы-и-альтернативы)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [18 · Программирование на уровне типов](../../modules/18-type-level-programming/overview.ru.md)
- [zod](../zod/overview.ru.md)

## Источники

- [type-fest: README](https://github.com/sindresorhus/type-fest)
- [type-fest: source](https://github.com/sindresorhus/type-fest/tree/main/source)
