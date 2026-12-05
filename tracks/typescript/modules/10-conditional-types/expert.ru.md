---
title: "Условные типы и infer: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 10-conditional-types
part: 2
tags: [typescript,conditional-types,infer,distribution,never,template-literal-types]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Условные типы и infer: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `T extends U ? X : Y` | условный тип | `extends` — проверка присваиваемости |
| `infer R` | вывод переменной типа | только в ветке `extends` |
| `infer R extends C` | вывод с ограничением | TS 4.7+ |
| `[T] extends [U]` | без распределения | проверка объединения целиком |
| `T extends U ? never : T` | фильтрация | основа `Exclude` |
| `T extends \`${infer A}x${infer B}\`` | разбор строк | шаблонные литеральные типы |
| `T extends readonly (infer E)[]` | элемент массива | |
| `T extends (...a: infer A) => infer R` | параметры и результат | |
| `T extends Promise<infer U>` | значение промиса | |
| `never` | пустой результат | исчезает из объединения |

## Внутреннее устройство

Условный тип вычисляется «отложенно», пока параметры не известны: для `T extends U ? X : Y` с неразрешённым `T` компилятор хранит сам условный тип и считает его совместимым только с идентичным. Когда параметр подставлен, проверка выполняется как присваиваемость `T` к `U` (для распределяющего случая — для каждого члена объединения). `infer` создаёт переменные вывода, кандидаты для которых собираются из совпадающей структуры; для нескольких вхождений в ковариантных позициях кандидаты объединяются, в контравариантных — пересекаются. Глубина вычисления ограничена (для хвостовой рекурсии — до 1000 шагов, см. примечания к выпуску TypeScript 4.5), а при превышении возникает ошибка «Type instantiation is excessively deep».

> ⚠️ Проверить: точное значение предела для обычной (нехвостовой) рекурсии зависит от версии компилятора и здесь не проверялось.

## Подвохи

- **`never` распределяется в `never`:**

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type IsNever<T> = T extends never ? true : false;
type R = IsNever<never>;                    // never: distribution over an empty union
type _1 = Expect<Equal<R, never>>;

type IsNever2<T> = [T] extends [never] ? true : false;
type _2 = Expect<Equal<IsNever2<never>, true>>;
type _3 = Expect<Equal<IsNever2<string>, false>>;
console.log("ok");
```

```text
ok
```

- **`any` даёт обе ветки:**

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type X = string extends any ? 1 : 2;
type Y<T> = T extends string ? "s" : "n";
type _1 = Expect<Equal<Y<any>, "s" | "n">>;       // any produces both branches
type _2 = Expect<Equal<Y<unknown>, "n">>;
console.log("ok");
```

```text
ok
```

- **`boolean` — это `true | false`:**

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type Y<T> = T extends true ? "t" : "f";
type _1 = Expect<Equal<Y<boolean>, "t" | "f">>;      // boolean is true | false: distributes
console.log("ok");
```

```text
ok
```

- **Условный тип в теле функции не сужается:** нужен `as` или перегрузки (см. продвинутую теорию).
- **`ReturnType` от перегруженной функции** берёт последнюю перегрузку:

```ts
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
declare function f(x: string): number;
declare function f(x: number): string;
type R = ReturnType<typeof f>;
type _1 = Expect<Equal<R, string>>;          // the last overload wins
console.log("ok");
```

```text
ok
```

- **Распределение только для «голого» параметра:** `T[] extends U[]` или `[T] extends [U]` не распределяются.
- **Рекурсия** без хвостового вызова быстро упирается в предел глубины.

## Компромиссы и альтернативы

- **Условный тип или перегрузки:** перегрузки проще читать и реализовывать; условный тип — когда связь «вход — выход» нужна внутри других типов.
- **Условные типы или отображаемые:** для преобразования полей чаще достаточно отображаемых типов.
- **Сложность и скорость:** тяжёлые условные типы замедляют проверку и портят сообщения об ошибках — измеряйте (см. модуль 20).

## Вопросы с собеседований

<details><summary>1. Что такое условный тип?</summary>

Тип вида `T extends U ? X : Y`: выбирает `X`, если `T` присваивается `U`, иначе `Y`.

→ [основы](basics.ru.md#условный-тип)

</details>

<details><summary>2. Что такое распределение (distribution)?</summary>

Если проверяемый тип — «голый» параметр типа, условный тип применяется к каждому члену объединения отдельно, а результаты объединяются.

→ [основы](basics.ru.md#распределение-по-объединению)

</details>

<details><summary>3. Как отключить распределение?</summary>

Обернуть обе стороны в кортеж: `[T] extends [U]`.

→ [основы](basics.ru.md#распределение-по-объединению)

</details>

<details><summary>4. Что делает `infer`?</summary>

Объявляет переменную типа внутри условия: компилятор выводит её из совпавшей структуры (`T extends Promise<infer U>`).

→ [основы](basics.ru.md#вывод-типов-infer)

</details>

<details><summary>5. Почему `IsNever<never>` через `T extends never ? true : false` даёт `never`?</summary>

`never` — пустое объединение: распределение по нему не выполняет ни одной ветки. Нужно `[T] extends [never]`.

→ [основы](basics.ru.md#значение-never-и-boolean)

</details>

<details><summary>6. Чему равен `Y<boolean>` для `T extends true ? "t" : "f"`?</summary>

`"t" | "f"`: `boolean` — это `true | false`, он распределяется.

→ [основы](basics.ru.md#значение-never-и-boolean)

</details>

<details><summary>7. Почему нельзя вернуть значение из функции с условным типом результата без `as`?</summary>

Внутри тела условный тип не разрешён: компилятор не знает ветку и не сужает по `instanceof`/`typeof`; используют приведение или перегрузки.

→ [продвинутая теория](advanced.ru.md#условные-типы-в-сигнатурах-функций)

</details>

<details><summary>8. Что даёт `infer X extends number`?</summary>

Ограничивает выводимый тип (TS 4.7+): если вывод не подходит под ограничение, ветка не выбирается; на нём строят разбор чисел из строк.

→ [продвинутая теория](advanced.ru.md#infer-с-ограничением-и-в-шаблонах)

</details>

<details><summary>9. Что получится при нескольких `infer X` в разных позициях?</summary>

В ковариантных позициях — объединение кандидатов, в контравариантных — пересечение.

→ [продвинутая теория](advanced.ru.md#несколько-infer-одной-переменной)

</details>

<details><summary>10. Как реализованы `Exclude` и `Extract`?</summary>

`T extends U ? never : T` и `T extends U ? T : never`: распределение по объединению отфильтровывает члены.

→ [продвинутая теория](advanced.ru.md#служебные-типы-на-основе-условных)

</details>

<details><summary>11. Чему равен `Y<any>` для `T extends string ? "s" : "n"`?</summary>

Объединению обеих веток `"s" | "n"`.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>12. Какое ограничение у рекурсивных условных типов?</summary>

Предел глубины вычисления; хвостовая рекурсия (с TS 4.5) допускает до ~1000 шагов, иначе возникает «excessively deep».

→ [экспертная теория](expert.ru.md#внутреннее-устройство)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)

## Источники

- [TypeScript Handbook: Conditional Types](https://www.typescriptlang.org/docs/handbook/2/conditional-types.html)
- [TypeScript 4.5: Tail-Recursion Elimination on Conditional Types](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-4-5.html#tail-recursion-elimination-on-conditional-types)
- [TypeScript Wiki: Performance](https://github.com/microsoft/TypeScript/wiki/Performance)
