---
title: "Цикл событий и параллелизм"
lang: ru
track: javascript
kind: module
doc: overview
slug: 13-event-loop-and-concurrency
part: 2
levels: [1, 2, 3, 4, 5]
tags: [event-loop, macrotask, microtask, timers, set-immediate, next-tick, worker-threads, atomics, shared-array-buffer]
versions: "ECMAScript 2025+, Node.js 24.15 LTS"
status: draft
updated: 2026-12-17
---

# Цикл событий и параллелизм

🌐 **Русский** · [English](overview.en.md)

## Коротко

JavaScript выполняет код в одном потоке. Параллельность создаёт среда выполнения: цикл событий (event loop) берёт готовые задачи из очередей и по одной выполняет их до конца. Долгие операции (ввод-вывод, таймеры) уходят «в фон» и возвращаются колбэками. Если нужно настоящее параллельное вычисление, используют рабочие потоки (worker threads) с обменом сообщениями и общей памятью.

## Ключевые идеи

- **Один поток, одна задача за раз:** пока выполняется синхронный код, ничего другого не происходит.
- **Макрозадачи** (таймеры, ввод-вывод, `setImmediate`) и **микрозадачи** (`then`, `queueMicrotask`) — разные очереди; микрозадачи выполняются полностью после каждой макрозадачи.
- **`process.nextTick`** — отдельная очередь Node.js, которая обслуживается раньше микрозадач промисов.
- **`setTimeout(fn, 0)` — не «сразу»:** это минимум одна итерация цикла.
- **Блокирующий код задерживает всё:** таймеры, ответы, обработку запросов.
- **Внутри колбэка ввода-вывода `setImmediate` всегда раньше `setTimeout(…, 0)`.**
- **Рабочие потоки** выполняют код параллельно; данные копируются (structured clone), передаются (transfer) или разделяются (`SharedArrayBuffer`).
- **`Atomics`** делают операции над общей памятью безопасными.
- **Для ввода-вывода рабочие потоки не нужны:** он и так асинхронный; они нужны для нагрузки на процессор.

## Минимальный пример

```js
console.log('1 sync');
setTimeout(() => console.log('4 timeout'), 0);
Promise.resolve().then(() => console.log('3 microtask'));
console.log('2 sync');
```

```text
1 sync
2 sync
3 microtask
4 timeout
```

Сначала весь синхронный код, затем микрозадачи, затем таймер.

## Когда применять и когда нет

| Задача | Выбор |
|---|---|
| Ввод-вывод, сеть, таймеры | обычная асинхронность, потоки не нужны |
| Тяжёлое вычисление (хэш, сжатие, разбор) | рабочий поток |
| Разбить долгую работу, не блокируя цикл | порции с `setImmediate` |
| Общий счётчик между потоками | `SharedArrayBuffer` + `Atomics` |
| Изоляция сбоя | отдельный процесс (`child_process`, [модуль 16](../../overview.ru.md)) |

- ❌ Не выполняйте долгие синхронные циклы в обработчике запроса.
- ❌ Не полагайтесь на точное время срабатывания таймера.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | однопоточность, очереди, таймеры, блокировка цикла, `setImmediate` и `nextTick` |
| [2. Продвинутая теория](advanced.ru.md) | фазы цикла Node.js, порядок очередей, рабочие потоки, сообщения, общая память, измерение задержек |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| [5. Запускаемые примеры](code/examples/) | примеры и [решения упражнений](code/solutions/) |
| 6. Тесты | пока не создан — `/learn javascript 13-event-loop-and-concurrency level 6` |

## Связанные материалы

- Пререквизиты: [12 · Промисы и async/await](../12-promises-and-async-await/overview.ru.md)
- Дальше: [14 · Ошибки и отладка](../14-errors-and-debugging/overview.ru.md)
- Аналоги в других треках: [C#: параллелизм](../../../csharp/modules/18-concurrency/overview.ru.md), [Python](../../../python/overview.ru.md) (GIL, asyncio), [Linux: процессы](../../../linux/overview.ru.md)
- [Обновления состояния и таймеры в React](../../../react/modules/03-state-and-events/overview.ru.md)
- [Производительность рендера в React](../../../react/modules/11-performance/overview.ru.md)
- Аналог в Python: [Asyncio](../../../python/modules/14-asyncio/overview.ru.md)
- Аналог в Python: [Потоки и процессы](../../../python/modules/15-concurrency/overview.ru.md)
- Дальше: [19 · Производительность и память](../19-performance-and-memory/overview.ru.md)
- [RxJS: операторы времени](../../../rxjs/modules/04-time-operators/overview.ru.md)
- [RxJS: планировщики](../../../rxjs/modules/10-schedulers/overview.ru.md)
- Аналог в C#: [справочник асинхронности .NET](../../../csharp/modules/10a-async-catalog/overview.ru.md)
