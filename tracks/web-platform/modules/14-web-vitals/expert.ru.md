---
title: "Core Web Vitals: экспертная теория"
lang: ru
track: web-platform
kind: module
doc: expert
slug: 14-web-vitals
part: 3
tags: [web-platform, performance, web-vitals, lcp, inp, cls]
versions: "Web Vitals (LCP, INP, CLS); Microsoft Edge 159"
status: draft
updated: 2026-12-30
---

# Core Web Vitals: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Тонкости определений

- LCP перестаёт обновляться после первого действия пользователя.
- Кандидаты LCP: `img`, картинка в `svg`, постер видео, блок с фоновой картинкой, текстовые блоки.
- CLS — не сумма за всё время, а наибольшее «окно» сдвигов: промежутки меньше 1 с, окно не длиннее 5 с.
- Сдвиг в течение 500 мс после действия не считается.
- Оценка сдвига = доля затронутой площади × доля расстояния.
- INP — почти самое долгое взаимодействие за визит; при большом их числе отбрасываются выбросы. Учитываются клики, касания и клавиши, не прокрутка и наведение.

## API

| `type` | Записи |
|---|---|
| `largest-contentful-paint` | кандидаты |
| `layout-shift` | сдвиги |
| `event` | взаимодействия |
| `long-animation-frame` | долгие кадры |
| `navigation`, `resource`, `paint` | загрузка |

Часть этих типов есть только в Chromium.

## Подвохи

- `buffered: true` возвращает записи, появившиеся до подписки.
- Фоновая вкладка искажает LCP.
- `transform` не считается сдвигом.
- Кадры и `iframe` чужих источников учитываются в полевых данных иначе, чем из скрипта.
- Возврат из bfcache — отдельное посещение.

## Компромиссы и альтернативы

Метрики — приближение опыта. Свои метки (`performance.mark`) измеряют то, что важно именно продукту, например «цена видна».

## Code review

Плохо:

```js
window.addEventListener('load', () => fetch('/vitals', { method: 'POST', body: String(performance.now()) }));
```

Замечания: `load` не отражает опыт; один замер вместо метрик; запрос потеряется при закрытии.

Лучше:

```js
onLCP(metric => navigator.sendBeacon('/vitals', JSON.stringify(metric)));
```

## Чек-лист code review

- Не добавляет ли изменение сдвигов?
- Есть ли отклик на действие в пределах кадра-двух?
- Не стал ли тяжелее главный элемент?
- Собираются ли полевые данные?

## Вопросы с собеседований

**1. Назовите Core Web Vitals.**

<details><summary>Ответ</summary>

LCP, INP, CLS.

</details>

**2. Пороги «хорошо»?**

<details><summary>Ответ</summary>

2,5 с; 200 мс; 0,1.

</details>

**3. Какой перцентиль?**

<details><summary>Ответ</summary>

75-й.

</details>

**4. Чем заменили FID?**

<details><summary>Ответ</summary>

INP: он учитывает все взаимодействия и весь путь до кадра.

</details>

**5. Поле против лаборатории?**

<details><summary>Ответ</summary>

Настоящие пользователи против контролируемого запуска.

</details>

**6. Почему CLS без единиц?**

<details><summary>Ответ</summary>

Произведение долей площади и расстояния.

</details>

**7. Что такое TBT?**

<details><summary>Ответ</summary>

Лабораторная замена для отзывчивости: блокирующее время длинных задач.

</details>

**8. Из чего состоит INP?**

<details><summary>Ответ</summary>

Задержка ввода, обработка, отрисовка.

</details>

**9. Зачем `sendBeacon`?**

<details><summary>Ответ</summary>

Отправка при уходе со страницы.

</details>

**10. Почему сдвиг после клика не считается?**

<details><summary>Ответ</summary>

Он ожидаем пользователем (в пределах 500 мс).

</details>

**11. Что чаще всего является LCP?**

<details><summary>Ответ</summary>

Крупная картинка или блок текста.

</details>

## Шпаргалка

- LCP ≤ 2,5 с · INP ≤ 200 мс · CLS ≤ 0,1 · p75.

## Связанные материалы

- [Диагностика](../15-performance-diagnostics/overview.ru.md)

## Источники

- [web.dev: Defining the Core Web Vitals thresholds](https://web.dev/articles/defining-core-web-vitals-thresholds)
- [MDN: PerformanceObserver](https://developer.mozilla.org/en-US/docs/Web/API/PerformanceObserver)
