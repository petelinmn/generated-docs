---
title: "08 · Обработка ошибок"
lang: ru
track: rxjs
kind: module
doc: overview
slug: 08-error-handling
part: 2
levels: [1, 2, 3, 4]
tags: [rxjs, error-handling, retry]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-07
---

# 08 · Обработка ошибок

🌐 **Русский** · [English](overview.en.md)

> Ошибка в RxJS — это конец потока: после `error` значений не будет. Восстановление означает подписку на что-то заново: на замену (`catchError`) или на тот же источник (`retry`).

## Коротко

Перехват, повторы, тайм-ауты и порядок операторов проверены на RxJS 7.8.2.

## Ключевые идеи

- `error` завершает поток.
- `catchError` подменяет его другим потоком.
- `retry` подписывается заново.
- `finalize` срабатывает при любом окончании.
- Порядок операторов меняет поведение.

## Минимальный пример

```ts
import { catchError, EMPTY, of, throwError } from 'rxjs';

const failing$ = throwError(() => new Error('404'));
const log = {
  next: (v: string) => console.log('next', v),
  error: (e: Error) => console.log('error', e.message),
  complete: () => console.log('complete'),
};

console.log('--- replace');
failing$.pipe(catchError(() => of('default'))).subscribe(log);

console.log('--- swallow');
failing$.pipe(catchError(() => EMPTY)).subscribe(log);

console.log('--- rethrow');
failing$
  .pipe(catchError((e: Error) => throwError(() => new Error(`load failed: ${e.message}`))))
  .subscribe(log);
```

```text
--- replace
next default
complete
--- swallow
complete
--- rethrow
error load failed: 404
```

## Когда использовать и когда нет

| Задача | Инструмент |
|---|---|
| Значение по умолчанию | `catchError` с `of` |
| Временный сбой сети | `retry` с задержкой |
| Слишком долгий ответ | `timeout` |
| Освободить ресурс, убрать индикатор | `finalize` |
| Периодический опрос | `repeat` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | catchError, retry, finalize |
| [2. Продвинутая теория](advanced.ru.md) | повторы с задержкой, repeat, materialize |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn rxjs 08-error-handling level 5` |
| 6. Тесты | пока не создан — `/learn rxjs 08-error-handling level 6` |

## Связанные материалы

- [06 · Операторы высшего порядка](../../modules/06-higher-order-mapping/overview.ru.md)
- [07 · Subject и разделение потока](../../modules/07-subjects-and-sharing/overview.ru.md)
- [Ошибки и отладка](../../../javascript/modules/14-errors-and-debugging/overview.ru.md)
- [RxJS: тестирование потоков](../09-testing/overview.ru.md)
- [RxJS: паттерны и подвохи](../12-patterns-and-pitfalls/overview.ru.md)
- [Angular: HTTP](../../../angular/modules/08-http/overview.ru.md)
