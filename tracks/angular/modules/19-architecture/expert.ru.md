---
title: "19 · Архитектура приложения: экспертная теория"
lang: ru
track: angular
kind: module
doc: expert
slug: 19-architecture
part: 3
tags: [angular, architecture, dependency-injection, style-guide]
versions: "Angular 22.3; TypeScript 6.0"
status: draft
updated: 2026-12-08
---

# 19 · Архитектура приложения: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Проверка направления зависимостей

```ts
// Features may use shared code, but not each other.
const files: Record<string, string> = {
  'features/cart/cart.ts': `import { money } from '../../shared/money';`,
  'features/orders/orders.ts': `import { Cart } from '../cart/cart';`,
  'shared/money.ts': ``,
};

const area = (path: string) => /^features\/[^/]+|^shared/.exec(path)![0];
const target = (from: string, spec: string) => new URL(spec, `file:///${from}`).pathname.slice(1);

for (const [file, source] of Object.entries(files)) {
  for (const [, spec] of source.matchAll(/from '(\.[^']+)'/g)) {
    const to = area(target(file, spec));
    if (to !== area(file) && to !== 'shared') console.log(`${file} must not import ${to}`);
  }
}
```

```text
features/orders/orders.ts must not import features/cart
```

Это учебная версия: в проекте то же делают правила линтера или инструмент монорепозитория, и запускают их в CI.

## Библиотеки

```bash
ng generate library ui-kit
ng build ui-kit
```

| Что | Правило |
|---|---|
| публичный API | то, что экспортирует `public-api.ts` |
| зависимости `@angular/*` | `peerDependencies`, чтобы не получить вторую копию Angular |
| подключение из приложения | по имени пакета, из собранного `dist`, а не из исходников |
| публикация | `npm publish` из `dist/ui-kit` |

Библиотека окупается, когда код нужен нескольким приложениям.

> ⚠️ Проверить: 

## Компромиссы

| Решение | Выигрыш | Цена |
|---|---|---|
| абстракция над данными | замена и тесты | лишний класс на каждый источник |
| фасад над стором | компоненты проще | прослойка, повторяющая методы |
| общая папка `shared` | меньше повторов | легко превращается в свалку |
| глобальный стор | всё в одном месте | всё связано со всем |
| ранние библиотеки | жёсткие границы | сборка и версии до того, как они нужны |
| micro-frontends | независимые релизы команд | сложность загрузки и общих зависимостей |

> ⚠️ Проверить: 

## Подвохи

- Компонент на сотни строк с HTTP, расчётами и разметкой.
- Циклические импорты между разделами.
- Реэкспорт всего через `index.ts` тянет лишнее в бандл.
- Корневой сервис, нужный одному разделу, не освобождается при уходе из него.
- Наследование компонентов вместо композиции и директив.
- Абстракция с единственной реализацией «на будущее».
- Бизнес-правила в шаблоне.

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Как группировать файлы?</summary>

По функциональности.

→ [основы](basics.ru.md#папки-по-функциональности)

</details>

<details><summary>2. Что делает презентационный компонент?</summary>

Показывает входы и сообщает о событиях.

→ [основы](basics.ru.md#отображение-и-связь-с-состоянием)

</details>

<details><summary>3. Какой модификатор для члена, читаемого только шаблоном?</summary>

`protected`.

→ [основы](basics.ru.md#правила-для-классов)

</details>

<details><summary>4. Почему абстрактный класс удобнее интерфейса?</summary>

Он существует во время работы и служит токеном.

→ [продвинутая](advanced.ru.md#зависимость-от-абстракции)

</details>

<details><summary>5. Что даёт `makeEnvironmentProviders`?</summary>

Запрещает подключать в компоненте.

→ [продвинутая](advanced.ru.md#функция-provide)

</details>

<details><summary>6. Как перехватить необработанные ошибки?</summary>

Своим `ErrorHandler`.

→ [продвинутая](advanced.ru.md#единая-обработка-ошибок)

</details>

<details><summary>7. Где проверять правила импортов?</summary>

В CI.

→ [эксперт](expert.ru.md#проверка-направления-зависимостей)

</details>

<details><summary>8. Куда класть `@angular/core` в библиотеке?</summary>

В `peerDependencies`.

→ [эксперт](expert.ru.md#библиотеки)

</details>

<details><summary>9. Цена абстракции без второй реализации?</summary>

Лишний код без пользы.

→ [эксперт](expert.ru.md#компромиссы)

</details>

<details><summary>10. Освобождается ли корневой сервис при уходе из раздела?</summary>

Нет.

→ [эксперт](expert.ru.md#подвохи)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
- [05 · Внедрение зависимостей](../../modules/05-dependency-injection/overview.ru.md)
- [11 · Управление состоянием](../../modules/11-state-management/overview.ru.md)
- [17 · Динамические компоненты и DI](../../modules/17-dynamic-components-and-advanced-di/overview.ru.md)
- [Внедрение зависимостей](../../../software-design/modules/07-dependency-injection/overview.ru.md)
- [Проектирование под тестируемость](../../../software-design/modules/14-designing-for-testability/overview.ru.md)

## Источники

- [Style guide](https://angular.dev/style-guide)
- [Creating libraries](https://angular.dev/tools/libraries/creating-libraries)
- [makeEnvironmentProviders](https://angular.dev/api/core/makeEnvironmentProviders)
- [provideAppInitializer](https://angular.dev/api/core/provideAppInitializer)
- [ErrorHandler](https://angular.dev/api/core/ErrorHandler)
