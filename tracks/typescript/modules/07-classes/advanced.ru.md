---
title: "Классы: продвинутая теория"
lang: ru
track: typescript
kind: module
doc: advanced
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Классы: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md). Примеры проверены `tsc --strict` и запущены на Node.js 24.15.

## private и #private

```ts
class Counter {
  #count = 0;                    // a real private field: enforced at runtime
  inc() { return ++this.#count; }
  static isCounter(x: unknown): x is Counter {
    return typeof x === "object" && x !== null && #count in x;
  }
}
const c = new Counter();
c.inc();
console.log(c.inc(), Counter.isCounter(c), Counter.isCounter({}), Object.keys(c));
```

```text
2 true false []
```

Поле `#count` недоступно даже через `Object.keys`, а проверка `#count in x` работает как надёжный «защитник» типа. Модификатор TypeScript `private` исчезает при компиляции:

```ts
class A {
  private secret = "s3";
}
const a = new A();
console.log((a as any).secret, Object.keys(a));      // TypeScript private is erased: reachable at runtime
```

```text
s3 [ 'secret' ]
```

Если приватность нужна во время выполнения, используйте `#поле`.

## override и noImplicitOverride

```ts
class Base { greet() { return "base"; } }
class Child extends Base {
  override greet() { return "child"; }
  override missing() { return 1; }
}
```

```text
snippet.ts(4,12): error TS4113: This member cannot have an 'override' modifier because it is not declared in the base class 'Base'.
```

С опцией `noImplicitOverride` каждое переопределение нужно пометить `override`, а `override` над несуществующим членом базового класса — ошибка.

## Тип this и цепочки вызовов

```ts
class Builder {
  private parts: string[] = [];
  add(p: string): this {            // returns the type of the actual subclass
    this.parts.push(p);
    return this;
  }
  build() { return this.parts.join(" "); }
}
class HtmlBuilder extends Builder {
  tag(t: string): this { return this.add(`<${t}>`); }
}
console.log(new HtmlBuilder().tag("b").add("hi").build());
```

```text
<b> hi
```

## Структурная типизация классов

```ts
class Point { constructor(public x: number, public y: number) {} }
class Vec { constructor(public x: number, public y: number) {} }
const p: Point = new Vec(1, 2);        // structural typing: different classes, same shape
console.log(p);

class A { private v = 1; }
class B { private v = 1; }
const a: A = new B();
```

```text
snippet.ts(8,7): error TS2322: Type 'B' is not assignable to type 'A'.
  Types have separate declarations of a private property 'v'.
```

Классы с одинаковой публичной формой взаимозаменяемы, но наличие `private`/`protected` члена делает тип номинальным: совместим только класс, объявивший этот член.

## Миксины

```ts
type Ctor<T = {}> = new (...args: any[]) => T;

function Timestamped<TBase extends Ctor>(Base: TBase) {
  return class extends Base {
    createdAt = new Date(0);
  };
}
class User { constructor(public name: string) {} }
const TimestampedUser = Timestamped(User);
const u = new TimestampedUser("Ann");
console.log(u.name, u.createdAt.getTime());
```

```text
Ann 0
```

Миксин — функция, принимающая конструктор и возвращающая расширенный класс; тип конструктора описывает `new (...args: any[]) => T`.

## Порядок инициализации

```ts
class A {
  x = this.compute();
  y = 10;
  compute() { return this.y * 2; }
}
console.log(new A().x);               // y is not yet initialized when x is computed
```

```text
NaN
```

```ts
class Base { constructor() { this.hook(); } hook() {} }
class Child extends Base {
  value = 1;
  hook() { console.log("value in hook:", this.value); }
}
new Child();
```

```text
value in hook: undefined
```

Поля инициализируются в порядке объявления, а подкласс — после завершения конструктора базового: метод, вызванный в конструкторе базового класса, увидит ещё не заданные поля подкласса.

## Definite assignment и привязка this

```ts
class Lazy {
  value!: string;                     // definite assignment: "trust me", set later
  init() { this.value = "ready"; }
}
const l = new Lazy();
console.log(l.value);                 // undefined before init
l.init();
console.log(l.value);
```

```text
undefined
ready
```

```ts
class Btn {
  label = "ok";
  onClick = () => this.label;                 // an arrow property: this is bound per instance
  method() { return this?.label; }
}
const b = new Btn();
const { onClick, method } = b;
console.log(onClick(), method());
```

```text
ok undefined
```

Оператор `!` («definite assignment») сообщает компилятору, что поле будет задано; проверки он не выполняет. Стрелочное свойство привязывает `this` к экземпляру, метод — нет.

## Связанные материалы

- [Основы](basics.ru.md) · [Экспертная теория](expert.ru.md)
- [19 · Декораторы](../19-decorators/overview.ru.md)
- [17 · Устройство системы типов](../17-type-system-internals/overview.ru.md)

## Источники

- [TypeScript Handbook: Classes — Member Visibility](https://www.typescriptlang.org/docs/handbook/2/classes.html#member-visibility)
- [TypeScript: noImplicitOverride](https://www.typescriptlang.org/tsconfig/#noImplicitOverride)
- [TypeScript Handbook: Mixins](https://www.typescriptlang.org/docs/handbook/mixins.html)
