---
title: "Объекты и интерфейсы"
lang: ru
track: typescript
kind: module
doc: overview
slug: 03-objects-and-interfaces
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,interface,type-alias,structural-typing,index-signature,declaration-merging,readonly]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Объекты и интерфейсы

🌐 **Русский** · [English](overview.en.md)

> Объектные типы TypeScript: `interface` и `type`, необязательные и `readonly` поля, структурная типизация, индексные сигнатуры и слияние деклараций.

## Коротко

Большинство данных в программе — объекты, и TypeScript описывает их формой: набором свойств и их типов. Для этого есть два инструмента: `interface` и `type`. Главное свойство системы типов — **структурная типизация**: значение подходит под тип, если у него есть нужные свойства, независимо от того, как оно создано. Поэтому класс, литерал и результат функции взаимозаменяемы, пока форма совпадает. Предыдущий модуль — [02 · Базовые типы](../02-basic-types/overview.ru.md); объекты JS — [05 · Объекты и прототипы](../../../javascript/modules/05-objects-and-prototypes/overview.ru.md).

## Ключевые идеи

- `interface` и `type` описывают форму объекта; для объектов они почти взаимозаменяемы.
- `?` делает поле необязательным, `readonly` запрещает присваивание (только на уровне типов, поверхностно).
- Типизация структурная: важна форма, а не имя типа.
- Лишние свойства запрещены только в «свежем» литерале объекта (проверка избыточных свойств).
- Индексная сигнатура `[key: string]: T` описывает словари; `Record<K, V>` — её краткая запись.
- `interface` расширяется через `extends` и сливается при повторном объявлении; `type` — через `&`.
- Сигнатуры вызова и конструктора описывают функции и классы.
- Тип `keyof T` — объединение имён свойств.

## Минимальный пример

```ts
interface User {
  id: number;
  name: string;
  email?: string;            // optional
  readonly createdAt: Date;  // cannot be reassigned
}

const u: User = { id: 1, name: "Ann", createdAt: new Date(0) };
u.name = "Anna";
console.log(u.name, u.email ?? "no email", u.createdAt.getTime());
```

```text
Anna no email 0
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Описание формы объекта, публичный контракт | `interface` |
| Объединение, кортеж, примитивный псевдоним | `type` |
| Словарь с произвольными ключами | индексная сигнатура или `Record` |
| Расширение чужого типа библиотеки | `interface` (слияние деклараций) |
| Комбинация нескольких форм | `&` или `extends` |

- ❌ Не полагайтесь на `readonly` как на защиту от изменения во время выполнения.
- ❌ Не описывайте словарь интерфейсом без индексной сигнатуры.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `interface` и `type`, необязательные поля, структурная типизация, словари |
| [2. Продвинутая теория](advanced.ru.md) | слияние деклараций, `readonly`, `exactOptionalPropertyTypes`, `keyof`, `in` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 03-objects-and-interfaces level 5` |
| 6. Тесты | пока не создан — `/learn typescript 03-objects-and-interfaces level 6` |

## Связанные материалы

- [02 · Базовые типы](../02-basic-types/overview.ru.md)
- [04 · Функции](../04-functions/overview.ru.md)
- [07 · Классы](../07-classes/overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)
- [05 · Объекты и прототипы (JavaScript)](../../../javascript/modules/05-objects-and-prototypes/overview.ru.md)
- Аналог: [C#: интерфейсы, структуры и записи](../../../csharp/modules/05-interfaces-structs-records/overview.ru.md)
