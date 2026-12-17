---
title: "RxJS"
lang: ru
track: rxjs
kind: track
doc: overview
slug: rxjs
tags: [rxjs, reactive-programming, observables, typescript]
versions: "RxJS 7.8; TypeScript 6.0"
default_level: 4
status: draft
updated: 2026-12-07
---

# RxJS

🌐 **Русский** · [English](overview.en.md)

## Коротко

RxJS — библиотека для работы с потоками значений во времени. `Observable` описывает источник, операторы преобразуют и объединяют потоки, подписка запускает выполнение и позволяет всё отменить. Это удобно там, где событий много и они зависят друг от друга: ввод пользователя, веб-сокеты, цепочки запросов, повторы и таймауты. Для одного асинхронного результата обычно хватает `Promise` и `async`/`await`.

**Пререквизиты:** [JavaScript](../javascript/overview.ru.md) (замыкания, промисы) и основы [TypeScript](../typescript/overview.ru.md). RxJS активно используется в [Angular](../angular/overview.ru.md), но не зависит от него.

Незнакомые понятия объяснены в [словаре терминов](glossary.ru.md): на сайте они подсвечены в тексте, по клику открывается подсказка.

## Окружение

| Что | Инструмент |
|---|---|
| Среда | Node.js 24; материалы проверены на RxJS 7.8.2 |
| Типы | TypeScript 6.0, `tsc --strict` |
| Установка | `npm install rxjs` |
| Запустить пример | сохранить код в `main.ts` в проекте с `"type": "module"` и выполнить `node main.ts` |
| Операторы со временем | `TestScheduler` из `rxjs/testing`: виртуальное время, результат мгновенный и воспроизводимый |
| Тесты уровня 6 | vitest, `npm test` в `code/` |

> Каждый пример проверен `tsc --strict` и запуском. Новая мажорная версия RxJS находится в бете (тег `next` в npm); материалы относятся к стабильной ветке 7.

## Дорожная карта

Прогресс изучения ведётся в [PROGRESS.md](../../PROGRESS.md). Уровень детализации модулей по умолчанию: **4** (теория и самопроверка), см. [уровни детализации](../../README.ru.md#уровни-детализации).

### Часть 1. Основы

- [01 · Observable и подписки](modules/01-observables-and-subscriptions/overview.ru.md) — `Observable`, `Observer`, `subscribe`, отписка, отличие от `Promise`
- [02 · Создание потоков](modules/02-creation/overview.ru.md) — `of`, `from`, `fromEvent`, `interval`, `timer`, `defer`, `EMPTY`
- [03 · Базовые операторы](modules/03-basic-operators/overview.ru.md) — `pipe`, `map`, `filter`, `tap`, `scan`, `take`, `takeUntil`, `distinctUntilChanged`
- [04 · Операторы времени](modules/04-time-operators/overview.ru.md) — `debounceTime`, `throttleTime`, `auditTime`, `delay`, `timeout`, буферы

### Часть 2. Продвинутые темы

- [05 · Комбинирование потоков](modules/05-combination/overview.ru.md) — `combineLatest`, `forkJoin`, `merge`, `concat`, `zip`, `withLatestFrom`, `race`
- [06 · Операторы высшего порядка](modules/06-higher-order-mapping/overview.ru.md) — `switchMap`, `mergeMap`, `concatMap`, `exhaustMap`, `groupBy`, `expand`
- [07 · Subject и разделение потока](modules/07-subjects-and-sharing/overview.ru.md) — виды `Subject`, горячие и холодные потоки, `share`, `shareReplay`
- [08 · Обработка ошибок](modules/08-error-handling/overview.ru.md) — `catchError`, `retry`, `repeat`, `finalize`, уведомления
- [09 · Тестирование потоков](modules/09-testing/overview.ru.md) — `TestScheduler`, marble-диаграммы, виртуальное время

### Часть 3. Темы для опытных

- [10 · Планировщики](modules/10-schedulers/overview.ru.md) — `queue`, `asap`, `async`, `animationFrame`, `observeOn`, `subscribeOn`
- [11 · Свои операторы и устройство](modules/11-custom-operators/overview.ru.md) — композиция, `new Observable`, teardown, обратное давление
- [12 · Паттерны и подвохи](modules/12-patterns-and-pitfalls/overview.ru.md) — состояние на `scan`, кеш, polling, поиск, утечки, переход на новые версии

## Код-ревью

[Задачи на код-ревью](code-review/overview.ru.md) — изменения из PR с заложенными проблемами, темы перемешаны.

## Связанные треки

- [Angular](../angular/overview.ru.md) — основной потребитель RxJS в экосистеме фронтенда
- [JavaScript](../javascript/overview.ru.md) — промисы и цикл событий, на которых всё работает
- [TypeScript](../typescript/overview.ru.md) — типы операторов
- [gRPC и Protocol Buffers](../grpc-and-protobuf/overview.ru.md)

## Источники

- [RxJS documentation](https://rxjs.dev/guide/overview)
- [RxJS API](https://rxjs.dev/api)
- [Репозиторий RxJS](https://github.com/ReactiveX/rxjs)
