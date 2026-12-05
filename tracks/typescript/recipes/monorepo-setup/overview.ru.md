---
title: "Монорепозиторий"
lang: ru
track: typescript
kind: recipe
doc: overview
slug: monorepo-setup
part: 3
levels: [1, 2, 3, 4]
tags: [monorepo,npm-workspaces,project-references,composite,tsc-build,typescript]
versions: "TypeScript 7.0.2, Node.js 24.15, npm 11"
status: draft
updated: 2026-12-04
---

# Монорепозиторий

🌐 **Русский** · [English](overview.en.md)

> Рецепт: монорепозиторий на TypeScript — npm workspaces для связи пакетов, общий базовый `tsconfig`, ссылки между проектами (project references) и сборка `tsc -b`, которая пересобирает только изменившееся.

## Коротко

Монорепозиторий хранит несколько пакетов в одном репозитории. Три составляющие: **workspaces** npm связывают пакеты между собой (пакет `@demo/app` видит `@demo/core` без публикации), **project references** сообщают компилятору порядок сборки и границы проектов, а **базовый `tsconfig.base.json`** убирает дублирование настроек. Команда `tsc -b` собирает проекты по порядку и пропускает актуальные. Рецепт опирается на [модуль 16](../../modules/16-build-and-monorepos/overview.ru.md) и [модуль 20](../../modules/20-compiler-performance/overview.ru.md).

## Ключевые идеи

- `"workspaces": ["packages/*"]` — пакеты связываются при `npm install`.
- У каждого пакета свой `tsconfig.json` с `composite` и `references` на зависимости.
- Корневой `tsconfig.json` содержит только ссылки (`"files": []`).
- Общие настройки — в `tsconfig.base.json`, пакеты наследуют их через `extends`.
- `tsc -b` собирает по графу ссылок; `tsc -b --clean` удаляет результат.
- Потребитель берёт зависимость по `exports` и `types`, как у обычного пакета.
- Корневые скрипты (`build`, `clean`) дают единый вход для людей и CI.

## Минимальный пример

```text
.
├── package.json
├── tsconfig.json
├── tsconfig.base.json
└── packages
    ├── core
    │   ├── package.json
    │   ├── tsconfig.json
    │   └── src/index.ts
    └── app
        ├── package.json
        ├── tsconfig.json
        └── src/main.ts
```

```console
$ npm install
added 2 packages
$ npm run build
$ node packages/app/dist/main.js
3
```

## Когда использовать и когда нет

| Ситуация | Подход |
|---|---|
| Несколько связанных пакетов с общим кодом | монорепозиторий |
| Один пакет | обычный проект |
| Нужно публиковать пакеты | см. [публикацию библиотеки](../library-publishing/overview.ru.md) |
| Очень большой монорепозиторий | кэширование и оркестраторы (например, Nx, Turborepo) |

- ❌ Не оставляйте связи между пакетами «по относительному пути» (`../core/src`): ломаются границы проектов.
- ❌ Не забывайте `references`: без них `tsc -b` не знает порядок.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `workspaces`, `tsconfig.base.json`, `references`, `tsc -b` |
| [2. Продвинутая теория](advanced.ru.md) | инкрементальная сборка, очистка, ошибки зависимостей |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn typescript monorepo-setup level 5` |
| 6. Тесты | пока не создан — `/learn typescript monorepo-setup level 6` |

## Связанные материалы

- [16 · Сборка и монорепозитории](../../modules/16-build-and-monorepos/overview.ru.md)
- [20 · Производительность компилятора](../../modules/20-compiler-performance/overview.ru.md)
- [Публикация библиотеки](../library-publishing/overview.ru.md)
