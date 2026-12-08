---
title: "19 · Проектирование и идиомы: экспертная теория"
lang: ru
track: golang
kind: module
doc: expert
slug: 19-design-and-idioms
part: 3
tags: [golang, project-layout, api-design, dependency-injection, idioms]
versions: "Go 1.27"
status: draft
updated: 2026-12-08
---

# 19 · Проектирование и идиомы: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Именование и документация

- Имя пакета короткое, в нижнем регистре, без подчёркиваний; вызов читается как `http.Client`, а не `http.HTTPClient`.
- Без префикса `Get` у геттеров: `u.Name()`.
- Интерфейс из одного метода — с суффиксом `-er`: `Reader`, `Notifier`.
- Аббревиатуры в одном регистре: `userID`, `ServeHTTP`.
- Чем короче область видимости, тем короче имя.
- Комментарий экспортированного имени начинается с этого имени; его показывает `go doc`.
- Сентинельные ошибки — `ErrXxx`, типы ошибок — `XxxError`; тексты ошибок со строчной буквы и без точки.

## Контракты API

- «Принимайте интерфейсы, возвращайте конкретные типы».
- `context.Context` — первый параметр, не поле структуры.
- Библиотека не вызывает `os.Exit`, `log.Fatal` и не паникует на ожидаемых ошибках.
- Библиотека не запускает горутину без способа её остановить; кто запустил, тот и ждёт.
- По возможности функция синхронна: конкурентность добавит вызывающий.
- Документируйте, безопасен ли тип для горутин и кто владеет переданным срезом или картой.
- Добавление метода в экспортированный интерфейс и поля в структуру, создаваемую без имён полей, ломает чужой код.
- Нет глобального изменяемого состояния и работы в `init`.

## Чек-лист ревью

| Проверка | Инструмент |
|---|---|
| Форматирование | `gofmt` |
| Подозрительные конструкции | `go vet` |
| Расширенный статический анализ | `staticcheck`, `golangci-lint` |
| Гонки | `go test -race` |
| Уязвимости зависимостей | `govulncheck` |
| Устаревшие приёмы | `go fix` |
| Ошибки не игнорируются, горутины завершаются, ресурсы закрываются | глаза |

Ориентиры по стилю — Effective Go и Go Code Review Comments. Распространённые «стандартные макеты» из чужих репозиториев не являются официальными: официальное руководство по структуре модуля — go.dev/doc/modules/layout.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Зачем `internal`?</summary>

Скрыть пакеты от внешнего импорта.

→ [основы](basics.ru.md#структура-сервиса)

</details>

<details><summary>2. Как делить на пакеты?</summary>

По предметным областям.

→ [основы](basics.ru.md#структура-сервиса)

</details>

<details><summary>3. Нужен ли DI-контейнер?</summary>

Обычно нет.

→ [основы](basics.ru.md#подмены-в-тестах)

</details>

<details><summary>4. Разрешены ли циклы импорта?</summary>

Нет.

→ [основы](basics.ru.md#циклы-импорта)

</details>

<details><summary>5. Что значит полезное нулевое значение?</summary>

Тип работает без конструктора.

→ [продвинутая](advanced.ru.md#полезное-нулевое-значение)

</details>

<details><summary>6. Когда нужны функциональные опции?</summary>

При многих необязательных настройках.

→ [продвинутая](advanced.ru.md#функциональные-опции)

</details>

<details><summary>7. Почему `err != nil` при нулевом указателе?</summary>

Интерфейс хранит тип.

→ [продвинутая](advanced.ru.md#типизированный-nil)

</details>

<details><summary>8. Когда выполняется `defer`?</summary>

При возврате из функции.

→ [продвинутая](advanced.ru.md#defer-в-цикле)

</details>

<details><summary>9. Где передавать `context`?</summary>

Первым параметром.

→ [эксперт](expert.ru.md#контракты-api)

</details>

<details><summary>10. Может ли библиотека вызывать `log.Fatal`?</summary>

Не должна.

→ [эксперт](expert.ru.md#контракты-api)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [04 · Интерфейсы](../../modules/04-interfaces/overview.ru.md)
- [05 · Ошибки](../../modules/05-errors/overview.ru.md)
- [06 · Пакеты и модули](../../modules/06-packages-and-modules/overview.ru.md)
- [07 · Тестирование](../../modules/07-testing/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование для тестируемости](../../../software-design/modules/14-designing-for-testability/overview.ru.md)
- [Архитектура в C#](../../../csharp/modules/21-architecture/overview.ru.md)

## Источники

- [Organizing a Go module](https://go.dev/doc/modules/layout)
- [Effective Go](https://go.dev/doc/effective_go)
- [Go Code Review Comments](https://go.dev/wiki/CodeReviewComments)
- [Package names](https://go.dev/blog/package-names)
- [Go doc comments](https://go.dev/doc/comment)
- [Frequently asked questions: nil error](https://go.dev/doc/faq#nil_error)
