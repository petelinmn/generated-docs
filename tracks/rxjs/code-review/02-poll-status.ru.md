---
title: "02 · Опрос статуса задачи"
lang: ru
track: rxjs
kind: code-review
doc: task
slug: 02-poll-status
part: 2
tags: [code-review]
versions: "RxJS 7.8, TypeScript 7.0"
status: draft
updated: 2026-12-16
---


# 02 · Опрос статуса задачи 🟡

🌐 **Русский** · [English](02-poll-status.en.md)

**[Все задачи](overview.ru.md)**

## Контекст PR

Страница опрашивает сервер, пока задача не завершится. Требования:

- Первый опрос — сразу, следующие — раз в секунду.
- Два опроса одновременно не выполняются: если ответ ещё не пришёл, очередной тик пропускается, а запрос не отменяется.
- Эмитятся все статусы, **включая** финальный `'done'`, после чего поток завершается.
- Неудавшийся опрос повторяется до 3 раз с паузой 2 секунды; потом ошибка передаётся дальше.
- Отписка прекращает опрос.

## Код

`poll-status.ts`:

```typescript
import { interval, Observable, retry, switchMap, takeWhile } from 'rxjs';

export function pollStatus(check: () => Observable<string>): Observable<string> {
  return interval(1000).pipe(
    switchMap(() => check()),
    takeWhile((status) => status !== 'done'),
    retry(3),
  );
}
```

## Как проходить

Напиши замечания так, как оставил бы их в PR: строка, что случится, насколько это серьёзно, как исправить. Только после этого открывай разбор.

## Разбор

<details><summary>Сколько здесь проблем</summary>

**4 проблемы:** 2 блокера и 2 важные. Ещё есть одно место, которое выглядит подозрительно, но верно.

</details>

<details><summary>Проблема 1</summary>

**Строка 4 · важно · первый опрос через секунду**

`interval(1000)` ждёт период перед первым значением. Для «сразу, затем каждую секунду» — `timer(0, 1000)`.

**Комментарий к PR:** «`timer(0, 1000)` вместо `interval`»

</details>

<details><summary>Проблема 2</summary>

**Строка 5 · блокер · `switchMap` отменяет медленный опрос**

Если ответ приходит дольше секунды, каждый тик отменяет предыдущий запрос, и ни один не завершается: статус не показывается никогда. Нужен `exhaustMap`: он игнорирует тики, пока внутренний поток занят.

**Комментарий к PR:** «Блокер: нужен `exhaustMap`»

</details>

<details><summary>Проблема 3</summary>

**Строка 6 · блокер · финальный статус теряется**

По умолчанию `takeWhile` не пропускает элемент, на котором условие стало ложным. Подписчик никогда не увидит `'done'` и не узнает, чем закончилась задача. Второй аргумент `inclusive = true`.

**Комментарий к PR:** «Блокер: `takeWhile(..., true)`»

</details>

<details><summary>Проблема 4</summary>

**Строка 7 · важно · повтор без паузы, и на внешнем потоке**

`retry(3)` повторяет сразу, а на упавшем сервисе это три мгновенных запроса подряд. Он ещё и пересоздаёт весь внешний поток, то есть таймер. Используй `retry({ count: 3, delay: 2000 })` на самом запросе.

**Комментарий к PR:** «Повтор с задержкой, на внутреннем запросе»

</details>

<details><summary>Ловушки: что здесь в порядке</summary>

**Строка 3.** Функция принимает фабрику, а не готовый `Observable`: каждый опрос должен создавать новый запрос. Так и надо.

</details>

<details><summary>Замечания вне счёта</summary>

Опрос раз в секунду без ограничения по времени может длиться вечно; для долгих задач стоит добавить `timeout` или рост интервала.

</details>

<details><summary>Исправленный код и тесты</summary>

Тесты показывают проблемы на исходном коде и проверяют исправления: [code/fixed/poll-status.ts](code/fixed/poll-status.ts), [code/tests/poll-status.test.ts](code/tests/poll-status.test.ts).

```bash
cd tracks/rxjs/code-review/code
npx vitest run poll-status
```

</details>

<details><summary>Связанные материалы</summary>

- [06 · Операторы высшего порядка](../modules/06-higher-order-mapping/overview.ru.md)
- [08 · Обработка ошибок](../modules/08-error-handling/overview.ru.md)
- [04 · Операторы времени](../modules/04-time-operators/overview.ru.md)

</details>

<details><summary>Источники</summary>

- [exhaustMap](https://rxjs.dev/api/operators/exhaustMap)
- [takeWhile](https://rxjs.dev/api/operators/takeWhile)
- [retry](https://rxjs.dev/api/operators/retry)

</details>
