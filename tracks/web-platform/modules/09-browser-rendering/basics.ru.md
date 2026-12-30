---
title: "Рендеринг в браузере: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 09-browser-rendering
part: 2
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Рендеринг в браузере: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 01](../01-how-a-page-works/overview.ru.md), [модуль 04](../04-box-model-and-flow/overview.ru.md) · **Время:** ~2,5 ч

## О чём этот модуль

Каталог «Лавки чая» вырос до тысячи товаров, и после нажатия «Выровнять карточки» страница замирает почти на секунду. Код выглядит невинно. Чтобы понять такое, нужно знать, что браузер делает между изменением DOM и пикселями.

К концу модуля читатель может назвать этапы кадра, объяснить, какое изменение какие этапы запускает, и найти в своём коде лишние пересчёты раскладки.

## Модель: конвейер

```mermaid
flowchart LR
  JS["JavaScript"] --> S["style"]
  S --> L["layout"]
  L --> P["paint"]
  P --> C["composite"]
```

| Этап | Что вычисляется |
|---|---|
| style | какие значения свойств у каждого элемента ([каскад](../03-css-cascade-and-selectors/overview.ru.md)) |
| layout (reflow) | размеры и положения коробок |
| paint | команды рисования: фон, текст, тени |
| composite | слои складываются в кадр, обычно на видеокарте |

Как в типографии: сначала решают, каким шрифтом набирать, потом верстают полосы, потом печатают краски, потом складывают листы. Изменить цвет — перепечатать; изменить ширину колонки — переверстать всё.

## Что запускает какие этапы

| Изменение | layout | paint | composite |
|---|---|---|---|
| `width`, `height`, `margin`, `top`, шрифт, добавление узлов | да | да | да |
| `color`, `background`, `box-shadow` | нет | да | да |
| `transform`, `opacity` (на своём слое) | нет | нет | да |

Поэтому движение делают через `transform`, а не `left`. Подробно — в [модуле 12](../12-animations/overview.ru.md).

## Главный поток и кадр

Скрипты, стиль, раскладка и отрисовка выполняются по очереди в главном потоке вкладки (main thread). Экран обновляется обычно 60 раз в секунду, и на всё между кадрами — около 16,7 мс. Браузер откладывает пересчёт: сто изменений стилей подряд дают один кадр и одну раскладку.

```mermaid
sequenceDiagram
  participant L as event loop
  participant S as script
  participant R as renderer
  L->>S: task (click, timer)
  S->>L: microtasks
  L->>R: time for a frame
  R->>S: requestAnimationFrame callbacks
  R->>R: style, layout, paint
```

Порядок виден из консоли:

```js
setTimeout(() => console.log('timeout'));
requestAnimationFrame(() => {
  console.log('rAF 1');
  queueMicrotask(() => console.log('microtask in rAF'));
  requestAnimationFrame(() => console.log('rAF 2'));
});
Promise.resolve().then(() => console.log('microtask'));
console.log('sync');
```

```text
sync
microtask
timeout
rAF 1
microtask in rAF
rAF 2
```

`requestAnimationFrame` выполняет функцию перед следующим кадром. Зарегистрированная внутри неё попадает уже в следующий. Порядок `timeout` и первого `rAF` не гарантирован: он зависит от того, когда подойдёт кадр.

## Принудительная раскладка

Если скрипт читает размер (`offsetWidth`, `getBoundingClientRect`) после изменения стиля, браузер не может ждать кадра и считает раскладку немедленно. В цикле это повторяется на каждом шаге.

```html
<div id="list"></div>
```

```js
for (let i = 0; i < 1000; i++) { const d = document.createElement('div'); d.textContent = 'tea ' + i; list.append(d); }

// interleaved: read, write, read, write...
for (const d of list.children) { d.style.width = list.offsetWidth - 10 + 'px'; }

// batched: one read, then only writes
const w = list.offsetWidth - 20 + 'px';
for (const d of list.children) d.style.width = w;
```

Счётчик раскладок браузера и время скрипта для каждого цикла:

```text
interleaved: layouts=1000, script ms=713
batched: layouts=1, script ms=1
```

Тысяча раскладок против одной. Время зависит от компьютера, соотношение — нет. Правило: сначала все чтения, потом все записи.

## Длинные задачи

Пока выполняется задача, нажатия и кадры ждут. Задачи дольше 50 мс называют длинными (long task). Их сообщает `PerformanceObserver`:

```js
new PerformanceObserver(list => {
  for (const e of list.getEntries()) console.log(`longtask ${e.duration >= 50 ? '>=50ms' : e.duration}`);
}).observe({ type: 'longtask' });
setTimeout(() => { const t = performance.now(); while (performance.now() - t < 120) {} });
```

```text
longtask >=50ms
```

## Как увидеть в DevTools

Вкладка Performance: запись, действие на странице, остановка. Жёлтое — скрипт, фиолетовое — стиль и раскладка, зелёное — отрисовка. Принудительная раскладка помечена предупреждением.

## Когда что использовать

| Задача | Подходит | Не подходит |
|---|---|---|
| изменение перед кадром | `requestAnimationFrame` | `setTimeout(…, 16)` |
| реакция на размер элемента | `ResizeObserver` | опрос в цикле |
| видимость элемента | `IntersectionObserver` | обработчик `scroll` с `getBoundingClientRect` |
| долгие вычисления | Web Worker или порции | один большой цикл |
| тысячи строк | виртуализация, `content-visibility` | всё в DOM |

## Попробуйте сами

<details>
<summary>В чередующемся цикле читайте <code>list.childElementCount</code> вместо <code>offsetWidth</code>.</summary>

Раскладка не понадобится: количество узлов известно из DOM. Останется один пересчёт.

</details>

<details>
<summary>Увеличьте число строк до 10 000.</summary>

Чередующийся цикл замедлится намного сильнее чем в десять раз: растут и число раскладок, и цена каждой.

</details>

<details>
<summary>Замените <code>width</code> на <code>color</code>.</summary>

Раскладка не потребуется ни в каком порядке, только отрисовка.

</details>

## Ошибки новичка

- ❌ Чтение размеров внутри цикла с записью.
- ❌ Анимация через `top`/`left`.
- ❌ Обработчик `scroll`, делающий тяжёлую работу на каждое событие.
- ❌ Выводы без записи профиля.

## Итоги

- Стиль → раскладка → отрисовка → композиция.
- Чем раньше этап затронут, тем дороже.
- Главный поток общий: длинная задача замораживает страницу.
- Чтения и записи разделяют.

**Дальше:** рисовать быстро мало, если файлы приходят поздно, — [модуль 10](../10-resource-loading/overview.ru.md). Слои и разбиение задач — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Асинхронность JavaScript](../../../javascript/overview.ru.md)

## Источники

- [web.dev: Rendering performance](https://web.dev/articles/rendering-performance)
- [web.dev: Avoid large, complex layouts and layout thrashing](https://web.dev/articles/avoid-large-complex-layouts-and-layout-thrashing)
- [HTML: event loop processing model](https://html.spec.whatwg.org/multipage/webappapis.html#event-loop-processing-model)
