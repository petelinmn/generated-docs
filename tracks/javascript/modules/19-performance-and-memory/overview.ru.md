---
title: "Производительность и память"
lang: ru
track: javascript
kind: module
doc: overview
slug: 19-performance-and-memory
part: 3
levels: [1, 2, 3, 4]
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-08
---

# Производительность и память

🌐 **Русский** · [English](overview.en.md)

> Как измерять и ускорять программы на Node.js и не терять память: профилировщик вместо догадок, понимание сборщика мусора V8 и поиск утечек.

## Коротко

Производительность — это измерения. Сначала находят узкое место профилировщиком (`--cpu-prof`, DevTools), потом правят алгоритм или структуру данных и только в последнюю очередь — тонкости V8. Память управляется сборщиком мусора (garbage collector, GC): «утечка» в JavaScript — это объект, который по-прежнему достижим из корня (глобальный кэш, слушатель, таймер, замыкание), хотя уже не нужен.

## Ключевые идеи

- Измеряйте: `performance.now()`, `mark`/`measure`, медиана нескольких запусков после прогрева.
- Узкие места находит профиль процессора, а не интуиция.
- V8 строит быстрый код для объектов одинаковой формы: одинаковый порядок свойств, без `delete`.
- GC поколенческий: короткоживущие объекты дёшевы, долгоживущие дороже.
- Утечка — это достижимость: ищите её снимками кучи и цепочками удержания.
- Блокирующий синхронный код бьёт по задержке цикла событий: следите за `monitorEventLoopDelay`.
- CPU-тяжёлую работу выносят в worker-потоки.

## Минимальный пример

```js
import { performance } from "node:perf_hooks";

function work() {
  let s = 0;
  for (let i = 0; i < 1e6; i++) s += i;
  return s;
}

const t0 = performance.now();
work();
const ms = performance.now() - t0;
console.log(typeof ms, ms >= 0);

performance.mark("start");
work();
performance.mark("end");
const m = performance.measure("work", "start", "end");
console.log(m.name, m.entryType, m.duration >= 0);
```

```text
number true
work measure true
```

## Когда применять и когда нет

| Ситуация | Что делать |
|---|---|
| Запросы стали медленнее | профиль процессора, задержка цикла событий |
| Память растёт и не падает | снимки кучи, поиск удерживающих ссылок |
| «Кажется, так быстрее» | не оптимизировать без измерения |
| Короткий скрипт | оптимизация обычно не нужна |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | измерения, `performance.now`, `memoryUsage`, формы объектов, основные приёмы |
| [2. Продвинутая теория](advanced.ru.md) | сборщик мусора, утечки, профили `--cpu-prof`, снимки кучи, задержка цикла событий |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn javascript 19-performance-and-memory level 5` |
| 6. Тесты | пока не создан — `/learn javascript 19-performance-and-memory level 6` |

## Связанные материалы

- [13 · Цикл событий и конкурентность](../13-event-loop-and-concurrency/overview.ru.md)
- [16 · Node.js: файлы, потоки, процессы](../16-nodejs-files-streams-processes/overview.ru.md)
- [18 · Метапрограммирование](../18-metaprogramming/overview.ru.md) — `WeakRef` и `WeakMap`
- [14 · Ошибки и отладка](../14-errors-and-debugging/overview.ru.md)
- [Pino](../../libraries/pino/overview.ru.md)
- Аналоги: [Python: производительность](../../../python/modules/18-performance/overview.ru.md)
- [RxJS: паттерны и подвохи](../../../rxjs/modules/12-patterns-and-pitfalls/overview.ru.md)
- [Angular: производительность](../../../angular/modules/15-performance/overview.ru.md)
- Теория: [сборка мусора](../../../compilers/modules/09-runtime-and-gc/overview.ru.md) и [JIT-компиляция](../../../compilers/modules/10-jit/overview.ru.md) — поколения, встроенные кеши, деоптимизации
