---
title: "Core Web Vitals: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Из чего состоит LCP

| Часть | Что это |
|---|---|
| TTFB | ожидание первого байта |
| задержка загрузки ресурса | пока браузер не начал качать картинку |
| время загрузки ресурса | сама загрузка |
| задержка отрисовки | пока элемент не показан |

Оптимизируют самую большую часть. Если картинка находится поздно, поможет `img` в разметке вместо фона CSS и `fetchpriority="high"`.

## Из чего состоит INP

Задержка ввода (поток занят чужой задачей) + время обработчиков + задержка до кадра (стили, раскладка, отрисовка). Долгий обработчик лечат так:

```js
button.addEventListener('click', async () => {
  showSpinner();
  await new Promise(r => requestAnimationFrame(() => setTimeout(r)));
  doHeavyWork();
});
```

## Сбор данных

```js
import { onCLS, onINP, onLCP } from 'web-vitals';
const send = metric => navigator.sendBeacon('/vitals', JSON.stringify({ name: metric.name, value: metric.value, id: metric.id, page: location.pathname }));
onCLS(send); onINP(send); onLCP(send);
```

`sendBeacon` отправляет данные, даже если страницу закрывают. Не отправляйте личные данные в адресах и метках.

## Бюджеты

Ограничения в CI: размер скриптов, LCP в Lighthouse CI. Бюджет ловит ухудшение до выпуска.

## Вспомогательные метрики

| Метрика | Что |
|---|---|
| TTFB | ответ сервера |
| FCP | первое содержимое |
| TBT | суммарная «лишняя» часть длинных задач в лаборатории |

## Одностраничные приложения

Переходы без загрузки документа стандартные метрики видят плохо: LCP считается для первой загрузки.

## Лучшие практики

- Смотреть распределения по устройствам и страницам.
- Мерить до и после изменения.

## Частые ошибки

- ❌ Убрать «крупный элемент», чтобы обмануть LCP.
- ❌ Индикатор загрузки, который сам сдвигает содержимое.

## Связанные материалы

- [Изображения](../11-images-fonts-media/overview.ru.md)

## Источники

- [web.dev: Optimize LCP](https://web.dev/articles/optimize-lcp)
- [GoogleChrome/web-vitals](https://github.com/GoogleChrome/web-vitals)
