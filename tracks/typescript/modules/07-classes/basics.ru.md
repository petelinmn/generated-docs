---
title: "Классы: базовая теория"
lang: ru
track: typescript
kind: module
doc: basics
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-24
---

# Классы: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Примеры проверены `tsc --strict` (TypeScript 7.0.2) и запущены на Node.js 24.15. Там, где используются свойства-параметры, `enum` и подобное, в проверке отключён `erasableSyntaxOnly`.

## О чём этот модуль

Класс объединяет данные и операции над ними. В TypeScript к классам JavaScript добавлены типы полей, модификаторы доступа, абстрактные классы и проверка соответствия интерфейсу `implements`. Сквозной пример — способы оплаты заказа: карта и наличные, у каждого своя комиссия, общий учёт потраченного. Классы JavaScript, `extends` и приватные поля `#` описаны в [модуле «Классы»](../../../javascript/modules/06-classes/basics.ru.md); интерфейсы — в [модуле 03](../03-objects-and-interfaces/basics.ru.md), обобщённые классы — в [модуле 06](../06-generics/basics.ru.md).

К концу модуля читатель умеет:

- объявлять поля и конструктор с проверкой `strictPropertyInitialization`;
- выбирать между `public`, `protected`, `private` и `#`;
- строить иерархии с `extends`, `super` и `abstract`;
- проверять класс на соответствие интерфейсу через `implements`;
- понимать, какие возможности классов не работают при запуске `node file.ts`.

## Поля и конструктор

```ts
class Account {
  owner: string;
  balance = 0;                         // initializer: the type is inferred as number

  constructor(owner: string) {
    this.owner = owner;
  }
  deposit(amount: number): void {
    this.balance += amount;
  }
}
const a = new Account("Ann");
a.deposit(50);
console.log(a);
```

```text
Account { owner: 'Ann', balance: 50 }
```

```ts
class User {
  name: string;
  age: number;
  constructor() {}
}
```

```text
snippet.ts(2,3): error TS2564: Property 'name' has no initializer and is not definitely assigned in the constructor.
snippet.ts(3,3): error TS2564: Property 'age' has no initializer and is not definitely assigned in the constructor.
```

Режим `strictPropertyInitialization` (часть `strict`) требует, чтобы поле было инициализировано при объявлении или в конструкторе.

## Модификаторы доступа

```ts
class Account {
  public owner: string;
  private balance = 0;
  protected id = 1;

  constructor(owner: string) { this.owner = owner; }
  deposit(n: number) { this.balance += n; return this.balance; }
}
const a = new Account("Ann");
console.log(a.deposit(10));
a.balance;
a.id;
```

```text
snippet.ts(11,3): error TS2341: Property 'balance' is private and only accessible within class 'Account'.
snippet.ts(12,3): error TS2445: Property 'id' is protected and only accessible within class 'Account' and its subclasses.
```

| Модификатор | Где доступно |
|---|---|
| `public` (по умолчанию) | везде |
| `protected` | в классе и подклассах |
| `private` | только в классе |
| `readonly` | запись только в конструкторе |

## Свойства-параметры

```ts
class Point {
  constructor(public readonly x: number, public readonly y: number) {}   // declares and assigns the fields
  toString() { return `(${this.x}, ${this.y})`; }
}
const p = new Point(1, 2);
console.log(String(p), p);
```

```text
(1, 2) Point { x: 1, y: 2 }
```

Модификатор перед параметром конструктора объявляет поле и присваивает его. Это синтаксис, порождающий код времени выполнения, поэтому его запрещает `erasableSyntaxOnly` (см. [модуль 01](../01-environment/overview.ru.md)).

## Наследование и abstract

```ts
class Animal {
  constructor(protected name: string) {}
  speak(): string { return `${this.name} makes a sound`; }
}
class Dog extends Animal {
  speak(): string { return `${this.name} barks`; }
  fetch() { return `${this.name} fetches`; }
}
const pets: Animal[] = [new Animal("Generic"), new Dog("Rex")];
console.log(pets.map((p) => p.speak()));
console.log(new Dog("Rex").fetch());
```

```text
[ 'Generic makes a sound', 'Rex barks' ]
Rex fetches
```

```ts
class A { constructor(public x: number) {} }
class B extends A {
  constructor(public y: number) {
    this.y = y;
  }
}
```

```text
snippet.ts(3,3): error TS2377: Constructors for derived classes must contain a 'super' call.
snippet.ts(4,5): error TS17009: 'super' must be called before accessing 'this' in the constructor of a derived class.
```

В классе-наследнике обращаться к `this` можно только после `super(...)`.

```ts
abstract class Shape {
  abstract area(): number;
  describe() { return `area=${this.area().toFixed(2)}`; }
}
class Circle extends Shape {
  constructor(private r: number) { super(); }
  area() { return Math.PI * this.r ** 2; }
}
console.log(new Circle(1).describe());
```

```text
area=3.14
```

```ts
abstract class Shape { abstract area(): number }
const s = new Shape();
class Bad extends Shape {}
```

