---
title: "Core Web Vitals: базовая теория"
lang: ru
track: web-platform
kind: module
doc: basics
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [модуль 09](../09-browser-rendering/overview.ru.md), [модуль 10](../10-resource-loading/overview.ru.md), [модуль 11](../11-images-fonts-media/overview.ru.md) · **Время:** ~2 ч

## О чём этот модуль

Владелец «Лавки чая» говорит: «у меня всё открывается мгновенно», а покупатели уходят, не дождавшись. У владельца быстрый ноутбук и прогретый кэш, у покупателя — телефон в метро. Нужны числа, которые отражают опыт покупателей.

К концу модуля читатель может объяснить три метрики, измерить их в браузере и связать плохое значение с причиной.

## Модель: три вопроса пользователя

```mermaid
flowchart LR
  A["Is it there yet? LCP"] --> B["Does it react? INP"]
  B --> C["Does it stay put? CLS"]
```

| Метрика | Что измеряет | Хорошо | Плохо |
|---|---|---|---|
| LCP (Largest Contentful Paint) | когда отрисован крупнейший элемент в окне | ≤ 2,5 с | > 4 с |
| INP (Interaction to Next Paint) | задержка от действия до следующего кадра | ≤ 200 мс | > 500 мс |
| CLS (Cumulative Layout Shift) | сколько содержимое неожиданно смещается | ≤ 0,1 | > 0,25 |

Между «хорошо» и «плохо» — «нуждается в улучшении». Страница проходит, если 75% посещений укладываются в «хорошо», отдельно для телефонов и компьютеров.

## Основные понятия

**Метрика** — число, которое заменяет ощущение «медленно». По числу можно сравнить две версии страницы и заметить ухудшение раньше, чем о нём напишут покупатели.

**Перцентиль** — значение, ниже которого лежит заданная доля измерений. 75-й перцентиль LCP, равный 3 с, означает: три четверти посещений увидели главный элемент не позже чем за 3 с, а четверть — позже. Среднее для этого не годится: одна зависшая вкладка искажает его, а сотня медленных телефонов растворяется среди быстрых компьютеров.

**Взаимодействие** — действие пользователя, на которое страница должна ответить: клик, касание, нажатие клавиши. Отклик складывается из ожидания, пока поток освободится, работы обработчиков и отрисовки следующего кадра. Пользователь видит только сумму.

**Сдвиг раскладки** — уже показанный элемент меняет положение без действия пользователя. Типичная неприятность: человек целится в кнопку «Отмена», над ней появляется баннер, и нажатие попадает в «Купить».

**`PerformanceObserver`** — объект браузера, который сообщает о записях измерений по мере их появления. Ему называют тип записей и функцию; параметр `buffered: true` отдаёт и то, что случилось до подписки, поэтому наблюдатель можно подключить не в самом начале.

## Измерение на странице

```html
<!doctype html><meta charset="utf-8"><style>body{margin:8px;font:16px sans-serif} #late{height:0}</style>
<div id="late"></div><h1 id="title">Green tea</h1><p id="big">A long description of the tea that is the largest block of text on this page, repeated to be large enough. A long description of the tea that is the largest block of text on this page.</p>
<button id="slow">Add to cart</button><button id="fast">Details</button>
<script>
const vitals = { lcp: null, cls: 0, inp: [] };
new PerformanceObserver(l => { for (const e of l.getEntries()) vitals.lcp = e.element?.id; }).observe({ type: 'largest-contentful-paint', buffered: true });
new PerformanceObserver(l => { for (const e of l.getEntries()) if (!e.hadRecentInput) vitals.cls += e.value; }).observe({ type: 'layout-shift', buffered: true });
new PerformanceObserver(l => { for (const e of l.getEntries()) if (e.interactionId && e.name === 'click') vitals.inp.push({ id: e.target?.id, duration: e.duration }); }).observe({ type: 'event', durationThreshold: 16, buffered: true });
document.querySelector('#slow').addEventListener('click', () => { const t = performance.now(); while (performance.now() - t < 300) {} document.querySelector('#title').textContent = 'Added'; });
document.querySelector('#fast').addEventListener('click', () => document.querySelector('#title').textContent = 'Details');
setTimeout(() => document.querySelector('#late').style.height = '150px', 800);
</script>
```

Страница открыта в окне 800×600; после появления «баннера» нажаты обе кнопки. Значения из объекта `vitals`:

```text
LCP element: #big, CLS after late banner: 0.098
#slow >=300ms, #fast <100ms
```

Разбор:

- Крупнейшим оказался абзац, а не заголовок: считается площадь видимой части.
- Блок высотой 150px, вставленный через 800 мс, сдвинул всё вниз и дал CLS 0,098 — почти предел одним изменением.
- Нажатие с 300-миллисекундным обработчиком — взаимодействие дольше 300 мс: пользователь всё это время не видел отклика.

Это учебный измеритель. В проекте берут библиотеку `web-vitals`: она учитывает тонкости вычисления.

## Поле и лаборатория

| | Полевые данные (field, RUM) | Лабораторные (lab) |
|---|---|---|
| Откуда | настоящие посетители | ваш запуск в заданных условиях |
| Инструменты | `web-vitals`, Chrome UX Report, Search Console | Lighthouse, DevTools, WebPageTest |
| Годится | оценить опыт и увидеть тренд | воспроизвести и отладить |
| INP | измеряется | Lighthouse не измеряет, вместо него TBT |

## Причины и лечение

| Плохая метрика | Частые причины | Что делать |
|---|---|---|
| LCP | медленный сервер, блокирующие стили, поздняя или тяжёлая картинка | ускорить ответ, [приоритеты](../10-resource-loading/overview.ru.md), размер картинки |
| INP | длинные задачи, тяжёлые обработчики, огромный DOM | [разбивать работу](../09-browser-rendering/overview.ru.md), показывать отклик сразу |
| CLS | картинки без размеров, вставки сверху, замена шрифта | резервировать место |

## Когда что использовать

Начинают с полевых данных: какая метрика и на каких страницах плохая. Затем воспроизводят в лаборатории с замедленным процессором и сетью.

## Попробуйте сами

<details>
<summary>Задайте блоку <code>#late</code> высоту 150px сразу, а по таймеру только заполните текстом.</summary>

CLS станет нулевым: место было зарезервировано.

</details>

<details>
<summary>В медленном обработчике сначала смените текст, а долгий цикл запустите через <code>setTimeout</code>.</summary>

Взаимодействие станет коротким: кадр с откликом отрисуется до долгой работы.

</details>

<details>
<summary>Вставьте баннер по нажатию кнопки, а не по таймеру.</summary>

Сдвиг сразу после действия помечается `hadRecentInput` и в CLS не входит.

</details>

## Ошибки новичка

- ❌ Судить по своему компьютеру.
- ❌ Смотреть на среднее вместо перцентиля.
- ❌ Считать оценку Lighthouse равной опыту пользователей.
- ❌ Лечить всё сразу, не определив метрику и причину.

## Итоги

- LCP, INP, CLS — загрузка, отклик, стабильность.
- Порог — 75-й перцентиль настоящих посещений.
- Поле говорит «что», лаборатория помогает понять «почему».

**Дальше:** причину ищут профилировщиком — [модуль 15](../15-performance-diagnostics/overview.ru.md). Части LCP и INP — в [продвинутой теории](advanced.ru.md).

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [web.dev: Web Vitals](https://web.dev/articles/vitals)
- [web.dev: INP](https://web.dev/articles/inp)
- [web.dev: CLS](https://web.dev/articles/cls)
