---
title: "Окружение и инструменты"
lang: ru
track: typescript
kind: module
doc: overview
slug: 01-environment
part: 1
levels: [1, 2, 3, 4]
tags: [typescript,tsc,tsconfig,strict,type-stripping]
versions: "TypeScript 7.0.2, Node.js 24.15"
status: draft
updated: 2026-12-04
---

# Окружение и инструменты

🌐 **Русский** · [English](overview.en.md)

> Окружение TypeScript: компилятор `tsc`, файл `tsconfig.json`, строгий режим и запуск `.ts`-файлов в Node.js.

## Коротко

TypeScript — это язык плюс компилятор `tsc`. Компилятор делает две вещи: проверяет типы и (по желанию) выводит обычный JavaScript, стирая аннотации. Начиная с версии 7.0 `tsc` — нативная программа, а режим `strict` включён по умолчанию. Для запуска не обязательно компилировать: Node.js 24 умеет сам стирать типы и выполнять `.ts`, но проверки типов при этом нет.

## Ключевые идеи

- Типы существуют только на этапе компиляции; в рантайме остаётся JavaScript.
- `tsc` и запуск — разные шаги: `tsc --noEmit` проверяет, `node app.ts` или `tsx app.ts` запускает.
- `tsconfig.json` управляет проверкой и выводом; `tsc --init` создаёт стартовый файл.
- `strict` включает набор строгих проверок; в 7.0 он включён по умолчанию, и отключать его не стоит.
- Node.js стирает только «стираемый» синтаксис: `enum` и `namespace` с кодом требуют флага или `tsx`.
- Типы пакетов подключаются через `types`; в 7.0 по умолчанию подключается пустой список.

## Минимальный пример

```ts
function greet(name: string): string {
  return "Hello, " + name;
}

console.log(greet("TypeScript"));
console.log(greet(42));
```

Ошибки компилятора:

```text
snippet.ts(6,19): error TS2345: Argument of type 'number' is not assignable to parameter of type 'string'.
```

```text
Hello, TypeScript
Hello, 42
```

Ошибка найдена до запуска, но программа всё равно выполнилась: типы стёрлись, а `42` просто склеился со строкой.

## Когда применять и когда нет

| Ситуация | Выбор |
|---|---|
| Приложение или библиотека, которую поддерживают долго | TypeScript со `strict` |
| Одноразовый скрипт на пару строк | JavaScript или `node file.ts` без проверки |
| Нужно запускать `.ts` с `enum`/декораторами | `tsx` или флаг Node.js |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | установка, `tsc`, `tsconfig.json`, режим `strict`, запуск `.ts` в Node.js |
| [2. Продвинутая теория](advanced.ru.md) | `erasableSyntaxOnly`, `verbatimModuleSyntax`, расширения в импортах, `tsx`, организация проекта |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript 01-environment level 5` |
| 6. Тесты | пока не создан — `/learn typescript 01-environment level 6` |

## Связанные материалы

- Пререквизит: [01 · Окружение JavaScript](../../../javascript/modules/01-environment/overview.ru.md)
- Дальше: [02 · Базовые типы](../02-basic-types/overview.ru.md)
- Аналоги: [Python: окружение](../../../python/modules/01-environment/overview.ru.md)
- [02 · Базовые типы](../02-basic-types/overview.ru.md)
- [08 · Модули и конфигурация](../08-modules-and-tsconfig/overview.ru.md)
