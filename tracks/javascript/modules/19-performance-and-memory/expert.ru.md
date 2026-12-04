---
title: "Производительность и память: экспертный уровень"
lang: ru
track: javascript
kind: module
doc: expert
slug: 19-performance-and-memory
part: 3
tags: [performance,memory,garbage-collection,v8,profiling,memory-leak,perf-hooks]
versions: "Node.js 24, V8 13.6"
status: draft
updated: 2026-12-04
---

# Производительность и память: экспертный уровень

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [основы](basics.ru.md) и [продвинутую теорию](advanced.ru.md). Примеры запускались на Node.js 24.15 (V8 13.6) с флагом `--allow-natives-syntax` там, где используются `%…`-функции — это внутренний отладочный интерфейс V8, он может меняться между версиями.

## Справочник

### Инструменты и флаги

| Инструмент | Назначение |
|---|---|
| `performance.now()`, `mark`, `measure` | замеры времени |
| `PerformanceObserver` (`gc`, `measure`, `function`) | подписка на события производительности |
| `monitorEventLoopDelay`, `eventLoopUtilization` | задержка и загрузка цикла событий |
| `process.memoryUsage()`, `memoryUsage.rss()` | память процесса |
| `v8.getHeapStatistics()`, `getHeapSpaceStatistics()` | состояние кучи |
| `v8.writeHeapSnapshot()` | снимок кучи |
| `--cpu-prof`, `--cpu-prof-dir`, `--cpu-prof-interval`, `--cpu-prof-name` | профиль процессора |
| `--heap-prof`, `--heap-prof-dir`, `--heap-prof-interval`, `--heap-prof-name` | профиль выделений |
| `--heapsnapshot-signal`, `--heapsnapshot-near-heap-limit` | снимок по сигналу или перед исчерпанием кучи |
| `--max-old-space-size`, `--max-semi-space-size` | размеры старого и молодого поколений |
| `--trace-gc`, `--expose-gc` | журнал сборок; функция `gc()` |
| `--inspect`, `--inspect-brk` | подключение DevTools |
| `--report-on-fatalerror`, `--diagnostic-dir` | диагностический отчёт при аварии |

### Виды элементов массива

| Вид | Содержимое |
|---|---|
| `PACKED_SMI_ELEMENTS` | только малые целые, без дырок |
| `PACKED_DOUBLE_ELEMENTS` | числа с плавающей точкой |
| `PACKED_ELEMENTS` | произвольные значения |
| `HOLEY_*` | то же, но есть «дырки» |

Переходы идут только вправо и не обращаются: Smi → Double → произвольные, PACKED → HOLEY.

## Внутреннее устройство

**Конвейер исполнения.** JavaScript разбирается и исполняется интерпретатором Ignition; горячие функции компилируются базовым компилятором Sparkplug, затем оптимизирующими Maglev и TurboFan. Оптимизация опирается на **предположения** (формы объектов, типы), которые собирают обратной связью (feedback). Если предположение нарушено, происходит деоптимизация — возврат к медленному коду.

**Формы и inline cache.** Объект хранит указатель на форму (Map); доступ `obj.x` в конкретном месте кода запоминает формы и смещение свойства. Одна форма — мономорфный доступ, 2–4 — полиморфный, больше — мегаморфный (общая таблица, медленнее).

**Быстрые свойства и словарный режим.** Пока свойства добавляются по порядку, у объекта быстрые свойства. Удаление не последнего свойства и многие динамические операции переводят объект в режим словаря:

```js
const fast = { a: 1, b: 2, c: 3 };
console.log(%HasFastProperties(fast));
delete fast.a;                                   // deleting a non-last property
console.log(%HasFastProperties(fast));

const clean = { a: 1, b: 2, c: 3 };
clean.a = undefined;                             // keeps the shape
console.log(%HasFastProperties(clean));
```

```text
true
false
true
```

**Виды элементов.**

