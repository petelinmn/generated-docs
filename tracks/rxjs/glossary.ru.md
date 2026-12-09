---
title: "Словарь терминов: RxJS"
lang: ru
track: rxjs
kind: track
doc: glossary
slug: rxjs
tags: [rxjs, glossary]
versions: "RxJS 7.8; TypeScript 6.0"
status: draft
updated: 2026-12-09
---

# Словарь терминов: RxJS

🌐 **Русский** · [English](glossary.en.md)

Короткие объяснения понятий. На сайте эти слова в тексте слегка подсвечены, по клику открывается объяснение. Подсветку можно выключить переключателем «Подсказки» в шапке сайта.

## Observable

<!-- match: observable, observables -->

Ленивый поток значений во времени: ничего не происходит, пока на него не подписались. [Подробнее](modules/01-observables-and-subscriptions/basics.ru.md)

## Подписка

<!-- match: подписка, подписки, подписку, подпиской, подписок, подписчик, подписчика, subscription, subscriptions, subscribe -->

Запуск Observable; объект подписки позволяет отписаться и освободить ресурсы. [Подробнее](modules/01-observables-and-subscriptions/basics.ru.md)

## Наблюдатель

<!-- match: наблюдатель, наблюдателя, наблюдатели, observer, observers -->

Объект с `next`, `error` и `complete`, получающий значения потока. [Подробнее](modules/01-observables-and-subscriptions/basics.ru.md)

## Холодный и горячий

<!-- match: холодный observable, горячий observable, cold observable, hot observable -->

Холодный создаёт источник на каждую подписку; горячий делит один источник между подписчиками. [Подробнее](modules/07-subjects-and-sharing/basics.ru.md)

## Оператор

<!-- match: оператор, оператора, операторы, операторов, оператору, оператором, операторе, operator, operators -->

Функция, которая принимает Observable и возвращает новый; цепочки собирают через `pipe`. [Подробнее](modules/03-basic-operators/basics.ru.md)

## pipe

<!-- match: `pipe`, `.pipe()` -->

Метод, последовательно применяющий операторы к потоку. [Подробнее](modules/03-basic-operators/basics.ru.md)

## Marble-диаграмма

<!-- match: marble diagram, marble diagrams, marble-диаграмма, marble-диаграммы, мраморная диаграмма -->

Текстовая запись потока во времени: `-a-b|`; применяется в тестах `TestScheduler`. [Подробнее](modules/09-testing/basics.ru.md)

## Subject

<!-- match: =Subject, `subject`, subjects, `behaviorsubject`, `replaysubject`, `asyncsubject` -->

Одновременно Observable и Observer: позволяет вручную отправлять значения нескольким подписчикам. [Подробнее](modules/07-subjects-and-sharing/basics.ru.md)

## Multicasting

<!-- match: multicast, multicasting, `share`, `sharereplay`, мультикаст -->

Один источник делится между несколькими подписчиками, а не запускается заново для каждого. [Подробнее](modules/07-subjects-and-sharing/basics.ru.md)

## Оператор высшего порядка

<!-- match: higher-order observable, higher-order, `switchmap`, `mergemap`, `concatmap`, `exhaustmap` -->

Observable, выдающий другие Observable; операторы `*Map` выбирают, как их объединять. [Подробнее](modules/06-higher-order-mapping/basics.ru.md)

## Противодавление

<!-- match: противодавление, backpressure, back pressure -->

Ситуация, когда источник выдаёт значения быстрее, чем потребитель успевает их обработать. [Подробнее](modules/12-patterns-and-pitfalls/basics.ru.md)

## Debounce и throttle

<!-- match: debounce, `debouncetime`, throttle, `throttletime` -->

`debounce` ждёт паузы в событиях, `throttle` пропускает не чаще заданной частоты. [Подробнее](modules/04-time-operators/basics.ru.md)

## Планировщик

<!-- match: планировщик, планировщика, планировщики, scheduler, schedulers -->

Определяет, когда и в каком контексте (микрозадача, таймер, кадр) доставляются значения. [Подробнее](modules/10-schedulers/basics.ru.md)

## Утечка подписки

<!-- match: утечка подписки, утечки подписок, утечку подписок, memory leak, `takeuntil`, `takeuntildestroyed` -->

Подписка живёт дольше, чем нужно, и держит память и работу; закрывают отпиской или `takeUntil`. [Подробнее](modules/12-patterns-and-pitfalls/basics.ru.md)

## Обработка ошибок

<!-- match: `catcherror`, `retry`, `retrywhen`, `onerrorresumenext` -->

Ошибка завершает поток; `catchError` подменяет его, `retry` подписывается заново. [Подробнее](modules/08-error-handling/basics.ru.md)

## combineLatest и forkJoin

<!-- match: `combinelatest`, `forkjoin`, `withlatestfrom`, `zip`, `merge`, `concat` -->

Операторы объединения нескольких потоков; различаются тем, когда и какие значения выдают. [Подробнее](modules/05-combination/basics.ru.md)

## Отписка

<!-- match: отмена подписки, unsubscribe, `unsubscribe` -->

Отписка останавливает поток и вызывает функцию очистки, возвращённую источником. [Подробнее](modules/01-observables-and-subscriptions/basics.ru.md)

## Пользовательский оператор

<!-- match: пользовательский оператор, пользовательского оператора, custom operator, custom operators -->

Функция вида `source => new Observable(...)` или композиция существующих операторов. [Подробнее](modules/11-custom-operators/basics.ru.md)

## Promise

<!-- match: =Promise, `firstvaluefrom`, `lastvaluefrom` -->

В отличие от Observable, Promise выполняется сразу и выдаёт одно значение; `firstValueFrom` превращает поток в Promise. [Подробнее](modules/02-creation/basics.ru.md)
