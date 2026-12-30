---
title: "Диагностика производительности: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Диагностика производительности: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 09](../09-browser-rendering/overview.ru.md), [модуль 14](../14-web-vitals/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Метрика [INP](../14-web-vitals/overview.ru.md) на странице заказа плохая, а каталог «Лавки чая» после получаса пользования еле шевелится. Метрика говорит, что проблема есть, но не где она. Нужны инструменты, которые показывают, какая функция заняла поток и что занимает память.

К концу модуля читатель может выбрать нужную вкладку DevTools, найти долгую задачу и подтвердить утечку памяти.

## Модель: врач

Сначала жалоба, потом измерение, затем гипотеза, лечение и повторное измерение.

```mermaid
flowchart LR
  A["Reproduce"] --> B["Measure"]
  B --> C["Find the biggest cost"]
  C --> D["Change one thing"]
  D --> E["Measure again"]
  E --> B
```

## Основные понятия

**Профилировщик** записывает, чем занимался браузер: какие функции вызывались и сколько длились, когда считались стили и раскладка. Он заменяет спор «наверное, тормозит список» записью, где это видно.

**Главный поток** выполняет скрипты, стили, раскладку и большую часть отрисовки по очереди. Пока идёт одно, остальное ждёт, поэтому долгая функция останавливает и реакцию на клики ([модуль 09](../09-browser-rendering/overview.ru.md)).

**Куча** (heap) — память, где лежат объекты JavaScript. **Сборщик мусора** время от времени освобождает те, до которых нельзя добраться по ссылкам от глобальных объектов, текущих функций и документа.

**Снимок кучи** — список всех объектов в памяти на данный момент с указанием, кто на кого ссылается. Один снимок мало что говорит; сравнение двух, до и после повторяющегося действия, показывает, что накапливается.

**Отсоединённый узел** (detached node) — элемент, убранный из документа, на который всё ещё есть ссылка из кода. Он не виден, но занимает память вместе со своими потомками.

**Замедление** (throttling) в DevTools искусственно тормозит процессор и сеть. Оно не превращает ноутбук в телефон, но позволяет увидеть проблемы, которые на быстрой машине незаметны.

## Инструменты

| Жалоба | Вкладка DevTools | Что смотреть |
|---|---|---|
| долго открывается | Network, Lighthouse | водопад, размеры, порядок |
| тормозит отклик и прокрутка | Performance | долгие задачи, flame chart |
| со временем всё хуже | Memory, Performance monitor | рост кучи и числа узлов DOM |
| лишний код | Coverage | неиспользуемые байты |

Замеряют в окне без расширений, с замедлением процессора и сети в панели Performance.

**Flame chart** читают так: по горизонтали время, по вертикали стек вызовов. Широкая полоса — дорогая функция; красный уголок отмечает долгую задачу (long task) — больше 50 мс, пока которой поток не отвечает.

## Долгий кадр из кода

Chromium умеет сообщить, какой сценарий занял кадр (Long Animation Frames):

```html
<!doctype html><meta charset="utf-8"><button id="b">Add to cart</button>
<script>
function heavy() { const t = performance.now(); while (performance.now() - t < 200) {} document.body.append('done'); }
new PerformanceObserver(list => {
  for (const f of list.getEntries()) {
    const s = f.scripts.find(s => s.invoker.includes('onclick'));
    if (!s) continue;
    console.log(`long animation frame: >=200ms ${f.duration >= 200}, blocking>100 ${f.blockingDuration > 100}, invoker=${s.invoker}, function=${s.sourceFunctionName}`);
  }
}).observe({ type: 'long-animation-frame', buffered: true });
document.querySelector('#b').onclick = heavy;
</script>
```

После нажатия кнопки:

```text
long animation frame: >=200ms true, blocking>100 true, invoker=BUTTON#b.onclick, function=heavy
```

Разбор: названы элемент, обработчик и функция. Такие записи можно собирать у настоящих пользователей.

## Утечка памяти

Сборщик мусора освобождает только недостижимые объекты. Если удалённые из страницы узлы остаются в массиве, карте или замыкании подписки, они живут дальше.

```html
<!doctype html><meta charset="utf-8"><div id="list"></div>
<script>
window.cache = [];
function render(keep) {
  const list = document.querySelector('#list');
  list.replaceChildren();
  for (let i = 0; i < 1000; i++) {
    const row = document.createElement('div');
    row.textContent = 'row ' + i;
    list.append(row);
    if (keep) window.cache.push(row);
  }
}
</script>
```

Число узлов DOM в памяти измерено после принудительной сборки мусора, относительно пустой страницы: после пяти вызовов `render(true)`, после очистки `cache` и списка и после пяти вызовов `render(false)`:

```text
leaking version, extra nodes after 5 renders: 10000
after cache.length = 0: 0
fixed version, after 5 renders: 2000
```

Разбор:

- 5 перерисовок по 1000 строк дали 10000 лишних узлов (элемент и его текст): старые строки удалены со страницы, но их держит `cache`.
- Очистка массива вместе со списком освободила всё.
- Исправленная версия держит только текущие 2000 узлов.

Вручную то же видно так: вкладка Memory → снимок кучи → действие несколько раз → второй снимок → сравнение и фильтр `Detached`.

## Когда что использовать

`console.time` и метки — проверить гипотезу об одном участке. Профилировщик — когда неизвестно, где искать. Полевые записи — когда у разработчика не воспроизводится.

## Попробуйте сами

<details>
<summary>Замените цикл в <code>heavy</code> на 30 мс.</summary>

Долгого кадра не будет: записи появляются для кадров дольше 50 мс.

</details>

<details>
<summary>Разбейте работу на куски по 20 мс через <code>setTimeout</code>.</summary>

Долгие кадры исчезнут, страница будет отвечать между кусками; общее время немного вырастет.

</details>

<details>
<summary>В <code>render(true)</code> кладите в массив только <code>row.textContent</code>.</summary>

Узлы не утекут: хранится строка, а не элемент.

</details>

## Ошибки новичка

- ❌ Профилировать отладочную сборку и считать это результатом.
- ❌ Мерить один раз.
- ❌ Оптимизировать не самое дорогое.
- ❌ Оставлять включённые расширения браузера.

## Итоги

- Измерить, изменить одно, измерить снова.
- Долгая задача мешает отклику; flame chart показывает виновника.
- Утечка — это лишняя ссылка.

**Дальше:** самый быстрый запрос — тот, которого не было, — [модуль 16](../16-caching-and-service-workers/overview.ru.md). Метки и снимки подробнее — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Событийный цикл JavaScript](../../../javascript/overview.ru.md)

## Источники

- [Chrome DevTools: Analyze runtime performance](https://developer.chrome.com/docs/devtools/performance)
- [Chrome: Long Animation Frames API](https://developer.chrome.com/docs/web-platform/long-animation-frames)
- [Chrome DevTools: Fix memory problems](https://developer.chrome.com/docs/devtools/memory-problems)
