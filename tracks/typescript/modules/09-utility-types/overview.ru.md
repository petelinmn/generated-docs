---
title: "Служебные типы"
lang: ru
track: typescript
kind: module
doc: overview
slug: 09-utility-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,utility-types,partial,pick,omit,record,returntype,awaited,noinfer]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Служебные типы

🌐 **Русский** · [English](overview.en.md)

> Служебные типы TypeScript: встроенные обобщённые типы `Partial`, `Pick`, `Omit`, `Record`, `ReturnType`, `Awaited` и другие, которые преобразуют существующие типы.

## Коротко

Служебные типы (utility types) — это готовые дженерики стандартной библиотеки TypeScript, которые строят новый тип из имеющегося: делают поля необязательными, выбирают подмножество ключей, вычисляют тип результата функции. Они избавляют от дублирования: вместо отдельных `UserPatch` и `UserPublic` пишут `Partial<User>` и `Omit<User, "password">`. Внутри это отображаемые и условные типы (модули 10 и 11). Предыдущий модуль — [08 · Модули и tsconfig](../08-modules-and-tsconfig/overview.ru.md).

## Ключевые идеи

- `Partial<T>`, `Required<T>`, `Readonly<T>` меняют модификаторы всех свойств (поверхностно).
- `Pick<T, K>` и `Omit<T, K>` выбирают и исключают свойства; `Omit` не проверяет ключи.
- `Record<K, V>` строит объект с заданным набором ключей.
- `Exclude`, `Extract`, `NonNullable` фильтруют объединения.
- `ReturnType`, `Parameters`, `ConstructorParameters`, `InstanceType` вычисляют типы из функций и классов.
- `Awaited<T>` снимает `Promise`; `NoInfer<T>` запрещает выводу использовать позицию.
- `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize` преобразуют строковые литералы.

## Минимальный пример

```ts
interface User { id: number; name: string; email?: string }

type Patch = Partial<User>;           // every property optional
function update(u: User, patch: Patch): User {
  return { ...u, ...patch };
}
console.log(update({ id: 1, name: "Ann" }, { name: "Anna" }));

type Full = Required<User>;           // every property required (also removes ?)
const f: Full = { id: 1, name: "A", email: "a@x" };
const ro: Readonly<User> = { id: 1, name: "A" };
console.log(f, ro);
```

```text
{ id: 1, name: 'Anna' }
{ id: 1, name: 'A', email: 'a@x' } { id: 1, name: 'A' }
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Частичное обновление объекта | `Partial<T>` |
| Публичная часть модели | `Omit<T, "secret">` или `Pick<T, K>` |
| Словарь по известным ключам | `Record<K, V>` |
| Тип результата функции | `ReturnType<typeof f>` |
| Неизменяемая конфигурация | `Readonly<T>` / `as const` |

- ❌ Не полагайтесь на `Omit` для проверки ключей: опечатка не даст ошибки.
- ❌ Не считайте `Readonly` глубоким: вложенные объекты остаются изменяемыми.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `Partial`, `Pick`, `Omit`, `Record`, `Exclude`, `ReturnType`, `Awaited` |
| [2. Продвинутая теория](advanced.ru.md) | комбинации, глубокие версии, `NoInfer`, `Omit` и объединения, гомоморфные отображения |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 09-utility-types level 5` |
| 6. Тесты | пока не создан — `/learn typescript 09-utility-types level 6` |

## Связанные материалы

- [03 · Объекты и интерфейсы](../03-objects-and-interfaces/overview.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [10 · Условные типы и infer](../10-conditional-types/overview.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)
- [type-fest (библиотека)](../../libraries/type-fest/overview.ru.md) — готовые служебные типы
