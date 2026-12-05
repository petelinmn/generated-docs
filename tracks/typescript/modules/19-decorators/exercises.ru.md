---
title: "Упражнения: декораторы"
lang: ru
track: typescript
kind: module
doc: exercises
slug: 19-decorators
part: 3
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Упражнения: декораторы

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены: TypeScript 7.0.2, Node.js 24.

## 1. 🟢 Журнал вызовов

**Задача:** напишите декоратор метода, который печатает `call имя(аргументы)`, и примените к `add`.

**Ожидаемый результат:** `call add(1, 2)` и `3`.

<details><summary>Подсказка</summary>

верните новую функцию с `this`.

</details>

<details><summary>Решение</summary>

```ts
function logged<This, Args extends unknown[], R>(
  target: (this: This, ...args: Args) => R,
  context: ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>,
) {
  return function (this: This, ...args: Args): R {
    console.log(`call ${String(context.name)}(${args.join(", ")})`);
    return target.call(this, ...args);
  };
}

class Calc {
  @logged add(a: number, b: number): number {
    return a + b;
  }
}
console.log(new Calc().add(1, 2));
```

```text
call add(1, 2)
3
```

</details>

## 2. 🟡 Привязка this

**Задача:** сделайте декоратор `bound`, чтобы метод можно было передать как колбэк.

**Ожидаемый результат:** `42`.

<details><summary>Подсказка</summary>

`context.addInitializer` и `bind`.

</details>

<details><summary>Решение</summary>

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
const read = new Counter().read;
console.log(read());
```

```text
42
```

</details>

## 3. 🔴 Перехват записи

**Задача:** с помощью `accessor` и декоратора печатайте `set count = …` при записи.

**Ожидаемый результат:** `set count = 5` и `5`.

<details><summary>Подсказка</summary>

верните `{ get, set }` из декоратора.

</details>

<details><summary>Решение</summary>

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

</details>
