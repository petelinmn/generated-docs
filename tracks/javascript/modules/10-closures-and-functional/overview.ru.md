---
title: "Замыкания и функциональный стиль"
lang: ru
track: javascript
kind: module
doc: overview
slug: 10-closures-and-functional
part: 2
levels: [1, 2, 3, 4]
tags: [closure, higher-order-function, currying, partial-application, composition, memoization, immutability, pure-function]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-07
---

# Замыкания и функциональный стиль

🌐 **Русский** · [English](overview.en.md)

## Коротко

Замыкание (closure) — функция вместе с переменными внешних областей, которые она «помнит». Благодаря ему функции создают функции с собственным скрытым состоянием: счётчики, фабрики, кэши. Функциональный стиль строится на этом: функции высшего порядка (higher-order functions), каррирование (currying), композиция (composition), чистые функции и неизменяемые данные (immutability).

## Ключевые идеи

- **Замыкание хранит ссылку на переменную, а не её значение:** изменения видны.
- **Каждый вызов фабрики создаёт своё окружение,** поэтому два счётчика не мешают друг другу.
- **Замыкания — способ приватного состояния** без классов.
- **Функция высшего порядка** принимает или возвращает функцию (`map`, `filter`, `reduce`, `bind`).
- **Каррирование и частичное применение** фиксируют часть аргументов; `fn.length` — число параметров до первого значения по умолчанию и rest.
- **Композиция** (`pipe`, `compose`) собирает функции в конвейер.
- **Мемоизация** кэширует результат чистой функции; для объектов-ключей нужна осторожность.
- **`Object.freeze` неглубокий;** для копий — spread, `structuredClone`, `toSorted`/`with`.
- **Рекурсия ограничена стеком;** вместо неё — цикл или trampoline.

## Минимальный пример

```js
function makeCounter() { let n = 0; return { inc: () => ++n, get: () => n }; }
const c1 = makeCounter(), c2 = makeCounter();
c1.inc(); c1.inc(); c2.inc();
console.log(c1.get(), c2.get());
```

```text
2 1
```

У каждого вызова `makeCounter` своя переменная `n`.

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Приватное состояние без класса | замыкание |
| Настройка функции «заранее» | частичное применение, `bind` |
| Цепочка преобразований | `pipe`/`compose`, цепочки `map`/`filter` |
| Дорогая чистая функция | мемоизация |
| Общее состояние объекта с методами | класс ([модуль 06](../06-classes/overview.ru.md)) |

- ❌ Не мемоизируйте функции с побочными эффектами и зависимостью от времени.
- ❌ Не считайте `Object.freeze` глубоким.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | замыкание, фабрики, приватное состояние, циклы, IIFE |
| [2. Продвинутая теория](advanced.ru.md) | функции высшего порядка, каррирование, композиция, мемоизация, неизменяемость |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn javascript 10-closures-and-functional level 5` |
| 6. Тесты | пока не создан — `/learn javascript 10-closures-and-functional level 6` |

## Связанные материалы

- Пререквизиты: [03 · Переменные и области видимости](../03-scopes-and-hoisting/overview.ru.md), [04 · Функции](../04-functions/overview.ru.md)
- Дальше: [11 · Итераторы и генераторы](../11-iterators-and-generators/overview.ru.md)
- Модули и их состояние: [09 · Модули](../09-modules/overview.ru.md)
- Аналоги в других треках: [C#: делегаты, события и лямбды](../../../csharp/modules/09-delegates-events-lambdas/overview.ru.md), [Python](../../../python/overview.ru.md)
- [Замыкания и снимки состояния в React](../../../react/modules/03-state-and-events/overview.ru.md)
- [Устаревшие значения в эффектах React](../../../react/modules/06-effects/overview.ru.md)
- [Пользовательские хуки React](../../../react/modules/09-custom-hooks/overview.ru.md)
- Аналог в Python: [Comprehensions и функциональный стиль](../../../python/modules/08-comprehensions-and-functional/overview.ru.md)
- Аналог в Python: [Декораторы и замыкания](../../../python/modules/10-decorators-and-closures/overview.ru.md)
- [RxJS: Observable и подписки](../../../rxjs/modules/01-observables-and-subscriptions/overview.ru.md)
- [RxJS: Subject и разделение потока](../../../rxjs/modules/07-subjects-and-sharing/overview.ru.md)
