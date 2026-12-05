---
title: "Условные типы и infer"
lang: ru
track: typescript
kind: module
doc: overview
slug: 10-conditional-types
part: 2
levels: [1, 2, 3, 4]
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Условные типы и infer

🌐 **Русский** · [English](overview.en.md)

> Условные типы TypeScript: `T extends U ? X : Y`, распределение по объединениям и вывод типов с помощью `infer`.

## Коротко

Условный тип — это «если-то-иначе» на уровне типов: `T extends U ? X : Y` выбирает `X`, если `T` подходит под `U`, иначе `Y`. Вместе с `infer` он позволяет «вытащить» часть типа — элемент массива, результат функции, значение промиса. Если параметр `T` не обёрнут, условный тип *распределяется* по объединению: `ToArray<string | number>` даёт `string[] | number[]`. На условных типах построены `Exclude`, `Extract`, `ReturnType`, `Awaited` и другие служебные типы ([модуль 09](../09-utility-types/overview.ru.md)). Предыдущий модуль — [09 · Служебные типы](../09-utility-types/overview.ru.md).

## Ключевые идеи

- `T extends U ? X : Y` проверяет совместимость и выбирает ветку.
- Для «голого» параметра типа условный тип распределяется по членам объединения.
- `infer R` объявляет переменную типа, которую вычисляет компилятор.
- `never` — пустое объединение: распределение по нему даёт `never`.
- Чтобы отключить распределение, оборачивают в кортеж: `[T] extends [U]`.
- Внутри дженерик-функции условный тип остаётся «отложенным», и вернуть значение без приведения нельзя.
- `infer X extends Y` (TS 4.7+) добавляет ограничение к выводимому типу.

## Минимальный пример

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsString<T> = T extends string ? "yes" : "no";

type A = IsString<string>;          // "yes"
type B = IsString<number>;          // "no"
type C = IsString<"literal">;       // "yes": a literal extends string
type _1 = Expect<Equal<A, "yes">>;
type _2 = Expect<Equal<B, "no">>;
type _3 = Expect<Equal<C, "yes">>;

const a: A = "yes";
console.log(a);
```

```text
yes
```

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Тип результата зависит от типа аргумента | условный тип |
| Извлечь часть типа | `infer` |
| Отфильтровать объединение | `Exclude`/`Extract` или свой условный тип |
| Простое преобразование полей | отображаемый тип (модуль 11) |
| Реализация функции зависит от типа | перегрузки (условный тип внутри тела не сужается) |

- ❌ Не пишите глубоко вложенные условные типы без необходимости: они дороги для компилятора.
- ❌ Не ожидайте, что условный тип в возвращаемом значении сузится внутри функции.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `T extends U ? X : Y`, распределение, `infer`, `never` и `boolean` |
| [2. Продвинутая теория](advanced.ru.md) | условные типы в функциях, фильтрация ключей, `infer extends`, несколько `infer` |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 10-conditional-types level 5` |
| 6. Тесты | пока не создан — `/learn typescript 10-conditional-types level 6` |

## Связанные материалы

- [05 · Объединения и сужение типов](../05-unions-and-narrowing/overview.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [09 · Служебные типы](../09-utility-types/overview.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
