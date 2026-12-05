---
title: "Декораторы"
lang: ru
track: typescript
kind: module
doc: overview
slug: 19-decorators
part: 3
levels: [1, 2, 3, 4]
tags: [typescript,decorators,class-decorators,method-decorators,accessor,decorator-metadata,ecmascript-decorators]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Декораторы

🌐 **Русский** · [English](overview.en.md)

> Декораторы TypeScript: стандартные декораторы ECMAScript для классов, методов, полей и аксессоров, их типизация и порядок применения.

## Коротко

Декоратор — функция, которая получает определённый элемент класса (класс, метод, поле, аксессор) и контекст и может заменить его или добавить поведение: журналирование, привязку `this`, значения по умолчанию, регистрацию маршрутов. Начиная с TypeScript 5.0 поддерживаются **стандартные декораторы ECMAScript** (stage 3) — без флагов: запись `@dec` перед элементом. Старые «экспериментальные» декораторы (`experimentalDecorators`) — другой, несовместимый механизм. Параметры в стандартных декораторах не поддерживаются. Предыдущий модуль — [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md), следующий — [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md).

## Ключевые идеи

- `@dec` применяется к классу, методу, геттеру/сеттеру, полю и `accessor`-полю; параметры не декорируются.
- Декоратор получает значение и объект контекста (`kind`, `name`, `static`, `private`, `metadata`, `addInitializer`).
- Метод-декоратор возвращает новую функцию; поле-декоратор — функцию-инициализатор; класс-декоратор — новый класс или ничего.
- Выражения декораторов вычисляются сверху вниз, а сами декораторы применяются снизу вверх.
- Ключевое слово `accessor` создаёт автоаксессор, который декоратор может перехватить.
- `context.addInitializer` выполняет код при создании экземпляра (например, `bind`).
- Типы контекста — `ClassMethodDecoratorContext`, `ClassFieldDecoratorContext` и т. д.

## Минимальный пример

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| Сквозное поведение методов (журнал, замер, кэш) | декоратор метода |
| Привязка `this` у методов | `addInitializer` |
| Регистрация маршрутов и метаданных | декораторы + `context.metadata` |
| Перехват чтения/записи поля | `accessor` + декоратор |
| Простая логика одного метода | обычная функция-обёртка |

- ❌ Не применяйте декораторы там, где хватает вызова функции: они скрывают поток управления.
- ❌ Не смешивайте стандартные и экспериментальные декораторы в одном проекте.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | декораторы класса и метода, контекст, где декоратор неприменим |
| [2. Продвинутая теория](advanced.ru.md) | поля, `accessor`, `addInitializer`, порядок, метаданные, экспериментальные декораторы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 19-decorators level 5` |
| 6. Тесты | пока не создан — `/learn typescript 19-decorators level 6` |

## Связанные материалы

- [07 · Классы](../07-classes/overview.ru.md)
- [06 · Дженерики](../06-generics/overview.ru.md)
- [18 · Программирование на уровне типов](../18-type-level-programming/overview.ru.md)
- [20 · Производительность компилятора](../20-compiler-performance/overview.ru.md)
- [Производительность компилятора](../20-compiler-performance/overview.ru.md) — замеры, incremental, isolatedDeclarations
