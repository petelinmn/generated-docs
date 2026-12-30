---
title: "Диагностика производительности: продвинутая теория"
lang: ru
track: web-platform
kind: module
doc: advanced
slug: 15-performance-diagnostics
part: 3
tags: [web-platform, performance, devtools, profiling, memory-leaks, long-tasks]
versions: "Microsoft Edge 159 DevTools"
status: draft
updated: 2026-12-30
---

# Диагностика производительности: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Свои метки

```js
performance.mark('total');
computeCart();
performance.measure('total', 'total');
```

Замеры видны на дорожке Timings в записи Performance и доступны через `PerformanceObserver` для отправки на сервер.

## Типовые находки в профиле

| В профиле | Причина |
|---|---|
| много коротких Layout внутри функции | [принудительная раскладка](../09-browser-rendering/overview.ru.md) в цикле |
| долгий Evaluate Script при загрузке | слишком большой бандл |
| частый GC | много временных объектов |
| долгий Recalculate Style | огромный DOM и сложные селекторы |

## Удерживающие цепочки

В снимке кучи панель Retainers показывает, кто ссылается на объект. Частые виновники: глобальные массивы и кэши без предела, неснятые обработчики на `window`, таймеры, замыкания, удерживающие DOM, наблюдатели без `disconnect()`.

```js
const controller = new AbortController();
window.addEventListener('resize', onResize, { signal: controller.signal });
// when the component is removed
controller.abort();
```

## Вынести из главного потока

Тяжёлые вычисления — в Web Worker: `worker.postMessage(data)`, результат приходит сообщением. DOM внутри worker недоступен.

## Лучшие практики

- Сохранять записи профиля «до» и «после».
- Проверять на слабом устройстве, а не только замедлением.
- Один замер — не вывод: смотреть медиану нескольких.

## Частые ошибки

- ❌ Кэш без предела и срока.
- ❌ Микрооптимизации цикла при проблеме в сети.

## Связанные материалы

- [Наблюдаемость](../../../observability/overview.ru.md)

## Источники

- [MDN: Performance API](https://developer.mozilla.org/en-US/docs/Web/API/Performance_API)
- [MDN: Web Workers](https://developer.mozilla.org/en-US/docs/Web/API/Web_Workers_API/Using_web_workers)
