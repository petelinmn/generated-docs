---
title: "Рендеринг в браузере"
lang: ru
track: web-platform
kind: module
doc: overview
slug: 09-browser-rendering
part: 2
levels: [1, 2, 3, 4]
tags: [web-platform, browser, rendering, reflow, repaint, event-loop]
versions: "Chromium (Microsoft Edge 159)"
status: draft
updated: 2026-12-30
---

# Рендеринг в браузере

🌐 **Русский** · [English](overview.en.md)

## Коротко

Из DOM и стилей браузер вычисляет стили, раскладку, отрисовывает и компонует кадр. Всё это и скрипты делят главный поток. Пока он занят, страница не отвечает.

## Ключевые идеи

- Конвейер: стиль → раскладка → отрисовка → композиция.
- Разные изменения запускают разные этапы.
- Кадр при 60 Гц — около 16,7 мс.
- Чтение размеров после записи заставляет считать раскладку сразу.
- Задача дольше 50 мс — длинная.

## Минимальный пример

```js
requestAnimationFrame(() => box.style.transform = 'translateX(100px)');
```

## Когда это нужно

- ✅ Подтормаживает прокрутка, ввод или анимация.
- ❌ Оптимизировать без измерения.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | этапы кадра, что их запускает, главный поток |
| [2. Продвинутая теория](advanced.ru.md) | принудительная раскладка, rAF, длинные задачи, слои |
| [3. Экспертная теория](expert.ru.md) | процессы и потоки, планирование, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | ещё не создан — `/learn web-platform 09-browser-rendering level 5` |
| 6. Тесты | ещё не создан — `/learn web-platform 09-browser-rendering level 6` |

## Связанные материалы

- Раньше: [01 · Как работает страница](../01-how-a-page-works/overview.ru.md), [04 · Блочная модель](../04-box-model-and-flow/overview.ru.md)
- Дальше: [10 · Загрузка ресурсов](../10-resource-loading/overview.ru.md)
- [04 · Web API (Rust Wasm)](../../../rust-wasm/modules/04-web-apis/overview.ru.md)
