---
title: "20 · Внутреннее устройство и миграции: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 20-internals-and-migration
part: 3
tags: [angular, compiler, ivy, migration]
versions: "Angular 22.3; Angular CLI 22.3"
status: draft
updated: 2026-12-08
---

# 20 · Внутреннее устройство и миграции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Что меняет обновление до 22

| Миграция в `@angular/core` | Что делает, чтобы сохранить поведение |
|---|---|
| `change-detection-eager` | добавляет `ChangeDetectionStrategy.Eager` компонентам |
| `http-xhr-backend` | добавляет `withXhr`, где используется XHR |
| `strict-templates-default` | пишет `strictTemplates: false`, если не задано |
| `incremental-hydration` | добавляет `withNoIncrementalHydration()` |
| `safe-optional-chaining` | оборачивает `?.` в шаблонах ради прежнего `null` |
| `can-match-snapshot-required` | добавляет третий аргумент вызовам `canMatch` |

После обновления эти заглушки стоит постепенно убирать.

> ⚠️ Проверить: 

## Схемы по запросу

| Схема `@angular/core:…` | Переводит на |
|---|---|
| `standalone` | standalone-компоненты |
| `control-flow` | `@if`, `@for`, `@switch` |
| `inject` | `inject()` |
| `signal-inputs`, `signal-queries`, `outputs`, `signals` | сигнальные API |
| `route-lazy-loading` | ленивые маршруты |
| `ngclass-to-class`, `ngstyle-to-style` | обычные привязки |
| `common-to-standalone` | отдельные импорты вместо `CommonModule` |
| `self-closing-tags` | самозакрывающиеся теги |
| `cleanup-unused-imports` | удаление лишних импортов |
| `service` | `@Service` вместо `@Injectable` |

## Компиляция

| Понятие | Смысл |
|---|---|
| AOT | шаблоны компилируются при сборке; режим по умолчанию |
| JIT | компиляция в браузере; в production не нужна |
| Ivy | текущий компилятор и runtime: инструкции вместо промежуточного дерева |
| partial compilation | формат библиотек, досборка в приложении |
| проверка типов шаблонов | `strictTemplates` |
| `ɵ` в имени | внутреннее API, не использовать в своём коде |

> ⚠️ Проверить: 

## Подвохи

- Прыжок через несколько мажорных версий пропускает миграции.
- Миграция переписывает файлы: запускайте на чистом дереве и читайте diff.
- Часть случаев миграция пропускает молча, пока не задан `--insert-todos`.
- После миграции могут остаться лишние импорты.
- Код, опирающийся на `ɵ`-имена, ломается при обновлении.
- Сторонние библиотеки задают потолок версии.
- Сигнал, прочитанный после `await` внутри `computed` или `effect`, не отслеживается.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Как переходить через несколько версий?</summary>

По одной мажорной.

→ [основы](basics.ru.md#обновление-версии)

</details>

<details><summary>2. Что делает `control-flow`?</summary>

Заменяет `*ngIf` и `*ngFor` блоками.

→ [основы](basics.ru.md#стало)

</details>

<details><summary>3. Почему вход мог не мигрировать?</summary>

Его сужение типа сломалось бы.

→ [основы](basics.ru.md#что-осталось-руками)

</details>

<details><summary>4. Что означают `rf & 1` и `rf & 2`?</summary>

Создание и обновление.

→ [продвинутая](advanced.ru.md#что-делает-компилятор)

</details>

<details><summary>5. Когда вычисляется `computed`?</summary>

При чтении, если зависимости изменились.

→ [продвинутая](advanced.ru.md#ленивый-граф)

</details>

<details><summary>6. Что, если результат `computed` не изменился?</summary>

Зависимые не пересчитываются.

→ [продвинутая](advanced.ru.md#равное-значение-останавливает-волну)

</details>

<details><summary>7. Увидит ли эффект каждое промежуточное значение?</summary>

Нет.

→ [продвинутая](advanced.ru.md#без-промежуточных-состояний)

</details>

<details><summary>8. Зачем миграция добавляет `Eager`?</summary>

Сохранить прежнее поведение.

→ [эксперт](expert.ru.md#что-меняет-обновление-до-22)

</details>

<details><summary>9. Что такое AOT?</summary>

Компиляция при сборке.

→ [эксперт](expert.ru.md#компиляция)

</details>

<details><summary>10. Можно ли использовать `ɵ`-API?</summary>

Не следует.

→ [эксперт](expert.ru.md#компиляция)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [01 · Основы и CLI](../../modules/01-basics-and-cli/overview.ru.md)
- [03 · Сигналы](../../modules/03-signals/overview.ru.md)
- [12 · Обнаружение изменений](../../modules/12-change-detection/overview.ru.md)

## Источники

- [Migrations](https://angular.dev/reference/migrations)
- [ng update](https://angular.dev/cli/update)
- [Versioning and releases](https://angular.dev/reference/releases)
- [AOT compilation](https://angular.dev/tools/cli/aot-compiler)
- [Signals](https://angular.dev/guide/signals)