```text
snippet.ts(2,11): error TS2511: Cannot create an instance of an abstract class.
snippet.ts(3,7): error TS2515: Non-abstract class 'Bad' does not implement inherited abstract member area from class 'Shape'.
```

## implements

```ts
interface Logger { log(msg: string): void }
interface Closable { close(): void }

class FileLogger implements Logger, Closable {
  log(msg: string) { console.log("file:", msg); }
  close() { console.log("closed"); }
}
const l: Logger = new FileLogger();
l.log("hi");
```

```text
file: hi
```

## Статические члены и accessor-ы

```ts
class Config {
  static readonly defaults = { retries: 3 };
  static #instances = 0;
  static create() { Config.#instances++; return new Config(); }
  static get count() { return Config.#instances; }
}
Config.create(); Config.create();
console.log(Config.defaults, Config.count);
```

```text
{ retries: 3 } 2
```

```ts
class Temp {
  #c = 0;
  get fahrenheit() { return this.#c * 9 / 5 + 32; }
  set fahrenheit(f: number) { this.#c = (f - 32) * 5 / 9; }
}
const t = new Temp();
t.fahrenheit = 212;
console.log(t.fahrenheit);
```

```text
212
```

## Аналогия: чертёж и изделия

Класс — чертёж, по которому делают одинаковые изделия (объекты). Абстрактный класс — незаконченный чертёж: «здесь будет комиссия, но как её считать, решит конкретная модель». Модификаторы доступа — таблички на дверях изделия: «служебное» (`private`), «только для своих моделей» (`protected`). Табличка — только предупреждение для проверяющего, замок не ставится: настоящий замок — `#` поле, которое JavaScript прячет сам.

```mermaid
classDiagram
    class Printable {
        <<interface>>
        describe() string
    }
    class PaymentMethod {
        <<abstract>>
        +label string
        -spentCents number
        -#secret string
        +fee(amount)* number
        +pay(amount) number
    }
    class Card
    class Cash
    Printable <|.. PaymentMethod
    PaymentMethod <|-- Card
    PaymentMethod <|-- Cash
```

## Сценарий: карта и наличные

Абстрактный `PaymentMethod` хранит общее: метку, учёт потраченного и секрет, а комиссию `fee` оставляет подклассам. `Card` берёт 2%, `Cash` — ноль и дополняет описание через `super`. Класс `Wallets` показывает статические члены. Все поля объявлены явно, без свойств-параметров, а в `tsconfig` включён `erasableSyntaxOnly`: код запускается напрямую командой `node wallet.ts`.

```ts
interface Printable {
  describe(): string;
}

abstract class PaymentMethod implements Printable {
  readonly label: string;
  private spentCents = 0;
  #secret: string;

  constructor(label: string, secret: string) {
    this.label = label;
    this.#secret = secret;
  }

  abstract fee(amountCents: number): number;

  pay(amountCents: number): number {
    const total = amountCents + this.fee(amountCents);
    this.spentCents += total;
    return total;
  }

  get spent(): number {
    return this.spentCents;
  }

  checkSecret(guess: string): boolean {
    return guess === this.#secret;
  }

  describe(): string {
    return `${this.label}: spent ${this.spentCents}`;
  }
}

class Card extends PaymentMethod {
  fee(amountCents: number): number {
    return Math.round(amountCents * 0.02);
  }
}

class Cash extends PaymentMethod {
  fee(): number {
    return 0;
  }

  describe(): string {
    return `${super.describe()} (cash)`;
  }
}

class Wallets {
  static #created = 0;
  static create(): Card {
    Wallets.#created++;
    return new Card("visa", "1234");
  }
  static get created(): number {
    return Wallets.#created;
  }
}

const card = Wallets.create();
const cash = new Cash("till", "0000");
const methods: PaymentMethod[] = [card, cash];

console.log(card.pay(1000), cash.pay(1000), card.spent);
console.log(methods.map((m) => m.describe()));
console.log(card.checkSecret("1234"), card.checkSecret("x"), Wallets.created);

const peek = card as unknown as { spentCents: number };
peek.spentCents = 0;
console.log(card.spent, Object.keys(card));
```

```text
1020 1000 1020
[ 'visa: spent 1020', 'till: spent 1000 (cash)' ]
true false 1
0 [ 'label', 'spentCents' ]
```

### Разбор

