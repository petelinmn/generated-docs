---
title: "Декораторы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Декораторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15 (через tsx). Никаких флагов компилятора для стандартных декораторов не нужно.

## Декоратор метода

Декоратор метода — функция с двумя аргументами: исходный метод и контекст. Она возвращает новую функцию, которая заменит метод. Здесь декоратор журналирует вызов и результат:

```ts
function logged<This, Args extends unknown[], R>(
  target: (this: This, ...args: Args) => R,
  context: ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>,
) {
  const name = String(context.name);
  return function (this: This, ...args: Args): R {
    console.log(`call ${name}(${args.join(", ")})`);
    const result = target.call(this, ...args);
    console.log(`result ${String(result)}`);
    return result;
  };
}

class Calc {
  @logged
  add(a: number, b: number): number {
    return a + b;
  }
}
console.log(new Calc().add(1, 2));
```

```text
call add(1, 2)
result 3
3
```

Типовые параметры `This`, `Args`, `R` сохраняют сигнатуру метода: декорированный `add` остаётся функцией `(a: number, b: number) => number`.

## Декоратор класса

Декоратор класса получает конструктор и может вернуть его же или новый класс. Здесь он запечатывает прототип (`Object.seal`):

```ts
function sealed<T extends new (...args: any[]) => object>(target: T, context: ClassDecoratorContext<T>) {
  console.log("decorating", String(context.name));
  Object.seal(target.prototype);
  return target;
}

@sealed
class P {
  x = 1;
}
console.log(Object.isSealed(P.prototype));
```

```text
decorating P
true
```

## Что получает декоратор: контекст

Второй аргумент описывает место применения: `kind` (`class`, `method`, `getter`, `field`, `accessor`), имя, признаки `static` и `private`. Вывод показывает, что получает декоратор на разных элементах (у класса поля `static` и `private` нет), и порядок применения: сначала методы, геттеры и аксессоры, затем поля (статические раньше экземплярных), последним — класс:

```ts
function show(_value: unknown, context: { kind: string; name: string | symbol | undefined; static?: boolean; private?: boolean }) {
  console.log(context.kind, String(context.name), "static:", context.static ?? "-", "private:", context.private ?? "-");
}

@show
class K {
  @show field = 1;
  @show static counter = 0;
  @show method() {}
  @show get value() { return 1; }
  @show accessor auto = 2;
  @show #secret() {}
}
```

```text
method method static: false private: false
getter value static: false private: false
accessor auto static: false private: false
method #secret static: false private: true
field counter static: true private: false
field field static: false private: false
class K static: - private: -
```

## Где декоратор неприменим

Контекст определяет, к чему декоратор можно прикрепить: метод-декоратор нельзя повесить на поле.

```ts
function onlyMethods(_t: unknown, _c: ClassMethodDecoratorContext) {}

class P {
  @onlyMethods field = 1;
}
```

```text
snippet.ts(4,4): error TS1240: Unable to resolve signature of property decorator when called as an expression.
  Argument of type 'ClassFieldDecoratorContext<P, number> & { name: "field"; private: false; static: false; }' is not assignable to parameter of type 'ClassMethodDecoratorContext<unknown, (this: unknown, ...args: any) => any>'.
    Types of property 'kind' are incompatible.
      Type '"field"' is not assignable to type '"method"'.
```

Стандартные декораторы не работают с параметрами методов:

```ts
function p(_t: unknown, _c: ClassMethodDecoratorContext) {}

class P {
  m(@p x: number) {}
}
```

```text
snippet.ts(4,5): error TS1206: Decorators are not valid here.
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [07 · Классы](../07-classes/overview.ru.md)

## Источники

- [TypeScript 5.0: Decorators](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#decorators)
- [TypeScript Handbook: Decorators](https://www.typescriptlang.org/docs/handbook/decorators.html)
- [TC39: Decorators proposal](https://github.com/tc39/proposal-decorators)
