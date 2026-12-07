---
title: "Классы"
lang: ru
track: typescript
kind: module
doc: overview
slug: 07-classes
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,classes,access-modifiers,abstract,implements,private-fields,mixin]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-07
---

# Классы

🌐 **Русский** · [English](overview.en.md)

> Классы в TypeScript: поля и конструкторы, модификаторы доступа, `abstract`, `implements`, свойства-параметры, статические члены и особенности по сравнению с JavaScript.

## Коротко

Классы TypeScript — это классы JavaScript плюс типы: объявление полей с типами, модификаторы `public`/`private`/`protected`/`readonly`, абстрактные классы, `implements` для проверки интерфейса и сокращённая запись «свойства-параметры» в конструкторе. Из-за структурной типизации класс — это ещё и тип формы, а не номинальный тип. Часть возможностей (модификаторы доступа, `abstract`) существует только на этапе компиляции; настоящая приватность во время выполнения — это `#поле`. Предыдущий модуль — [06 · Дженерики](../06-generics/overview.ru.md); классы JS — [06 · Классы](../../../javascript/modules/06-classes/overview.ru.md).

## Ключевые идеи

- Поля объявляют с типом; в `strict` они должны быть инициализированы в конструкторе или при объявлении.
- `private`/`protected` проверяются только компилятором; `#field` защищён и во время выполнения.
- `constructor(public x: number)` объявляет и присваивает поле (флаг `erasableSyntaxOnly` это запрещает).
- `abstract` — класс или метод без реализации; создать экземпляр нельзя.
- `implements` проверяет соответствие интерфейсу; кода не добавляет.
- `override` (с `noImplicitOverride`) защищает от опечаток в переопределении.
- Классы типизируются структурно, кроме классов с `private`/`protected` членами.
- Тип `this` позволяет цепочки вызовов с сохранением подкласса.

## Минимальный пример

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

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Состояние с поведением, несколько экземпляров | класс |
| Иерархия с общей логикой | базовый класс (`abstract`) |
| Контракт без реализации | `interface` и `implements` |
| Данные без поведения | интерфейс или `type` |
| Одиночная функция с замыканием | функция, а не класс |

- ❌ Не полагайтесь на `private` как на защиту секретов: во время выполнения он не существует.
- ❌ Не создавайте иерархии ради повторного использования кода: предпочитайте композицию.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | поля, конструктор, модификаторы доступа, `abstract`, `implements`, статические члены |
| [2. Продвинутая теория](advanced.ru.md) | `#private`, `override`, тип `this`, структурная типизация, миксины, порядок инициализации |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 07-classes level 5` |
| 6. Тесты | пока не создан — `/learn typescript 07-classes level 6` |

## Связанные материалы

- [03 · Объекты и интерфейсы](../03-objects-and-interfaces/overview.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [19 · Декораторы](../19-decorators/overview.ru.md)
- [06 · Классы (JavaScript)](../../../javascript/modules/06-classes/overview.ru.md)
- Аналог: [C#: основы ООП](../../../csharp/modules/04-oop-basics/overview.ru.md)
- [08 · Модули и конфигурация](../08-modules-and-tsconfig/overview.ru.md)
- [19 · Декораторы](../19-decorators/overview.ru.md)
- [Angular: основы и CLI](../../../angular/modules/01-basics-and-cli/overview.ru.md)