- `abstract fee(...)` не имеет тела: `new PaymentMethod(...)` невозможно (`TS2511: Cannot create an instance of an abstract class`), а подкласс без `fee` не компилируется (`TS2515`). `pay` вызывает `this.fee(...)` и получает комиссию конкретного подкласса: карта на 1000 списывает `1020`, наличные — `1000` (первая строка вывода).
- `methods.map((m) => m.describe())` вызывает метод у объектов разных классов через общий тип; `Cash` переопределяет `describe` и добавляет `(cash)` к результату базовой версии через `super.describe()`. Это полиморфизм: вывод `visa: spent 1020` и `till: spent 1000 (cash)`.
- `private spentCents` — защита только компилятора. Последние строки вывода показывают это: через приведение `card as unknown as { spentCents: number }` поле сброшено в `0`, а `Object.keys(card)` перечисляет `spentCents` — во время выполнения оно обычное свойство. `#secret` защищён самим JavaScript: в `Object.keys` его нет, а обращение извне невозможно даже через `any` (результат `undefined` в «Попробуйте сами»).
- `implements Printable` — проверка, а не наследование: если убрать `describe`, `tsc` сообщит `TS2420: Class 'A' incorrectly implements interface 'Printable'`. Интерфейс исчезает при компиляции и ничего в класс не добавляет.
- `static #created` и `static get created()` держат счётчик на уровне класса: `Wallets.created` равно `1` после одного вызова `create()`. Запись `constructor(public x: number)` в этом файле намеренно не применена: Node.js при запуске `.ts` выдаёт `ERR_UNSUPPORTED_TYPESCRIPT_SYNTAX`, поэтому поле объявлено и присвоено отдельно.

## Класс как тип и как значение

Объявление `class Card` создаёт две сущности: значение (конструктор, который существует во время выполнения) и тип `Card` (форма экземпляра, существует только при компиляции). Поэтому `Card` можно использовать в аннотации `const c: Card` и в выражении `new Card(...)`. Из структурной типизации следует, что переменной типа `Card` подходит любой объект с теми же публичными полями и методами; наличие `private` или `protected` членов делает тип «номинальным»: совместимыми остаются только экземпляры этого же класса и его наследников. Поэтому классы с приватными полями нельзя подменить литералами, что удобно в тестах не всегда.

## Когда что использовать

| Нужно | Конструкция | Заметка |
|---|---|---|
| скрыть от внешнего кода (проверка) | `private` | только при компиляции |
| скрыть по-настоящему | `#field` | защищает среда выполнения |
| доступ подклассам | `protected` | |
| неизменяемое поле | `readonly` | запись только в конструкторе |
| общий код + обязательные методы | `abstract class` | нельзя создать экземпляр |
| только обязательства без кода | `interface` + `implements` | стирается при компиляции |
| значение уровня класса | `static` | не в экземпляре |
| вычисляемое свойство | `get` / `set` | вызывается как поле |

Сравнение: наследование связывает классы жёстко, и для расширения поведения часто достаточно композиции — передать в класс функцию или объект-стратегию ([Паттерны проектирования](../../../software-design/overview.ru.md)). В отличие от C# и Java, где `private` — защита времени выполнения, в TypeScript `private` — только проверка компилятора, а `#` — защита JavaScript. Из-за структурной типизации (см. [модуль 03](../03-objects-and-interfaces/basics.ru.md)) класс с приватным полем совместим только с экземплярами того же класса.

## Попробуйте сами

1. Попробуйте `new PaymentMethod(...)` и класс-наследник без метода `fee`. Какие ошибки выдаст `tsc`?
2. Напишите в обычном JavaScript `const p = new P(); console.log(p.x, p.y)` для класса `P { private x = 1; #y = 2 }`. Что выведется и почему?
3. Уберите метод `describe` из класса, который объявлен как `implements Printable`. Что скажет `tsc`?

<details>
<summary>Ответы</summary>

1. `error TS2511: Cannot create an instance of an abstract class.` и `error TS2515: Non-abstract class 'B' does not implement inherited abstract member f from class 'A'.`
2. Выведется `1 undefined`: `private` стирается, поле `x` — обычное свойство; `#y` — настоящее приватное поле, снаружи оно недоступно, `p.y` — другое, несуществующее свойство.
3. `error TS2420: Class 'A' incorrectly implements interface 'Printable'. Property 'describe' is missing in type 'A' but required in type 'Printable'.`

</details>

## Итоги

- Поля класса объявляют с типами и инициализируют при объявлении или в конструкторе.
- `private` и `protected` — проверки компилятора, `#` — настоящая приватность.
- `abstract` задаёт обязательные методы без реализации; `implements` проверяет соответствие интерфейсу.
- `super(...)` вызывается в подклассе до обращения к `this`.
- Свойства-параметры и `enum` не работают при запуске `.ts` в Node.js без сборки; включите `erasableSyntaxOnly`, чтобы узнать об этом заранее.

**Дальше:** код программы живёт в нескольких файлах: как подключать одни файлы к другим, как работают пути, расширения `.ts` и опции `module`, — в модуле [«Модули и tsconfig»](../08-modules-and-tsconfig/basics.ru.md).

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [Обзор](overview.ru.md)
- [06 · Классы (JavaScript)](../../../javascript/modules/06-classes/overview.ru.md)

## Источники

- [TypeScript Handbook: Classes](https://www.typescriptlang.org/docs/handbook/2/classes.html)
- [TypeScript: strictPropertyInitialization](https://www.typescriptlang.org/tsconfig/#strictPropertyInitialization)
- [TypeScript: erasableSyntaxOnly](https://www.typescriptlang.org/tsconfig/#erasableSyntaxOnly)
