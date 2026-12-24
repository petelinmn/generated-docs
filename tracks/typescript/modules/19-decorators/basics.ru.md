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
updated: 2026-12-24
---

# Декораторы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15 (через tsx). Никаких флагов компилятора для стандартных декораторов не нужно.

## О чём этот модуль

Декоратор — функция, которая оборачивает или регистрирует класс или его член: журналирование вызовов, кэширование, проверка прав, регистрация сервиса. Запись `@имя` перед методом сообщает, что метод пройдёт через эту функцию при определении класса. Модуль разбирает стандартные декораторы (TC39), которые поддерживает TypeScript без флагов. Сквозной пример — сервис расчёта цены с журналированием и кэшем. Строится на классах ([модуль 07](../07-classes/basics.ru.md)), обобщениях ([модуль 06](../06-generics/basics.ru.md)) и типах функций ([модуль 04](../04-functions/basics.ru.md)); замыкания и функции высшего порядка — в [JavaScript: замыкания](../../../javascript/modules/10-closures-and-functional/basics.ru.md).

К концу модуля читатель умеет:

- написать декоратор метода, сохраняющий его сигнатуру через типовые параметры;
- написать фабрику декораторов с параметром (`@service("pricing")`);
- прочитать контекст декоратора: `kind`, `name`, `static`, `private`;
- понимать, когда декоратор выполняется (при определении класса);
- знать ограничения: параметры методов и запуск без сборки.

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

## Аналогия: упаковка подарка

Метод — подарок, декоратор — обёртка: подарок внутри не меняется, но снаружи появляется бантик (журнал), пломба (проверка прав) или копилка (кэш). Обёртку накладывают один раз, когда подарок собирают (при определении класса), а не при каждом вручении. Несколько обёрток надеваются друг на друга. Но обёртка не знает, кому вручают: кэш, созданный в обёртке, общий для всех получателей.

```mermaid
sequenceDiagram
    participant C as class definition
    participant D as decorator
    participant I as instance
    C->>D: logged(target, context)
    D-->>C: new function replaces the method
    I->>C: svc.total(3, 1200)
    C->>D: wrapper runs: log, call original, log
    D-->>I: result 3600
```

## Сценарий: сервис цены с журналом и кэшем

`@logged` печатает вызов и результат метода `total`. `@memoized` запоминает результат `basePrice` по ключу. `@service("pricing")` — фабрика: при определении класса записывает его в реестр. Файл `service.ts` проходит `tsc --strict` без дополнительных флагов, а запускается через `tsx`, потому что Node.js 24 не разбирает запись `@`:

```ts
function logged<This, Args extends unknown[], R>(
  target: (this: This, ...args: Args) => R,
  context: ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>,
) {
  const name = String(context.name);
  return function (this: This, ...args: Args): R {
    console.log(`-> ${name}(${args.join(", ")})`);
    const result = target.call(this, ...args);
    console.log(`<- ${name} = ${String(result)}`);
    return result;
  };
}

function memoized<This, K extends string | number, R>(
  target: (this: This, key: K) => R,
  _context: ClassMethodDecoratorContext<This, (this: This, key: K) => R>,
) {
  const cache = new Map<K, R>();
  return function (this: This, key: K): R {
    if (cache.has(key)) return cache.get(key) as R;
    const value = target.call(this, key);
    cache.set(key, value);
    return value;
  };
}

const registry: string[] = [];

function service(name: string) {
  return function <T extends new (...args: never[]) => object>(target: T, context: ClassDecoratorContext<T>) {
    registry.push(`${name}:${String(context.name)}`);
    return target;
  };
}

@service("pricing")
class PriceService {
  calls = 0;

  @logged
  total(qty: number, priceCents: number): number {
    return qty * priceCents;
  }

  @memoized
  basePrice(sku: string): number {
    this.calls++;
    return sku.length * 100;
  }
}

const svc = new PriceService();
console.log(svc.total(3, 1200));
console.log(svc.basePrice("MUG-1"), svc.basePrice("MUG-1"), svc.basePrice("TEA"), "loads:", svc.calls);
console.log(registry);
```

```text
$ npx tsc -p .              # types: no output
$ node service.ts          # Node.js cannot parse the "@" syntax
SyntaxError: Invalid or unexpected token

$ npx tsx service.ts       # tsx 4.23 compiles the decorators
-> total(3, 1200)
<- total = 3600
3600
500 500 300 loads: 2
[ 'pricing:PriceService' ]
```

### Разбор