```js
const a = [1, 2, 3];
console.log(%HasSmiElements(a));
a.push(1.5);
console.log(%HasSmiElements(a), %HasDoubleElements(a));
a.push("text");
console.log(%HasDoubleElements(a), %HasObjectElements(a));
```

```text
true
false true
false true
```

**Сборка мусора.** Молодое поколение: полупространства, копирующий Scavenge (параллельный); старое: инкрементальная и конкурентная маркировка, параллельное очищение и уплотнение страниц. Пауза «остановить мир» (stop-the-world) сокращается, но не исчезает.

## Подвохи

### 1. Дырки не исчезают

```js
const a = [1, 2, 3];
console.log(%HasHoleyElements(a));
a[5] = 6;                                       // writing past the end leaves holes
console.log(%HasHoleyElements(a));
a.length = 3;                                   // the holes are gone, the kind is not
console.log(%HasHoleyElements(a));
```

```text
false
true
true
```

### 2. `delete` ломает быстрые свойства

См. пример выше: `delete fast.a` перевёл объект в режим словаря, а присваивание `undefined` — нет.

### 3. Буфер из пула удерживает общий пул

```js
console.log(Buffer.poolSize);
console.log(Buffer.allocUnsafe(10).buffer.byteLength);   // a slice of a shared 8 KiB pool
console.log(Buffer.alloc(10).buffer.byteLength);         // its own memory
console.log(Buffer.allocUnsafe(10000).buffer.byteLength);
```

```text
8192
8192
10
10000
```

`Buffer.allocUnsafe` для небольших размеров нарезает кусок общего пула в 8 КиБ (поэтому он быстр и «небезопасен»: память не обнуляется). Срез такого буфера удерживает весь пул. Для долгоживущих данных копируйте: `Buffer.from(buf)`.

### 4. Один замер не доказывает ничего

JIT, GC и кэши процессора искажают единичные замеры. Нужны прогрев, несколько запусков и статистика.

### 5. Замыкания делят контекст

Одна большая переменная в общем контексте удерживается всеми замыканиями (пример про `leaky` и `tidy` выше).

### 6. `gc()` не гарантирует очистку `WeakRef`

Цель `WeakRef` живёт до конца текущей задачи, поэтому сначала нужно отдать управление циклу событий (см. пример выше).

### 7. `--trace-gc` и профили — не для продакшена «навсегда»

Профилирование добавляет накладные расходы; включайте на время диагностики.

### 8. `heapUsed` растёт без утечки

Сборка не мгновенна: ориентируйтесь на значение после нескольких сборок и на тренд.

## Компромиссы и альтернативы

- **Clinic.js**, **0x** — инструменты поверх тех же профилей (флеймграфы).
- **Chrome DevTools** — основной интерфейс для профилей и снимков.
- **Метрики в продакшене**: `prom-client`, OpenTelemetry — задержка цикла событий, GC, память.
- **Worker-потоки** вместо оптимизации, когда задача CPU-bound.
- **Нативные аддоны / WebAssembly** для горячих вычислений.

## Вопросы с собеседований

<details><summary>1. Как правильно измерять время выполнения кода в Node.js?</summary>

`performance.now()` (монотонные миллисекунды) или `performance.mark`/`measure`. Измерять несколько запусков после прогрева и брать медиану: JIT-компилятор оптимизирует код не сразу.

