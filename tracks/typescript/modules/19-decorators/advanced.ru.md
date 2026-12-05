---
title: "Декораторы: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Декораторы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Декоратор поля

Декоратор поля получает `undefined` вместо значения и может вернуть функцию-инициализатор: она принимает начальное значение и возвращает итоговое:

```ts
function defaultValue<T>(value: T) {
  return function (_: undefined, context: ClassFieldDecoratorContext) {
    return function (this: unknown, initial: T | undefined): T {
      return initial ?? value;
    };
  };
}

class Cfg {
  @defaultValue(8080) port!: number;
  @defaultValue("localhost") host!: string;
}
const c = new Cfg();
console.log(c.host, c.port);
```

```text
localhost 8080
```

## accessor и автоаксессоры

Ключевое слово `accessor` создаёт для поля пару геттер/сеттер с приватным хранилищем. Декоратор получает `get` и `set` и может вернуть собственные, перехватив чтение и запись:

```ts
function tracked<This, V>(
  target: ClassAccessorDecoratorTarget<This, V>,
  context: ClassAccessorDecoratorContext<This, V>,
): ClassAccessorDecoratorResult<This, V> {
  return {
    get(this: This) {
      return target.get.call(this);
    },
    set(this: This, value: V) {
      console.log(`set ${String(context.name)} =`, value);
      target.set.call(this, value);
    },
  };
}

class Store {
  @tracked accessor count = 0;
}
const s = new Store();
s.count = 5;
console.log(s.count);
```

```text
set count = 5
5
```

## addInitializer: код при создании экземпляра

`context.addInitializer` регистрирует функцию, которая выполняется при создании каждого экземпляра. Классический пример — привязка метода к `this`, чтобы его можно было передавать как колбэк:

```ts
function bound<This extends object>(_: unknown, context: ClassMethodDecoratorContext<This>) {
  context.addInitializer(function (this: This) {
    (this as any)[context.name] = (this as any)[context.name].bind(this);
  });
}

class Counter {
  value = 42;
  @bound read() {
    return this.value;
  }
}
const read = new Counter().read;           // detached from the instance
console.log(read());
```

```text
42
```

## Порядок вычисления и применения

Выражения декораторов вычисляются сверху вниз (как обычные вызовы), а применяются снизу вверх — ближайший к элементу декоратор срабатывает первым:

```ts
const make = (n: string) => (_t: unknown, ctx: { name: string | symbol }) => {
  console.log("apply", n, String(ctx.name));
};
function factory(n: string) {
  console.log("factory", n);
  return make(n);
}

class X {
  @factory("A") @factory("B") m() {}
}
```

```text
factory A
factory B
apply B m
apply A m
```

## Метаданные

`context.metadata` — объект, общий для всех декораторов одного класса. Его можно прочитать как `Class[Symbol.metadata]`: так фреймворки собирают, например, маршруты. В Node.js 24 символа `Symbol.metadata` может не быть, поэтому в примере добавлен простой полифил; для типов нужен `lib: esnext.decorators`:

```ts
(Symbol as any).metadata ??= Symbol("Symbol.metadata");   // a polyfill for runtimes without Symbol.metadata

function route(method: string) {
  return (_: unknown, context: ClassMethodDecoratorContext) => {
    context.metadata[String(context.name)] = method;
  };
}

class Api {
  @route("GET") list() {}
  @route("POST") create() {}
}
console.log((Api as any)[Symbol.metadata]);
```

```text
[Object: null prototype] { list: 'GET', create: 'POST' }
```

## Экспериментальные декораторы

Опция `experimentalDecorators` включает старый механизм — другие сигнатуры (`target`, `key`, `descriptor`) и поддержку параметров. Он несовместим со стандартным: декоратор написан под один из них.

```ts
function legacy(target: any, key: string, desc: PropertyDescriptor) {
  console.log("legacy", key);
}

class L {
  @legacy m() {}
}
```

```text
legacy m
```

## Частые ошибки

- **Декоратор «не того вида»** — метод-декоратор на поле (ошибка компилятора).
- **Параметры методов** — стандартные декораторы их не поддерживают.
- **Путаница порядка** — вычисляются сверху вниз, применяются снизу вверх.
- **`this` в декорированном методе** — оборачивайте функцией с явным `this` и сохраняйте типы через параметры `This`/`Args`.
- **Смешение стандартных и экспериментальных декораторов** в одном проекте.

## Связанные материалы

- [Базовая теория](basics.ru.md)
- [Экспертная теория](expert.ru.md)
- [07 · Классы](../07-classes/overview.ru.md)

## Источники

- [TypeScript 5.0: Decorators](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#decorators)
- [TypeScript 5.2: Decorator Metadata](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-2.html#decorator-metadata)
- [TSConfig: experimentalDecorators](https://www.typescriptlang.org/tsconfig/#experimentalDecorators)
