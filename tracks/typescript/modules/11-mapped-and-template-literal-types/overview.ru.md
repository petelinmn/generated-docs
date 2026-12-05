---
title: "Отображаемые и шаблонные литеральные типы"
lang: ru
track: typescript
kind: module
doc: overview
slug: 11-mapped-and-template-literal-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,mapped-types,template-literal-types,keyof,typeof,indexed-access,key-remapping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Отображаемые и шаблонные литеральные типы

🌐 **Русский** · [English](overview.en.md)

> Отображаемые и шаблонные литеральные типы TypeScript: `keyof`, `typeof`, индексированный доступ, `{ [K in keyof T]: ... }` и строковые типы с шаблонами.

## Коротко

Это инструменты, которые строят новые типы из существующих. `keyof T` даёт имена свойств, `typeof x` — тип значения, `T[K]` — тип свойства. **Отображаемый тип** (mapped type) обходит ключи и создаёт новый объект: `{ [K in keyof T]: boolean }`; модификаторы `?`, `readonly` можно добавлять и снимать (`-?`, `-readonly`), а `as` переименовывает или отфильтровывает ключи. **Шаблонные литеральные типы** собирают и разбирают строки на уровне типов: `` `on${Capitalize<E>}` ``. Служебные типы ([модуль 09](../09-utility-types/overview.ru.md)) — готовые отображаемые типы. Предыдущий модуль — [10 · Условные типы и `infer`](../10-conditional-types/overview.ru.md).

## Ключевые идеи

- `keyof T` — объединение ключей, `T[K]` — индексированный доступ, `typeof x` — тип значения.
- `{ [K in keyof T]: X }` — гомоморфное отображение: сохраняет `?` и `readonly` и работает с массивами и кортежами.
- Модификаторы: `+?`, `-?`, `+readonly`, `-readonly`.
- `as` в отображении переименовывает ключ или исключает его (через `never`).
- Шаблонные типы `` `${A}-${B}` `` дают декартово произведение объединений.
- `infer` внутри шаблонов разбирает строки.
- Встроенные `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` преобразуют регистр.

## Минимальный пример

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Flags<T> = { [K in keyof T]: boolean };
interface Features { dark: string; beta: number }

type F = Flags<Features>;                  // { dark: boolean; beta: boolean }
type _1 = Expect<Equal<F, { dark: boolean; beta: boolean }>>;
const f: F = { dark: true, beta: false };
console.log(f);

type Getters<T> = { [K in keyof T]: () => T[K] };
type G = Getters<Features>;
const g: G = { dark: () => "x", beta: () => 1 };
console.log(g.beta());
```

```text
{ dark: true, beta: false }
1
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Преобразовать все поля типа | отображаемый тип |
| Переименовать или отфильтровать ключи | `as` в отображении |
| Типизировать имена событий, маршруты | шаблонные литеральные типы |
| Тип по значению-константе | `typeof` и `as const` |
| Разбор строки на типах | `infer` в шаблоне |

- ❌ Не создавайте шаблонные типы с огромным декартовым произведением: объединение быстро разрастается.
- ❌ Не заменяйте простые интерфейсы сложными отображениями: они ухудшают сообщения об ошибках.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `keyof`, `typeof`, индексированный доступ, отображаемые типы, модификаторы, шаблонные типы |
| [2. Продвинутая теория](advanced.ru.md) | `as`-переименование, разбор строк, типы маршрутов, гомоморфные отображения, взрыв объединений |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 11-mapped-and-template-literal-types level 5` |
| 6. Тесты | пока не создан — `/learn typescript 11-mapped-and-template-literal-types level 6` |

## Связанные материалы

- [09 · Служебные типы](../09-utility-types/overview.ru.md)
- [10 · Условные типы и `infer`](../10-conditional-types/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
- [type-fest (библиотека)](../../libraries/type-fest/overview.ru.md) — готовые служебные типы
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
