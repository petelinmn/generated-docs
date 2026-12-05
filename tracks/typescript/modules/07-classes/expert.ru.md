---
title: "Классы: экспертная теория"
lang: ru
track: typescript
kind: module
doc: expert
slug: 07-classes
part: 1
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Классы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Версия: TypeScript 7.0.2, Node.js 24.15.

## Справочник

| Конструкция | Назначение | Замечания |
|---|---|---|
| `class A { x: T }` | поле | в `strict` — инициализация обязательна |
| `x!: T` | definite assignment | отключает проверку инициализации |
| `x?: T` | необязательное поле | тип `T \| undefined` |
| `readonly x` | запись только в конструкторе | |
| `public/protected/private` | доступ | только проверка компиляции |
| `#x` | приватное поле ECMAScript | защита во время выполнения |
| `static x` / `static {}` | статические члены / блок | |
| `constructor(public x)` | свойство-параметр | порождает код, запрещён `erasableSyntaxOnly` |
| `abstract class/method` | без реализации | экземпляр создать нельзя |
| `implements I` | проверка интерфейса | кода не добавляет |
| `extends B` | наследование | `super()` обязателен до `this` |
| `override` | явное переопределение | с `noImplicitOverride` |
| `get x()` / `set x(v)` | accessor-ы | типы геттера и сеттера могут различаться |
| `accessor x` | автоаксессор | для декораторов |
| `this` (тип) | текущий подкласс | для цепочек вызовов |
| `declare x: T` | поле без выдачи кода | нужно с `useDefineForClassFields` |

Опции `tsconfig`: `strictPropertyInitialization`, `useDefineForClassFields`, `noImplicitOverride`, `noImplicitThis`, `erasableSyntaxOnly`, `experimentalDecorators`.

## Внутреннее устройство

Начиная с `target` ES2022 (и при включённой по умолчанию `useDefineForClassFields`) поля класса выдаются как настоящие поля JavaScript с семантикой `[[Define]]`, а не как присваивания в конструкторе. Из-за этого поле подкласса без инициализатора может затереть значение, заданное конструктором базового класса. Модификаторы `public`/`private`/`protected`, `abstract`, `implements` и аннотации стираются, `#private` остаётся в JS. Свойства-параметры раскрываются в присваивания в начале конструктора.

## Подвохи

- **Вызов переопределяемого метода из конструктора** видит неинициализированные поля подкласса (см. продвинутую теорию):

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

- **`private` в TypeScript — не секрет:** `(a as any).secret` и `Object.keys` видят его во время выполнения.
- **Свойство-метод и стрелочное свойство** различаются: метод общий в прототипе, стрелка создаётся на каждый экземпляр.
- **`this` теряется** при передаче метода как колбэка:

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

- **Структурная совместимость размывает «номинальность»:** `new Vec()` подходит под `Point`, если формы совпадают.
- **Порядок инициализации:** поле может использовать ещё не заданное другое поле:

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

- **Типы геттера и сеттера** могут различаться (TS 5.1+), но чтение и запись при этом несимметричны.

## Компромиссы и альтернативы

- **Класс или фабричная функция с замыканием:** замыкание даёт настоящую приватность без `#`, класс — прототипы и `instanceof`.
- **Наследование или композиция:** композиция гибче; наследование — только для настоящего отношения «является».
- **`private` или `#private`:** `#` надёжнее, но не виден в отладчике и сериализации.
- **`abstract class` или `interface`:** абстрактный класс может содержать общую реализацию, интерфейс — нет.

## Вопросы с собеседований

<details><summary>1. Чем `private` отличается от `#private`?</summary>

`private` проверяется только компилятором и стирается; `#field` — настоящее приватное поле JavaScript, защищённое во время выполнения.

→ [продвинутая теория](advanced.ru.md#private-и-private)

</details>

<details><summary>2. Что делает `constructor(public x: number)`?</summary>

Объявляет поле `x` и присваивает ему аргумент; это «свойство-параметр», порождающее код и запрещённое `erasableSyntaxOnly`.

→ [основы](basics.ru.md#свойства-параметры)

</details>

<details><summary>3. Чем `abstract` класс отличается от интерфейса?</summary>

Абстрактный класс может содержать реализацию и состояние, но экземпляр не создаётся; интерфейс только описывает форму и стирается.

→ [основы](basics.ru.md#наследование-и-abstract)

</details>

<details><summary>4. Что проверяет `implements`?</summary>

Что класс имеет члены интерфейса; наследования и кода он не добавляет.

→ [основы](basics.ru.md#implements)

</details>

<details><summary>5. Зачем `override` и `noImplicitOverride`?</summary>

Помечает переопределение явно и ловит опечатку в имени метода, когда в базовом классе такого члена нет.

→ [продвинутая теория](advanced.ru.md#override-и-noimplicitoverride)

</details>

<details><summary>6. Совместимы ли два класса с одинаковой формой?</summary>

Да, если у них нет `private`/`protected` членов: типизация структурная. Наличие таких членов делает тип номинальным.

→ [продвинутая теория](advanced.ru.md#структурная-типизация-классов)

</details>

<details><summary>7. Почему плох вызов виртуального метода из конструктора базового класса?</summary>

Поля подкласса ещё не инициализированы: метод увидит `undefined`.

→ [продвинутая теория](advanced.ru.md#порядок-инициализации)

</details>

<details><summary>8. Что значит `value!: string`?</summary>

Definite assignment: компилятор не проверяет инициализацию; ответственность на программисте.

→ [продвинутая теория](advanced.ru.md#definite-assignment-и-привязка-this)

</details>

<details><summary>9. Как сохранить `this` при передаче метода колбэком?</summary>

Стрелочное свойство, `bind` или обёртка-стрелка; обычный метод теряет контекст.

→ [экспертная теория](expert.ru.md#подвохи)

</details>

<details><summary>10. Что такое тип `this` в методе?</summary>

Тип текущего подкласса: позволяет цепочки вызовов, в которых результат остаётся типом подкласса.

→ [продвинутая теория](advanced.ru.md#тип-this-и-цепочки-вызовов)

</details>

<details><summary>11. Что делает `useDefineForClassFields`?</summary>

Выдаёт поля класса как настоящие поля JS (`[[Define]]`), из-за чего поле подкласса без инициализатора может затереть значение базового.

→ [экспертная теория](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>12. Что такое миксин?</summary>

Функция, принимающая конструктор и возвращающая расширенный класс; способ комбинировать поведение без множественного наследования.

→ [продвинутая теория](advanced.ru.md#миксины)

</details>


## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [19 · Декораторы](../19-decorators/overview.ru.md)
- [06 · Классы (JavaScript)](../../../javascript/modules/06-classes/overview.ru.md)

## Источники

- [TypeScript Handbook: Classes](https://www.typescriptlang.org/docs/handbook/2/classes.html)
- [TypeScript: useDefineForClassFields](https://www.typescriptlang.org/tsconfig/#useDefineForClassFields)
- [TypeScript Handbook: Abstract Classes](https://www.typescriptlang.org/docs/handbook/2/classes.html#abstract-classes-and-members)
