---
title: "03 · Middleware: экспертная теория"
lang: ru
track: go-web
kind: module
doc: expert
slug: 03-middleware
part: 1
tags: [golang, net-http, middleware, logging, recovery]
versions: "Go 1.27"
status: draft
updated: 2026-12-30
---

# 03 · Middleware: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

## Порядок цепочки

Типичный порядок снаружи внутрь:

| Слой | Почему здесь |
|---|---|
| идентификатор запроса | нужен всем следующим |
| журнал и метрики | видят итоговый статус, включая отказы |
| восстановление после паники | 500 попадает в журнал |
| ограничение нагрузки | отказ до дорогой работы |
| CORS | предварительный запрос идёт без токена |
| аутентификация | до бизнес-кода |
| CSRF, лимит тела | перед чтением тела |

## Паника после начала ответа

Если обработчик уже отправил часть тела, `recovery` не может сменить статус: `http.Error` только допишет текст. Надёжнее прервать соединение — `panic(http.ErrAbortHandler)` — чтобы клиент не принял обрезанный ответ за успешный.

## Горутины

`recover` действует только в своей горутине. Запущенная из обработчика горутина нуждается в собственном восстановлении и не должна использовать `w` после возврата обработчика.

## Обёртка: что ещё учесть

- `WriteHeader` с кодами 1xx может вызываться до основного статуса.
- `io.Copy` использует `ReaderFrom` оригинала; обёртка без него теряет оптимизацию отправки файлов.
- `http.TimeoutHandler` буферизует ответ и несовместим с потоковой отдачей.

## Вопросы с собеседований

<details>
<summary>Что такое middleware в Go?</summary>


`func(http.Handler) http.Handler`.


</details>

<details>
<summary>Какой слой выполнится первым?</summary>


Внешний.


</details>

<details>
<summary>Как прервать цепочку?</summary>


Ответить и не вызывать `next`.


</details>

<details>
<summary>Как узнать статус ответа?</summary>


Обернуть `ResponseWriter`.


</details>

<details>
<summary>Зачем `Unwrap`?</summary>


Чтобы `ResponseController` добрался до `Flush` и дедлайнов.


</details>

<details>
<summary>Почему ключ контекста — свой тип?</summary>


Строки разных пакетов могут совпасть.


</details>

<details>
<summary>Что класть в контекст?</summary>


Данные, живущие вместе с запросом.


</details>

<details>
<summary>Ловит ли `recover` панику в дочерней горутине?</summary>


Нет.


</details>

<details>
<summary>Чем CSRF отличается от CORS?</summary>


CSRF — защита от нежелательных действий, CORS — разрешение на чтение ответов.


</details>

<details>
<summary>Как ограничить частоту в кластере?</summary>


Общее хранилище или шлюз.


</details>

## Чек-лист code review

- `next` не вызывается после отказа.
- Восстановление после паники есть и стоит внутри журнала.
- Обёртка реализует `Unwrap`.
- Ключи контекста приватны.
- В журнал не пишутся токены и тела с личными данными.
- Метки метрик берутся из `r.Pattern`.

## Связанные материалы

- [net/http изнутри](../01-net-http/overview.ru.md)
- [Запросы и ответы](../02-requests-and-responses/overview.ru.md)
- [Синхронизация и context](../../../golang/modules/10-synchronization-and-context/overview.ru.md)
- [Журналирование и конфигурация](../../../golang/modules/14-logging-and-configuration/overview.ru.md)
- [Безопасность приложений](../../../application-security/overview.ru.md)

## Источники

- [ResponseController](https://pkg.go.dev/net/http#ResponseController)
- [http.TimeoutHandler](https://pkg.go.dev/net/http#TimeoutHandler)
- [golang.org/x/time/rate](https://pkg.go.dev/golang.org/x/time/rate)