→ [basics](basics.ru.md#измерения)

</details>

<details><summary>2. Что такое «форма» (hidden class, Map) объекта в V8?</summary>

Внутреннее описание набора и порядка свойств. Объекты с одинаковой формой используют общие inline cache и быстрый доступ; разный порядок свойств даёт разные формы.

→ [basics](basics.ru.md#формы-объектов)

</details>

<details><summary>3. Как устроен сборщик мусора V8 в двух словах?</summary>

Поколенческий: молодое поколение собирается быстро копирующим сборщиком (Scavenge), выжившие объекты переезжают в старое поколение, которое собирается Mark-Compact (маркировка, очистка, уплотнение) с инкрементальной и параллельной работой.

→ [advanced](advanced.ru.md#сборщик-мусора-v8)

</details>

<details><summary>4. Назовите типичные причины утечек памяти в Node.js.</summary>

Глобальные кэши без вытеснения, слушатели событий, добавляемые и не снимаемые, таймеры и интервалы, замыкания с общим контекстом, накопление данных в массивах и `Map`.

→ [advanced](advanced.ru.md#утечки-памяти)

</details>

<details><summary>5. Как найти утечку?</summary>

Снимать кучу (`v8.writeHeapSnapshot`, DevTools) в разные моменты, сравнивать, смотреть цепочку удержания (retainers); следить за `heapUsed` после принудительного `gc()` в тестовой среде.

→ [advanced](advanced.ru.md#снимки-кучи)

</details>

<details><summary>6. Чем `--cpu-prof` отличается от `--heap-prof`?</summary>

`--cpu-prof` сохраняет профиль процессора (где тратится время), `--heap-prof` — выборочный профиль выделений памяти (кто выделяет).

→ [advanced](advanced.ru.md#профиль-процессора)

</details>

<details><summary>7. Зачем `monitorEventLoopDelay`?</summary>

Измеряет задержку цикла событий: если она велика, синхронный код блокирует обработку запросов. Дополняет `eventLoopUtilization`.

→ [advanced](advanced.ru.md#задержка-цикла-событий)

</details>

<details><summary>8. Что такое inline cache и мономорфность?</summary>

Место обращения к свойству запоминает формы объектов. Одна форма — мономорфный (быстрый) случай, 2–4 — полиморфный, больше — мегаморфный (медленный).

→ [expert](expert.ru.md#внутреннее-устройство)

</details>

<details><summary>9. Почему `delete obj.prop` считается плохой практикой?</summary>

Удаление не последнего свойства переводит объект в медленный режим словаря. Вместо этого присвойте `undefined` или создайте новый объект без свойства.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>10. Что такое «виды элементов» (elements kinds) массива?</summary>

Внутреннее представление: Smi, double, произвольные значения, с дырками и без. Переходы идут только в сторону более общего вида и не откатываются.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>11. Что происходит с видом массива после записи за его концом?</summary>

Образуются дырки, массив получает вид HOLEY, и даже после уменьшения `length` он не возвращается к PACKED. Разница обычно мала; измеряйте, не гадайте.

→ [expert](expert.ru.md#подвохи)

</details>

<details><summary>12. Когда оптимизировать, а когда нет?</summary>

Сначала измерить и найти узкое место профилировщиком. Читаемый код с правильными структурами данных и алгоритмом важнее микрооптимизаций.

→ [basics](basics.ru.md#когда-оптимизировать)

</details>


## Шпаргалка

```text
Измерить      performance.now() / mark / measure, медиана после прогрева
CPU           node --cpu-prof app.js  → .cpuprofile → DevTools
Память        v8.writeHeapSnapshot() → DevTools → Retainers
Цикл событий  monitorEventLoopDelay, eventLoopUtilization
GC            --trace-gc, PerformanceObserver("gc")
Лимит         --max-old-space-size=<МБ>
```

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [13 · Цикл событий и конкурентность](../13-event-loop-and-concurrency/overview.ru.md)
- [18 · Метапрограммирование](../18-metaprogramming/overview.ru.md)

## Источники

- [V8: Elements kinds](https://v8.dev/blog/elements-kinds)
- [V8: Maglev — V8's fastest optimizing JIT](https://v8.dev/blog/maglev)
- [V8: Fast properties in V8](https://v8.dev/blog/fast-properties)
- [Node.js: CLI options](https://nodejs.org/api/cli.html)
- [Node.js: Buffer.allocUnsafe](https://nodejs.org/api/buffer.html#static-method-bufferallocunsafesize)