- Декоратор метода получает исходный функцию `target` и контекст `context`, а возвращает функцию, заменяющую метод. Типовые параметры `This`, `Args`, `R` в `logged` сохраняют сигнатуру: `svc.total(3, 1200)` по-прежнему проверяется как `(qty: number, priceCents: number) => number`. В выводе строки `->` и `<-` печатает обёртка, а число `3600` — внешний `console.log`.
- `memoized` создаёт `Map` один раз, при применении декоратора, и обёртка использует его для каждого вызова. Вывод `500 500 300 loads: 2` показывает: `"MUG-1"` загружен один раз (второй вызов взят из кэша), `"TEA"` — второй раз, итого `calls` равно 2. Но кэш общий для всех экземпляров класса: если создать второй экземпляр и вызвать `load("x")` с тем же ключом, его поле `calls` останется нулём (`1 0` в проверке), а метод для него не выполнится. Для кэша на экземпляр состояние хранят в `WeakMap` по `this`.
- `service("pricing")` — фабрика декораторов: функция, возвращающая декоратор, поэтому в записи стоят скобки с аргументом. Декоратор класса получает конструктор и `ClassDecoratorContext`; здесь он записывает `pricing:PriceService` в `registry`. Декоратор выполняется при определении класса, а не при создании экземпляра: запись в реестре появляется до первого `new PriceService()` (в проверке: «decorating method», затем «class defined», затем «instance created»).
- `tsc` не требует флагов: стандартные декораторы поддерживаются из коробки (в отличие от прежних «экспериментальных», с `experimentalDecorators`). Но Node.js 24 не умеет разбирать `@`, и запуск `node service.ts` завершается ошибкой `SyntaxError`; нужен `tsx` или сборка, превращающая декораторы в обычный код.
- Типизация защищает форму: `memoized` принимает метод с одним параметром `string | number`; применение к методу с двумя параметрами (`total`) не скомпилируется. Это отличие от декораторов без типов, где ошибка проявилась бы только при выполнении.

## Когда что использовать

| Нужно | Декоратор | Заметка |
|---|---|---|
| журнал, замер времени | метод | оборачивает вызов |
| кэш результата | метод | состояние общее; для экземпляра — `WeakMap` |
| регистрация класса | класс | выполняется при определении |
| проверка прав на метод | метод | выбросить ошибку до вызова |
| наблюдение за полем | `accessor` | перехватывает чтение и запись |
| параметры с аргументом | фабрика `@dec(arg)` | функция, возвращающая декоратор |
| параметр метода | не поддерживается | стандартные декораторы его не знают |

Сравнение: в C# и Java аналог — атрибуты и аннотации, но они только хранят метаданные, а обработку делает фреймворк через рефлексию; декоратор TypeScript — исполняемая функция. В Python декораторы устроены так же (`@functools.cache`) ([Python: декораторы](../../../python/modules/10-decorators-and-closures/basics.ru.md)). Фреймворки вроде Angular и NestJS опираются на декораторы и метаданные; прикладной код чаще пользуется готовыми, чем пишет свои. Прежние «экспериментальные» декораторы (`experimentalDecorators`) работают иначе и несовместимы со стандартными.

## Попробуйте сами

1. Создайте два экземпляра класса с методом `@memoized load(k)` и вызовите `load("x")` у обоих. Чему равны `calls`?
2. Выведите в декораторе `context.kind` и выполните `console.log` до и после определения класса. Когда декоратор срабатывает?
3. Запустите файл с декоратором командой `node service.ts`. Что произойдёт?

<details>
<summary>Ответы</summary>

1. `1 0`: кэш создан один раз для метода, а не для экземпляра, поэтому второй экземпляр получил результат из кэша и его метод не выполнялся.
2. Строка «decorating method» печатается сразу при определении класса — до «class defined» и до создания экземпляра.
3. `SyntaxError: Invalid or unexpected token` на строке с `@`: встроенный разбор Node.js 24 декораторов не поддерживает.

</details>

## Итоги

- Декоратор — функция `(значение, контекст) => замена`; метод заменяется новой функцией, класс — новым или тем же конструктором.
- Типовые параметры сохраняют сигнатуру декорируемого метода.
- Фабрика декораторов — функция, возвращающая декоратор; её вызывают в записи `@dec(arg)`.
- Декоратор выполняется при определении класса; состояние внутри него общее для всех экземпляров.
- Стандартные декораторы не нуждаются в флагах `tsc`, но не запускаются командой `node` без сборки.

**Дальше:** декораторы определяют поведение классов, а заметный вклад в время работы компилятора вносят сами типы: как измерять и ускорять проверку больших проектов — в модуле [«Производительность компилятора»](../20-compiler-performance/basics.ru.md).

## Связанные материалы

- [Обзор](overview.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [07 · Классы](../07-classes/overview.ru.md)

## Источники

- [TypeScript 5.0: Decorators](https://www.typescriptlang.org/docs/handbook/release-notes/typescript-5-0.html#decorators)
- [TypeScript Handbook: Decorators](https://www.typescriptlang.org/docs/handbook/decorators.html)
- [TC39: Decorators proposal](https://github.com/tc39/proposal-decorators)
