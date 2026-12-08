---
title: "09 · Тестирование потоков: экспертная теория"
lang: ru
track: rxjs
kind: module
doc: expert
slug: 09-testing
part: 2
tags: [rxjs, testing, marble-testing, virtual-time]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 09 · Тестирование потоков: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Как выглядит провал

```ts
import assert from 'node:assert/strict';
import { delay } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler((actual, expected) => {
  const frames = (log: { frame: number }[]) => log.map((entry) => entry.frame).join(',');
  assert.equal(frames(actual), frames(expected), `frames: got ${frames(actual)}, expected ${frames(expected)}`);
});

try {
  scheduler.run(({ cold, expectObservable }) => {
    // Wrong expectation on purpose: the delay is 2 ms, not 1 ms.
    expectObservable(cold('a|').pipe(delay(2))).toBe('-a|');
  });
} catch (e) {
  console.log((e as Error).message);
}
```

```text
frames: got 2,2, expected 1,2

'2,2' !== '1,2'
```

Сравнивается список событий с номерами кадров; свою функцию сравнения можно сделать нагляднее.

## Промисы и виртуальное время

```ts
import { delay, from, of } from 'rxjs';
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});
const seen: string[] = [];

scheduler.run(() => {
  of('timer').pipe(delay(1000)).subscribe((v) => seen.push(v));
  from(Promise.resolve('promise')).subscribe((v) => seen.push(v));
});

console.log('after run:', seen.join(','));
queueMicrotask(() => queueMicrotask(() => console.log('later:', seen.join(','))));
```

```text
after run: timer
later: timer,promise
```

`TestScheduler` подменяет таймеры планировщиков RxJS, но не микрозадачи. Промисы в таком тесте заменяйте на `cold`.

## Разбор диаграммы

```ts
import { TestScheduler } from 'rxjs/testing';

const scheduler = new TestScheduler(() => {});

scheduler.run(() => {
  for (const m of TestScheduler.parseMarbles('  -a (bc) 5ms |', undefined, undefined, false, true)) {
    console.log(m.frame, m.notification.kind, m.notification.kind === 'N' ? m.notification.value : '');
  }
});
```

```text
1 N a
2 N b
2 N c
11 C 
```

В `run` пробелы не значат ничего и служат для выравнивания. Группа `(bc)` стоит на кадре 2, но сдвигает время на 4 кадра.

## Справочник синтаксиса

| Знак | Значение |
|---|---|
| `-` | один кадр |
| `10ms`, `2s`, `1m` | пропуск времени, отделяется пробелами |
| `a`, `b`, `0` | значение |
| `\|` | завершение |
| `#` | ошибка |
| `()` | события одного кадра |
| `^` | точка подписки (`hot`, подписки) |
| `!` | отписка (подписки) |
| пробел | игнорируется внутри `run` |

| Помощник `run` | Назначение |
|---|---|
| `cold`, `hot` | тестовые источники |
| `expectObservable` | ожидание событий |
| `expectSubscriptions` | ожидание подписок |
| `flush` | выполнить накопленное до конца колбэка |
| `time` | число миллисекунд по диаграмме |
| `animate` | кадры для `animationFrames` |

Группа в скобках занимает столько кадров, сколько в ней символов, включая скобки.

> ⚠️ Проверить: 

## Подвохи

- Проверка в `subscribe` асинхронного потока без ожидания даёт тест, который всегда проходит.
- Без функции сравнения (`() => {}`) marble-тест ничего не проверяет.
- `100ms` без пробелов вокруг читается не так, как задумано.
- `TestScheduler` вне `run` использует 10 мс на кадр и другие правила.
- `scheduler.run` не ждёт промисов и `await` внутри колбэка.
- Общий изменяемый счётчик между тестами делает их зависимыми от порядка.
- Слишком подробные диаграммы ломаются от любой замены операторов: проверяйте поведение.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Нужен ли `TestScheduler` для `from([1,2]).pipe(map(f))`?</summary>

Нет.

→ [основы](basics.ru.md#синхронный-поток)

</details>

<details><summary>2. Ждёт ли тест реальный час?</summary>

Нет, время виртуальное.

→ [основы](basics.ru.md#виртуальное-время)

</details>

<details><summary>3. Что значит `|`?</summary>

Завершение.

→ [основы](basics.ru.md#первая-marble-диаграмма)

</details>

<details><summary>4. Сколько длится `-` внутри `run`?</summary>

Одну миллисекунду.

→ [основы](basics.ru.md#время-в-миллисекундах)

</details>

<details><summary>5. Как обозначается ошибка?</summary>

`#`.

→ [продвинутая](advanced.ru.md#ошибки)

</details>

<details><summary>6. Что проверяет `expectSubscriptions`?</summary>

Моменты подписки и отписки.

→ [продвинутая](advanced.ru.md#проверка-подписок)

</details>

<details><summary>7. Что значит `^` в `hot`?</summary>

Момент подписки теста.

→ [продвинутая](advanced.ru.md#горячий-источник)

</details>

<details><summary>8. Как проверить бесконечный поток?</summary>

Задать диаграмму отписки.

→ [продвинутая](advanced.ru.md#бесконечный-поток)

</details>

<details><summary>9. Почему промис не сработал внутри `run`?</summary>

Микрозадачи не виртуализируются.

→ [эксперт](expert.ru.md#промисы-и-виртуальное-время)

</details>

<details><summary>10. Что значат пробелы в диаграмме?</summary>

Ничего.

→ [эксперт](expert.ru.md#разбор-диаграммы)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Операторы времени](../../modules/04-time-operators/overview.ru.md)
- [08 · Обработка ошибок](../../modules/08-error-handling/overview.ru.md)
- [Тестирование в JavaScript](../../../javascript/modules/15-testing/overview.ru.md)

## Источники

- [Marble-тестирование](https://rxjs.dev/guide/testing/marble-testing)
- [TestScheduler](https://rxjs.dev/api/testing/TestScheduler)
- [lastValueFrom](https://rxjs.dev/api/index/function/lastValueFrom)
