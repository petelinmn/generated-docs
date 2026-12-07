---
title: "Итераторы и генераторы"
lang: ru
track: javascript
kind: module
doc: overview
slug: 11-iterators-and-generators
part: 2
levels: [1, 2, 3, 4]
tags: [iterator, iterable, generator, iteration-protocol, async-iterator, async-generator, iterator-helpers, lazy-evaluation]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-07
---

# Итераторы и генераторы

🌐 **Русский** · [English](overview.en.md)

## Коротко

Протокол итерации — договорённость, по которой `for...of`, spread, деструктуризация, `Map`, `Set` и `Array.from` перебирают значения. Итерируемый объект (iterable) умеет создать итератор (iterator), а тот отдаёт значения по одному через `next()`. Генератор (`function*`) — самый простой способ написать итератор: функция, которую можно приостановить на `yield`. Асинхронные версии (`for await`, `async function*`) перебирают значения, которые приходят со временем.

## Ключевые идеи

- **Итерируемый объект** имеет метод `[Symbol.iterator]()`, возвращающий итератор.
- **Итератор** имеет `next()`, возвращающий `{ value, done }`.
- **`for...of`, spread, деструктуризация** работают с любым итерируемым объектом; обычный объект `{}` не итерируем.
- **Генератор** приостанавливается на `yield` и возобновляется по `next()`; он ленив и может быть бесконечным.
- **`next(x)` передаёт значение внутрь** генератора как результат `yield`.
- **`return()` и `throw()`** завершают генератор или бросают в него исключение; `finally` при этом выполняется.
- **Досрочный выход из `for...of`** вызывает `return()` итератора: ресурсы освобождаются.
- **Хелперы итераторов** (`map`, `filter`, `take`, `drop`, `toArray`, …) работают лениво прямо на итераторах.
- **Асинхронные итераторы** (`Symbol.asyncIterator`, `async function*`, `for await`) перебирают данные по мере поступления.

## Минимальный пример

```js
function* nat() { let n = 0; while (true) yield n++; }
console.log(nat().filter(x => x % 2).map(x => x * x).take(4).toArray());
```

```text
[ 1, 9, 25, 49 ]
```

Бесконечная последовательность обрабатывается лениво: вычисляется только то, что нужно для четырёх результатов.

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Свой тип, по которому можно делать `for...of` | `[Symbol.iterator]` (часто генератор) |
| Ленивая или бесконечная последовательность | генератор |
| Постраничная загрузка, поток событий | асинхронный генератор + `for await` |
| Простое преобразование готового массива | методы массива ([модуль 07](../07-arrays-and-collections/overview.ru.md)) |
| Параллельные запросы | промисы ([модуль 12](../12-promises-and-async-await/overview.ru.md)), не `for await` |

- ❌ Не используйте генераторы там, где хватает массива: накладные расходы без пользы.
- ❌ Не ждите, что `for await` выполнит шаги параллельно: он последовательный.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | протокол итерации, `for...of`, свой итерируемый объект, генераторы, `yield`, ленивость |
| [2. Продвинутая теория](advanced.ru.md) | `next(x)`, `yield*`, `return`/`throw`, закрытие итераторов, хелперы итераторов, асинхронные итераторы |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn javascript 11-iterators-and-generators level 5` |
| 6. Тесты | пока не создан — `/learn javascript 11-iterators-and-generators level 6` |

## Связанные материалы

- Пререквизиты: [07 · Массивы и коллекции](../07-arrays-and-collections/overview.ru.md), [10 · Замыкания и функциональный стиль](../10-closures-and-functional/overview.ru.md)
- Дальше: [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md)
- Аналоги в других треках: [C#: LINQ и `yield return`](../../../csharp/modules/07-linq/overview.ru.md), [Python](../../../python/overview.ru.md) (генераторы и итераторы)
- Аналог в Python: [Итераторы и генераторы](../../../python/modules/07-iterators-and-generators/overview.ru.md)
- [RxJS: создание потоков](../../../rxjs/modules/02-creation/overview.ru.md)
- [RxJS: свои операторы и устройство](../../../rxjs/modules/11-custom-operators/overview.ru.md)
