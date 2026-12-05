---
title: "Программирование на уровне типов"
lang: ru
track: typescript
kind: module
doc: overview
slug: 18-type-level-programming
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,type-level-programming,recursive-types,tuple-types,template-literal-types,builder-pattern,branded-types,union-to-intersection]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Программирование на уровне типов

🌐 **Русский** · [English](overview.en.md)

> Программирование на уровне типов в TypeScript: рекурсивные типы, манипуляции кортежами и строками, типобезопасные API, brand-типы и пределы рекурсии.

## Коротко

Система типов TypeScript — маленький функциональный язык: условные типы (`extends ? :`) — это `if`, `infer` — сопоставление с образцом, рекурсия — цикл, кортежи — списки, объединения — множества. Из них собирают типы, которые разбирают строки (`Split`, `CamelCase`), вычисляют пути объектов (`Paths<T>`), задают аргументы функций по данным (`emit("open", payload)`) или накапливают знания по шагам (builder). Мощь имеет цену: сложные типы замедляют компиляцию, плохо читаются в сообщениях об ошибках и упираются в предел рекурсии (около 1000 шагов для хвостовой рекурсии). Основа — модули [10](../10-conditional-types/overview.ru.md) и [11](../11-mapped-and-template-literal-types/overview.ru.md). Предыдущий модуль — [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md), следующий — [19 · Декораторы](../19-decorators/overview.ru.md).

## Ключевые идеи

- Условный тип — `if`, `infer` — сопоставление, рекурсивный тип — цикл; кортежи служат списками.
- Арифметику строят на длине кортежей (`BuildTuple<N>["length"]`).
- Строки разбирают шаблонными типами с `infer`: `Split`, `Join`, `CamelCase`.
- `Paths<T>` и `Get<T, P>` делают доступ по пути типобезопасным.
- Builder накапливает тип пересечением на каждом шаге.
- Условный тип в rest-параметре меняет сигнатуру в зависимости от данных.
- Бренды (`T & { [brand]: B }`) отличают одинаковые по форме значения.
- Рекурсия ограничена: хвостовая — около 1000, прочая — меньше (ошибка TS2589).

## Минимальный пример

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Paths<T> = T extends object
  ? { [K in keyof T & string]: T[K] extends object ? K | `${K}.${Paths<T[K]>}` : K }[keyof T & string]
  : never;
type Get<T, P extends string> = P extends `${infer H}.${infer R}`
  ? H extends keyof T ? Get<T[H], R> : never
  : P extends keyof T ? T[P] : never;

type Cfg = { db: { host: string; port: number }; name: string };
type _1 = Expect<Equal<Paths<Cfg>, "db" | "db.host" | "db.port" | "name">>;
type _2 = Expect<Equal<Get<Cfg, "db.port">, number>>;

function get<T, P extends Paths<T>>(o: T, p: P): Get<T, P & string> {
  return p.split(".").reduce<any>((acc, k) => acc[k], o);
}

const cfg: Cfg = { db: { host: "h", port: 5432 }, name: "n" };
const port = get(cfg, "db.port");
type _3 = Expect<Equal<typeof port, number>>;
console.log(port);
```

```text
5432
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Типобезопасный доступ по строковому пути | `Paths<T>` и `Get<T, P>` |
| События с разной нагрузкой | карта событий + условный rest-параметр |
| Пошаговое накопление типа | builder с пересечением |
| Не перепутать единицы измерения | brand |
| Разобрать строку (маршрут, имя) | шаблонные типы с `infer` |

- ❌ Не заменяйте типами то, что проще проверить во время выполнения.
- ❌ Не строите глубокие рекурсивные типы без нужды: они замедляют компиляцию (см. модуль 20).

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | кортежи как списки, арифметика, разбор строк, рекурсивные отображения |
| [2. Продвинутая теория](advanced.ru.md) | `Paths`/`Get`, builder, типизированные события, `UnionToIntersection`, бренды, пределы рекурсии |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 18-type-level-programming level 5` |
| 6. Тесты | пока не создан — `/learn typescript 18-type-level-programming level 6` |

## Связанные материалы

- [10 · Условные типы и `infer`](../10-conditional-types/overview.ru.md)
- [11 · Отображаемые и шаблонные литеральные типы](../11-mapped-and-template-literal-types/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)
- [19 · Декораторы](../19-decorators/overview.ru.md)
- [Производительность компилятора](../20-compiler-performance/overview.ru.md) — замеры, incremental, isolatedDeclarations
- [type-fest (библиотека)](../../libraries/type-fest/overview.ru.md) — готовые служебные типы
